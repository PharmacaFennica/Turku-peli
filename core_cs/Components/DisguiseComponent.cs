using Godot;
using ProjektAura.Core.Autoloads;

namespace ProjektAura.Core.Components;

/// <summary>
/// Hallitsee pelaajan havaitun yhteiskuntaluokan, märkyyden ja epäilyskertoimen.
/// </summary>
public partial class DisguiseComponent : Node
{
    public string SocialClass { get; private set; } = "working";
    public string CoverTitle { get; private set; } = "KIRJAPAINON LÄHETTI";
    public float Wetness { get; private set; } = 0.65f;
    public float BloodVisibility { get; private set; } = 0.0f;

    public void ToggleTestDisguise()
    {
        if (SocialClass == "working")
        {
            SocialClass = "bourgeois";
            CoverTitle = "YLIOPISTON KANSLISTI";
        }
        else
        {
            SocialClass = "working";
            CoverTitle = "KIRJAPAINON LÄHETTI";
        }

        WorldState.Instance?.SetCover(CoverTitle, SocialClass);
        EventBus.Instance?.EmitSignal(EventBus.SignalName.ToastNotification, $"Peite vaihdettu: {CoverTitle}");
    }

    public float GetSuspicionMultiplier(string zoneExpectedClass, bool isDoingIllegalAction)
    {
        float mult = 1.0f;
        if (zoneExpectedClass != SocialClass)
        {
            mult += 0.35f;
        }
        if (BloodVisibility > 0.1f)
        {
            mult += 1.5f;
        }
        if (isDoingIllegalAction)
        {
            mult += 2.2f;
        }
        return mult;
    }
}
