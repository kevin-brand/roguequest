using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace RogueQuest.Engine.Graphics.Sprites;

public record Sprite(Texture2D Texture, Rectangle SourceRectangle)
{
    public int Width => SourceRectangle.Width;
    public int Height => SourceRectangle.Height;
}
