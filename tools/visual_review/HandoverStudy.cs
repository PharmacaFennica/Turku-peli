using Godot;
using System.Collections.Generic;
using ProjektAura.Core.Autoloads;

namespace ProjektAura.Expansions.Tuomiokirkko;

// An isolated blocking study. None of the stand-ins participate in gameplay.
public partial class HandoverStudy : Node3D
{
    private readonly Dictionary<string,Vector3> _marks = new();
    private readonly Camera3D _cam = new() { Name = "Shoulder", Near = .05f };
    private readonly Shader _shader = GD.Load<Shader>("res://shaders/texel_snapped_pbr.gdshader");
    private readonly Node3D _stage = new() { Name = "Study" };
    private ShaderMaterial _coat = null!, _ink = null!, _skin = null!, _brass = null!, _wood = null!;

    private ShaderMaterial Paint(string map, Color tint)
    {
        var m = new ShaderMaterial { Shader = _shader };
        string path = "res://assets_shared/textures/" + map;
        m.SetShaderParameter("albedo_tex", GD.Load<Texture2D>(path + "_albedo.png"));
        m.SetShaderParameter("roughness_tex", GD.Load<Texture2D>(path + "_roughness.png"));
        m.SetShaderParameter("albedo_tint", tint);
        m.SetShaderParameter("texels_per_meter",64f);
        return m;
    }

    private void Box(Material mat, Vector3 pos, Vector3 size, float yaw=0, float pitch=0)
    {
        _stage.AddChild(new MeshInstance3D {
            Mesh = new BoxMesh { Size = size }, MaterialOverride = mat,
            Position = pos, Rotation = new(pitch,yaw,0)
        });
    }

    private void Beam(Material mat, Vector3 a, Vector3 b, float width)
    {
        var node = new MeshInstance3D {
            Mesh = new BoxMesh { Size = new(width,width,a.DistanceTo(b)+.025f) },
            MaterialOverride = mat, Position = (a+b)/2
        };
        _stage.AddChild(node);
        node.Basis = Basis.LookingAt(b-a,Vector3.Up);
    }

    private void Figure(string role, Vector3 head, float yaw, ShaderMaterial cloth)
    {
        _marks[role] = head;
        var basis = new Basis(Vector3.Up,yaw);
        Vector3 At(float x,float y,float z) => head + basis * new Vector3(x,y,z);
        Box(cloth,At(0,-.62f,0),new(.47f,.88f,.31f),yaw);
        Box(cloth,At(0,-.28f,0),new(.54f,.22f,.33f),yaw);
        Box(_ink,At(0,-.16f,0),new(.34f,.13f,.31f),yaw);
        Box(_skin,head,new(.235f,.285f,.23f),yaw);
        Box(_ink,At(0,.044f,.092f),new(.242f,.18f,.09f),yaw);
        Box(cloth,At(0,.148f,0),new(.295f,.085f,.31f),yaw);
        Box(_ink,At(0,.105f,-.062f),new(.29f,.034f,.32f),yaw);
        Box(_skin,At(0,-.022f,-.124f),new(.045f,.058f,.044f),yaw);
        Box(_ink,At(0,-.063f,-.122f),new(.134f,.029f,.026f),yaw);
        for(int i=-1;i<=1;i+=2)
        {
            Box(_ink,At(i*.058f,.012f,-.116f),new(.048f,.019f,.015f),yaw);
            Box(_ink,At(i*.123f,-1.3f,0),new(.19f,.60f,.23f),yaw);
            if(role=="Guard" || (role=="Player" && i<0) || (role=="Seller" && i>0))
                Beam(cloth,At(i*.276f,-.22f,0),At(i*.32f,-.84f,-.06f),.14f);
        }
        if(role=="Guard")
        {
            Box(_brass,At(0,.141f,-.158f),new(.06f,.055f,.012f),yaw);
            for(int i=0;i<4;i++) Box(_brass,At(0,-.3f-i*.12f,-.17f),Vector3.One*.038f,yaw);
        }
        if(role=="Player")
            Beam(_wood,At(.18f,-.18f,.18f),At(-.2f,-.92f,.18f),.075f);
    }

