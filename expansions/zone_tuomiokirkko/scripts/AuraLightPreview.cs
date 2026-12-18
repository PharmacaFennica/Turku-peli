using Godot;

namespace ProjektAura.Expansions.Tuomiokirkko;

/// <summary>L cycles through the original, P3 preview and fixed P4 lighting study. The scene and its resources stay untouched on disk.</summary>
public partial class AuraLightPreview : Node
{
    private WorldEnvironment? _world;
    private DirectionalLight3D? _sun;
    private Godot.Environment _original = null!, _previewB = null!;
    private Color _sunColor;
    private float _sunEnergy, _bias;
    private Godot.Environment _day = null!;
    private readonly System.Collections.Generic.List<Lamp> _lamps = new();
    private ShaderMaterial? _glass;
    private float _emission;
    private int _profile;

    private record Lamp(GasLampFlicker Light, Color Color, float Energy, float Range, float Bias, bool Street);

    public string ProfileName() => _profile switch { 0 => "A", 1 => "B", _ => "Overcast1642" };

    public override void _Ready()
    {
        _world = GetNodeOrNull<WorldEnvironment>("../../WorldEnvironment");
        _sun = GetNodeOrNull<DirectionalLight3D>("../../AutumnSun1642");
        if (_world?.Environment == null || _sun == null)
        {
            SetProcessUnhandledInput(false);
            return;
        }
        _original = _world.Environment;
        _previewB = (Godot.Environment)_original.Duplicate();
        _previewB.AmbientLightEnergy = .32f;
        _previewB.VolumetricFogDensity = .009f;
        _previewB.VolumetricFogEmissionEnergy = .12f;
        _previewB.GlowIntensity = .22f;
        if (_original.Sky?.SkyMaterial is ProceduralSkyMaterial source)
        {
            var sky = (ProceduralSkyMaterial)source.Duplicate();
            sky.SkyTopColor = new Color(.30f, .42f, .51f);
            sky.SkyHorizonColor = new Color(.68f, .76f, .80f);
            sky.GroundHorizonColor = new Color(.45f, .51f, .53f);
            sky.GroundBottomColor = new Color(.11f, .14f, .16f);
            _previewB.Sky = new Sky { SkyMaterial = sky };
        }
        _sunColor = _sun.LightColor;
        _sunEnergy = _sun.LightEnergy;
        _bias = _sun.ShadowNormalBias;
        // A and B keep the scene's volumetric settings. P4 uses ordinary fog only.
        _day = (Godot.Environment)_previewB.Duplicate();
        _day.Sky = new Sky
        {
            RadianceSize = Sky.RadianceSizeEnum.Size128,
            SkyMaterial = new ShaderMaterial { Shader = GD.Load<Shader>("res://shaders/overcast1642.gdshader") }
        };
        _day.VolumetricFogEnabled = false;
        _day.FogEnabled = true;
        _day.FogLightColor = new Color(.65f, .74f, .79f);
        _day.FogDensity = .0032f;
        _day.FogHeight = .5f;
        _day.FogHeightDensity = .018f;
        _day.FogSkyAffect = .12f;
        _day.AmbientLightEnergy = .35f;
        _day.GlowIntensity = .16f;

        foreach (var post in GetNode<Node>("../GasLamps1911").GetChildren())
            if (post.GetNodeOrNull<GasLampFlicker>("AmberLight") is { } light)
                Remember(light, true);
        var stall = GetNode<Node>("../MarketStallInteractable");
        foreach (var child in stall.GetChildren())
            if (child is GasLampFlicker light) Remember(light, false);
        // All seven lantern meshes share this runtime material.
        _glass = stall.GetNode<MeshInstance3D>("StallLantern").MaterialOverride as ShaderMaterial;
        if (_glass != null) _emission = _glass.GetShaderParameter("emission_energy").AsSingle();
        Apply(2);
    }

    private void Remember(GasLampFlicker light, bool street) =>
        _lamps.Add(new(light, light.LightColor, light.BaseEnergy, light.OmniRange, light.ShadowNormalBias, street));

    private void Apply(int profile)
    {
        if (_world == null || _sun == null) return;
        _profile = profile;
        bool day = profile == 2;
        _world.Environment = profile switch { 0 => _original, 1 => _previewB, _ => _day };
        _sun.LightColor = profile switch
        {
            0 => _sunColor,
            1 => new Color(.75f, .85f, .92f),
            _ => new Color(.91f, .95f, 1f)
        };
        _sun.LightEnergy = profile switch { 0 => _sunEnergy, 1 => 1.05f, _ => 1.18f };
        _sun.ShadowNormalBias = profile == 0 ? _bias : .65f;
        foreach (var (light, color, energy, range, bias, street) in _lamps)
        {
            if (!IsInstanceValid(light)) continue;
            light.LightColor = !day ? color : street ? new Color(1f, .63f, .29f) : new Color(1f, .69f, .32f);
            light.BaseEnergy = !day ? energy : street ? 4f : 2.8f;
            light.LightEnergy = light.BaseEnergy;
            light.OmniRange = !day ? range : street ? 11f : 6f;
            light.ShadowNormalBias = day && street ? .75f : bias;
        }
        _glass?.SetShaderParameter("emission_energy", day ? 4.5f : _emission);
        GD.Print($"[Aura] {ProfileName()}");
    }

    public override void _UnhandledInput(InputEvent e)
    {
        if (e is InputEventKey { Pressed: true, Echo: false, Keycode: Key.L })
            Apply((_profile + 1) % 3);
    }

    public override void _ExitTree()
    {
        if (_profile != 0 && IsInstanceValid(_world) && IsInstanceValid(_sun)) Apply(0);
        _lamps.Clear();
    }
}
