using Godot;

namespace ProjektAura.Expansions.Tuomiokirkko;

/// <summary>Decorative, non-pushing traffic. Add directly to the block builder.</summary>
public partial class HorseCartAmbient : Node3D
{
    [Export(PropertyHint.Range, "0,5,0.1")] public float Speed { get; set; } = 2.4f;
    [Export(PropertyHint.Range, "0,1,0.01")] public float StartFraction { get; set; } = .33f;

    // Block-local metres. The bridge spans x = -68..-40 with rails at z = 3.2 and 12.8.
    private const float West = -78, East = 7, Mid = 8, Radius = 2.25f;
    private const float Straight = East - West, Bend = Mathf.Pi * Radius;
    private const float Length = 2 * (Straight + Bend), WheelRadius = .52f;
    private float _distance, _speed, _stride, _gait;
    private Node3D? _player;
    private readonly Node3D[] _legs = new Node3D[4];
    private readonly Node3D[] _wheels = new Node3D[2];
    private Node3D _wagon = null!, _head = null!;

    public override void _Ready()
    {
        _distance = StartFraction * Length;
        Build();
        Pose();
    }

    private static Vector3 Road(float distance)
    {
        float s = Mathf.PosMod(distance, Length);
        bool returning = s >= Straight + Bend;
        if (returning) s -= Straight + Bend;
        float sign = returning ? -1 : 1;
        float angle = Mathf.Max(0, s - Straight) / Radius;
        float x = (returning ? East : West) + sign *
            (Mathf.Min(s, Straight) + Radius * Mathf.Sin(angle));
        float z = Mid - sign * Radius * Mathf.Cos(angle);
        float y = .30f - .35f * Mathf.Clamp((x + 40f) / 1.4f, 0, 1)
            + .05f * Mathf.SmoothStep(-18, -17, x);
        return new(x, y, z);
    }

    private bool Blocked()
    {
        if (!IsInstanceValid(_player) || !_player!.IsInsideTree())
            _player = GetTree().GetFirstNodeInGroup("player") as Node3D;
        if (_player == null) return false;
        Vector3 p = GetParent<Node3D>().ToLocal(_player.GlobalPosition);
        // Follow the bend rather than testing an infinite straight ray.
        for (int i = 0; i <= 8; i++)
        {
            Vector3 d = p - Road(_distance + i * .45f);
            if (Mathf.Abs(d.Y) < 2 && d.X * d.X + d.Z * d.Z < 1.21f) return true;
        }
        // The muzzle extends beyond the tangent on sharp turns.
        Vector3 local = ToLocal(_player.GlobalPosition);
        return local.X >= 0 && local.X < 2.6f && Mathf.Abs(local.Z) < .96f && Mathf.Abs(local.Y) < 2;
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        _speed = Blocked() ? 0 : Mathf.MoveToward(_speed, Mathf.Clamp(Speed, 0, 5), dt * 1.6f);
        if (_speed == 0 && _gait == 0) return;
        _gait = Mathf.MoveToward(_gait, Mathf.Min(1, _speed / 1.4f), dt * 5);
        float step = dt * _speed;
        _distance = Mathf.PosMod(_distance + step, Length);
        _stride = Mathf.PosMod(_stride + step * Mathf.Tau / 2.1f, Mathf.Tau);
        foreach (var wheel in _wheels) wheel.RotateZ(-step / WheelRadius);
        Pose();
    }

    private void Pose()
    {
        Vector3 front = Road(_distance);
        Vector3 dir = Road(_distance + .1f) - Road(_distance - .1f);
        Position = front;
        Rotation = new(0, -Mathf.Atan2(dir.Z, dir.X), 0);
        Vector3 axle = Road(_distance - 2.7f);
        Vector3 draw = front - axle;
        _wagon.Transform = Transform.AffineInverse() * new Transform3D(
            new Basis(Vector3.Up, -Mathf.Atan2(draw.Z, draw.X)), axle);
        for (int i = 0; i < 4; i++)
        {
            float phase = _stride + (i % 2) * Mathf.Pi + (i / 2) * Mathf.Pi / 2;
            _legs[i].Rotation = new(0, 0, .32f * _gait * Mathf.Sin(phase));
            _legs[i].Position = new(i < 2 ? .54f : -.54f,
                .99f + .085f * _gait * Mathf.Max(0, Mathf.Cos(phase)), i % 2 == 0 ? -.21f : .21f);
        }
        _head.Rotation = new(0, 0, .04f * _gait * Mathf.Sin(2 * _stride));
    }

    private static Node3D Pivot(Node3D parent, string name, Vector3 pos)
    {
        var node = new Node3D { Name = name, Position = pos };
        parent.AddChild(node);
        return node;
    }

    private static void Part(Node3D parent, Mesh mesh, Material material, Vector3 pos, Vector3 rotation = default)
    {
        parent.AddChild(new MeshInstance3D {
            Mesh = mesh, MaterialOverride = material, Position = pos, Rotation = rotation
        });
    }

