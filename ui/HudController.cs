using Godot;
using ProjektAura.Core.Autoloads;

namespace ProjektAura.UI;

/// <summary>
/// Konseptikuvan mukainen historiallinen HUD (Turku 1911).
/// </summary>
public partial class HudController : CanvasLayer
{
    private Label _locationTimeLabel = null!;
    private Label _objectiveLabel = null!;
    private Label _coverLabel = null!;
    private Label _toastLabel = null!;
    private PanelContainer _interactPanel = null!;
    private Label _interactLabel = null!;
    private ColorRect[] _suspicionBars = new ColorRect[6];
    private ColorRect _playerDot = null!;
    private ColorRect _guardDot = null!;
    private Vector3 _interactWorldPos = Vector3.Zero;
    private bool _interactVisible = false;
    private float _toastTimer = 0f;

    private static readonly Color PanelBg = new(0.08f, 0.09f, 0.10f, 0.78f);
    private static readonly Color BrassBorder = new(0.68f, 0.56f, 0.34f, 0.85f);
    private static readonly Color AmberActive = new(0.92f, 0.67f, 0.24f, 1.0f);
    private static readonly Color AmberEmpty = new(0.20f, 0.22f, 0.24f, 0.85f);

    public override void _Ready()
    {
        BuildHudUi();

        if (EventBus.Instance != null)
        {
            EventBus.Instance.WorldTimeTick += OnTimeTick;
            EventBus.Instance.SuspicionChanged += OnSuspicionChanged;
            EventBus.Instance.ObjectiveUpdated += OnObjectiveUpdated;
            EventBus.Instance.InteractPromptChanged += OnInteractPromptChanged;
            EventBus.Instance.ToastNotification += OnToast;
        }

        if (WorldState.Instance != null)
        {
            OnTimeTick(WorldState.Instance.CurrentYear, WorldState.Instance.CurrentHour, WorldState.Instance.CurrentMinute);
            OnObjectiveUpdated(WorldState.Instance.ActiveObjective, WorldState.Instance.ActiveCoverRole);
            OnSuspicionChanged(WorldState.Instance.StreetSuspicion, WorldState.MaxStreetSuspicion);
        }
    }

    public override void _ExitTree()
    {
        if (EventBus.Instance != null)
        {
            EventBus.Instance.WorldTimeTick -= OnTimeTick;
            EventBus.Instance.SuspicionChanged -= OnSuspicionChanged;
            EventBus.Instance.ObjectiveUpdated -= OnObjectiveUpdated;
            EventBus.Instance.InteractPromptChanged -= OnInteractPromptChanged;
            EventBus.Instance.ToastNotification -= OnToast;
        }
    }

    private StyleBoxFlat CreatePanelStyle(int border = 1)
    {
        return new StyleBoxFlat
        {
            BgColor = PanelBg,
            BorderColor = BrassBorder,
            BorderWidthBottom = border,
            BorderWidthTop = border,
            BorderWidthLeft = border,
            BorderWidthRight = border,
            ContentMarginLeft = 10,
            ContentMarginRight = 10,
            ContentMarginTop = 7,
            ContentMarginBottom = 7
        };
    }

