using System;
using System.Collections.Generic;
using Godot;

namespace ProjektAura.Core.Geodata;

/// <summary>
/// Streams sparse 150 x 150 m Turku geodata chunks within a strict 3 x 3 neighborhood (radius = 1 chunk)
/// around the focus coordinate, enforcing persistent feature deduplication and seamless chunk-local UV phase.
/// </summary>
public partial class ChunkNeighborhoodLoader : Node3D
{
    [Export] public string RegistryPath { get; set; } = "res://expansions/zone_tuomiokirkko/geodata/turku_geodata_registry.json";
    [Export] public bool BuildVisualMeshes { get; set; } = true;
    [Export] public double TerrainUvTilePeriodM { get; set; } = 4.0;
    [Export] public bool ShowHistoricalMapOverlay { get; set; } = false;

    private SparseChunkRegistry? _registry;
    private readonly Dictionary<ChunkId, Node3D> _loadedChunkNodes = new();
    private readonly Dictionary<ChunkId, (GeodataChunkDto Data, N2000ElevationTile Elevation)> _loadedChunkData = new();
    private readonly Dictionary<ChunkId, List<string>> _chunkOwnedFeatures = new();
    private readonly Dictionary<ChunkId, MeshInstance3D> _chunkMapOverlays = new();
    private readonly HashSet<string> _activeFeatureIds = new(StringComparer.Ordinal);
    private ChunkId? _currentCenterChunk;
    private int _duplicateSkippedCount;

    private ShaderMaterial? _terrainMat;
    private ShaderMaterial? _buildingMat;
    private ShaderMaterial? _bridgeMat;
    private ShaderMaterial? _waterMat;
    private StandardMaterial3D? _historicalMapMat;
    private Texture2D? _historicalMapTex;

    public SparseChunkRegistry? Registry => _registry;

    public override void _Ready()
    {
        EnsureInitialized();
        UpdateFocusLocal(0.0, 0.0);
    }

    public void EnsureInitialized()
    {
        if (_registry != null) return;
        _registry = SparseChunkRegistry.LoadFromResource(RegistryPath);
        if (BuildVisualMeshes)
        {
            InitMaterials();
        }
    }

    public void InitializeRegistry(string registryPath)
    {
        ClearLoadedChunks();
        RegistryPath = registryPath;
        _registry = SparseChunkRegistry.LoadFromResource(RegistryPath);
        _currentCenterChunk = null;
        if (BuildVisualMeshes && _terrainMat == null)
        {
            InitMaterials();
        }
    }

    private void InitMaterials()
    {
        var shader = GD.Load<Shader>("res://shaders/texel_snapped_pbr.gdshader");
        if (shader == null) return;

        _terrainMat = new ShaderMaterial { Shader = shader };
        var alb = GD.Load<Texture2D>("res://assets_shared/textures/granite_a_albedo.png");
        var rgh = GD.Load<Texture2D>("res://assets_shared/textures/granite_a_roughness.png");
        var wet = GD.Load<Texture2D>("res://assets_shared/textures/granite_a_wetness.png");
        _terrainMat.SetShaderParameter("albedo_tex", alb);
        _terrainMat.SetShaderParameter("roughness_tex", rgh);
        _terrainMat.SetShaderParameter("wetness_tex", wet);
        _terrainMat.SetShaderParameter("paving_color", alb);
        _terrainMat.SetShaderParameter("paving_roughness", rgh);
        _terrainMat.SetShaderParameter("paving_mask", wet);
        _terrainMat.SetShaderParameter("granite", true);
        _terrainMat.SetShaderParameter("stabilize_paving", true);
        _terrainMat.SetShaderParameter("use_world_planar_uv", false);
        _terrainMat.SetShaderParameter("texels_per_meter", 48.0f);
        _terrainMat.SetShaderParameter("wetness_sensitivity", 0.75f);
        _terrainMat.SetShaderParameter("albedo_tint", new Color(0.92f, 0.94f, 0.90f));

        _buildingMat = MakeSimpleSkarvenMaterial(
            shader,
            "res://assets_shared/textures/plaster_ochre_albedo.png",
            "res://assets_shared/textures/plaster_ochre_roughness.png",
            new Color(0.92f, 0.88f, 0.82f),
            48.0f,
            0.35f);

        _bridgeMat = MakeSimpleSkarvenMaterial(
            shader,
            "res://assets_shared/textures/granite_a_albedo.png",
            "res://assets_shared/textures/granite_a_roughness.png",
            new Color(0.82f, 0.82f, 0.84f),
            48.0f,
            0.70f);

        _waterMat = MakeSimpleSkarvenMaterial(
            shader,
            "res://assets_shared/textures/aura_water_albedo.png",
            "res://assets_shared/textures/aura_water_roughness.png",
            new Color(0.85f, 0.92f, 0.95f),
            32.0f,
            1.0f);

        if (_registry?.HistoricalMap != null && ResourceLoader.Exists(_registry.HistoricalMap.ImageResourcePath))
        {
            _historicalMapTex = GD.Load<Texture2D>(_registry.HistoricalMap.ImageResourcePath);
            if (_historicalMapTex != null)
            {
                _historicalMapMat = new StandardMaterial3D
                {
                    ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                    Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                    AlbedoColor = new Color(1.0f, 1.0f, 1.0f, 0.85f),
                    AlbedoTexture = _historicalMapTex,
                    CullMode = BaseMaterial3D.CullModeEnum.Disabled
                };
            }
        }
    }

