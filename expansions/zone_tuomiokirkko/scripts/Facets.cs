using Godot;
using static ProjektAura.Expansions.Tuomiokirkko.Wardrobe;

namespace ProjektAura.Expansions.Tuomiokirkko;

// Coordinates are metres, -Z is forward. Each moving joint gets one draw surface.
internal sealed class Facets
{
    private readonly SurfaceTool _mesh = new();
    public Facets() => _mesh.Begin(Mesh.PrimitiveType.Triangles);

    public void Finish(Node3D joint, ShaderMaterial mat)
    {
        _mesh.SetMaterial(mat);
        joint.AddChild(new MeshInstance3D { Name = "Form", Mesh = _mesh.Commit() });
        _mesh.Dispose();
    }

    private void Face(Dye dye, Vector3 a, Vector3 b, Vector3 c, Vector3 outward)
    {
        var n = (c-a).Cross(b-a);
        if (n.LengthSquared() < 1e-14f) return;
        if (n.Dot(outward) < 0) { (b,c) = (c,b); n = -n; }
        n = n.Normalized();
        var u = (b-a).Normalized();
        var v = n.Cross(u);
        int i = (int)dye;
        var center = new Vector2(i%8*128+64, i/8*128+64);
        var origin = (a+b+c)/3;
        void Vertex(Vector3 p)
        {
            var xy = new Vector2((p-origin).Dot(u), (p-origin).Dot(v));
            _mesh.SetNormal(n);
            _mesh.SetUV((center + xy*64) / new Vector2(1024,512));
            _mesh.AddVertex(p);
        }
        Vertex(a); Vertex(b); Vertex(c);
    }

    public void Patch(Dye dye, Vector3 a, Vector3 b, Vector3 c, Vector3 d, bool back = false)
    {
        var n = back ? Vector3.Back : Vector3.Forward;
        Face(dye,a,b,c,n);
        Face(dye,a,c,d,n);
    }

    public readonly record struct Ring(float Y, float X, float Z, float Shift = 0);
    public void Lathe(Dye dye, float x, float z, int sides, params Ring[] rings)
    {
        Vector3 Point(Ring r, int i)
        {
            float a = Mathf.Tau * (i+.5f) / sides;
            return new(x + r.X*Mathf.Sin(a), r.Y, z + r.Shift - r.Z*Mathf.Cos(a));
        }
        for (int i = 0; i < sides; i++)
        {
            var bottom = rings[0];
            var top = rings[^1];
            Face(dye,new(x,bottom.Y,z+bottom.Shift),Point(bottom,i),Point(bottom,i+1),Vector3.Down);
            Face(dye,new(x,top.Y,z+top.Shift),Point(top,i+1),Point(top,i),Vector3.Up);
            for (int j = 1; j < rings.Length; j++)
            {
                var a = Point(rings[j-1],i);
                var b = Point(rings[j-1],i+1);
                var c = Point(rings[j],i+1);
                var d = Point(rings[j],i);
                var n = (a+b)*.5f - new Vector3(x,a.Y,z+rings[j-1].Shift);
                Face(dye,a,b,c,n);
                Face(dye,a,c,d,n);
            }
        }
    }

    public void Block(Dye dye, float x, float y, float z, float w, float h, float depth)
    {
        Lathe(dye,x,z,4,new(y-h/2,w*.707107f,depth*.707107f),new(y+h/2,w*.707107f,depth*.707107f));
    }
}
