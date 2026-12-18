using Godot;
using System.Collections.Generic;
using System.Text.Json;

namespace ProjektAura.Core.Autoloads;

/// <summary>
/// Lataa ulkoiset .pck-laajennuspaketit ja rekisteröi alueiden manifest.json-tiedostot.
/// </summary>
public partial class ExpansionLoader : Node
{
    public static ExpansionLoader? Instance { get; private set; }

    public List<string> LoadedExpansionIds { get; } = new();

    public override void _EnterTree()
    {
        Instance = this;
    }

    public override void _Ready()
    {
        ScanForPckPacks("user://expansions");
        ScanForPckPacks("res://expansions");
        RegisterBuiltInManifest("res://expansions/zone_tuomiokirkko/manifest.json");
    }

    private void ScanForPckPacks(string directoryPath)
    {
        if (!DirAccess.DirExistsAbsolute(directoryPath))
        {
            return;
        }

        using var dir = DirAccess.Open(directoryPath);
        if (dir == null) return;

        dir.ListDirBegin();
        string fileName = dir.GetNext();
        while (!string.IsNullOrEmpty(fileName))
        {
            if (!dir.CurrentIsDir() && fileName.EndsWith(".pck"))
            {
                string fullPath = $"{directoryPath}/{fileName}";
                bool ok = ProjectSettings.LoadResourcePack(fullPath, replaceFiles: false);
                GD.Print($"[ExpansionLoader] Ladattu .pck: {fullPath} -> {(ok ? "OK" : "VIRHE")}");
            }
            fileName = dir.GetNext();
        }
        dir.ListDirEnd();
    }

    public void RegisterBuiltInManifest(string manifestPath)
    {
        if (!FileAccess.FileExists(manifestPath)) return;

        string raw = FileAccess.GetFileAsString(manifestPath);
        try
        {
            using var doc = JsonDocument.Parse(raw);
            if (doc.RootElement.TryGetProperty("expansion_id", out var idProp))
            {
                string id = idProp.GetString() ?? "unknown";
                if (!LoadedExpansionIds.Contains(id))
                {
                    LoadedExpansionIds.Add(id);
                    GD.Print($"[ExpansionLoader] Rekisteröity moduuli: {id}");
                }
            }
        }
        catch (JsonException ex)
        {
            GD.PushWarning($"[ExpansionLoader] Virheellinen manifest {manifestPath}: {ex.Message}");
        }
    }
}
