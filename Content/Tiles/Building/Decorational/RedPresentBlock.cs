using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Xenon.Content.Dusts;

namespace Xenon.Content.Tiles.Building.Decorational;

public class RedPresentBlock : ModTile
{
    public override void SetStaticDefaults()
    {
        Main.tileSolid[Type] = true;
        Main.tileMergeDirt[Type] = true;
        Main.tileMerge[Type][ModContent.TileType<GreenPresentBlock>()] = true;
        Main.tileMerge[ModContent.TileType<GreenPresentBlock>()][Type] = true;
        Main.tileBlockLight[Type] = true;
        AddMapEntry(new Color(194, 46, 50));
        HitSound = SoundID.Dig;
        DustType = ModContent.DustType<PaperDust>();
    }

    #region Hit and Kill Sound
    public override bool KillSound(int i, int j, bool fail)
    {
        switch (Main.rand.Next(3))
        {
            case 0:
                SoundEngine.PlaySound(PresentHit1);
                break;
            case 1:
                SoundEngine.PlaySound(PresentHit2);
                break;
            case 2:
                SoundEngine.PlaySound(PresentHit3);
                break;
        }
        return true;
    }
    static SoundStyle PresentHit1 = new SoundStyle($"Xenon/Assets/SFX/PresentBlockHit1")
    {
        Volume = 1f,
        Pitch = 0f,
        PitchVariance = 0f,
        MaxInstances = 10,
    };
    static SoundStyle PresentHit2 = new SoundStyle($"Xenon/Assets/SFX/PresentBlockHit2")
    {
        Volume = 1f,
        Pitch = 0f,
        PitchVariance = 0f,
        MaxInstances = 10,
    };
    static SoundStyle PresentHit3 = new SoundStyle($"Xenon/Assets/SFX/PresentBlockHit3")
    {
        Volume = 1f,
        Pitch = 0f,
        PitchVariance = 0f,
        MaxInstances = 10,
    };
    #endregion

    public override void NumDust(int i, int j, bool fail, ref int num)
    {
        num = fail ? 1 : 3;
    }
}