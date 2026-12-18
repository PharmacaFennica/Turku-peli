using Godot;

namespace ProjektAura.Expansions.Tuomiokirkko;

/// <summary>
/// Rakentaa modulaarisen, testattavan Turun tuomiokirkon alueen (1911)
/// käyttäen Skarven-tyylistä texel-snapped PBR -shaderia ja 48 px/m tekselitiheyttä.
/// </summary>
public partial class TuomiokirkkoBlockBuilder : Node3D
{
    private Shader _skarvenShader = null!;
    private ShaderMaterial _cobbleMat = null!;
    private ShaderMaterial _brickMat = null!;
    private ShaderMaterial _copperMat = null!;
    private ShaderMaterial _plasterMat = null!;
    private ShaderMaterial _woodMat = null!;
    private ShaderMaterial _gravelMat = null!;
    private ShaderMaterial _waterMat = null!;
    private ShaderMaterial _lanternGlassMat = null!;
    private ShaderMaterial _foliageMat = null!;
    private ShaderMaterial _newspaperMat = null!;
    private ShaderMaterial _gendarmeMat = null!;
    private ShaderMaterial _contactMat = null!;

    public override void _Ready()
    {
        _skarvenShader = GD.Load<Shader>("res://shaders/texel_snapped_pbr.gdshader");
        InitMaterials();

        BuildGroundAndPlaza();
        BuildTurkuCathedral();
        BuildOldAcademyBuilding();
        BuildParkAndAurajoki();
        BuildGasLamps();
        BuildMarketStallAndContact();
        BuildPatrolGendarme();
#if DEBUG
        AddChild(new ProjektAura.Core.Integrations.DebugOverlay { Name = "DebugOverlay" });
#endif
        AddChild(new HorseCartAmbient { Name = "HorseCartAmbient" });
        AddChild(new TuomiokirkkoAudioAmbience { Name = "AudioAmbience" });
        AddChild(new AuraLightPreview { Name = "AuraLightPreview" });
    }

    private ShaderMaterial MakeMat(string alb, string rgh, Color tint, float tpm = 48f, float wetSens = 0.65f, bool worldUv = true, float emissionEnergy = 0f)
    {
        var m = new ShaderMaterial { Shader = _skarvenShader };
        m.SetShaderParameter("albedo_tex", GD.Load<Texture2D>($"res://assets_shared/textures/{alb}"));
        m.SetShaderParameter("roughness_tex", GD.Load<Texture2D>($"res://assets_shared/textures/{rgh}"));
        m.SetShaderParameter("albedo_tint", tint);
        m.SetShaderParameter("use_world_planar_uv", worldUv);
        m.SetShaderParameter("texels_per_meter", tpm);
        m.SetShaderParameter("wetness_sensitivity", wetSens);
        m.SetShaderParameter("emission_energy", emissionEnergy);
        return m;
    }

