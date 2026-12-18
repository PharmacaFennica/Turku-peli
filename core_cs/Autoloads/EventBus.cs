using Godot;

namespace ProjektAura.Core.Autoloads;

/// <summary>
/// Taso 2 -sopimus: Keskitetty globaali signaaliväylä.
/// Kaikki järjestelmät viestivät tämän kautta ilman suoria riippuvuuksia.
/// </summary>
public partial class EventBus : Node
{
    public static EventBus? Instance { get; private set; }

    [Signal] public delegate void WorldTimeTickEventHandler(int year, int hour, int minute);
    [Signal] public delegate void WetnessChangedEventHandler(float newWetness);
    [Signal] public delegate void PlayerDisguiseChangedEventHandler(string coverTitle, string socialClass, float wetness);
    [Signal] public delegate void SuspicionChangedEventHandler(float currentSuspicion, float maxSuspicion);
    [Signal] public delegate void EvidenceCreatedEventHandler(string evidenceId, string evidenceType, Vector3 location);
    [Signal] public delegate void OhranaDossierUpdatedEventHandler(float dossierHeat, bool linkedToCivilian);
    [Signal] public delegate void InteractPromptChangedEventHandler(bool visible, string label, Vector3 worldPosition);
    [Signal] public delegate void ObjectiveUpdatedEventHandler(string objectiveTitle, string coverTitle);
    [Signal] public delegate void ToastNotificationEventHandler(string message);

    public override void _EnterTree()
    {
        Instance = this;
    }

    public override void _ExitTree()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
