using System;
using System.Configuration;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Xenon.Content.Projectiles.Ranged.Ammo.Flames;

namespace Xenon.Content.Projectiles.Ranged.Ammo.Flames
{
    public class LightFlames : CustomFlames
    {
        public override void SetDefaults()
		{
			base.SetDefaults();

            color = new Color(255, 160, 20, 200);  // End Color
			color2 = new Color(255, 255, 80, 70); // Start Color
			
			Color colorDeAlphad = color * 0.5f;
			color3 = Color.Lerp(colorDeAlphad, color2, 0.25f); // I dunno

			color4 = new Color(80, 80, 80, 100); // Burnoff Color (Usually Smoke)

            inflictBuff = BuffID.OnFire;
            timeInflicted = 10 * 60;
		}

    }
}