    private void InitMaterials()
    {
        _cobbleMat = MakeMat("granite_a_albedo.png", "granite_a_roughness.png", Colors.White, 48f, 0.95f);
        var retention = GD.Load<Texture2D>("res://assets_shared/textures/granite_a_wetness.png");
        _cobbleMat.SetShaderParameter("wetness_tex", retention);
        _cobbleMat.SetShaderParameter("paving_mask", retention);
        _cobbleMat.SetShaderParameter("granite", true);
        _cobbleMat.SetShaderParameter("paving_color", _cobbleMat.GetShaderParameter("albedo_tex"));
        _cobbleMat.SetShaderParameter("paving_roughness", _cobbleMat.GetShaderParameter("roughness_tex"));
        _cobbleMat.SetShaderParameter("stabilize_paving", true);
        _brickMat = MakeMat("cathedral_brick_albedo.png", "cathedral_brick_roughness.png", new Color(0.95f, 0.90f, 0.88f), 32f, 0.45f);
        _copperMat = MakeMat("cathedral_copper_albedo.png", "cathedral_copper_roughness.png", Colors.White, 32f, 0.55f);
        _plasterMat = MakeMat("plaster_ochre_albedo.png", "plaster_ochre_roughness.png", Colors.White, 32f, 0.35f);
        _woodMat = MakeMat("wood_planks_albedo.png", "wood_planks_roughness.png", Colors.White, 48f, 0.60f);
        _gravelMat = MakeMat("park_gravel_albedo.png", "park_gravel_roughness.png", Colors.White, 48f, 0.70f);
        _waterMat = MakeMat("aura_water_albedo.png", "aura_water_roughness.png", Colors.White, 32f, 1.0f);
        _newspaperMat = MakeMat("newspaper_stack_albedo.png", "newspaper_stack_roughness.png", Colors.White, 64f, 0.1f, false);
        _foliageMat = MakeMat("park_gravel_albedo.png", "park_gravel_roughness.png", new Color(1.15f, 0.78f, 0.32f), 32f, 0.3f);
        _gendarmeMat = MakeMat("gendarme_coat_albedo.png", "gendarme_coat_roughness.png", Colors.White, 64f, 0.4f, false);
        _contactMat = MakeMat("wool_coat_albedo.png", "wool_coat_roughness.png", new Color(0.75f, 0.72f, 0.66f), 64f, 0.4f, false);

        _lanternGlassMat = MakeMat("plaster_ochre_albedo.png", "plaster_ochre_roughness.png", new Color(1f, 0.8f, 0.45f), 48f, 0f, false, 6.5f);
        _lanternGlassMat.SetShaderParameter("emission_color", new Color(1.0f, 0.68f, 0.24f));
    }

    private void AddStaticBox(Node3D parent, string name, Vector3 size, Vector3 pos, Material mat, Vector3? rotDeg = null)
    {
        var body = new StaticBody3D { Name = name, Position = pos };
        if (rotDeg.HasValue) body.RotationDegrees = rotDeg.Value;

        var mi = new MeshInstance3D { Mesh = new BoxMesh { Size = size }, MaterialOverride = mat };
        var col = new CollisionShape3D { Shape = new BoxShape3D { Size = size } };
        body.AddChild(mi);
        body.AddChild(col);
        parent.AddChild(body);
    }

    private void AddVisualMesh(Node3D parent, string name, Mesh mesh, Vector3 pos, Material mat, Vector3? rotDeg = null)
    {
        var mi = new MeshInstance3D { Name = name, Mesh = mesh, Position = pos, MaterialOverride = mat };
        if (rotDeg.HasValue) mi.RotationDegrees = rotDeg.Value;
        parent.AddChild(mi);
    }

    // The upper face joins both landings. Keep the vertical risers visual only.
    private void AddWalkSlope(Node3D parent, string name, Vector3 start, Vector3 end, float width, bool visible)
    {
        Vector3 run = end - start;
        const float thickness = .16f;
        float angle = Mathf.Atan2(run.Y, run.X);
        var body = new StaticBody3D {
            Name = name, Rotation = new(0, 0, angle),
            Position = (start + end) / 2 - Vector3.Up.Rotated(Vector3.Back, angle) * (thickness / 2)
        };
        Vector3 size = new(run.Length(), thickness, width);
        body.AddChild(new CollisionShape3D { Shape = new BoxShape3D { Size = size } });
        if (visible) AddVisualMesh(body, "Stone", new BoxMesh { Size = size }, Vector3.Zero, _cobbleMat);
        parent.AddChild(body);
    }