    private static ShaderMaterial MakeSimpleSkarvenMaterial(
        Shader shader,
        string albedoPath,
        string roughnessPath,
        Color tint,
        float texelsPerMeter,
        float wetSens)
    {
        var mat = new ShaderMaterial { Shader = shader };
        mat.SetShaderParameter("albedo_tex", GD.Load<Texture2D>(albedoPath));
        mat.SetShaderParameter("roughness_tex", GD.Load<Texture2D>(roughnessPath));
        mat.SetShaderParameter("albedo_tint", tint);
        mat.SetShaderParameter("use_world_planar_uv", true);
        mat.SetShaderParameter("texels_per_meter", texelsPerMeter);
        mat.SetShaderParameter("wetness_sensitivity", wetSens);
        return mat;
    }

    public override void _ExitTree()
    {
        _terrainMat = null;
        _buildingMat = null;
        _bridgeMat = null;
        _waterMat = null;
        _historicalMapMat = null;
        _historicalMapTex = null;
        _chunkMapOverlays.Clear();
    }

    public void UpdateFocusLocal(double localX, double localZ)
    {
        EnsureInitialized();
        if (_registry == null) return;

        ChunkId center = _registry.Contract.LocalToChunk(localX, localZ);
        if (_currentCenterChunk.HasValue && _currentCenterChunk.Value == center)
            return;

        _currentCenterChunk = center;
        var desired = new HashSet<ChunkId>();
        foreach (ChunkId neighbor in center.Get3x3Neighborhood())
        {
            if (_registry.HasChunk(neighbor))
                desired.Add(neighbor);
        }

        var toUnload = new List<ChunkId>();
        foreach (ChunkId existing in _loadedChunkNodes.Keys)
        {
            if (!desired.Contains(existing))
                toUnload.Add(existing);
        }
        foreach (ChunkId id in toUnload)
        {
            UnloadChunk(id);
        }

        foreach (ChunkId id in desired)
        {
            if (!_loadedChunkNodes.ContainsKey(id))
                LoadAndMountChunk(id);
        }
    }

    private void ClearLoadedChunks()
    {
        var all = new List<ChunkId>(_loadedChunkNodes.Keys);
        foreach (ChunkId id in all)
        {
            UnloadChunk(id);
        }
        _duplicateSkippedCount = 0;
    }

    private void UnloadChunk(ChunkId id)
    {
        if (_chunkOwnedFeatures.TryGetValue(id, out var ids))
        {
            foreach (string fid in ids)
                _activeFeatureIds.Remove(fid);
            _chunkOwnedFeatures.Remove(id);
        }

        if (_loadedChunkNodes.TryGetValue(id, out Node3D? node))
        {
            RemoveChild(node);
            node.QueueFree();
            _loadedChunkNodes.Remove(id);
        }

        _chunkMapOverlays.Remove(id);
        _loadedChunkData.Remove(id);
    }

