using Godot;
using ProjektAura.Core.Geodata;

namespace ProjektAura.Tools;

/// <summary>
/// Standalone P5.5 1:1 Turku geodata study scene (F6).
/// Keys 1-5 switch across verified landmark and chunk-seam camera presets;
/// M toggles the georeferenced Mercator 1913-1914 reference map overlay;
/// WASD + Shift fly camera across chunks while ChunkNeighborhoodLoader updates 3x3 streaming.
/// </summary>
public partial class GeodataStudy : Node3D
{
    private ChunkNeighborhoodLoader _loader = null!;
    private Camera3D _camera = null!;

    private static readonly (string Label, Vector3 Pos, Vector3 Target)[] Presets =
    {
        ("Auransilta origo (0,0) -> Tuomiokirkko", new Vector3(-22f, 24f, 34f), new Vector3(140f, 8f, -110f)),
        ("Tuomiokirkkosilta -> Tuomiokirkontori", new Vector3(260f, 22f, -385f), new Vector3(490f, 12f, -385f)),
        ("Ruutusauma c_2_-3 | c_3_-3 (X=450)", new Vector3(430f, 26f, -320f), new Vector3(506f, 14f, -396f)),
        ("Vanha Suurtori ja Vartiovuori (N2000)", new Vector3(260f, 52f, -150f), new Vector3(381f, 47f, 4f)),
        ("Negatiiviset ruudut: Kaupungintalo & Kauppatori", new Vector3(-40f, 38f, 10f), new Vector3(-125f, 8f, -350f))
    };

    public override void _Ready()
    {
        _loader = GetNode<ChunkNeighborhoodLoader>("ChunkNeighborhoodLoader");
        _camera = GetNode<Camera3D>("Camera");
        Frame(0);
    }

    public void Frame(int index)
    {
        if (index < 0 || index >= Presets.Length) return;
        var (_, pos, target) = Presets[index];
        _camera.GlobalPosition = pos;
        _camera.LookAt(target, Vector3.Up);
        _loader.UpdateFocusLocal(pos.X, pos.Z);
    }

    public override void _UnhandledInput(InputEvent e)
    {
        if (e is InputEventKey { Pressed: true, Echo: false } key)
        {
            if (key.Keycode == Key.M)
            {
                _loader.SetHistoricalMapOverlay(!_loader.IsHistoricalMapOverlayEnabled());
                return;
            }
            int idx = (int)key.Keycode - (int)Key.Key1;
            if (idx >= 0 && idx < Presets.Length)
                Frame(idx);
        }
    }

    public override void _Process(double delta)
    {
        Vector3 move = Vector3.Zero;
        if (Input.IsKeyPressed(Key.W)) move -= _camera.GlobalTransform.Basis.Z;
        if (Input.IsKeyPressed(Key.S)) move += _camera.GlobalTransform.Basis.Z;
        if (Input.IsKeyPressed(Key.A)) move -= _camera.GlobalTransform.Basis.X;
        if (Input.IsKeyPressed(Key.D)) move += _camera.GlobalTransform.Basis.X;
        if (Input.IsKeyPressed(Key.Q)) move += Vector3.Down;
        if (Input.IsKeyPressed(Key.E)) move += Vector3.Up;

        if (move.LengthSquared() > 0.0001f)
        {
            float speed = Input.IsKeyPressed(Key.Shift) ? 140.0f : 45.0f;
            _camera.GlobalPosition += move.Normalized() * speed * (float)delta;
            _loader.UpdateFocusLocal(_camera.GlobalPosition.X, _camera.GlobalPosition.Z);
        }
    }
}