    private void BuildGroundAndPlaza()
    {
        var plaza = new Node3D { Name = "TuomiokirkontoriPlaza" };
        AddChild(plaza);

        AddStaticBox(plaza, "CobblestoneSquare", new Vector3(44f, 0.4f, 68f), new Vector3(4f, -0.2f, 0f), _cobbleMat);
        AddStaticBox(plaza, "UnikankareMound", new Vector3(54f, 1.4f, 52f), new Vector3(45f, 0.3f, 0f), _gravelMat);

        for (int i = 0; i < 4; i++)
        {
            AddVisualMesh(plaza, $"CathedralStep_{i}", new BoxMesh { Size = new(1.2f, 0.25f * (i + 1), 10f) },
                new Vector3(15.2f + i * 0.9f, 0.125f * (i + 1), 0f), _cobbleMat);
        }

        AddWalkSlope(plaza, "StairWalk", new(14.15f, 0, 0), new(17.75f, 1, 0), 10, false);
        AddStaticBox(plaza, "StoneWallNorth", new Vector3(1.1f, 1.1f, 18f), new Vector3(18f, 0.9f, -15f), _cobbleMat);
        AddStaticBox(plaza, "StoneWallSouth", new Vector3(1.1f, 1.1f, 18f), new Vector3(18f, 0.9f, 15f), _cobbleMat);
    }

    // One static mesh per landmark, surfaces grouped by material and indexing. Local +Z faces out.
    private sealed class Masonry(Node3D root)
    {
        // Keep indexed primitives separate from the unindexed arch triangles.
        private readonly System.Collections.Generic.Dictionary<(Material Material, bool Indexed), SurfaceTool> layers = new();
        private readonly StaticBody3D shell = new() { Name = "Shell" };
        private Transform3D frame = Transform3D.Identity;

        public void Face(Vector3 origin = default, float yaw = 0)
            => frame = new Transform3D(new Basis(Vector3.Up, yaw), origin);

        private SurfaceTool Layer(Material m, bool indexed = false)
        {
            if (!layers.TryGetValue((m, indexed), out var st))
            {
                st = new SurfaceTool();
                st.Begin(Mesh.PrimitiveType.Triangles);
                layers.Add((m, indexed), st);
            }
            return st;
        }

        public void Place(Material m, PrimitiveMesh mesh, Vector3 center, float yaw = 0)
        {
            Layer(m, true).AppendFrom(mesh, 0, frame * new Transform3D(new Basis(Vector3.Up, yaw), center));
            mesh.Dispose();
        }

        public void Box(Material m, Vector3 size, Vector3 center, bool solid = false)
        {
            Place(m, new BoxMesh { Size = size }, center);
            if (solid)
                shell.AddChild(new CollisionShape3D {
                    Shape = new BoxShape3D { Size = size },
                    Transform = frame * new Transform3D(Basis.Identity, center)
                });
        }

        public void Drum(Material m, float bottom, float top, float y, float height, float x = 0, float z = 0)
            => Place(m, new CylinderMesh { RadialSegments = 12, Rings = 0,
                BottomRadius = bottom, TopRadius = top, Height = height }, new(x, y + height / 2, z));

        // Clockwise winding. UVs are unused on world-projected materials.
        private void Triangle(Material m, Vector3 a, Vector3 b, Vector3 c)
        {
            var st = Layer(m);
            st.SetNormal(frame.Basis * (c - a).Cross(b - a).Normalized());
            st.SetUV(Vector2.Zero);
            st.SetTangent(new Plane(Vector3.Right, 1));
            st.AddVertex(frame * a);
            st.AddVertex(frame * b);
            st.AddVertex(frame * c);
        }

        private void Quad(Material m, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            Triangle(m, a, b, c);
            Triangle(m, a, c, d);
        }

