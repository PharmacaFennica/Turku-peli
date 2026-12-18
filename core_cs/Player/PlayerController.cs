using Godot;
using ProjektAura.Core.Autoloads;
using ProjektAura.Core.Components;

namespace ProjektAura.Core.Player;

/// <summary>
/// 3. ja 1. persoonan hahmo-ohjain Projekti Auraan.
/// Ohjaus: WASD liike, Shift juoksu, Hiiri kamera, E vuorovaikutus,
/// V kameran vaihto (3P/1P), C peitteen testi, R sade/märkyys-testi, Esc hiiri vapaa/lukittu.
/// </summary>
public partial class PlayerController : CharacterBody3D
{
    [Export] public float WalkSpeed { get; set; } = 3.6f;
    [Export] public float SprintSpeed { get; set; } = 6.2f;
    [Export] public float MouseSensitivity { get; set; } = 0.0028f;

    public DisguiseComponent Disguise { get; private set; } = null!;
    public bool IsPerformingSuspiciousAction { get; set; } = false;

    private Node3D _cameraPivot = null!;
    private SpringArm3D _springArm = null!;
    private Camera3D _camera = null!;
    private Node3D _visualRig = null!;
    private float _pitch = -0.18f;
    private bool _firstPerson = false;
    private float _gravity = 18.0f;

