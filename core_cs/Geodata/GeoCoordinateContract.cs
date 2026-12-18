using System;
using System.Collections.Generic;
using System.Text.Json;
using Godot;

namespace ProjektAura.Core.Geodata;

/// <summary>
/// Immutable P5.5 coordinate contract for Turku 1:1 (EPSG:3067 <-> local X east, Z south,
/// N2000 height, chunk-local UV phase, and shared world-to-map normalized projection).
/// </summary>
public sealed class GeoCoordinateContract
{
    public GeodataContractDto Raw { get; }
    public string Crs => Raw.Crs;
    public string VerticalDatum => Raw.VerticalDatum;
    public double ScaleMetersPerUnit => Raw.ScaleMetersPerUnit;
    public double ChunkSizeM => Raw.ChunkSizeM;
    public double OriginE0 => Raw.Origin.E0;
    public double OriginN0 => Raw.Origin.N0;
    public double? WaterSurfaceN2000M => Raw.WaterSurfaceN2000M;
    public double WaterSurfaceReferenceEstimateM => Raw.WaterSurfaceReferenceEstimateM;
    public string? HistoricalMapGeorefPath => Raw.HistoricalMapGeorefPath;
    public BoundsXzDto WorldMapBoundsLocalXz => Raw.WorldMapBoundsLocalXz;
    public IReadOnlyList<ControlPointDto> ControlPoints => Raw.ControlPoints;

    public GeoCoordinateContract(GeodataContractDto dto)
    {
        Raw = dto ?? throw new ArgumentNullException(nameof(dto));
        if (dto.Crs != "EPSG:3067")
            throw new InvalidOperationException($"Unsupported CRS '{dto.Crs}'; expected 'EPSG:3067'.");
        if (dto.VerticalDatum != "N2000")
            throw new InvalidOperationException($"Unsupported vertical datum '{dto.VerticalDatum}'; expected 'N2000'.");
        if (dto.ScaleMetersPerUnit <= 0.0)
            throw new InvalidOperationException("ScaleMetersPerUnit must be positive.");
        if (dto.ChunkSizeM <= 0.0)
            throw new InvalidOperationException("ChunkSizeM must be positive.");
    }

    public static GeoCoordinateContract LoadFromResource(string resPath)
    {
        if (!FileAccess.FileExists(resPath))
            throw new System.IO.FileNotFoundException($"Geodata contract resource not found: {resPath}");
        string raw = FileAccess.GetFileAsString(resPath);
        var dto = JsonSerializer.Deserialize<GeodataContractDto>(raw)
            ?? throw new InvalidOperationException($"Failed to deserialize geodata contract: {resPath}");
        return new GeoCoordinateContract(dto);
    }

    public LocalWorldPoint2D Epsg3067ToLocal(double e, double n)
    {
        double x = (e - OriginE0) / ScaleMetersPerUnit;
        double z = (OriginN0 - n) / ScaleMetersPerUnit;
        return new LocalWorldPoint2D(x, z);
    }

    public Epsg3067Point LocalToEpsg3067(double x, double z)
    {
        double e = OriginE0 + x * ScaleMetersPerUnit;
        double n = OriginN0 - z * ScaleMetersPerUnit;
        return new Epsg3067Point(e, n);
    }

    public Vector3 ToGodotVector3(double e, double n, double heightN2000M)
    {
        LocalWorldPoint2D p = Epsg3067ToLocal(e, n);
        return new Vector3((float)p.X, (float)heightN2000M, (float)p.Z);
    }

    public ChunkId LocalToChunk(double x, double z)
    {
        return ChunkId.FromLocalPosition(x, z, ChunkSizeM);
    }

    public ChunkId Epsg3067ToChunk(double e, double n)
    {
        LocalWorldPoint2D p = Epsg3067ToLocal(e, n);
        return LocalToChunk(p.X, p.Z);
    }

    public void GetChunkWorldBounds(ChunkId chunk, out double minX, out double maxX, out double minZ, out double maxZ)
    {
        minX = chunk.X * ChunkSizeM;
        maxX = minX + ChunkSizeM;
        minZ = chunk.Z * ChunkSizeM;
        maxZ = minZ + ChunkSizeM;
    }

    public void GetChunkEpsg3067Bounds(ChunkId chunk, out double minE, out double maxE, out double minN, out double maxN)
    {
        GetChunkWorldBounds(chunk, out double minX, out double maxX, out double minZ, out double maxZ);
        Epsg3067Point nw = LocalToEpsg3067(minX, minZ);
        Epsg3067Point se = LocalToEpsg3067(maxX, maxZ);
        minE = nw.E;
        maxE = se.E;
        minN = se.N;
        maxN = nw.N;
    }

    public static (double U, double V) WorldToMapNormalized(
        double x,
        double z,
        double mapMinX,
        double mapMaxX,
        double mapMinZ,
        double mapMaxZ)
    {
        double u = (x - mapMinX) / (mapMaxX - mapMinX);
        double v = (z - mapMinZ) / (mapMaxZ - mapMinZ);
        return (u, v);
    }

    public static LocalWorldPoint2D MapNormalizedToWorld(
        double u,
        double v,
        double mapMinX,
        double mapMaxX,
        double mapMinZ,
        double mapMaxZ)
    {
        double x = mapMinX + u * (mapMaxX - mapMinX);
        double z = mapMinZ + v * (mapMaxZ - mapMinZ);
        return new LocalWorldPoint2D(x, z);
    }

    public (double U, double V) WorldToCorridorMapNormalized(double x, double z)
    {
        return WorldToMapNormalized(
            x, z,
            WorldMapBoundsLocalXz.MinX, WorldMapBoundsLocalXz.MaxX,
            WorldMapBoundsLocalXz.MinZ, WorldMapBoundsLocalXz.MaxZ);
    }

    public LocalWorldPoint2D CorridorMapNormalizedToWorld(double u, double v)
    {
        return MapNormalizedToWorld(
            u, v,
            WorldMapBoundsLocalXz.MinX, WorldMapBoundsLocalXz.MaxX,
            WorldMapBoundsLocalXz.MinZ, WorldMapBoundsLocalXz.MaxZ);
    }

    private static double PositiveMod(double value, double period)
    {
        double r = value % period;
        return r < 0.0 ? r + period : r;
    }

    /// <summary>
    /// Computes the double-precision texture phase offset [0, 1) at a chunk's local origin
    /// so adjacent chunks preserve continuous world texture phase without 32-bit float precision loss at 2-4 km.
    /// </summary>
    public Vector2 ComputeChunkUvOriginPhase(ChunkId chunk, double tilePeriodM = 4.0)
    {
        double originX = chunk.X * ChunkSizeM;
        double originZ = chunk.Z * ChunkSizeM;
        double phaseU = PositiveMod(originX, tilePeriodM) / tilePeriodM;
        double phaseV = PositiveMod(originZ, tilePeriodM) / tilePeriodM;
        return new Vector2((float)phaseU, (float)phaseV);
    }

    /// <summary>
    /// Computes continuous chunk-local UV coordinates without modulo discontinuities or derivative spikes.
    /// </summary>
    public Vector2 ComputeChunkLocalUv(ChunkId chunk, double localInChunkX, double localInChunkZ, double tilePeriodM = 4.0)
    {
        Vector2 phase = ComputeChunkUvOriginPhase(chunk, tilePeriodM);
        float u = phase.X + (float)(localInChunkX / tilePeriodM);
        float v = phase.Y + (float)(localInChunkZ / tilePeriodM);
        return new Vector2(u, v);
    }
}
