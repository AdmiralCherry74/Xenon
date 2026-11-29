using System;
using System.Configuration;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Xenon.Content.Projectiles.Ranged.Ammo.Flames;

namespace Xenon.Content.Projectiles.Ranged.Ammo.Flames
{
    public class CombustionFlames : CustomFlames
    {
        public override void SetDefaults()
		{
			base.SetDefaults();

            color = new Color(255, 255, 20, 200);  // End Color
			color2 = new Color(255, 255, 255, 70); // Start Color
			
			Color colorDeAlphad = color * 0.5f;
			color3 = Color.Lerp(colorDeAlphad, color2, 0.25f); // I dunno

			color4 = new Color(80, 80, 80, 100); // Burnoff Color (Usually Smoke)

            inflictBuff = BuffID.OnFire3;
			timeInflicted = 20 * 60;
		}

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
			base.OnHitNPC(target, hit, damageDone);

			DoExplosion(target.Center);
        }

		public override void OnHitPlayer(Player target, Player.HurtInfo info)
		{
			base.OnHitPlayer(target, info);

			DoExplosion(target.Center);
		}

		private void DoExplosion(Vector2 targetPos)
		{
			if (Main.rand.NextBool(20))
			{
				SoundEngine.PlaySound(SoundID.Item14, Projectile.position);
				
				int damage = (int)(Projectile.damage * 2.5f);
				Projectile.NewProjectile(Projectile.GetSource_Death(), targetPos, Vector2.Zero, ProjectileID.Volcano, damage * 3, Projectile.knockBack * 5, Projectile.owner);
			}
		}

    }
}