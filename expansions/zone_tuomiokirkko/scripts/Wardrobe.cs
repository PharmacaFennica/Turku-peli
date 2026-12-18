using Godot;

namespace ProjektAura.Expansions.Tuomiokirkko;

// A single atlas shared by every joint and LOD in this scene. 2 m per swatch.
internal static class Wardrobe
{
    internal enum Dye
    {
        Coal, Slate, Navy, Indigo, Umber, Russet, Tweed, Moss,
        Boot, Hide, Saddle, Brass, Red, Linen, Apron, Seam,
        Skin, Cheek, Lip, Hair, Silver, Ivory, Eye, Brow,
        Wine, Black, Cuff, Gold, Stitch, Trouser, Glove, Band
    }

    public static ShaderMaterial Create()
    {
        string[] palette = {
            "20262c","38414a","172b48","294564","593e31","785039","655849","3f5149",
            "241d1c","46291c","865331","cb994a","922929","dfd4b7","aa8d64","17191c",
            "cf9269","b56f50","833f32","3a281f","766454","eee0c7","202329","382119",
            "68332c","161719","434542","f3cd73","ab875d","333138","3a2a23","61211f"
        };
        var color = new byte[1024 * 512 * 3];
        var rough = new byte[1024 * 512];
        var random = new System.Random(1911);
        for (int i = 0; i < palette.Length; i++)
        {
            var c = new Color(palette[i]);
            var d = (Dye)i;
            bool metal = d is Dye.Gold or Dye.Brass;
            bool leather = d is Dye.Boot or Dye.Saddle or Dye.Hide or Dye.Glove;
            bool wool = i < 8 || d is Dye.Trouser or Dye.Tweed or Dye.Apron;
            for (int y = 0; y < 128; y++)
            for (int x = 0; x < 128; x++)
            {
                int k = (i / 8 * 128 + y) * 1024 + i % 8 * 128 + x;
                int grain = random.Next(-6, 7);
                int weave = wool ? ((x + (x / 5 % 2 == 0 ? y : -y)) & 3) - 1 : 0;
                float scale = 1f + (grain + 2 * weave) * (wool ? .016f : .006f);
                color[3*k] = (byte)Mathf.Min(255, c.R8 * scale);
                color[3*k+1] = (byte)Mathf.Min(255, c.G8 * scale);
                color[3*k+2] = (byte)Mathf.Min(255, c.B8 * scale);
                rough[k] = (byte)((metal ? 76 : leather ? 129 : wool ? 229 : 196) + grain * 2);
            }
        }
        var mat = new ShaderMaterial { Shader = GD.Load<Shader>("res://shaders/texel_snapped_pbr.gdshader") };
        mat.SetShaderParameter("albedo_tex", ImageTexture.CreateFromImage(Image.CreateFromData(1024,512,false,Image.Format.Rgb8,color)));
        mat.SetShaderParameter("roughness_tex", ImageTexture.CreateFromImage(Image.CreateFromData(1024,512,false,Image.Format.L8,rough)));
        mat.SetShaderParameter("use_world_planar_uv", false);
        mat.SetShaderParameter("texels_per_meter", 64f);
        mat.SetShaderParameter("wetness_sensitivity", .25f);
        return mat;
    }
}