    private void LoadAndMountChunk(ChunkId id)
    {
        if (_registry == null) return;
        var (data, elev) = _registry.LoadChunk(id);
        _loadedChunkData[id] = (data, elev);

        _registry.Contract.GetChunkWorldBounds(id, out double minX, out _, out double minZ, out _);
        var chunkNode = new Node3D
        {
            Name = id.Key,
            Position = new Vector3((float)minX, 0.0f, (float)minZ)
        };
        chunkNode.SetMeta("chunk_x", id.X);
        chunkNode.SetMeta("chunk_z", id.Z);
        chunkNode.SetMeta("vertical_datum", elev.SourceId);

        var ownedIds = new List<string>();

        if (BuildVisualMeshes)
        {
            MeshInstance3D terrain = BuildTerrainMesh(id, elev, minX, minZ);
            chunkNode.AddChild(terrain);

            if (_historicalMapMat != null && _registry.HistoricalMap != null)
            {
                MeshInstance3D mapOverlay = BuildHistoricalMapOverlayMesh(id, elev, minX, minZ);
                chunkNode.AddChild(mapOverlay);
                _chunkMapOverlays[id] = mapOverlay;
            }
        }

        foreach (GeoBuildingDto b in data.Buildings)
        {
            if (!_activeFeatureIds.Add(b.FeatureId))
            {
                _duplicateSkippedCount++;
                continue;
            }
            ownedIds.Add(b.FeatureId);
            if (BuildVisualMeshes)
            {
                chunkNode.AddChild(BuildBuildingMesh(b, minX, minZ));
            }
        }

        foreach (GeoBridgeDto br in data.Bridges)
        {
            if (!_activeFeatureIds.Add(br.FeatureId))
            {
                _duplicateSkippedCount++;
                continue;
            }
            ownedIds.Add(br.FeatureId);
            if (BuildVisualMeshes)
            {
                chunkNode.AddChild(BuildBridgeMesh(br, minX, minZ));
            }
        }

        foreach (GeoWaterDto w in data.WaterAreas)
        {
            if (!_activeFeatureIds.Add(w.FeatureId))
            {
                _duplicateSkippedCount++;
                continue;
            }
            ownedIds.Add(w.FeatureId);
            if (BuildVisualMeshes)
            {
                chunkNode.AddChild(BuildWaterMesh(w, minX, minZ));
            }
        }

        _chunkOwnedFeatures[id] = ownedIds;
        _loadedChunkNodes[id] = chunkNode;
        AddChild(chunkNode);
    }

    private MeshInstance3D BuildTerrainMesh(ChunkId id, N2000ElevationTile tile, double chunkMinX, double chunkMinZ)
    {
        var st = new SurfaceTool();
        st.Begin(Mesh.PrimitiveType.Triangles);

        int w = tile.GridWidth;
        int h = tile.GridHeight;
        double step = tile.GridStepM;

        for (int iz = 0; iz < h - 1; iz++)
        {
            double z0 = iz * step;
            double z1 = (iz + 1) * step;
            for (int ix = 0; ix < w - 1; ix++)
            {
                double x0 = ix * step;
                double x1 = (ix + 1) * step;

                float y00 = (float)tile.GetVertexHeight(ix, iz);
                float y10 = (float)tile.GetVertexHeight(ix + 1, iz);
                float y01 = (float)tile.GetVertexHeight(ix, iz + 1);
                float y11 = (float)tile.GetVertexHeight(ix + 1, iz + 1);

                var v00 = new Vector3((float)x0, y00, (float)z0);
                var v10 = new Vector3((float)x1, y10, (float)z0);
                var v01 = new Vector3((float)x0, y01, (float)z1);
                var v11 = new Vector3((float)x1, y11, (float)z1);

                Vector2 uv00 = _registry!.Contract.ComputeChunkLocalUv(id, x0, z0, TerrainUvTilePeriodM);
                Vector2 uv10 = _registry.Contract.ComputeChunkLocalUv(id, x1, z0, TerrainUvTilePeriodM);
                Vector2 uv01 = _registry.Contract.ComputeChunkLocalUv(id, x0, z1, TerrainUvTilePeriodM);
                Vector2 uv11 = _registry.Contract.ComputeChunkLocalUv(id, x1, z1, TerrainUvTilePeriodM);

                AddTriangle(st, v00, v10, v11, uv00, uv10, uv11);
                AddTriangle(st, v00, v11, v01, uv00, uv11, uv01);
            }
        }

        st.GenerateNormals();
        ArrayMesh mesh = st.Commit();
        return new MeshInstance3D
        {
            Name = "TerrainN2000",
            Mesh = mesh,
            MaterialOverride = _terrainMat
        };
    }

