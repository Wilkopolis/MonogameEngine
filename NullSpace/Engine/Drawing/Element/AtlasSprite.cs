using Microsoft.Xna.Framework.Graphics;

namespace NullSpace;

public partial class NullSpace
{
    public class AtlasSprite : Sprite
    {
        public Rectangle SourceRect;

        public AtlasSprite(TextureEntry texture, Rectangle sourceRect)
        {
            texture.Used = true;
            texture.Load();

            this.Texture = texture.Texture;

            SourceRect = sourceRect;
        }

        public override void Resize()
        {
            this.Width = SourceRect.Width;
            this.Height = SourceRect.Height;
        }

        public override void Draw(bool cursor = false)
        {
            if (DraggingElement == this && !cursor)
                return;

            if (!IsVisible())
                return;

            Vector2 position = ScreenPos();
            Vector2 sanitized = position;
            if (SnapToPixel)
                sanitized = new Vector2((float)Math.Round(position.X), (float)Math.Round(position.Y));

            if (RotationStyle == RotationStyle.Fixed)
                sanitized += Origin;
            else if (RotationStyle == RotationStyle.InPlace)
                sanitized += Origin * Scale;

            if (cursor)
            {
                sanitized = new Vector2(CurrentMouseState.X, CurrentMouseState.Y) + Origin + this.CursorOffset;
            }

            spriteBatch.Begin(SpriteSortMode.Immediate, BlendState);

            Vector2 scale = new Vector2(Scale, Scale);
            if (ScaleVector.X != 1 || ScaleVector.Y != 1)
                scale = ScaleVector;

            // only used in drawing
            sanitized += TextOffset;

            SpriteEffects flipX = FlipHorizontal ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            SpriteEffects flipY = FlipVertical ? SpriteEffects.FlipVertically : SpriteEffects.None;

            for (int i = 0; i < DrawTimes; i++)
                spriteBatch.Draw(GetTexture(), sanitized, this.SourceRect, Color.White * GetAlpha(), Rotation, Origin, scale, flipX | flipY, 1f);

            spriteBatch.End();
        }
    }
}