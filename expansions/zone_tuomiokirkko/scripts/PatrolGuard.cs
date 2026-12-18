using Godot;
using ProjektAura.Core.Components;
using ProjektAura.Core.Player;

namespace ProjektAura.Expansions.Tuomiokirkko;

public partial class PatrolGuard : CharacterBody3D
{
    [Export] public float PatrolSpeed { get; set; } = 1.65f;
    public Vector3[] Waypoints { get; set; } =
    {
        new Vector3(6f, 0f, -10f),
        new Vector3(6f, 0f, 12f),
        new Vector3(-6f, 0f, 12f),
        new Vector3(-6f, 0f, -10f)
    };

    private int _currentWp = 0;
    private SuspicionSensorComponent _sensor = null!;

    public override void _Ready()
    {
        AddToGroup("guard");
        _sensor = new SuspicionSensorComponent
        {
            Name = "SuspicionSensor",
            VisionRange = 20.0f,
            VisionHalfAngleDeg = 50.0f,
            BaseSuspicionRate = 48.0f
        };
        AddChild(_sensor);
    }

    public bool IsSeeingPlayer(PlayerController player)
    {
        return _sensor.CanSeePlayer(player);
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        if (Waypoints.Length > 0)
        {
            Vector3 target = Waypoints[_currentWp];
            Vector3 toTarget = new Vector3(target.X - GlobalPosition.X, 0f, target.Z - GlobalPosition.Z);
            if (toTarget.Length() < 0.7f)
            {
                _currentWp = (_currentWp + 1) % Waypoints.Length;
            }
            else
            {
                Vector3 dir = toTarget.Normalized();
                Velocity = new Vector3(dir.X * PatrolSpeed, 0f, dir.Z * PatrolSpeed);
                MoveAndSlide();
                LookAt(GlobalPosition + dir, Vector3.Up);
            }
        }

        var player = GetTree().GetFirstNodeInGroup("player") as PlayerController;
        if (player != null && _sensor.CanSeePlayer(player))
        {
            float dist = GlobalPosition.DistanceTo(player.GlobalPosition);
            if (dist < 10.5f)
            {
                float mult = player.Disguise.GetSuspicionMultiplier("working", player.IsPerformingSuspiciousAction);
                _sensor.RegisterSighting(dt, mult * (dist < 4.5f ? 1.35f : 0.45f));
            }
        }
    }
}