    private MeshInstance3D BuildHistoricalMapOverlayMesh(ChunkId id, N2000ElevationTile tile, double chunkMinX, double chunkMinZ)
    {
        var st = new SurfaceTool();
        st.Begin(Mesh.PrimitiveType.Triangles);

        HistoricalMapGeoref map = _registry!.HistoricalMap!;
        GeoCoordinateContract contract = _registry.Contract;
        int w = tile.GridWidth;
        int h = tile.GridHeight;
        double step = tile.GridStepM;
        const float yOffset = 0.08f;

        for (int iz = 0; iz < h - 1; iz++)
        {
            double z0 = iz * step;
            double z1 = (iz + 1) * step;
            for (int ix = 0; ix < w - 1; ix++)
            {
                double x0 = ix * step;
                double x1 = (ix + 1) * step;

                var v00 = new Vector3((float)x0, (float)tile.GetVertexHeight(ix, iz) + yOffset, (float)z0);
                var v10 = new Vector3((float)x1, (float)tile.GetVertexHeight(ix + 1, iz) + yOffset, (float)z0);
                var v01 = new Vector3((float)x0, (float)tile.GetVertexHeight(ix, iz + 1) + yOffset, (float)z1);
                var v11 = new Vector3((float)x1, (float)tile.GetVertexHeight(ix + 1, iz + 1) + yOffset, (float)z1);

                var (u00, tv00) = map.LocalToTextureUv(chunkMinX + x0, chunkMinZ + z0, contract);
                var (u10, tv10) = map.LocalToTextureUv(chunkMinX + x1, chunkMinZ + z0, contract);
                var (u01, tv01) = map.LocalToTextureUv(chunkMinX + x0, chunkMinZ + z1, contract);
                var (u11, tv11) = map.LocalToTextureUv(chunkMinX + x1, chunkMinZ + z1, contract);

                var uv00 = new Vector2((float)u00, (float)tv00);
                var uv10 = new Vector2((float)u10, (float)tv10);
                var uv01 = new Vector2((float)u01, (float)tv01);
                var uv11 = new Vector2((float)u11, (float)tv11);

                AddTriangle(st, v00, v10, v11, uv00, uv10, uv11);
                AddTriangle(st, v00, v11, v01, uv00, uv11, uv01);
            }
        }

        st.GenerateNormals();
        var mi = new MeshInstance3D
        {
            Name = "HistoricalMap1914Overlay",
            Mesh = st.Commit(),
            MaterialOverride = _historicalMapMat,
            Visible = ShowHistoricalMapOverlay,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off
        };
        mi.SetMeta("map_id", map.MapId);
        return mi;
    }

    private MeshInstance3D BuildBuildingMesh(GeoBuildingDto b, double chunkMinX, double chunkMinZ)
    {
        var pts = ToChunkLocalPolygon(b.FootprintLocalXz, chunkMinX, chunkMinZ);
        float baseY = (float)b.BaseHeightN2000M - 0.5f;
        float topY = (float)(b.BaseHeightN2000M + b.EstimatedRoofHeightM);
        ArrayMesh mesh = ExtrudePolygonPrism(pts, baseY, topY);
        var mi = new MeshInstance3D
        {
            Name = b.FeatureId.Replace(":", "_"),
            Mesh = mesh,
            MaterialOverride = _buildingMat
        };
        mi.SetMeta("feature_id", b.FeatureId);
        mi.SetMeta("construction_year", b.ConstructionYear);
        mi.SetMeta("floor_level", b.FloorLevel);
        mi.SetMeta("base_height_n2000_m", b.BaseHeightN2000M);
        mi.SetMeta("crosses_chunk_boundary", b.CrossesChunkBoundary);
        return mi;
    }

