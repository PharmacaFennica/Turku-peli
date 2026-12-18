using Godot;

namespace ProjektAura.Expansions.Tuomiokirkko;

/// <summary>Temporary L-key comparison. The scene and its resources stay untouched on disk.</summary>
public partial class AuraLightPreview : Node
{
    private WorldEnvironment? _world;
    private DirectionalLight3D? _sun;
    private Godot.Environment _original = null!, _overcast = null!;
    private Color _sunColor;
    private float _sunEnergy, _bias;
    private bool _preview;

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
        _overcast = (Godot.Environment)_original.Duplicate();
        _overcast.AmbientLightEnergy = .32f;
        _overcast.VolumetricFogDensity = .009f;
        _overcast.VolumetricFogEmissionEnergy = .12f;
        _overcast.GlowIntensity = .22f;
        if (_original.Sky?.SkyMaterial is ProceduralSkyMaterial source)
        {
            var sky = (ProceduralSkyMaterial)source.Duplicate();
            sky.SkyTopColor = new Color(.30f, .42f, .51f);
            sky.SkyHorizonColor = new Color(.68f, .76f, .80f);
            sky.GroundHorizonColor = new Color(.45f, .51f, .53f);
            sky.GroundBottomColor = new Color(.11f, .14f, .16f);
            _overcast.Sky = new Sky { SkyMaterial = sky };
        }
        _sunColor = _sun.LightColor;
        _sunEnergy = _sun.LightEnergy;
        _bias = _sun.ShadowNormalBias;
        Apply(true);
    }

    private void Apply(bool preview)
    {
        if (_world == null || _sun == null) return;
        _preview = preview;
        _world.Environment = preview ? _overcast : _original;
        _sun.LightColor = preview ? new Color(.75f, .85f, .92f) : _sunColor;
        _sun.LightEnergy = preview ? 1.05f : _sunEnergy;
        _sun.ShadowNormalBias = preview ? .65f : _bias;
        GD.Print(preview ? "[Aura] B - Overcast 16:42" : "[Aura] A - Original");
    }

    public override void _UnhandledInput(InputEvent e)
    {
        if (e is InputEventKey { Pressed: true, Echo: false, Keycode: Key.L })
            Apply(!_preview);
    }

    public override void _ExitTree()
    {
        if (_preview && IsInstanceValid(_world) && IsInstanceValid(_sun)) Apply(false);
    }
}
