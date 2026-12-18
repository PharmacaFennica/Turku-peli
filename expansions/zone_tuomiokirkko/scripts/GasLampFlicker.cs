using Godot;

namespace ProjektAura.Expansions.Tuomiokirkko;

public partial class GasLampFlicker : OmniLight3D
{
    [Export] public float BaseEnergy { get; set; } = 3.2f;
    [Export] public float FlickerAmplitude { get; set; } = 0.28f;
    private float _phase;

    public override void _Ready()
    {
        _phase = (float)GD.RandRange(0.0, 100.0);
    }

    public override void _Process(double delta)
    {
        _phase += (float)delta * 5.2f;
        float wave = Mathf.Sin(_phase) * 0.6f + Mathf.Sin(_phase * 2.7f) * 0.4f;
        LightEnergy = BaseEnergy + wave * FlickerAmplitude;
    }
}
