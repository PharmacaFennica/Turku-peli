using Godot;

namespace ProjektAura.Expansions.Tuomiokirkko;

public partial class AurajokiSurface : MeshInstance3D
{
    private Material _original = null!;
    private ShaderMaterial _river = null!;

    public override void _Ready()
    {
        _original = MaterialOverride;
        _river = new ShaderMaterial { Shader = GD.Load<Shader>("res://shaders/aurajoki_surface.gdshader") };
        MaterialOverride = _river;
    }

    public override void _UnhandledInput(InputEvent e)
    {
        if (e is InputEventKey { Pressed: true, Echo: false, Keycode: Key.J })
        {
            MaterialOverride = MaterialOverride == _river ? _original : _river;
            GD.Print(MaterialOverride == _river ? "[Aura] River P4.5" : "[Aura] River P4");
        }
    }
}
