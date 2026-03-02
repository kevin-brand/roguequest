using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace RogueQuest.Engine.Graphics.Sprites;

public class SpriteAtlas(Texture2D texture)
{
    private Dictionary<string, Sprite> _sprites = [];

    public Texture2D Texture { get; set; } = texture;

    public void AddSprite(string name, Rectangle textureSourceRect)
    {
        Sprite region = new(Texture, textureSourceRect);
        _sprites.Add(name, region);
    }

    public Sprite GetSprite(string name)
    {
        return _sprites[name];
    }

    public bool RemoveSprite(string name)
    {
        return _sprites.Remove(name);
    }

    public void Clear()
    {
        _sprites.Clear();
    }

    public static SpriteAtlas FromFile(ContentManager content, string fileName)
    {
        string filePath = Path.Combine(content.RootDirectory, fileName);

        using Stream stream = TitleContainer.OpenStream(filePath);
        using XmlReader reader = XmlReader.Create(stream);
        XDocument doc = XDocument.Load(reader);
        XElement? root = doc.Root;

        string? texturePath = root?.Element("Texture")?.Value;

        Debug.Assert(texturePath != null, $"{texturePath} did not point at a valid texture!");

        var texture = content.Load<Texture2D>(texturePath);
        var atlas = new SpriteAtlas(texture);
        var sprites = root?.Element("Regions")?.Elements("Region");

        if (sprites != null)
        {
            foreach (var sprite in sprites)
            {
                string? name = sprite.Attribute("name")?.Value;
                int x = int.Parse(sprite.Attribute("x")?.Value ?? "0");
                int y = int.Parse(sprite.Attribute("y")?.Value ?? "0");
                int width = int.Parse(sprite.Attribute("width")?.Value ?? "0");
                int height = int.Parse(sprite.Attribute("height")?.Value ?? "0");

                if (!string.IsNullOrEmpty(name))
                {
                    atlas.AddSprite(name, new Rectangle(x, y, width, height));
                }
            }
        }

        return atlas;
    }
}
