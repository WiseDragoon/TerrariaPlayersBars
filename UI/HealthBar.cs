using Microsoft.Xna.Framework;
using Terraria;

namespace PlayerBars.UI {
    internal class HealthBar : PlayerBar {
        protected override bool Enabled => BarsContainer.ShowHealthBar;

        protected override int Row => 0;

        protected override float GetPercentage(Player player) => (float)player.statLife / player.statLifeMax2;

        protected override Color GetColor(float percentage) {
            if (percentage > 0.9f)
                return new Color(10, 245, 0, 200);
            if (percentage > 0.5f)
                return new Color(200, 200, 0, 200);
            if (percentage > 0.15f)
                return new Color(200, 100, 0, 200);
            return new Color(245, 10, 0, 200);
        }
    }
}
