using Godot;
using ProjektAura.Core.Autoloads;

namespace ProjektAura.Core.Components;

/// <summary>
/// Santarmin / konstaapelin näkökenttä- ja epäilysanturi.
/// </summary>
public partial class SuspicionSensorComponent : Node3D
{
    [Export] public float VisionRange { get; set; } = 22.0f;
    [Export] public float VisionHalfAngleDeg { get; set; } = 52.0f;
    [Export] public float BaseSuspicionRate { get; set; } = 55.0f;

    public bool CanSeePlayer(Node3D player)
    {
        Vector3 eyeOrigin = GlobalPosition + Vector3.Up * 1.65f;
        Vector3 targetPoint = player.GlobalPosition + Vector3.Up * 1.25f;
        Vector3 toPlayer = targetPoint - eyeOrigin;
        float dist = toPlayer.Length();

        if (dist > VisionRange || dist < 0.01f)
            return false;

        Vector3 forward = -GlobalTransform.Basis.Z.Normalized();
        float dot = forward.Dot(toPlayer.Normalized());
        float angleDeg = Mathf.RadToDeg(Mathf.Acos(Mathf.Clamp(dot, -1f, 1f)));
        if (angleDeg > VisionHalfAngleDeg)
            return false;

        var space = GetWorld3D().DirectSpaceState;
        var query = PhysicsRayQueryParameters3D.Create(eyeOrigin, targetPoint);
        query.Exclude = new Godot.Collections.Array<Rid>();
        if (GetParent() is CollisionObject3D parentBody)
        {
            query.Exclude.Add(parentBody.GetRid());
        }

        var hit = space.IntersectRay(query);
        if (hit.Count == 0) return true;

        var collider = hit["collider"].AsGodotObject();
        return collider == player;
    }

    public void RegisterSighting(float delta, float suspicionMultiplier)
    {
        WorldState.Instance?.AddSuspicion(BaseSuspicionRate * suspicionMultiplier * delta);
    }
}
