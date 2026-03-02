using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RogueQuest.Engine.Graphics.Sprites;

namespace RogueQuest.Engine.Graphics.Rendering;

public sealed class PixelRenderer(SpriteBatch spriteBatch)
{
    private readonly SpriteBatch _spriteBatch = spriteBatch;

    public void Begin(Matrix? transform = null)
    {
        _spriteBatch.Begin(
            SpriteSortMode.Deferred,
            BlendState.AlphaBlend,
            SamplerState.PointClamp,
            null,
            null,
            null,
            transform ?? Matrix.Identity
        );
    }

    public void End()
    {
        _spriteBatch.End();
    }

    public void Draw(SpriteInstance instance, Vector2 position)
    {
        Draw(
            instance.Sprite,
            position,
            instance.Color,
            instance.Origin,
            instance.Effects,
            instance.LayerDepth
        );
    }

    public void Draw(
        Sprite sprite,
        Vector2 position,
        Color color,
        Vector2 origin,
        SpriteEffects effects,
        float layerDepth
    )
    {
        _spriteBatch.Draw(
            sprite.Texture,
            position,
            sprite.SourceRectangle,
            color,
            0f,
            origin,
            1f,
            effects,
            layerDepth
        );
    }
}
