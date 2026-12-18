using Godot;
using ProjektAura.Expansions.Tuomiokirkko;

namespace ProjektAura.Tools;

public partial class FigureStudy : Node3D
{
    private readonly PeriodFigure[] _cast = new PeriodFigure[4];
    private Camera3D _camera = null!;

    public override void _Ready()
    {
        var mat = Wardrobe.Create();
        _camera = GetNode<Camera3D>("Camera");
        var roles = new[] { Outfit.Courier, Outfit.Seller, Outfit.Guard, Outfit.Clerk };
        for (int i=0; i<_cast.Length; i++)
        {
            var figure = PeriodFigure.Make(roles[i],mat);
            figure.Position = new((1.5f-i)*.95f,0,0);
            figure.Rotation = new(0,i%2 == 0 ? .31f : -.31f,0);
            _cast[i] = figure;
            AddChild(figure);
        }
        Frame(0);
    }

    public void Frame(int index)
    {
        if (index < 0 || index > 4) return;
        _camera.Position = index == 0 ? new Vector3(0,1.08f,-3.78f) :
            new Vector3(_cast[index-1].Position.X,1.49f,-1.16f);
        _camera.LookAt(new Vector3(_camera.Position.X,index == 0 ? .91f : 1.49f,0));
    }

    public override void _UnhandledInput(InputEvent e)
    {
        if (e is InputEventKey { Pressed: true, Echo: false } key)
            Frame((int)key.Keycode - (int)Key.Key0);
    }

    public override void _Process(double delta)
    {
        float turn = Input.GetAxis("ui_left","ui_right");
        if (turn != 0)
            foreach (var actor in _cast) actor.RotateY(turn*(float)delta*1.6f);
    }
}
