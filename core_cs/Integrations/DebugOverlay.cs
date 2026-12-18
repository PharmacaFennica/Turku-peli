using Godot;
using ProjektAura.Core.Components;

namespace ProjektAura.Core.Integrations;

public partial class DebugOverlay : Node3D
{
#if DEBUG
    private GodotObject? _draw;
    private readonly ImmediateMesh _lines = new();
    private SuspicionSensorComponent? _sensor;
    private bool _on;

    public override void _Ready()
    {
        SetProcess(false);
        if (Engine.HasSingleton("DebugDraw3D"))
        {
            var api = Engine.GetSingleton("DebugDraw3D");
            if (api.HasMethod("draw_line")) _draw = api;
        }
        if (_draw != null)
        {
            var cfg = _draw.Get("config").AsGodotObject();
            if (cfg != null)
                foreach (var prop in cfg.GetPropertyList())
                {
                    var key = prop["name"].AsString();
                    if (key == "use_frustum_culling") cfg.Set(key,true);
                    if (key is "freeze_3d_render" or "force_use_camera_from_scene") cfg.Set(key,false);
                }
        }
        else
        {
            TopLevel = true;
            GlobalTransform = Transform3D.Identity;
            AddChild(new MeshInstance3D {
                Name = "LocalLines", Mesh = _lines,
                CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
                MaterialOverride = new StandardMaterial3D {
                    ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                    VertexColorUseAsAlbedo = true
                }
            });
        }
    }

    public override void _UnhandledKeyInput(InputEvent e)
    {
        if (e is not InputEventKey { Pressed:true, Echo:false, Keycode:Key.F7 }) return;
        _on = !_on;
        _lines.ClearSurfaces();
        SetProcess(_on);
        GD.Print($"F7 overlay={_on} backend={(_draw == null ? "ImmediateMesh" : "DebugDraw3D")}");
    }

    private void Line(Vector3 a, Vector3 b, Color c)
    {
        if (_draw != null) { _draw.Call("draw_line",a,b,c,0f); return; }
        _lines.SurfaceSetColor(c);
        _lines.SurfaceAddVertex(a);
        _lines.SurfaceAddVertex(b);
    }

    public override void _Process(double delta)
    {
        if (!_on) return;
        if (_draw == null) { _lines.ClearSurfaces(); _lines.SurfaceBegin(Mesh.PrimitiveType.Lines); }
        var grid = GetParent().Name.ToString()=="TexelYard" ? new Vector3(0,.035f,1.25f) : new Vector3(4,.035f,0);
        for (int i=-2; i<=2; i++)
        {
            Line(grid+new Vector3(i,0,-2),grid+new Vector3(i,0,2),Colors.Cyan);
            Line(grid+new Vector3(-2,0,i),grid+new Vector3(2,0,i),Colors.Cyan);
        }
        if (!IsInstanceValid(_sensor))
            _sensor = GetTree().GetFirstNodeInGroup("guard")?.GetNodeOrNull<SuspicionSensorComponent>("SuspicionSensor");
        if (_sensor != null)
        {
            var eye = _sensor.GlobalPosition + Vector3.Up*1.65f;
            var forward = -_sensor.GlobalBasis.Z.Normalized();
            var last = eye;
            for (int i=0; i<=32; i++)
            {
                float angle = Mathf.DegToRad(_sensor.VisionHalfAngleDeg*(i/16f-1));
                var end = eye + forward.Rotated(Vector3.Up,angle)*_sensor.VisionRange;
                Line(last,end,Colors.Gold);
                last = end;
            }
            Line(last,eye,Colors.Gold);
            var player = GetTree().GetFirstNodeInGroup("player") as Node3D;
            if (player!=null) Line(eye,player.GlobalPosition+Vector3.Up*1.25f,_seen?Colors.LimeGreen:Colors.Red);
        }
        if (_draw == null) _lines.SurfaceEnd();
    }

    private bool _seen;
    public override void _PhysicsProcess(double delta)
    {
        if (_on && IsInstanceValid(_sensor) && GetTree().GetFirstNodeInGroup("player") is Node3D p)
            _seen = _sensor!.CanSeePlayer(p);
    }
#endif
}