    private MeshInstance3D BuildBridgeMesh(GeoBridgeDto br, double chunkMinX, double chunkMinZ)
    {
        var st = new SurfaceTool();
        st.Begin(Mesh.PrimitiveType.Triangles);
        float baseY = (float)br.DeckHeightN2000M - 0.6f;
        float topY = (float)br.DeckHeightN2000M + 0.25f;

        foreach (var part in br.PartsLocalXz)
        {
            var pts = ToChunkLocalPolygon(part, chunkMinX, chunkMinZ);
            AppendPrismToSurfaceTool(st, pts, baseY, topY);
        }

        st.GenerateNormals();
        var mi = new MeshInstance3D
        {
            Name = br.FeatureId.Replace(":", "_"),
            Mesh = st.Commit(),
            MaterialOverride = _bridgeMat
        };
        mi.SetMeta("feature_id", br.FeatureId);
        mi.SetMeta("built_year", br.BuiltYear);
        mi.SetMeta("crosses_chunk_boundary", br.CrossesChunkBoundary);
        return mi;
    }

    private MeshInstance3D BuildWaterMesh(GeoWaterDto water, double chunkMinX, double chunkMinZ)
    {
        var pts = ToChunkLocalPolygon(water.PolygonLocalXz, chunkMinX, chunkMinZ);
        double refWaterY = _registry!.Contract.WaterSurfaceN2000M ?? _registry.Contract.WaterSurfaceReferenceEstimateM;
        ArrayMesh mesh = BuildFlatPolygonMesh(pts, (float)refWaterY);
        var mi = new MeshInstance3D
        {
            Name = water.FeatureId.Replace(":", "_").Replace(".", "_"),
            Mesh = mesh,
            MaterialOverride = _waterMat
        };
        mi.SetMeta("feature_id", water.FeatureId);
        mi.SetMeta("water_level_provisional", !_registry.Contract.WaterSurfaceN2000M.HasValue);
        return mi;
    }

    private static List<Vector2> ToChunkLocalPolygon(List<List<double>> worldRing, double chunkMinX, double chunkMinZ)
    {
        var pts = new List<Vector2>(worldRing.Count);
        foreach (var pair in worldRing)
        {
            if (pair.Count >= 2)
                pts.Add(new Vector2((float)(pair[0] - chunkMinX), (float)(pair[1] - chunkMinZ)));
        }
        return pts;
    }

    private static ArrayMesh BuildFlatPolygonMesh(List<Vector2> pts, float y)
    {
        var st = new SurfaceTool();
        st.Begin(Mesh.PrimitiveType.Triangles);
        if (pts.Count >= 3)
        {
            int[] indices = Geometry2D.TriangulatePolygon(pts.ToArray());
            for (int i = 0; i + 2 < indices.Length; i += 3)
            {
                Vector2 a = pts[indices[i]];
                Vector2 b = pts[indices[i + 1]];
                Vector2 c = pts[indices[i + 2]];
                var va = new Vector3(a.X, y, a.Y);
                var vb = new Vector3(b.X, y, b.Y);
                var vc = new Vector3(c.X, y, c.Y);
                Vector3 cross = (vc - va).Cross(vb - va);
                if (cross.Y < 0.0f)
                {
                    AddTriangle(st, va, vc, vb, a * 0.25f, c * 0.25f, b * 0.25f);
                }
                else
                {
                    AddTriangle(st, va, vb, vc, a * 0.25f, b * 0.25f, c * 0.25f);
                }
            }
        }
        st.GenerateNormals();
        return st.Commit();
    }

