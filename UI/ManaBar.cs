using Microsoft.Xna.Framework;
using Terraria;

namespace PlayerBars.UI {
    internal class ManaBar : PlayerBar {
        protected override bool Enabled => BarsContainer.ShowManaBar;

        protected override int Row => 1;

        protected override float GetPercentage(Player player) => (float)player.statMana / player.statManaMax2;

        protected override Color GetColor(float percentage) => new(100, 130, 210, 200);
    }
}