    private void BuildHudUi()
    {
        var root = new Control();
        root.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        root.MouseFilter = Control.MouseFilterEnum.Ignore;
        AddChild(root);

        // Vasen yläkulma
        var topLeft = new PanelContainer { Position = new Vector2(22, 18) };
        topLeft.AddThemeStyleboxOverride("panel", CreatePanelStyle(1));
        root.AddChild(topLeft);

        var tlHbox = new HBoxContainer();
        tlHbox.AddThemeConstantOverride("separation", 10);
        topLeft.AddChild(tlHbox);

        var crest = new TextureRect
        {
            Texture = GD.Load<Texture2D>("res://assets_shared/textures/turku_coat_of_arms.png"),
            CustomMinimumSize = new Vector2(36, 36),
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered
        };
        tlHbox.AddChild(crest);

        var tlVbox = new VBoxContainer();
        tlHbox.AddChild(tlVbox);

        var cityLbl = new Label { Text = "TURKU • 1911" };
        cityLbl.AddThemeFontSizeOverride("font_size", 18);
        cityLbl.AddThemeColorOverride("font_color", new Color(0.95f, 0.92f, 0.84f));
        tlVbox.AddChild(cityLbl);

        _locationTimeLabel = new Label { Text = "TUOMIOKIRKONTORI • 16:42" };
        _locationTimeLabel.AddThemeFontSizeOverride("font_size", 12);
        _locationTimeLabel.AddThemeColorOverride("font_color", new Color(0.76f, 0.78f, 0.76f));
        tlVbox.AddChild(_locationTimeLabel);

        // Oikea yläkulma: Minikartta
        var mapPanel = new PanelContainer();
        mapPanel.SetAnchorsPreset(Control.LayoutPreset.TopRight);
        mapPanel.OffsetLeft = -212;
        mapPanel.OffsetRight = -22;
        mapPanel.OffsetTop = 18;
        mapPanel.OffsetBottom = 216;
        mapPanel.AddThemeStyleboxOverride("panel", CreatePanelStyle(1));
        root.AddChild(mapPanel);

        var mapHolder = new Control { CustomMinimumSize = new Vector2(180, 180) };
        mapPanel.AddChild(mapHolder);

        var mapTex = new TextureRect
        {
            Texture = GD.Load<Texture2D>("res://assets_shared/textures/minimap_tuomiokirkko.png"),
            CustomMinimumSize = new Vector2(180, 180),
            StretchMode = TextureRect.StretchModeEnum.Scale
        };
        mapHolder.AddChild(mapTex);

        var mapCaption = new Label { Text = "N • TUOMIOKIRKKO", Position = new Vector2(34, 4) };
        mapCaption.AddThemeFontSizeOverride("font_size", 11);
        mapCaption.AddThemeColorOverride("font_color", new Color(0.95f, 0.91f, 0.78f));
        mapHolder.AddChild(mapCaption);

        _playerDot = new ColorRect { Color = AmberActive, Size = new Vector2(7, 7), Position = new Vector2(96, 90) };
        mapHolder.AddChild(_playerDot);

        _guardDot = new ColorRect { Color = new Color(0.85f, 0.25f, 0.22f), Size = new Vector2(6, 6), Position = new Vector2(110, 82) };
        mapHolder.AddChild(_guardDot);

        // Vasen alakulma: Tehtävä & Peite
        var botLeft = new PanelContainer();
        botLeft.SetAnchorsPreset(Control.LayoutPreset.BottomLeft);
        botLeft.OffsetLeft = 22;
        botLeft.OffsetRight = 380;
        botLeft.OffsetTop = -84;
        botLeft.OffsetBottom = -18;
        botLeft.AddThemeStyleboxOverride("panel", CreatePanelStyle(1));
        root.AddChild(botLeft);

        var blVbox = new VBoxContainer();
        botLeft.AddChild(blVbox);

        _objectiveLabel = new Label { Text = "◆  TEHTÄVÄ: TOIMITA OIKOVEDOS" };
        _objectiveLabel.AddThemeFontSizeOverride("font_size", 14);
        _objectiveLabel.AddThemeColorOverride("font_color", new Color(0.96f, 0.90f, 0.74f));
        blVbox.AddChild(_objectiveLabel);

        _coverLabel = new Label { Text = "◎  PEITE: KIRJAPAINON LÄHETTI" };
        _coverLabel.AddThemeFontSizeOverride("font_size", 13);
        _coverLabel.AddThemeColorOverride("font_color", new Color(0.76f, 0.80f, 0.82f));
        blVbox.AddChild(_coverLabel);

        // Oikea alakulma: 6-portainen EPÄILYS
        var botRight = new PanelContainer();
        botRight.SetAnchorsPreset(Control.LayoutPreset.BottomRight);
        botRight.OffsetLeft = -212;
        botRight.OffsetRight = -22;
        botRight.OffsetTop = -78;
        botRight.OffsetBottom = -18;
        botRight.AddThemeStyleboxOverride("panel", CreatePanelStyle(1));
        root.AddChild(botRight);

        var brVbox = new VBoxContainer();
        brVbox.AddThemeConstantOverride("separation", 5);
        botRight.AddChild(brVbox);

        var suspTitle = new Label { Text = "EPÄILYS", HorizontalAlignment = HorizontalAlignment.Center };
        suspTitle.AddThemeFontSizeOverride("font_size", 13);
        suspTitle.AddThemeColorOverride("font_color", new Color(0.92f, 0.88f, 0.80f));
        brVbox.AddChild(suspTitle);

        var barHbox = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
        barHbox.AddThemeConstantOverride("separation", 5);
        brVbox.AddChild(barHbox);

        for (int i = 0; i < 6; i++)
        {
            var rect = new ColorRect { CustomMinimumSize = new Vector2(22, 14), Color = AmberEmpty };
            barHbox.AddChild(rect);
            _suspicionBars[i] = rect;
        }

        // Ohjevinkki yläkeskellä
        var hintLbl = new Label
        {
            Text = "[WASD] Liiku  [Shift] Juokse  [E] Toimi  [V] 3P/1P  [C] Peite  [R] Sade/Kuiva  [Esc] Hiiri",
            HorizontalAlignment = HorizontalAlignment.Center
        };
        hintLbl.SetAnchorsPreset(Control.LayoutPreset.TopWide);
        hintLbl.OffsetTop = 10;
        hintLbl.AddThemeFontSizeOverride("font_size", 12);
        hintLbl.AddThemeColorOverride("font_color", new Color(0.84f, 0.86f, 0.88f, 0.72f));
        root.AddChild(hintLbl);

        // Toast-ilmoitus
        _toastLabel = new Label
        {
            Text = "",
            HorizontalAlignment = HorizontalAlignment.Center,
            Visible = false
        };
        _toastLabel.SetAnchorsPreset(Control.LayoutPreset.CenterTop);
        _toastLabel.OffsetTop = 58;
        _toastLabel.OffsetLeft = -240;
        _toastLabel.OffsetRight = 240;
        _toastLabel.AddThemeFontSizeOverride("font_size", 16);
        _toastLabel.AddThemeColorOverride("font_color", AmberActive);
        root.AddChild(_toastLabel);

        // Maailmaan projektoitu [E]-kehote
        _interactPanel = new PanelContainer { Visible = false };
        _interactPanel.AddThemeStyleboxOverride("panel", CreatePanelStyle(1));
        root.AddChild(_interactPanel);

        _interactLabel = new Label { Text = "[E] LUOVUTA OIKOVEDOS" };
        _interactLabel.AddThemeFontSizeOverride("font_size", 14);
        _interactLabel.AddThemeColorOverride("font_color", new Color(0.96f, 0.94f, 0.88f));
        _interactPanel.AddChild(_interactLabel);
    }

