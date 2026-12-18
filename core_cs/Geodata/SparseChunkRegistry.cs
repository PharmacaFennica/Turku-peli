using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Godot;

namespace ProjektAura.Core.Geodata;

public sealed class RegistryIntegrityReport
{
    public bool Ok { get; init; }
    public int RegisteredChunkCount { get; init; }
    public int BuildingCount { get; init; }
    public int BridgeCount { get; init; }
    public int CrossBoundaryCount { get; init; }
    public int CheckedSeamEdges { get; init; }
    public double MaxSeamGapM { get; init; }
    public List<string> DuplicateIds { get; } = new();
    public List<string> OwnerMismatches { get; } = new();
    public List<string> InvalidFloorLevels { get; } = new();
}

/// <summary>
/// Sparse 150 x 150 m chunk registry backed by Turku open geodata JSON manifests.
/// Loads only chunks present in the registry and never instantiates empty grids.
/// </summary>
public sealed class SparseChunkRegistry
{
    public GeoCoordinateContract Contract { get; }
    public GeodataRegistryDto RawRegistry { get; }
    public HistoricalMapGeoref? HistoricalMap { get; }

    private readonly Dictionary<ChunkId, ChunkRegistryEntryDto> _entries = new();
    private readonly Dictionary<ChunkId, (GeodataChunkDto Data, N2000ElevationTile Elevation)> _cache = new();

    public int RegisteredChunkCount => _entries.Count;

    private SparseChunkRegistry(GeoCoordinateContract contract, GeodataRegistryDto registry, HistoricalMapGeoref? historicalMap)
    {
        Contract = contract;
        RawRegistry = registry;
        HistoricalMap = historicalMap;
        foreach (ChunkRegistryEntryDto entry in registry.Chunks)
        {
            var id = new ChunkId(entry.ChunkX, entry.ChunkZ);
            _entries[id] = entry;
        }
    }

    public static SparseChunkRegistry LoadFromResource(string registryResPath)
    {
        if (!FileAccess.FileExists(registryResPath))
            throw new System.IO.FileNotFoundException($"Geodata registry resource not found: {registryResPath}");

        string raw = FileAccess.GetFileAsString(registryResPath);
        var registry = JsonSerializer.Deserialize<GeodataRegistryDto>(raw)
            ?? throw new InvalidOperationException($"Failed to deserialize registry: {registryResPath}");

        var contract = GeoCoordinateContract.LoadFromResource(registry.ContractPath);
        if (Math.Abs(registry.ChunkSizeM - contract.ChunkSizeM) > 1e-6)
            throw new InvalidOperationException("Registry chunk size does not match coordinate contract.");

        HistoricalMapGeoref? historicalMap = null;
        if (!string.IsNullOrEmpty(contract.HistoricalMapGeorefPath) && FileAccess.FileExists(contract.HistoricalMapGeorefPath))
        {
            historicalMap = HistoricalMapGeoref.LoadFromResource(contract.HistoricalMapGeorefPath);
        }

        return new SparseChunkRegistry(contract, registry, historicalMap);
    }

    public bool HasChunk(ChunkId id) => _entries.ContainsKey(id);

    public IReadOnlyCollection<ChunkId> GetRegisteredChunkIds() => _entries.Keys;

    public (GeodataChunkDto Data, N2000ElevationTile Elevation) LoadChunk(ChunkId id)
    {
        if (_cache.TryGetValue(id, out var cached))
            return cached;

        if (!_entries.TryGetValue(id, out ChunkRegistryEntryDto? entry))
            throw new KeyNotFoundException($"Chunk {id.Key} is not registered in the sparse geodata index.");

        if (!FileAccess.FileExists(entry.ResourcePath))
            throw new System.IO.FileNotFoundException($"Chunk file missing: {entry.ResourcePath}");

        string raw = FileAccess.GetFileAsString(entry.ResourcePath);
        var dto = JsonSerializer.Deserialize<GeodataChunkDto>(raw)
            ?? throw new InvalidOperationException($"Failed to deserialize chunk: {entry.ResourcePath}");

        if (dto.ChunkX != id.X || dto.ChunkZ != id.Z)
            throw new InvalidOperationException($"Chunk coordinate mismatch in {entry.ResourcePath}.");

        var tile = new N2000ElevationTile(id, Contract, dto.Elevation);
        var pair = (dto, tile);
        _cache[id] = pair;
        return pair;
    }