    private static ArrayMesh ExtrudePolygonPrism(List<Vector2> pts, float baseY, float topY)
    {
        var st = new SurfaceTool();
        st.Begin(Mesh.PrimitiveType.Triangles);
        AppendPrismToSurfaceTool(st, pts, baseY, topY);
        st.GenerateNormals();
        return st.Commit();
    }

    private static void AppendPrismToSurfaceTool(SurfaceTool st, List<Vector2> pts, float baseY, float topY)
    {
        if (pts.Count < 3) return;
        int[] indices = Geometry2D.TriangulatePolygon(pts.ToArray());
        for (int i = 0; i + 2 < indices.Length; i += 3)
        {
            Vector2 a = pts[indices[i]];
            Vector2 b = pts[indices[i + 1]];
            Vector2 c = pts[indices[i + 2]];
            var va = new Vector3(a.X, topY, a.Y);
            var vb = new Vector3(b.X, topY, b.Y);
            var vc = new Vector3(c.X, topY, c.Y);
            if ((vc - va).Cross(vb - va).Y < 0.0f)
            {
                AddTriangle(st, va, vc, vb, a * 0.25f, c * 0.25f, b * 0.25f);
            }
            else
            {
                AddTriangle(st, va, vb, vc, a * 0.25f, b * 0.25f, c * 0.25f);
            }
        }

        // Ensure clockwise winding in XZ so outward wall faces face outside
        float signedArea2 = 0.0f;
        for (int i = 0; i < pts.Count; i++)
        {
            Vector2 p0 = pts[i];
            Vector2 p1 = pts[(i + 1) % pts.Count];
            signedArea2 += p0.X * p1.Y - p1.X * p0.Y;
        }
        bool ccwInXz = signedArea2 > 0.0f;

        for (int i = 0; i < pts.Count; i++)
        {
            Vector2 p0 = pts[i];
            Vector2 p1 = pts[(i + 1) % pts.Count];
            var b0 = new Vector3(p0.X, baseY, p0.Y);
            var b1 = new Vector3(p1.X, baseY, p1.Y);
            var t0 = new Vector3(p0.X, topY, p0.Y);
            var t1 = new Vector3(p1.X, topY, p1.Y);
            if (ccwInXz)
            {
                AddTriangle(st, b0, b1, t1, Vector2.Zero, Vector2.Right, Vector2.One);
                AddTriangle(st, b0, t1, t0, Vector2.Zero, Vector2.One, Vector2.Up);
            }
            else
            {
                AddTriangle(st, b0, t1, b1, Vector2.Zero, Vector2.One, Vector2.Right);
                AddTriangle(st, b0, t0, t1, Vector2.Zero, Vector2.Up, Vector2.One);
            }
        }
    }

    private static void AddTriangle(
        SurfaceTool st,
        Vector3 a, Vector3 b, Vector3 c,
        Vector2 uva, Vector2 uvb, Vector2 uvc)
    {
        st.SetUV(uva);
        st.AddVertex(a);
        st.SetUV(uvb);
        st.AddVertex(b);
        st.SetUV(uvc);
        st.AddVertex(c);
    }

    // --- GDScript-friendly inspection & regression test API ---

    public int GetRegisteredChunkCount()
    {
        EnsureInitialized();
        return _registry!.RegisteredChunkCount;
    }

    public int GetLoadedChunkCount() => _loadedChunkNodes.Count;

    public string GetCurrentCenterChunkKey() => _currentCenterChunk.HasValue ? _currentCenterChunk.Value.Key : "";

    public Godot.Collections.Array GetLoadedChunkKeys()
    {
        var arr = new Godot.Collections.Array();
        foreach (ChunkId id in _loadedChunkNodes.Keys)
            arr.Add(id.Key);
        return arr;
    }

    public int GetActiveFeatureCount() => _activeFeatureIds.Count;

    public Godot.Collections.Array GetActiveFeatureIds()
    {
        var arr = new Godot.Collections.Array();
        foreach (string id in _activeFeatureIds)
            arr.Add(id);
        return arr;
    }

    public int GetDuplicateSkippedCount() => _duplicateSkippedCount;

