using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.ID;

namespace Xenon.Content.Walls.DecorationWall.SeeThrough;

public class IndigoStainedGlassWall : ModWall
{
    public override void SetStaticDefaults()
    {
        Main.wallHouse[Type] = true;
        Main.wallLight[Type] = true;
        WallID.Sets.Transparent[Type] = true;
        AddMapEntry(new Color(119, 108, 174));
        DustType = DustID.Ice;
        HitSound = SoundID.Shatter;
    }
}