    public override void _Process(double delta)
    {
        if (_toastTimer > 0f)
        {
            _toastTimer -= (float)delta;
            if (_toastTimer <= 0f) _toastLabel.Visible = false;
        }

        var cam = GetViewport().GetCamera3D();
        if (cam != null && _interactVisible)
        {
            if (cam.IsPositionBehind(_interactWorldPos))
            {
                _interactPanel.Visible = false;
            }
            else
            {
                _interactPanel.Visible = true;
                Vector2 screenPos = cam.UnprojectPosition(_interactWorldPos);
                _interactPanel.Position = screenPos - new Vector2(_interactPanel.Size.X * 0.5f, _interactPanel.Size.Y * 0.5f);
            }
        }
        else
        {
            _interactPanel.Visible = false;
        }

        var player = GetTree().GetFirstNodeInGroup("player") as Node3D;
        if (player != null) _playerDot.Position = WorldToMinimap(player.GlobalPosition);

        var guard = GetTree().GetFirstNodeInGroup("guard") as Node3D;
        if (guard != null) _guardDot.Position = WorldToMinimap(guard.GlobalPosition);
    }

    private static Vector2 WorldToMinimap(Vector3 pos)
    {
        float nx = Mathf.Clamp((pos.X + 60f) / 120f, 0.04f, 0.94f);
        float nz = Mathf.Clamp((pos.Z + 60f) / 120f, 0.04f, 0.94f);
        return new Vector2(nx * 180f - 3f, nz * 180f - 3f);
    }

    private void OnTimeTick(int year, int hour, int minute)
    {
        string district = WorldState.Instance?.ActiveDistrict ?? "TUOMIOKIRKONTORI";
        _locationTimeLabel.Text = $"{district} • {hour:00}:{minute:00}";
    }

    private void OnObjectiveUpdated(string objective, string cover)
    {
        _objectiveLabel.Text = $"◆  TEHTÄVÄ: {objective}";
        _coverLabel.Text = $"◎  PEITE: {cover}";
    }

    private void OnSuspicionChanged(float current, float max)
    {
        int filled = Mathf.Clamp(Mathf.CeilToInt((current / Mathf.Max(1f, max)) * 6f), 0, 6);
        for (int i = 0; i < 6; i++)
        {
            _suspicionBars[i].Color = i < filled ? AmberActive : AmberEmpty;
        }
    }

    private void OnInteractPromptChanged(bool visible, string label, Vector3 worldPos)
    {
        _interactVisible = visible;
        _interactLabel.Text = label;
        _interactWorldPos = worldPos;
    }

    private void OnToast(string msg)
    {
        _toastLabel.Text = msg;
        _toastLabel.Visible = true;
        _toastTimer = 4.0f;
    }
}