    private static void Box(Node3D parent, Material material, Vector3 size, Vector3 pos, float tilt = 0)
        => Part(parent, new BoxMesh { Size = size }, material, pos, new(0, 0, tilt));

    private void Build()
    {
        var shader = GD.Load<Shader>("res://shaders/texel_snapped_pbr.gdshader");
        ShaderMaterial Paint(string texture, Color tint)
        {
            var mat = new ShaderMaterial { Shader = shader };
            string path = "res://assets_shared/textures/" + texture;
            mat.SetShaderParameter("albedo_tex", GD.Load<Texture2D>(path + "_albedo.png"));
            mat.SetShaderParameter("roughness_tex", GD.Load<Texture2D>(path + "_roughness.png"));
            mat.SetShaderParameter("albedo_tint", tint);
            mat.SetShaderParameter("use_world_planar_uv", false);
            mat.SetShaderParameter("texels_per_meter", 64f);
            return mat;
        }
        var wood = Paint("wood_planks", new(.93f, .74f, .54f));
        var coat = Paint("plaster_ochre", new(.62f, .32f, .19f));
        var dark = Paint("wool_coat", new(.32f, .25f, .22f));
        var brass = Paint("plaster_ochre", new(1, .78f, .29f));
        var lamp = Paint("plaster_ochre", Colors.White);
        lamp.SetShaderParameter("emission_color", new Vector3(1, .52f, .13f));
        lamp.SetShaderParameter("emission_energy", 4f);

        var torso = new SphereMesh { Radius = .46f, Height = .92f, Rings = 5, RadialSegments = 10 };
        var body = new MeshInstance3D { Name = "Horse", Mesh = torso, MaterialOverride = coat,
            Position = new(0, 1.19f, 0), Scale = new(2, 1, .8f) };
        AddChild(body);
        Box(this, dark, new(.16f, .94f, .76f), new(.21f, 1.19f, 0));
        Box(this, dark, new(.16f, .88f, .18f), new(-.93f, 1.01f, 0), -.29f);
        _head = Pivot(this, "Neck", new(.54f, 1.28f, 0));
        Box(_head, coat, new(.43f, .92f, .41f), new(.17f, .32f, 0), -.51f);
        Box(_head, dark, new(.1f, .86f, .21f), new(-.03f, .43f, 0), -.51f);
        Box(_head, coat, new(.7f, .35f, .33f), new(.56f, .61f, 0), -.57f);
        Box(_head, dark, new(.22f, .28f, .31f), new(.86f, .41f, 0), -.57f);
        for (int i = 0; i < 4; i++)
        {
            _legs[i] = Pivot(this, $"Leg{i}", Vector3.Zero);
            Box(_legs[i], coat, new(.19f, .55f, .17f), new(0, -.2f, 0));
            Box(_legs[i], dark, new(.115f, .43f, .12f), new(0, -.66f, 0));
            Box(_legs[i], dark, new(.21f, .14f, .16f), new(.035f, -.92f, 0));
        }

        _wagon = Pivot(this, "Cart", Vector3.Zero);
        Box(_wagon, wood, new(1.95f, .15f, 1.28f), new(0, .68f, 0));
        Box(_wagon, dark, new(.14f, .14f, 1.72f), new(0, WheelRadius, 0));
        for (int i = 0; i < 2; i++)
        {
            int side = i * 2 - 1;
            Box(_head, coat, new(.11f, .25f, .09f), new(.3f, .89f, side * .11f), .16f);
            Box(_head, dark, new(.07f, .07f, .04f), new(.53f, .71f, side * .17f));
            Box(_wagon, wood, new(1.94f, .47f, .09f), new(0, .96f, side * .6f));
            Box(_wagon, wood, new(.09f, .47f, 1.11f), new(.92f * side, .96f, 0));
            Box(_wagon, wood, new(2.15f, .08f, .08f), new(1.86f, .94f, side * .44f), .13f);
            var wheel = _wheels[i] = Pivot(_wagon, $"Wheel{i}", new(0, WheelRadius, side * .76f));
            Part(wheel, new TorusMesh { InnerRadius = .44f, OuterRadius = WheelRadius,
                Rings = 16, RingSegments = 6 }, dark, Vector3.Zero, new(Mathf.Pi / 2, 0, 0));
            for (int j = 0; j < 5; j++)
                Box(wheel, wood, new(.94f, .045f, .05f), Vector3.Zero, j * Mathf.Pi / 5);
            Box(wheel, brass, new(.14f, .14f, .16f), Vector3.Zero);
        }
        Box(_wagon, dark, new(.06f, .85f, .06f), new(.8f, 1.38f, -.59f));
        Box(_wagon, lamp, new(.16f, .23f, .16f), new(.8f, 1.63f, -.71f));
        Box(_wagon, brass, new(.23f, .055f, .23f), new(.8f, 1.77f, -.71f));
        _wagon.AddChild(new OmniLight3D {
            Name = "CarriageLamp", Position = new(.8f, 1.63f, -.77f),
            LightColor = new(1, .56f, .24f), LightEnergy = 1.65f, OmniRange = 4, ShadowEnabled = false
        });
    }
}