        // Two curved halves, a recessed panel and a projecting masonry surround.
        public void Lancet(Material panel, Material trim, float x, float y, float radius,
            float straight, float rim, float depth, bool door = false)
        {
            Vector3 start = new(x, y, .035f);
            Vector3 front = Vector3.Back * depth;
            Vector3 center = start + Vector3.Up * straight * .6f;
            Vector3 Point(int i, float r)
            {
                int k = System.Math.Abs(i);
                float t = Mathf.Min(k, 6) / 6f;
                float dx = System.Math.Sign(i) * r * (2 * t - t * t);
                float dy = k == 7 ? 0 : straight + 1.48f * r * (1 - t);
                return start + new Vector3(dx, dy, 0);
            }
            for (int i = -7; i < 7; i++)
            {
                var a = Point(i, radius);
                var b = Point(i + 1, radius);
                var c = Point(i, radius + rim);
                var d = Point(i + 1, radius + rim);
                Triangle(panel, center, a, b);
                Quad(trim, a, a + front, b + front, b);
                Quad(trim, a + front, c + front, d + front, b + front);
                Quad(trim, c + front, c - Vector3.Back * .05f, d - Vector3.Back * .05f, d + front);
            }
            Triangle(panel, center, Point(7, radius), Point(-7, radius));
            Box(trim, new(2 * (radius + rim) + .16f, rim, depth + .2f),
                new(x, y - rim / 2, depth / 2));
            Box(trim, new(.105f, straight + radius * 1.45f, .14f),
                new(x, y + (straight + radius * 1.45f) / 2, .103f));
            Box(trim, new(2 * radius, .105f, .14f), new(x, y + straight, .103f));
            if (!door)
                Box(trim, new(2 * radius, .08f, .12f), new(x, y + straight * .48f, .1f));
        }

        public void Finish()
        {
            var mesh = new ArrayMesh();
            foreach (var (material, st) in layers)
            {
                st.SetMaterial(material.Material);
                st.Commit(mesh);
                st.Dispose();
            }
            root.AddChild(shell);
            root.AddChild(new MeshInstance3D { Name = "Architecture", Mesh = mesh });
        }
    }

    private ShaderMaterial Glass() => MakeMat("leaded_glass_albedo.png",
        "leaded_glass_roughness.png", Colors.White, 48, .2f);

    private ShaderMaterial Limestone() => MakeMat("plaster_ochre_albedo.png",
        "plaster_ochre_roughness.png", new Color(1.22f, 1.38f, 1.65f), 48, .25f);

