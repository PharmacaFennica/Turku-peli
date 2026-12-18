using Godot;
using static ProjektAura.Expansions.Tuomiokirkko.Wardrobe;
using static ProjektAura.Expansions.Tuomiokirkko.Wardrobe.Dye;

namespace ProjektAura.Expansions.Tuomiokirkko;

public enum Outfit { Courier, Clerk, Seller, Guard }

internal sealed class Tailor(Outfit role, bool far)
{
    private readonly bool officer = role == Outfit.Guard;
    private readonly bool vendor = role == Outfit.Seller;
    private readonly bool clerk = role == Outfit.Clerk;
    private readonly Dye coat = role switch { Outfit.Seller => Umber, Outfit.Guard => Navy, Outfit.Clerk => Moss, _ => Coal };
    private readonly int sides = far ? 6 : 12;

    public void Head(Facets m)
    {
        Dye hair = vendor ? Silver : Hair;
        m.Lathe(Dye.Skin,0,0,sides,new(.003f,vendor ? .067f : officer ? .062f : .05f,.062f,-.044f),new(.048f,vendor ? .099f : .084f,.09f,-.021f),
            new(.123f,vendor ? .107f : .098f,.109f,-.008f),new(.201f,.095f,.108f),new(.239f,.064f,.079f));
        m.Lathe(hair,0,.048f,sides,new(.046f,.075f,.052f),new(.174f,.106f,.079f),new(.22f,.093f,.06f));
        if (!far)
        {
            foreach (int s in new[]{-1,1})
            {
                m.Lathe(Cheek,s*(vendor ? .105f : .096f),0,6,new(.067f,.01f,.012f),new(.117f,.018f,.024f),new(.137f,.012f,.02f));
                m.Block(hair,s*(vendor ? .098f : .089f),.146f,-.047f,.018f,.071f,.031f);
                m.Block(Ivory,s*.039f,.129f,-.108f,.036f,.011f,.009f);
                m.Block(Eye,s*.036f,.129f,-.114f,.014f,.014f,.006f);
                m.Patch(Brow,new(s*.014f,vendor ? .155f : .144f,-.117f),new(s*.068f,.152f,-.092f),
                    new(s*.064f,.164f,-.094f),new(s*.017f,vendor ? .164f : .157f,-.117f));
                if (vendor || officer)
                    m.Patch(vendor ? Silver : Hair,new(0,.077f,-.129f),new(s*.043f,.068f,-.115f),
                        new(s*.072f,vendor ? .048f : .035f,-.10f),new(0,.051f,-.125f));
            }
            m.Lathe(Dye.Skin,0,-.113f,5,new(.078f,vendor ? .026f : .019f,.015f),new(.091f,vendor ? .031f : .022f,.035f),new(.144f,.011f,.007f));
            m.Block(Lip,0,.043f,-.112f,.059f,.008f,.009f);
        }
        if (clerk)
        {
            m.Lathe(Black,0,0,sides,new(.185f,.148f,.166f),new(.199f,.151f,.169f));
            m.Lathe(Coal,0,0,sides,new(.196f,.116f,.133f),new(.275f,.115f,.128f),new(.308f,.084f,.096f),new(.316f,.042f,.05f));
            m.Lathe(Hide,0,0,sides,new(.202f,.119f,.136f),new(.224f,.118f,.135f));
            return;
        }
        m.Lathe(officer ? Boot : Coal,0,-.093f,sides,new(.169f,.105f,.098f),new(.181f,.107f,.101f,.008f));
        m.Lathe(officer ? Band : Coal,0,0,sides,new(.176f,.108f,.127f),new(.22f,.114f,.132f));
        if (officer)
        {
            m.Lathe(Navy,0,0,sides,new(.218f,.123f,.144f),new(.263f,.148f,.172f),new(.28f,.135f,.16f));
            m.Lathe(Red,0,0,sides,new(.26f,.149f,.173f),new(.267f,.148f,.172f));
            m.Block(Gold,0,.211f,-.133f,.028f,.036f,.014f);
        }
        else
            m.Lathe(vendor ? Tweed : Slate,0,0,sides,new(.19f,.126f,.153f,-.019f),
                new(.228f,.135f,.15f),new(.263f,.096f,.104f,.029f),new(.273f,.032f,.037f,.043f));
    }