    public Godot.Collections.Array GetCrossBoundaryFeatureIds()
    {
        EnsureInitialized();
        var arr = new Godot.Collections.Array();
        foreach (ChunkId id in _registry!.GetRegisteredChunkIds())
        {
            var (data, _) = _registry.LoadChunk(id);
            foreach (GeoBuildingDto b in data.Buildings)
            {
                if (b.CrossesChunkBoundary) arr.Add(b.FeatureId);
            }
            foreach (GeoBridgeDto br in data.Bridges)
            {
                if (br.CrossesChunkBoundary) arr.Add(br.FeatureId);
            }
        }
        return arr;
    }

    public double SampleLoadedHeightN2000(double localX, double localZ)
    {
        EnsureInitialized();
        ChunkId id = _registry!.Contract.LocalToChunk(localX, localZ);
        if (!_loadedChunkData.TryGetValue(id, out var pair))
            return double.NaN;
        return pair.Elevation.SampleHeightN2000(localX, localZ);
    }

    public Vector2 Epsg3067ToLocal(double e, double n)
    {
        EnsureInitialized();
        LocalWorldPoint2D p = _registry!.Contract.Epsg3067ToLocal(e, n);
        return new Vector2((float)p.X, (float)p.Z);
    }

    public Godot.Collections.Dictionary Epsg3067ToLocalDouble(double e, double n)
    {
        EnsureInitialized();
        LocalWorldPoint2D p = _registry!.Contract.Epsg3067ToLocal(e, n);
        return new Godot.Collections.Dictionary { { "x", p.X }, { "z", p.Z } };
    }

    public Godot.Collections.Dictionary LocalToEpsg3067Double(double x, double z)
    {
        EnsureInitialized();
        Epsg3067Point p = _registry!.Contract.LocalToEpsg3067(x, z);
        return new Godot.Collections.Dictionary { { "e", p.E }, { "n", p.N } };
    }

    public string LocalToChunkKey(double x, double z)
    {
        EnsureInitialized();
        return _registry!.Contract.LocalToChunk(x, z).Key;
    }

    public Vector2 ComputeChunkUvPhase(int cx, int cz, double tilePeriodM = 4.0)
    {
        EnsureInitialized();
        return _registry!.Contract.ComputeChunkUvOriginPhase(new ChunkId(cx, cz), tilePeriodM);
    }

    public Vector2 ComputeChunkLocalUv(int cx, int cz, double localInChunkX, double localInChunkZ, double tilePeriodM = 4.0)
    {
        EnsureInitialized();
        return _registry!.Contract.ComputeChunkLocalUv(new ChunkId(cx, cz), localInChunkX, localInChunkZ, tilePeriodM);
    }

    public Godot.Collections.Dictionary WorldToMapNormalized(double x, double z)
    {
        EnsureInitialized();
        var (u, v) = _registry!.Contract.WorldToCorridorMapNormalized(x, z);
        return new Godot.Collections.Dictionary { { "u", u }, { "v", v } };
    }

    public Godot.Collections.Dictionary MapNormalizedToWorld(double u, double v)
    {
        EnsureInitialized();
        LocalWorldPoint2D p = _registry!.Contract.CorridorMapNormalizedToWorld(u, v);
        return new Godot.Collections.Dictionary { { "x", p.X }, { "z", p.Z } };
    }

