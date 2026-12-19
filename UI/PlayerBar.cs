using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.UI;

namespace PlayerBars.UI {
    /// <summary>Draws a two-layer resource bar next to the local player. Subclasses supply the value, colour and row.</summary>
    internal abstract class PlayerBar : UIElement {
        private readonly Texture2D _backTexture = TextureAssets.Hb2.Value;
        private readonly Texture2D _fillTexture = TextureAssets.Hb1.Value;

        protected abstract bool Enabled { get; }

        /// <summary>Row below the first bar; each row is stacked by one bar height plus a 1px gap.</summary>
        protected abstract int Row { get; }

        protected abstract float GetPercentage(Player player);

        protected abstract Color GetColor(float percentage);

        public override void Draw(SpriteBatch spriteBatch) {
            if (!Enabled)
                return;

            Player player = Main.LocalPlayer;

            if (player.statLife <= 0)
                return;

            float percentage = Utils.Clamp(GetPercentage(player), 0f, 1f);

            if (BarsContainer.AutoHideOnFull && percentage >= 1f)
                return;

            float scale = BarsContainer.Scale;
            Vector2 playerPos = player.Center.ToScreenPosition();

            float offset = BarsContainer.Offset * Main.GameZoomTarget;
            float xPos = playerPos.X - _fillTexture.Width / 2f * scale;
            float yPos = playerPos.Y + (player.gravDir == -1f ? -offset : offset);
            yPos += Row * (1f + _fillTexture.Height * scale);

            Vector2 position = new(xPos, yPos);
            Color color = GetColor(percentage);

            // The small bar that doesn't decrease
            spriteBatch.Draw(
                _backTexture,
                position,
                new Rectangle(0, 0, _backTexture.Width, _backTexture.Height),
                color,
                0f,
                Vector2.Zero,
                scale,
                SpriteEffects.None,
                0f);
            // The big bar that shrinks with the value
            spriteBatch.Draw(
                _fillTexture,
                position,
                new Rectangle(0, 0, (int)(_fillTexture.Width * percentage), _fillTexture.Height),
                color,
                0f,
                Vector2.Zero,
                scale,
                SpriteEffects.None,
                0f);
        }
    }
}