    public override void _Ready()
    {
        GD.Seed(19111642);
        var world = WorldState.Instance!;
        world.SetProcess(false);
        world.ApplyWetness(.65f);
        var main = GD.Load<PackedScene>("res://expansions/zone_tuomiokirkko/scenes/TuomiokirkkoMain.tscn").Instantiate<Node3D>();
        main.ProcessMode = ProcessModeEnum.Disabled;
        AddChild(main);
        main.GetNode<CanvasLayer>("Hud").Hide();
        main.GetNode<Node3D>("Player").Hide();
        var block = main.GetNode<Node3D>("TuomiokirkkoBlockBuilder");
        var stall = block.GetNode<Node3D>("MarketStallInteractable");
        stall.Hide();
        block.GetNode<Node3D>("GendarmePatrol").Hide();
        foreach(var n in block.FindChildren("*","OmniLight3D",true,false))
            if(n is GasLampFlicker lamp) lamp.LightEnergy = lamp.BaseEnergy;

        AddChild(_stage);
        _stage.Position = stall.Position + new Vector3(0,0,2);
        _stage.Rotation = new(0,-1.32f,0);
        _stage.AddChild(_cam);
        _cam.Position = new(0,1.58f,0);
        _cam.Rotation = new(-.07f,0,0);
        _cam.MakeCurrent();
        Input.MouseMode = Input.MouseModeEnum.Visible;

        _coat = Paint("wool_coat",new(.94f,.99f,1.04f));
        _ink = Paint("wool_coat",new(.45f,.42f,.41f));
        _skin = Paint("plaster_ochre",new(1,.70f,.56f));
        _brass = Paint("plaster_ochre",new(1.3f,1.04f,.46f));
        _wood = Paint("wood_planks",new(.9f,.72f,.55f));
        var seller = Paint("wool_coat",new(1.65f,1.03f,.64f));
        var paper = Paint("plaster_ochre",new(1.38f,1.55f,1.9f));
        var print = Paint("newspaper_stack",Colors.White);
        var uniform = Paint("gendarme_coat",new(.8f,1,1.3f));
        Figure("Player",new(-.326f,1.58f,-1.2f),-.45f,_coat);
        Figure("Seller",new(1.04f,1.55f,-2.46f),2.35f,seller);
        Figure("Guard",new(0,1.60f,-5.7f),3.05f,uniform);

        var sheet = new Vector3(.20f,1.15f,-1.75f);
        _marks["Paper"] = sheet;
        Box(paper,sheet,new(.35f,.012f,.245f),-.18f,.23f);
        for(int i=0;i<5;i++)
        {
            var basis = Basis.FromEuler(new(.23f,-.18f,0));
            Box(_ink,sheet+basis*new Vector3(0,.008f,i*.035f-.076f),
                new(i==0?.17f:.24f,.002f,i==0?.017f:.006f),-.18f,.23f);
        }
        Beam(_coat,new(-.10f,1.32f,-1.1f),new(-.09f,1.05f,-1.36f),.16f);
        Beam(_coat,new(-.09f,1.05f,-1.36f),new(.018f,1.13f,-1.64f),.135f);
        Box(_skin,new(.044f,1.14f,-1.68f),new(.088f,.063f,.128f),-.4f);
        Beam(seller,new(.82f,1.29f,-2.32f),new(.68f,1.13f,-2.06f),.16f);
        Beam(seller,new(.68f,1.13f,-2.06f),new(.42f,1.13f,-1.82f),.13f);
        Box(_skin,new(.383f,1.145f,-1.80f),new(.14f,.061f,.09f),.6f);

        Vector3 SizeOf(string name) => ((BoxShape3D)stall.GetNode<StaticBody3D>(name).GetChild<CollisionShape3D>(1).Shape).Size;
        var counter = SizeOf("Counter");
        Box(_wood,new(1.43f,counter.Y/2,-1.94f),counter);
        Box(_wood,new(1.65f,1.25f,-2.18f),SizeOf("PostFL"));
        Box(_wood,new(1.68f,2.38f,-1.94f),SizeOf("Awning"),0,.17f);
        for(int i=0;i<6;i++)
            Box(i%2==0?print:paper,new(.62f,.968f+i*.031f,-1.61f),new(.41f,.03f,.294f),.02f*i);
        var glow = Paint("plaster_ochre",Colors.White);
        glow.SetShaderParameter("emission_color",new Vector3(1,.57f,.16f));
        glow.SetShaderParameter("emission_energy",3.1f);
        var bulb = new Vector3(1.28f,1.55f,-2.05f);
        _marks["Lamp"] = bulb;
        Box(glow,bulb,new(.116f,.21f,.116f));
        foreach(int sign in new[]{-1,1})
        {
            Box(_ink,bulb+new Vector3(0,sign*.118f,0),new(.19f,.032f,.19f));
            Box(_ink,bulb+new Vector3(.067f*sign,0,.062f),new(.013f,.214f,.013f));
        }
        Box(_ink,bulb+new Vector3(0,.43f,0),new(.016f,.62f,.016f));
        _stage.AddChild(new OmniLight3D { Position = bulb + new Vector3(-.14f,0,.09f),
            LightEnergy=2.2f, OmniRange=4, LightColor=new(1,.65f,.32f) });
        SetView(50);
    }

    public void SetView(int angle)
    {
        _cam.Fov = angle;
        var size = GetViewport().GetVisibleRect().Size;
        GD.Print($"P1 FOV {angle} Transform3D {_cam.GlobalTransform}");
        foreach(var mark in _marks)
            GD.Print(mark.Key," % ",_cam.UnprojectPosition(_stage.ToGlobal(mark.Value))/size*100);
    }

    public override void _UnhandledInput(InputEvent e)
    {
        if(e is not InputEventKey { Pressed:true, Echo:false } key) return;
        switch(key.Keycode)
        {
            case Key.Key1: SetView(46); break;
            case Key.Key2: SetView(50); break;
            case Key.Key3: SetView(55); break;
        }
    }
}