    public Godot.Collections.Dictionary GetContractSummary()
    {
        EnsureInitialized();
        GeoCoordinateContract c = _registry!.Contract;
        var cps = new Godot.Collections.Array();
        foreach (ControlPointDto cp in c.ControlPoints)
        {
            var item = new Godot.Collections.Dictionary
            {
                { "id", cp.Id },
                { "name", cp.Name },
                { "primary_source", cp.PrimarySource },
                { "e", cp.PrimaryEpsg3067.Count >= 2 ? cp.PrimaryEpsg3067[0] : 0.0 },
                { "n", cp.PrimaryEpsg3067.Count >= 2 ? cp.PrimaryEpsg3067[1] : 0.0 },
                { "x", cp.LocalXz.Count >= 2 ? cp.LocalXz[0] : 0.0 },
                { "z", cp.LocalXz.Count >= 2 ? cp.LocalXz[1] : 0.0 },
                { "has_residual", cp.ResidualM.HasValue },
                { "residual_m", cp.ResidualM ?? -1.0 }
            };
            cps.Add(item);
        }
        return new Godot.Collections.Dictionary
        {
            { "crs", c.Crs },
            { "vertical_datum", c.VerticalDatum },
            { "scale_meters_per_unit", c.ScaleMetersPerUnit },
            { "chunk_size_m", c.ChunkSizeM },
            { "e0", c.OriginE0 },
            { "n0", c.OriginN0 },
            { "has_locked_water_level", c.WaterSurfaceN2000M.HasValue },
            { "water_surface_reference_estimate_m", c.WaterSurfaceReferenceEstimateM },
            { "control_points", cps }
        };
    }

    public Godot.Collections.Dictionary ValidateRegistryIntegrity()
    {
        EnsureInitialized();
        RegistryIntegrityReport report = _registry!.ValidateAllRegisteredChunks();
        return new Godot.Collections.Dictionary
        {
            { "ok", report.Ok },
            { "registered_chunk_count", report.RegisteredChunkCount },
            { "building_count", report.BuildingCount },
            { "bridge_count", report.BridgeCount },
            { "cross_boundary_count", report.CrossBoundaryCount },
            { "checked_seam_edges", report.CheckedSeamEdges },
            { "max_seam_gap_m", report.MaxSeamGapM },
            { "duplicate_ids", report.DuplicateIds.Count },
            { "owner_mismatches", report.OwnerMismatches.Count },
            { "invalid_floor_levels", report.InvalidFloorLevels.Count }
        };
    }

    public void SetHistoricalMapOverlay(bool enabled)
    {
        ShowHistoricalMapOverlay = enabled;
        foreach (MeshInstance3D overlay in _chunkMapOverlays.Values)
        {
            overlay.Visible = enabled;
        }
    }

    public bool IsHistoricalMapOverlayEnabled() => ShowHistoricalMapOverlay;

    public Godot.Collections.Dictionary GetHistoricalMapSummary()
    {
        EnsureInitialized();
        HistoricalMapGeoref? map = _registry?.HistoricalMap;
        if (map == null)
        {
            return new Godot.Collections.Dictionary { { "loaded", false } };
        }
        return new Godot.Collections.Dictionary
        {
            { "loaded", true },
            { "map_id", map.MapId },
            { "image_resource_path", map.ImageResourcePath },
            { "width_px", map.ImageWidthPx },
            { "height_px", map.ImageHeightPx },
            { "gcp_count", map.GroundControlPoints.Count },
            { "rmse_m", map.RmseM },
            { "max_residual_m", map.MaxResidualM },
            { "north_deg", map.NorthClockwiseFromImageUpDeg },
            { "scale_x_m", map.PixelScaleXM },
            { "scale_y_m", map.PixelScaleYM }
        };
    }

    public Godot.Collections.Dictionary LocalToHistoricalMapPixel(double x, double z)
    {
        EnsureInitialized();
        HistoricalMapGeoref? map = _registry?.HistoricalMap
            ?? throw new InvalidOperationException("Historical map georeferencing is not loaded.");
        var (px, py) = map.LocalToPixel(x, z, _registry!.Contract);
        var (u, v) = map.LocalToTextureUv(x, z, _registry.Contract);
        return new Godot.Collections.Dictionary
        {
            { "px", px },
            { "py", py },
            { "u", u },
            { "v", v },
            { "in_bounds", map.IsPixelInBounds(px, py) }
        };
    }

    public Godot.Collections.Dictionary HistoricalMapPixelToLocal(double px, double py)
    {
        EnsureInitialized();
        HistoricalMapGeoref? map = _registry?.HistoricalMap
            ?? throw new InvalidOperationException("Historical map georeferencing is not loaded.");
        LocalWorldPoint2D p = map.PixelToLocal(px, py, _registry!.Contract);
        return new Godot.Collections.Dictionary { { "x", p.X }, { "z", p.Z } };
    }
}