    private void BuildTurkuCathedral()
    {
        var cathedral = new Node3D { Name = "CathedralLandmark", Position = new(26, 1, 0) };
        AddChild(cathedral);
        var b = new Masonry(cathedral);
        var stone = Limestone();
        var glass = Glass();
        var clock = MakeMat("west_clock_albedo.png", "west_clock_roughness.png",
            Colors.White, 32, .2f, false);
        clock.SetShaderParameter("emission_tex", clock.GetShaderParameter("albedo_tex"));
        clock.SetShaderParameter("emission_energy", .45f);
        var gilt = MakeMat("plaster_ochre_albedo.png", "plaster_ochre_roughness.png",
            new Color(1.6f, 1.12f, .44f), 48);
        gilt.SetShaderParameter("emission_color", new Vector3(1, .61f, .18f));
        gilt.SetShaderParameter("emission_energy", .28f);
        b.Box(_brickMat, new(10.5f, 24, 10.5f), new(0, 12, 0), true);
        b.Box(_brickMat, new(8.4f, 10, 8.4f), new(0, 28.5f, 0), true);
        b.Box(_brickMat, new(34, 15, 18), new(22, 7.5f, 0), true);
        b.Place(_copperMat, new PrismMesh { Size = new(19.5f, 9.5f, 35.5f) },
            new(22, 19.7f, 0), Mathf.Pi / 2);
        b.Face(new(-5.25f, 0, 0), -Mathf.Pi / 2);
        b.Lancet(_woodMat, stone, 0, .13f, 1.56f, 3.8f, .52f, .69f, true);
        for (int i = -1; i <= 1; i++)
            b.Lancet(glass, stone, i * 1.85f, 8, .66f, i == 0 ? 5 : 4, .14f, .22f);

        for (int side = -1; side <= 1; side += 2)
        {
            b.Face(new(7, 0, side * 11.25f), -Mathf.Pi / 2);
            b.Lancet(glass, stone, 0, 1.8f, 1.12f, 4.25f, .21f, .34f);
            b.Face(new(5, 0, side * 7.12f), -Mathf.Pi / 2);
            b.Lancet(glass, stone, 0, 3, 1, 8.5f, .2f, .32f);
            b.Face(new(20, 0, side * 13.5f), side == 1 ? 0 : Mathf.Pi);
            b.Box(_brickMat, new(26, 9, 4.5f), new(0, 4.5f, -2.25f), true);
            b.Place(_copperMat, new PrismMesh { Size = new(10, 2.2f, 26.6f) },
                new(0, 10.05f, -4.55f), Mathf.Pi / 2);
            for (int i = -3; i <= 2; i++)
            {
                float x = i * 5;
                if (i >= -2) b.Lancet(glass, stone, x, 1.8f, 1.22f, 4.25f, .21f, .34f);
                for (int j = 0; j < 3; j++)
                {
                    float h = 2.9f;
                    float z = 1.65f - j * .41f;
                    b.Box(_brickMat, new(1.22f - j * .14f, h, z),
                        new(x + 2.5f, (j + .5f) * h, z / 2 - .1f), j == 0);
                    b.Box(stone, new(1.34f - j * .14f, .18f, z + .14f),
                        new(x + 2.5f, (j + 1) * h, z / 2 - .1f));
                }
            }
            b.Face(new(20, 0, side * 9), side == 1 ? 0 : Mathf.Pi);
            for (int i = -2; i <= 2; i++)
                b.Lancet(glass, stone, i * 5, 11.55f, .7f, 1.85f, .12f, .19f);
            b.Lancet(glass, stone, side * 16, 2, 1.28f, 9, .22f, .3f);
        }

        for (int i = 0; i < 4; i++)
        {
            float angle = i * Mathf.Pi / 2;
            b.Face(Vector3.Back.Rotated(Vector3.Up, angle) * 4.2f, angle);
            for (int j = -1; j <= 1; j++)
                b.Lancet(glass, stone, j * 2, 25, .65f, 3.12f, .14f, .2f);
            b.Place(clock, new QuadMesh { Size = new(2, 2) }, new(0, 31.32f, .05f));
        }
        b.Face();
        b.Box(stone, new(10.9f, .36f, 10.9f), new(0, 23.88f, 0));
        b.Box(_copperMat, new(9.2f, .55f, 9.2f), new(0, 33.42f, 0));
        b.Drum(_copperMat, 4.6f, 3, 33.68f, 2);
        b.Drum(_copperMat, 3, 2.45f, 35.68f, 2.6f);
        b.Drum(_copperMat, 2.86f, 2.86f, 38.28f, .42f);
        b.Drum(glass, 1.74f, 1.74f, 38.7f, 4.6f);
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.Pi / 4;
            b.Drum(stone, .22f, .17f, 38.7f, 4.6f, 2 * Mathf.Cos(a), 2 * Mathf.Sin(a));
        }
        b.Drum(_copperMat, 2.67f, 2.67f, 43.3f, .4f);
        b.Drum(_copperMat, 2.67f, 1.28f, 43.7f, 2);
        b.Drum(_copperMat, 1.28f, .14f, 45.7f, 10);
        b.Drum(gilt, .17f, .46f, 55.7f, .42f);
        b.Drum(gilt, .46f, .14f, 56.12f, .42f);
        b.Box(gilt, new(.21f, 2.6f, .21f), new(0, 57.76f, 0));
        b.Box(gilt, new(.24f, .2f, 1.6f), new(0, 58.2f, 0));
        b.Finish();
    }

    private void BuildOldAcademyBuilding()
    {
        var academy = new Node3D { Name = "OldAcademyBlock", Position = new(22, 0, 34) };
        AddChild(academy);
        var b = new Masonry(academy);
        var stone = Limestone();
        var glass = Glass();
        b.Box(_plasterMat, new(36, 13.5f, 14), new(0, 6.75f, 0), true);
        b.Place(_copperMat, new PrismMesh { Size = new(15, 4.2f, 37) },
            new(0, 15.6f, 0), Mathf.Pi / 2);
        foreach (float y in new[] { .64f, 6.1f, 12.85f, 13.38f })
            b.Box(stone, new(36.5f, y < 1 ? 1.28f : .31f, 14.5f), new(0, y, 0));

        for (int wall = 0; wall < 4; wall++)
        {
            float a = wall * Mathf.Pi / 2;
            int bays = wall % 2 == 0 ? 6 : 2;
            b.Face(Vector3.Back.Rotated(Vector3.Up, a) * (bays == 6 ? 7 : 18), a);
            for (int i = -bays; i <= bays; i++)
            for (int row = 0; row < 2; row++)
            {
                if (wall == 2 && i == 0 && row == 0) continue;
                float x = i * 2.72f;
                float y = row == 0 ? 3.52f : 9.32f;
                b.Box(stone, new(1.71f, 3.52f, .18f), new(x, y, .06f));
                b.Box(glass, new(1.38f, 3.18f, .06f), new(x, y, .16f));
                b.Box(stone, new(.08f, 3.22f, .09f), new(x, y, .2f));
                b.Box(stone, new(1.42f, .1f, .09f), new(x, y + .42f, .2f));
                b.Box(stone, new(1.96f, .19f, .43f), new(x, y - 1.78f, .13f));
            }
        }
        b.Face(new(0, 0, -7), Mathf.Pi);
        b.Box(_woodMat, new(2.42f, 5.2f, .38f), new(0, 2.6f, .15f));
        b.Box(stone, new(.1f, 5.2f, .14f), new(0, 2.6f, .34f));
        for (int i = 0; i < 6; i++)
        {
            float x = (i - 2.5f) * 2.16f;
            b.Box(stone, new(1.19f, .81f, 1.19f), new(x, .405f, 1.67f), true);
            b.Drum(stone, .57f, .47f, .81f, .43f, x, 1.67f);
            b.Drum(stone, .47f, .37f, 1.24f, 10.36f, x, 1.67f);
            b.Drum(stone, .37f, .63f, 11.6f, .41f, x, 1.67f);
            b.Box(stone, new(1.31f, .34f, 1.31f), new(x, 12.17f, 1.67f));
        }
        b.Box(stone, new(12.42f, .98f, 2.55f), new(0, 12.82f, 1.2f));
        b.Box(stone, new(13, .32f, 2.9f), new(0, 13.43f, 1.28f));
        b.Place(stone, new PrismMesh { Size = new(13, 2.92f, 3) }, new(0, 15.04f, 1.25f));
        b.Place(_plasterMat, new PrismMesh { Size = new(10.8f, 2.27f, .1f) }, new(0, 14.91f, 2.74f));
        b.Finish();

        var northBlock = new Node3D { Name = "PiispankatuFacadeBlock", Position = new Vector3(10f, 0f, -36f) };
        AddChild(northBlock);
        AddStaticBox(northBlock, "NorthBuilding", new Vector3(30f, 11f, 12f), new Vector3(0f, 5.5f, 0f), _plasterMat);
        AddVisualMesh(northBlock, "NorthRoof", new PrismMesh { Size = new Vector3(13f, 3.8f, 31f) },
            new Vector3(0f, 12.9f, 0f), _brickMat, new Vector3(0f, 90f, 0f));
    }

    private void BuildParkAndAurajoki()
    {
        var west = new Node3D { Name = "ParkAndAurajoki" };
        AddChild(west);

        AddStaticBox(west, "ParkGround", new Vector3(26f, 0.4f, 68f), new Vector3(-30f, -0.25f, 0f), _gravelMat);

        AddStaticBox(west, "BrahePedestal", new Vector3(2.8f, 2.4f, 2.8f), new Vector3(-24f, 1.2f, 12f), _cobbleMat);
        AddVisualMesh(west, "BraheStatueSilhouette", new CylinderMesh { TopRadius = 0.42f, BottomRadius = 0.55f, Height = 2.4f, RadialSegments = 8 },
            new Vector3(-24f, 3.6f, 12f), _copperMat);

        Vector3[] treePositions =
        {
            new(-22f, 0f, -14f), new(-28f, 0f, -6f), new(-20f, 0f, -24f),
            new(-32f, 0f, 16f), new(-21f, 0f, 22f), new(12f, 0f, -20f),
            new(12f, 0f, 20f)
        };
        for (int i = 0; i < treePositions.Length; i++)
        {
            var tp = treePositions[i];
            AddStaticBox(west, $"TreeTrunk_{i}", new Vector3(0.55f, 4.2f, 0.55f), tp + new Vector3(0f, 2.1f, 0f), _woodMat);
            AddVisualMesh(west, $"TreeCanopy_{i}", new SphereMesh { Radius = 3.2f, Height = 5.2f, RadialSegments = 7, Rings = 4 },
                tp + new Vector3(0f, 5.8f, 0f), _foliageMat);
        }

        AddStaticBox(west, "RiverQuayEast", new Vector3(2.2f, 3.0f, 80f), new Vector3(-43.5f, -1.2f, 0f), _cobbleMat);
        AddStaticBox(west, "RiverQuayWest", new Vector3(24f, 3.0f, 80f), new Vector3(-76f, -1.2f, 0f), _cobbleMat);
        west.AddChild(new AurajokiSurface
        {
            Name = "AurajokiWater", Mesh = new PlaneMesh { Size = new Vector2(24f, 96f) },
            Position = new Vector3(-54f, -1.6f, 0f), MaterialOverride = _waterMat
        });

        AddStaticBox(west, "TuomiokirkkosiltaDeck", new Vector3(28f, 0.8f, 10f), new Vector3(-54f, -0.1f, 8f), _cobbleMat);
        AddWalkSlope(west, "BridgeApproach", new(-40, .30f, 8), new(-38.6f, -.05f, 8), 10, true);
        AddStaticBox(west, "BridgeRailNorth", new Vector3(28f, 1.0f, 0.5f), new Vector3(-54f, 0.8f, 3.2f), _cobbleMat);
        AddStaticBox(west, "BridgeRailSouth", new Vector3(28f, 1.0f, 0.5f), new Vector3(-54f, 0.8f, 12.8f), _cobbleMat);
    }

    private void BuildGasLamps()
    {
        var lamps = new Node3D { Name = "GasLamps1911" };
        AddChild(lamps);

        Vector3[] positions =
        {
            new(-4.5f, 0f, -6.5f),
            new(11.0f, 0f, -5.5f),
            new(11.0f, 0f, 5.5f),
            new(-16.0f, 0f, 6.0f),
            new(-41.0f, 0f, 3.5f),
            new(-41.0f, 0f, 12.5f)
        };

        for (int i = 0; i < positions.Length; i++)
        {
            var lp = positions[i];
            var post = new Node3D { Name = $"GasLamp_{i}", Position = lp };
            lamps.AddChild(post);

            AddStaticBox(post, "Pole", new Vector3(0.18f, 3.8f, 0.18f), new Vector3(0f, 1.9f, 0f), _gendarmeMat);
            AddVisualMesh(post, "LanternBox", new BoxMesh { Size = new Vector3(0.36f, 0.48f, 0.36f) }, new Vector3(0f, 4.0f, 0f), _lanternGlassMat);

            var light = new GasLampFlicker
            {
                Name = "AmberLight",
                Position = new Vector3(0f, 3.85f, 0f),
                LightColor = new Color(1.0f, 0.67f, 0.25f),
                BaseEnergy = 4.2f,
                OmniRange = 16.5f,
                OmniAttenuation = 1.45f,
                ShadowEnabled = (i < 4),
                ShadowBias = 0.04f,
                ShadowNormalBias = 1.2f
            };
            post.AddChild(light);
        }
    }

    private void BuildMarketStallAndContact()
    {
        var stall = new Node3D { Name = "MarketStallInteractable", Position = new Vector3(-2.5f, 0f, -5.2f) };
        AddChild(stall);

        AddStaticBox(stall, "Counter", new Vector3(2.8f, 0.95f, 1.1f), new Vector3(0f, 0.475f, 0f), _woodMat);
        AddStaticBox(stall, "PostFL", new Vector3(0.14f, 2.5f, 0.14f), new Vector3(-1.3f, 1.25f, 0.48f), _woodMat);
        AddStaticBox(stall, "PostFR", new Vector3(0.14f, 2.5f, 0.14f), new Vector3(1.3f, 1.25f, 0.48f), _woodMat);
        AddStaticBox(stall, "PostBL", new Vector3(0.14f, 2.7f, 0.14f), new Vector3(-1.3f, 1.35f, -0.48f), _woodMat);
        AddStaticBox(stall, "PostBR", new Vector3(0.14f, 2.7f, 0.14f), new Vector3(1.3f, 1.35f, -0.48f), _woodMat);
        AddStaticBox(stall, "Awning", new Vector3(3.2f, 0.12f, 1.9f), new Vector3(0f, 2.55f, 0.1f), _plasterMat, new Vector3(10f, 0f, 0f));

        AddStaticBox(stall, "NewsStack1", new Vector3(0.45f, 0.22f, 0.36f), new Vector3(-0.6f, 1.06f, 0.1f), _newspaperMat);
        AddStaticBox(stall, "NewsStack2", new Vector3(0.45f, 0.18f, 0.36f), new Vector3(-0.1f, 1.04f, -0.05f), _newspaperMat);
        AddStaticBox(stall, "Crate", new Vector3(0.8f, 0.65f, 0.7f), new Vector3(1.85f, 0.325f, 0.15f), _woodMat);

        AddVisualMesh(stall, "StallLantern", new CylinderMesh { TopRadius = 0.12f, BottomRadius = 0.14f, Height = 0.32f, RadialSegments = 6 },
            new Vector3(0.95f, 1.12f, 0.25f), _lanternGlassMat);
        var stallLight = new GasLampFlicker
        {
            Position = new Vector3(0.95f, 1.32f, 0.25f),
            LightColor = new Color(1.0f, 0.65f, 0.20f),
            BaseEnergy = 3.6f,
            OmniRange = 9.5f,
            ShadowEnabled = true,
            ShadowBias = 0.03f
        };
        stall.AddChild(stallLight);

        var contact = new ContactNpc { Name = "PressContactNpc", Position = new Vector3(0f, 0f, -1.1f) };
        stall.AddChild(contact);
        AddVisualMesh(contact, "Body", new BoxMesh { Size = new Vector3(0.50f, 1.35f, 0.30f) }, new Vector3(0, 0.68f, 0), _contactMat);
        AddVisualMesh(contact, "Head", new BoxMesh { Size = new Vector3(0.24f, 0.26f, 0.24f) }, new Vector3(0, 1.52f, 0), _plasterMat);
        AddVisualMesh(contact, "Cap", new BoxMesh { Size = new Vector3(0.28f, 0.09f, 0.30f) }, new Vector3(0, 1.68f, 0.02f), _gendarmeMat);
    }

    private void BuildPatrolGendarme()
    {
        var guard = new PatrolGuard { Name = "GendarmePatrol", Position = new Vector3(6.5f, 0f, -9f) };
        AddChild(guard);

        var col = new CollisionShape3D
        {
            Shape = new CapsuleShape3D { Radius = 0.34f, Height = 1.75f },
            Position = new Vector3(0f, 0.875f, 0f)
        };
        guard.AddChild(col);

        AddVisualMesh(guard, "UniformCoat", new BoxMesh { Size = new Vector3(0.54f, 1.38f, 0.32f) }, new Vector3(0, 0.69f, 0), _gendarmeMat);
        var face = MakeMat("plaster_ochre_albedo.png", "plaster_ochre_roughness.png", Colors.White, 64f, .35f, false);
        AddVisualMesh(guard, "Head", new BoxMesh { Size = new Vector3(0.24f, 0.26f, 0.24f) }, new Vector3(0, 1.54f, 0), face);
        AddVisualMesh(guard, "OfficerCap", new CylinderMesh { TopRadius = 0.17f, BottomRadius = 0.14f, Height = 0.12f, RadialSegments = 8 },
            new Vector3(0, 1.72f, 0), _gendarmeMat);
    }
}
