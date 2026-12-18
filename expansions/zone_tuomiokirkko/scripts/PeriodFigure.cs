using Godot;

namespace ProjektAura.Expansions.Tuomiokirkko;

public partial class PeriodFigure : Node3D
{
    private Node3D _near = null!, _far = null!;
    private readonly Node3D[] _arms = new Node3D[2], _legs = new Node3D[2], _knees = new Node3D[2];
    private CharacterBody3D? _actor;
    private float _phase, _stride;

    internal static PeriodFigure Make(Outfit role, ShaderMaterial mat, CharacterBody3D? actor = null)
    {
        var figure = new PeriodFigure { Name = role.ToString(), _actor = actor };
        var cut = new Tailor(role, false);
        var simple = new Tailor(role, true);

        Node3D Joint(Node3D parent, string name, Vector3 pos, System.Action<Facets> build)
        {
            var joint = new Node3D { Name = name, Position = pos };
            parent.AddChild(joint);
            var mesh = new Facets();
            build(mesh);
            mesh.Finish(joint, mat);
            return joint;
        }

        figure._near = Joint(figure,"Near",Vector3.Zero,cut.Body);
        figure._far = Joint(figure,"Far",Vector3.Zero,simple.Distant);
        figure._far.Visible = false;
        Joint(figure._near,"Head",new(0,1.48f,0),cut.Head);
        Joint(figure._far,"Head",new(0,1.48f,0),simple.Head);
        for (int i=0; i<2; i++)
        {
            int side = i*2-1;
            string suffix = i == 0 ? "R" : "L";
            var arm = Joint(figure._near,"Shoulder"+suffix,new(side*.242f,1.355f,0),cut.Sleeve);
            arm.Rotation = new(0,0,side*.102f);
            var elbow = Joint(arm,"Elbow",new(0,-.309f,0),cut.Forearm);
            elbow.Rotation = new(role == Outfit.Seller ? 1.05f : .26f,0,0);
            var wrist = Joint(elbow,"Wrist",new(0,-.252f,0),m => cut.Hand(m,side));
            wrist.AddChild(new Marker3D { Name = "PaperGrip", Position = new(-side*.039f,-.085f,-.046f) });
            figure._arms[i] = arm;
            figure._legs[i] = Joint(figure._near,"Hip"+suffix,new(side*.108f,.85f,0),cut.Thigh);
            figure._knees[i] = Joint(figure._legs[i],"Knee",new(0,-.39f,0),cut.Shin);
        }
        return figure;
    }

    public override void _Process(double delta)
    {
        if (!IsVisibleInTree()) return;
        if (GetViewport().GetCamera3D() is { } camera)
        {
            float distance = camera.GlobalPosition.DistanceSquaredTo(GlobalPosition);
            bool distant = distance > (_near.Visible ? 26*26 : 23*23);
            if (distant != _far.Visible)
            {
                _near.Visible = !distant;
                _far.Visible = distant;
            }
        }
        if (_actor == null || !_near.Visible) return;
        var velocity = _actor.GlobalBasis.Inverse() * _actor.Velocity;
        float speed = new Vector2(velocity.X,velocity.Z).Length();
        float dt = (float)delta;
        _stride = Mathf.MoveToward(_stride, Mathf.Min(1f,speed/2f), dt*7f);
        _phase = Mathf.PosMod(_phase + dt * Mathf.Min(13f,speed*4.4f), Mathf.Tau);
        var direction = new Vector2(velocity.X, -velocity.Z).Normalized();
        float step = Mathf.Sin(_phase)*_stride;
        for (int i=0; i<2; i++)
        {
            int side = i*2-1;
            float swing = side*step;
            _arms[i].Rotation = new(-swing*.36f*direction.Y,0,side*.102f);
            _legs[i].Rotation = new(swing*.47f*direction.Y,0,swing*.31f*direction.X);
            _knees[i].Rotation = new(-Mathf.Max(0,side*Mathf.Cos(_phase))*.57f*_stride,0,0);
        }
    }
}
