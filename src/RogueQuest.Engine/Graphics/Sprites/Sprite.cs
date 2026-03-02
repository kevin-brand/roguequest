using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace RogueQuest.Engine.Graphics.Sprites;

public record Sprite(Texture2D Texture, Rectangle SourceRectangle)
{
    public int Width => SourceRectangle.Width;
    public int Height => SourceRectangle.Height;

    public void Draw(SpriteBatch spriteBatch, Vector2 position, Color color)
    {
        Draw(
            spriteBatch,
            position,
            color,
            0.0f,
            Vector2.Zero,
            Vector2.One,
            SpriteEffects.None,
            0.0f
        );
    }

    public void Draw(
        SpriteBatch spriteBatch,
        Vector2 position,
        Color color,
        float rotation,
        Vector2 origin,
        Vector2 scale,
        SpriteEffects effects,
        float layerDepth
    )
    {
        spriteBatch.Draw(
            Texture,
            position,
            SourceRectangle,
            color,
            rotation,
            origin,
            scale,
            effects,
            layerDepth
        );
    }
}
