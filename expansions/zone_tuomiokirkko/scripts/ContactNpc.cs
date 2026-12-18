using Godot;
using ProjektAura.Core.Autoloads;
using ProjektAura.Core.Player;

namespace ProjektAura.Expansions.Tuomiokirkko;

public partial class ContactNpc : Node3D
{
    [Export] public float InteractRadius { get; set; } = 3.4f;
    private bool _playerInRange = false;

    public override void _Process(double delta)
    {
        var player = GetTree().GetFirstNodeInGroup("player") as PlayerController;
        if (player == null) return;

        float dist = GlobalPosition.DistanceTo(player.GlobalPosition);
        bool inRange = dist <= InteractRadius && WorldState.Instance != null && !WorldState.Instance.ProofDelivered;

        if (inRange)
        {
            _playerInRange = true;
            EventBus.Instance?.EmitSignal(
                EventBus.SignalName.InteractPromptChanged,
                true,
                "[E] LUOVUTA OIKOVEDOS",
                GlobalPosition + Vector3.Up * 1.45f);
        }
        else if (_playerInRange)
        {
            _playerInRange = false;
            EventBus.Instance?.EmitSignal(EventBus.SignalName.InteractPromptChanged, false, "", Vector3.Zero);
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!_playerInRange || WorldState.Instance == null || WorldState.Instance.ProofDelivered)
            return;

        if (@event is InputEventKey key && key.Pressed && !key.Echo && key.Keycode == Key.E)
        {
            var player = GetTree().GetFirstNodeInGroup("player") as PlayerController;
            var guard = GetTree().GetFirstNodeInGroup("guard") as PatrolGuard;

            WorldState.Instance.ProofDelivered = true;
            EventBus.Instance?.EmitSignal(EventBus.SignalName.InteractPromptChanged, false, "", Vector3.Zero);

            bool seenByGuard = guard != null && player != null && guard.IsSeeingPlayer(player);
            if (seenByGuard)
            {
                WorldState.Instance.AddSuspicion(320f);
                WorldState.Instance.AddOhranaHeat(25f, true);
                EventBus.Instance?.EmitSignal(EventBus.SignalName.EvidenceCreated, "ev_tuomiokirkko_handoff", "witnessed_handoff", GlobalPosition);
                EventBus.Instance?.EmitSignal(EventBus.SignalName.ToastNotification, "SANTARMI NÄKI LUOVUTUKSEN! Poistu Tuomiokirkkosillan yli!");
                WorldState.Instance.SetObjective("PAKENE TUOMIOKIRKKOSILLAN YLI");
            }
            else
            {
                EventBus.Instance?.EmitSignal(EventBus.SignalName.ToastNotification, "Oikovedos luovutettu huomaamatta. Poistu sillan suuntaan.");
                WorldState.Instance.SetObjective("PALAA AURAJOEN RANTAAN");
            }
        }
    }
}
