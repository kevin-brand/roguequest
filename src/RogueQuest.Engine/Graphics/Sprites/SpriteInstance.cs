using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace RogueQuest.Engine.Graphics.Sprites;

public class SpriteInstance(Sprite sprite)
{
    public Sprite Sprite { get; set; } = sprite;

    public Color Color { get; set; } = Color.White;
    public Vector2 Origin { get; set; } = Vector2.Zero;
    public SpriteEffects Effects { get; set; } = SpriteEffects.None;
    public float LayerDepth { get; set; } = 0.0f;

    public void CenterOrigin()
    {
        Origin = new Vector2(Sprite.Width, Sprite.Height) * 0.5f;
    }
}