    public void Body(Facets m)
    {
        float hem = officer ? .49f : .685f;
        m.Lathe(coat,0,0,sides,new(hem,.254f,.174f),new(.87f,.23f,.16f),new(1.05f,.195f,.135f),
            new(1.315f,.246f,.152f),new(1.405f,.241f,.12f),new(1.46f,.111f,.103f));
        m.Lathe(Dye.Skin,0,0,8,new(1.41f,.072f,.074f),new(1.55f,.071f,.077f));
        m.Lathe(officer ? Band : clerk ? Linen : vendor ? Tweed : Slate,0,0,sides,
            new(1.417f,.135f,.12f),new(officer ? 1.505f : 1.485f,.119f,.116f));
        if (!far)
        {
            m.Patch(clerk ? Linen : Black,new(-.084f,1.447f,-.127f),new(.084f,1.447f,-.127f),
                new(.009f,1.212f,-.153f),new(-.009f,1.212f,-.153f));
            if (clerk) m.Block(Wine,0,1.361f,-.151f,.036f,.176f,.017f);
            foreach (int s in new[]{-1,1})
            {
                if (!vendor) m.Patch(officer ? Indigo : clerk ? Coal : Slate,
                    new(s*.094f,1.474f,-.105f),new(s*.162f,1.379f,-.128f),
                    new(0,1.155f,-.16f),new(s*.048f,1.35f,-.159f));
                m.Block(coat,s*.131f,.934f,-.128f,.135f,.043f,.043f);
                if (officer)
                {
                    m.Block(Band,s*.189f,1.437f,0,.135f,.021f,.078f);
                    m.Block(Brass,s*.15f,1.45f,0,.018f,.011f,.027f);
                }
            }
            for (int i=0; i<5; i++)
            for (int j=0; j<(officer ? 2 : 1); j++)
                m.Block(officer ? Brass : Hide,officer ? (j-.5f)*.146f : 0,1.341f-i*.11f,-.15f,.022f,.022f,.018f);
            m.Block(Seam,0,.908f,.161f,.009f,.4f,.013f);
        }
        if (vendor)
        {
            m.Patch(Apron,new(-.126f,1.349f,-.162f),new(.126f,1.349f,-.162f),
                new(.206f,.552f,-.197f),new(-.206f,.552f,-.197f));
            m.Lathe(Tweed,0,0,sides,new(.974f,.217f,.181f),new(1.025f,.216f,.183f));
            m.Block(Tweed,.037f,.816f,-.19f,.196f,.129f,.015f);
            m.Block(Hide,.037f,.874f,-.201f,.198f,.013f,.008f);
            foreach (int s in new[]{-1,1})
                m.Patch(Apron,new(s*.084f,1.346f,-.165f),new(s*.113f,1.346f,-.165f),
                    new(s*.151f,1.432f,-.093f),new(s*.124f,1.443f,-.097f));
        }
        if (officer)
        {
            m.Lathe(Boot,0,0,sides,new(.987f,.221f,.162f),new(1.069f,.212f,.157f));
            m.Block(Brass,0,1.025f,-.159f,.092f,.065f,.02f);
            m.Block(Hide,.223f,.925f,0,.094f,.197f,.138f);
        }
        if (role == Outfit.Courier)
        {
            foreach (int side in new[]{-1,1})
            {
                // Follow the shoulder, chest and waist instead of cutting through the coat.
                float z = side*.17f;
                m.Patch(Hide,new(-.192f,1.432f,side*.084f),new(-.13f,1.465f,side*.086f),
                    new(-.046f,1.36f,z),new(-.111f,1.324f,z),side>0);
                m.Patch(Hide,new(-.111f,1.324f,z),new(-.046f,1.36f,z),
                    new(.125f,1.16f,z),new(.064f,1.122f,z),side>0);
                m.Patch(Hide,new(.064f,1.122f,z),new(.125f,1.16f,z),
                    new(.232f,.98f,side*.136f),new(.182f,.948f,side*.149f),side>0);
            }
            m.Patch(Hide,new(.18f,.953f,-.149f),new(.232f,.98f,-.136f),
                new(.236f,.948f,.136f),new(.18f,.917f,.136f));
            m.Block(Hide,-.157f,1.443f,0,.068f,.026f,.174f);
            m.Block(Brass,-.017f,1.259f,.174f,.052f,.025f,.012f);
            m.Block(Hide,.172f,.829f,.19f,.214f,.263f,.169f);
            m.Block(Saddle,.172f,.922f,.198f,.226f,.117f,.184f);
            m.Block(Boot,.172f,.885f,.294f,.039f,.149f,.014f);
            m.Block(Brass,.172f,.852f,.305f,.046f,.035f,.012f);
            m.Block(Stitch,.172f,.712f,.277f,.185f,.007f,.007f);
        }
    }

