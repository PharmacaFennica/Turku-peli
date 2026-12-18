using Godot;
using ProjektAura.Core.Autoloads;

namespace ProjektAura.Expansions.Tuomiokirkko;

public partial class FigureAdapter : Node
{
    private PeriodFigure _courier = null!, _clerk = null!;
    private EventBus? _bus;

    public override void _Ready()
    {
        var atlas = Wardrobe.Create();
        var guard = GetNode<CharacterBody3D>("../GendarmePatrol");
        guard.AddChild(PeriodFigure.Make(Outfit.Guard,atlas,guard));
        var stall = GetNode<Node3D>("../MarketStallInteractable/PressContactNpc");
        var seller = PeriodFigure.Make(Outfit.Seller,atlas);
        seller.Rotation = new(0,Mathf.Pi,0);
        stall.AddChild(seller);
        var player = GetNode<CharacterBody3D>("../../Player");
        void Dress()
        {
            var rig = player.GetNode<Node3D>("VisualRig");
            foreach (var child in rig.GetChildren())
                if (child is MeshInstance3D mesh && mesh.Mesh is BoxMesh) mesh.Visible = false;
            _courier = PeriodFigure.Make(Outfit.Courier,atlas,player);
            _clerk = PeriodFigure.Make(Outfit.Clerk,atlas,player);
            rig.AddChild(_courier);
            rig.AddChild(_clerk);
            Change("",WorldState.Instance?.ActiveSocialClass ?? "working",0);
            _bus = EventBus.Instance;
            if (_bus != null) _bus.PlayerDisguiseChanged += Change;
        }
        if (player.IsNodeReady()) Dress();
        else player.Ready += Dress;
    }

    private void Change(string title, string socialClass, float wetness)
    {
        _clerk.Visible = socialClass == "bourgeois";
        _courier.Visible = !_clerk.Visible;
    }

    public override void _ExitTree()
    {
        if (IsInstanceValid(_bus)) _bus!.PlayerDisguiseChanged -= Change;
    }
}