    public override void _Ready()
    {
        AddToGroup("player");
        SetupComponents();
        SetupBodyAndCamera();
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    private void SetupComponents()
    {
        Disguise = new DisguiseComponent { Name = "DisguiseComponent" };
        AddChild(Disguise);
    }

    private void SetupBodyAndCamera()
    {
        var col = new CollisionShape3D
        {
            Shape = new CapsuleShape3D { Radius = 0.34f, Height = 1.75f },
            Position = new Vector3(0f, 0.875f, 0f)
        };
        AddChild(col);

        _visualRig = new Node3D { Name = "VisualRig" };
        AddChild(_visualRig);

        var coatMat = CreateSkarvenMaterial(
            "res://assets_shared/textures/wool_coat_albedo.png",
            "res://assets_shared/textures/wool_coat_roughness.png",
            new Color(0.85f, 0.87f, 0.90f), false, 64f);

        var skinMat = CreateSkarvenMaterial(
            "res://assets_shared/textures/plaster_ochre_albedo.png",
            "res://assets_shared/textures/plaster_ochre_roughness.png",
            new Color(0.95f, 0.78f, 0.66f), false, 64f);

        var leatherMat = CreateSkarvenMaterial(
            "res://assets_shared/textures/wood_planks_albedo.png",
            "res://assets_shared/textures/wood_planks_roughness.png",
            new Color(0.70f, 0.50f, 0.36f), false, 64f);

        AddPart(_visualRig, new BoxMesh { Size = new Vector3(0.52f, 0.88f, 0.30f) }, new Vector3(0, 1.02f, 0), coatMat);
        AddPart(_visualRig, new BoxMesh { Size = new Vector3(0.18f, 0.62f, 0.20f) }, new Vector3(-0.14f, 0.31f, 0), coatMat);
        AddPart(_visualRig, new BoxMesh { Size = new Vector3(0.18f, 0.62f, 0.20f) }, new Vector3(0.14f, 0.31f, 0), coatMat);
        AddPart(_visualRig, new BoxMesh { Size = new Vector3(0.24f, 0.26f, 0.24f) }, new Vector3(0, 1.58f, 0), skinMat);
        AddPart(_visualRig, new BoxMesh { Size = new Vector3(0.27f, 0.09f, 0.30f) }, new Vector3(0, 1.72f, -0.03f), coatMat);
        AddPart(_visualRig, new BoxMesh { Size = new Vector3(0.16f, 0.30f, 0.34f) }, new Vector3(0.30f, 0.85f, 0.04f), leatherMat);

        _cameraPivot = new Node3D { Name = "CameraPivot", Position = new Vector3(0.42f, 1.62f, 0f) };
        AddChild(_cameraPivot);

        _springArm = new SpringArm3D
        {
            SpringLength = 2.65f,
            Margin = 0.2f
        };
        _springArm.AddExcludedObject(GetRid());
        _cameraPivot.AddChild(_springArm);

        _camera = new Camera3D
        {
            Fov = 62.0f,
            Far = 450.0f,
            Current = true
        };
        _springArm.AddChild(_camera);
    }

    private static void AddPart(Node3D parent, Mesh mesh, Vector3 pos, Material mat)
    {
        var mi = new MeshInstance3D { Mesh = mesh, Position = pos, MaterialOverride = mat };
        parent.AddChild(mi);
    }

    private static ShaderMaterial CreateSkarvenMaterial(string albPath, string rghPath, Color tint, bool worldUv, float tpm)
    {
        var mat = new ShaderMaterial
        {
            Shader = GD.Load<Shader>("res://shaders/texel_snapped_pbr.gdshader")
        };
        mat.SetShaderParameter("albedo_tex", GD.Load<Texture2D>(albPath));
        mat.SetShaderParameter("roughness_tex", GD.Load<Texture2D>(rghPath));
        mat.SetShaderParameter("albedo_tint", tint);
        mat.SetShaderParameter("use_world_planar_uv", worldUv);
        mat.SetShaderParameter("texels_per_meter", tpm);
        mat.SetShaderParameter("wetness_sensitivity", 0.35f);
        return mat;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventMouseMotion mm && Input.MouseMode == Input.MouseModeEnum.Captured)
        {
            RotateY(-mm.Relative.X * MouseSensitivity);
            _pitch = Mathf.Clamp(_pitch - mm.Relative.Y * MouseSensitivity, -1.15f, 0.95f);
            _cameraPivot.Rotation = new Vector3(_pitch, 0f, 0f);
        }

        if (@event is InputEventKey key && key.Pressed && !key.Echo)
        {
            if (key.Keycode == Key.Escape)
            {
                Input.MouseMode = Input.MouseMode == Input.MouseModeEnum.Captured
                    ? Input.MouseModeEnum.Visible
                    : Input.MouseModeEnum.Captured;
            }
            else if (key.Keycode == Key.V)
            {
                _firstPerson = !_firstPerson;
                _springArm.SpringLength = _firstPerson ? 0.0f : 2.65f;
                _cameraPivot.Position = _firstPerson ? new Vector3(0f, 1.62f, -0.15f) : new Vector3(0.42f, 1.62f, 0f);
                _visualRig.Visible = !_firstPerson;
            }
            else if (key.Keycode == Key.C)
            {
                Disguise.ToggleTestDisguise();
            }
            else if (key.Keycode == Key.R && WorldState.Instance != null)
            {
                float nextWet = WorldState.Instance.WorldWetness > 0.5f ? 0.08f : 0.85f;
                WorldState.Instance.ApplyWetness(nextWet);
                EventBus.Instance?.EmitSignal(EventBus.SignalName.ToastNotification,
                    nextWet > 0.5f ? "Sää: Syyssade (märät mukulakivet)" : "Sää: Kuiva iltapäivä");
            }
            else if (key.Keycode == Key.F9)
            {
                WorldState.Instance?.SaveToDisk();
                EventBus.Instance?.EmitSignal(EventBus.SignalName.ToastNotification, "Tila tallennettu (aura_save_v1.json)");
            }
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        Vector2 move = Vector2.Zero;
        if (Input.IsKeyPressed(Key.W) || Input.IsKeyPressed(Key.Up)) move.Y -= 1f;
        if (Input.IsKeyPressed(Key.S) || Input.IsKeyPressed(Key.Down)) move.Y += 1f;
        if (Input.IsKeyPressed(Key.A) || Input.IsKeyPressed(Key.Left)) move.X -= 1f;
        if (Input.IsKeyPressed(Key.D) || Input.IsKeyPressed(Key.Right)) move.X += 1f;
        if (move.LengthSquared() > 1f) move = move.Normalized();

        bool sprinting = Input.IsKeyPressed(Key.Shift);
        float speed = sprinting ? SprintSpeed : WalkSpeed;

        Vector3 dir = (Transform.Basis * new Vector3(move.X, 0f, move.Y)).Normalized();
        Vector3 vel = Velocity;
        if (!IsOnFloor())
        {
            vel.Y -= _gravity * dt;
        }
        else if (Input.IsKeyPressed(Key.Space))
        {
            vel.Y = 5.5f;
        }

        vel.X = Mathf.MoveToward(vel.X, dir.X * speed, 24f * dt);
        vel.Z = Mathf.MoveToward(vel.Z, dir.Z * speed, 24f * dt);
        Velocity = vel;
        MoveAndSlide();

        if (!IsPerformingSuspiciousAction && WorldState.Instance != null && WorldState.Instance.StreetSuspicion > 0f)
        {
            WorldState.Instance.AddSuspicion(-6.5f * dt);
        }
    }
}