    public void Sleeve(Facets m)
    {
        m.Lathe(coat,0,0,8,new(-.328f,.067f,.069f),new(-.107f,.087f,.093f),
            new(.015f,.081f,.094f),new(.062f,.049f,.059f));
    }

    public void Forearm(Facets m)
    {
        m.Lathe(coat,0,0,8,new(-.247f,.055f,.061f),new(-.086f,.073f,.074f),new(.022f,.069f,.069f));
        m.Lathe(officer ? Band : vendor ? Tweed : clerk ? Linen : Cuff,0,0,8,
            new(-.259f,.057f,.062f),new(-.214f,.061f,.067f));
    }

    public void Hand(Facets m, int side)
    {
        Dye hand = vendor || officer ? Glove : Dye.Skin;
        m.Lathe(hand,0,0,7,new(-.149f,.032f,.037f,-.013f),new(-.112f,.041f,.062f),
            new(-.04f,.039f,.057f),new(.02f,.031f,.039f));
        m.Lathe(hand,-side*.031f,-.042f,6,new(-.092f,.014f,.019f,-.015f),new(-.031f,.022f,.02f));
    }

    public void Thigh(Facets m)
    {
        m.Lathe(Trouser,0,0,8,new(-.405f,.077f,.083f),new(-.2f,.095f,.115f),new(.018f,.099f,.12f));
    }

    public void Shin(Facets m)
    {
        m.Lathe(Trouser,0,0,8,new(-.37f,.076f,.084f),new(-.11f,.083f,.093f),new(.035f,.079f,.088f));
        if (officer) m.Lathe(Boot,0,0,8,new(-.37f,.084f,.092f),new(-.065f,.093f,.103f));
        m.Lathe(Boot,0,-.045f,8,new(-.443f,.086f,.157f),new(-.394f,.084f,.156f),new(-.325f,.073f,.089f,.039f));
        m.Lathe(Black,0,-.045f,8,new(-.46f,.088f,.16f),new(-.437f,.088f,.16f));
    }

    public void Distant(Facets m)
    {
        Body(m);
        foreach (int side in new[]{-1,1})
        {
            m.Lathe(coat,side*.26f,0,6,new(.78f,.062f,.07f,-.087f),new(1.37f,.085f,.097f));
            m.Block(Glove,side*.26f,.725f,-.091f,.091f,.13f,.095f);
            m.Lathe(Trouser,side*.11f,0,6,new(.094f,.08f,.094f),new(.77f,.103f,.116f));
            m.Block(Boot,side*.11f,.06f,-.04f,.15f,.12f,.25f);
        }
    }
}
