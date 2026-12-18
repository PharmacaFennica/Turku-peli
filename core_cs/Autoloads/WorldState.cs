using Godot;
using System.Collections.Generic;
using System.Text.Json;

namespace ProjektAura.Core.Autoloads;

/// <summary>
/// Keskitetty, versioitu maailmantila (SaveVersion = 1).
/// Säilyttää peitteen, tehtävän, epäilyksen, Ohranan kansion ja ryhmittymäsuhteet.
/// </summary>
public partial class WorldState : Node
{
    public static WorldState? Instance { get; private set; }

    public int SaveVersion { get; set; } = 1;
    public int CurrentYear { get; set; } = 1911;
    public int CurrentHour { get; set; } = 16;
    public int CurrentMinute { get; set; } = 42;
    public string ActiveDistrict { get; set; } = "TUOMIOKIRKONTORI";

    public string ActiveObjective { get; set; } = "TOIMITA OIKOVEDOS";
    public string ActiveCoverRole { get; set; } = "KIRJAPAINON LÄHETTI";
    public string ActiveSocialClass { get; set; } = "working";

    public float StreetSuspicion { get; private set; } = 0f;
    public const float MaxStreetSuspicion = 600f;

    public float OhranaDossierHeat { get; private set; } = 12f;
    public bool ProofDelivered { get; set; } = false;
    public float WorldWetness { get; private set; } = 0.65f;

    public Dictionary<string, float> FactionStandings { get; } = new()
    {
        { "aktivistit", 25f },
        { "kagaali", 15f },
        { "tyovaenliike", 20f },
        { "paikallispoliisi", 0f },
        { "ohrana", -40f },
        { "alamaailma", 5f }
    };

    private float _clockAccumulator = 0f;

    public override void _EnterTree()
    {
        Instance = this;
    }

    public override void _Ready()
    {
        ApplyWetness(WorldWetness);
    }

    public override void _Process(double delta)
    {
        _clockAccumulator += (float)delta;
        if (_clockAccumulator >= 8.0f)
        {
            _clockAccumulator -= 8.0f;
            CurrentMinute++;
            if (CurrentMinute >= 60)
            {
                CurrentMinute = 0;
                CurrentHour = (CurrentHour + 1) % 24;
            }
            EventBus.Instance?.EmitSignal(EventBus.SignalName.WorldTimeTick, CurrentYear, CurrentHour, CurrentMinute);
        }
    }

    public void AddSuspicion(float amount)
    {
        float next = Mathf.Clamp(StreetSuspicion + amount, 0f, MaxStreetSuspicion);
        if (!Mathf.IsEqualApprox(next, StreetSuspicion))
        {
            StreetSuspicion = next;
            EventBus.Instance?.EmitSignal(EventBus.SignalName.SuspicionChanged, StreetSuspicion, MaxStreetSuspicion);
        }
    }

    public void AddOhranaHeat(float deltaHeat, bool linkedToCivilian = false)
    {
        OhranaDossierHeat = Mathf.Clamp(OhranaDossierHeat + deltaHeat, 0f, 100f);
        EventBus.Instance?.EmitSignal(EventBus.SignalName.OhranaDossierUpdated, OhranaDossierHeat, linkedToCivilian);
    }

    public void SetObjective(string newObjective)
    {
        ActiveObjective = newObjective;
        EventBus.Instance?.EmitSignal(EventBus.SignalName.ObjectiveUpdated, ActiveObjective, ActiveCoverRole);
    }

    public void SetCover(string coverTitle, string socialClass)
    {
        ActiveCoverRole = coverTitle;
        ActiveSocialClass = socialClass;
        EventBus.Instance?.EmitSignal(EventBus.SignalName.PlayerDisguiseChanged, ActiveCoverRole, ActiveSocialClass, WorldWetness);
        EventBus.Instance?.EmitSignal(EventBus.SignalName.ObjectiveUpdated, ActiveObjective, ActiveCoverRole);
    }

    public void ApplyWetness(float value)
    {
        WorldWetness = Mathf.Clamp(value, 0f, 1f);
        RenderingServer.GlobalShaderParameterSet("world_wetness", WorldWetness);
        EventBus.Instance?.EmitSignal(EventBus.SignalName.WetnessChanged, WorldWetness);
    }

    public void SaveToDisk(string path = "user://aura_save_v1.json")
    {
        var payload = new
        {
            SaveVersion,
            CurrentYear,
            CurrentHour,
            CurrentMinute,
            ActiveDistrict,
            ActiveObjective,
            ActiveCoverRole,
            ActiveSocialClass,
            StreetSuspicion,
            OhranaDossierHeat,
            ProofDelivered,
            WorldWetness,
            FactionStandings
        };
        string json = JsonSerializer.Serialize(payload, new JsonSerializerOptions { WriteIndented = true });
        using var file = FileAccess.Open(path, FileAccess.ModeFlags.Write);
        file?.StoreString(json);
    }
}