    public RegistryIntegrityReport ValidateAllRegisteredChunks()
    {
        var seenIds = new HashSet<string>(StringComparer.Ordinal);
        var duplicates = new List<string>();
        var ownerMismatches = new List<string>();
        var invalidFloorLevels = new List<string>();
        var loaded = new Dictionary<ChunkId, (GeodataChunkDto Data, N2000ElevationTile Elevation)>();

        int buildings = 0;
        int bridges = 0;
        int crossBoundary = 0;

        foreach (ChunkId id in _entries.Keys.OrderBy(c => c.X).ThenBy(c => c.Z))
        {
            var chunk = LoadChunk(id);
            loaded[id] = chunk;

            foreach (GeoBuildingDto b in chunk.Data.Buildings)
            {
                buildings++;
                if (!seenIds.Add(b.FeatureId))
                    duplicates.Add(b.FeatureId);

                if (b.CrossesChunkBoundary)
                    crossBoundary++;

                if (b.FloorLevel < LocalWorldPoint3D.MinFloorLevel || b.FloorLevel > LocalWorldPoint3D.MaxFloorLevel)
                    invalidFloorLevels.Add(b.FeatureId);

                if (b.AnchorLocalXz.Count >= 2 && b.OwnerChunk.Count >= 2)
                {
                    ChunkId computed = Contract.LocalToChunk(b.AnchorLocalXz[0], b.AnchorLocalXz[1]);
                    if (computed != id || b.OwnerChunk[0] != id.X || b.OwnerChunk[1] != id.Z)
                        ownerMismatches.Add(b.FeatureId);
                }
                else
                {
                    ownerMismatches.Add(b.FeatureId);
                }
            }

            foreach (GeoBridgeDto br in chunk.Data.Bridges)
            {
                bridges++;
                if (!seenIds.Add(br.FeatureId))
                    duplicates.Add(br.FeatureId);

                if (br.CrossesChunkBoundary)
                    crossBoundary++;

                if (br.AnchorLocalXz.Count >= 2 && br.OwnerChunk.Count >= 2)
                {
                    ChunkId computed = Contract.LocalToChunk(br.AnchorLocalXz[0], br.AnchorLocalXz[1]);
                    if (computed != id || br.OwnerChunk[0] != id.X || br.OwnerChunk[1] != id.Z)
                        ownerMismatches.Add(br.FeatureId);
                }
                else
                {
                    ownerMismatches.Add(br.FeatureId);
                }
            }
        }

        double maxSeamGap = 0.0;
        int seamEdges = 0;

        foreach (var (id, (_, tile)) in loaded)
        {
            var eastId = new ChunkId(id.X + 1, id.Z);
            if (loaded.TryGetValue(eastId, out var east))
            {
                seamEdges++;
                int lastCol = tile.GridWidth - 1;
                for (int iz = 0; iz < tile.GridHeight; iz++)
                {
                    double gap = Math.Abs(tile.GetVertexHeight(lastCol, iz) - east.Elevation.GetVertexHeight(0, iz));
                    maxSeamGap = Math.Max(maxSeamGap, gap);
                }
            }

            var southId = new ChunkId(id.X, id.Z + 1);
            if (loaded.TryGetValue(southId, out var south))
            {
                seamEdges++;
                int lastRow = tile.GridHeight - 1;
                for (int ix = 0; ix < tile.GridWidth; ix++)
                {
                    double gap = Math.Abs(tile.GetVertexHeight(ix, lastRow) - south.Elevation.GetVertexHeight(ix, 0));
                    maxSeamGap = Math.Max(maxSeamGap, gap);
                }
            }
        }

        var report = new RegistryIntegrityReport
        {
            Ok = duplicates.Count == 0 && ownerMismatches.Count == 0 && invalidFloorLevels.Count == 0 && maxSeamGap < 1e-6,
            RegisteredChunkCount = _entries.Count,
            BuildingCount = buildings,
            BridgeCount = bridges,
            CrossBoundaryCount = crossBoundary,
            CheckedSeamEdges = seamEdges,
            MaxSeamGapM = maxSeamGap
        };
        report.DuplicateIds.AddRange(duplicates);
        report.OwnerMismatches.AddRange(ownerMismatches);
        report.InvalidFloorLevels.AddRange(invalidFloorLevels);
        return report;
    }
}
