#if DEBUG && AURA_GDUNIT
using Godot;
using GdUnit4;
using static GdUnit4.Assertions;

namespace ProjektAura.Tests;

[TestSuite]
public class GraniteTests
{
    [TestCase, RequireGodotRuntime]
    public void AllGraniteMapsShareTheFourMetreGrid()
    {
        foreach (var variant in new[] {"a","b"})
        foreach (var channel in new[] {"albedo","roughness","wetness"})
        {
            var tex = GD.Load<Texture2D>($"res://assets_shared/textures/granite_{variant}_{channel}.png");
            using var image = tex.GetImage();
            AssertThat(image.GetWidth()).IsEqual(192);
            AssertThat(image.GetHeight()).IsEqual(192);
            AssertThat(image.HasMipmaps()).IsTrue();
        }
    }
}
#endif
