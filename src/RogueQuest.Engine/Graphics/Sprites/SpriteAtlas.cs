using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace RogueQuest.Engine.Graphics.Sprites;

public class SpriteAtlas
{
    private Dictionary<string, Sprite> _regions;

    public Texture2D Texture { get; set; }

    public SpriteAtlas() => _regions = [];

    public SpriteAtlas(Texture2D texture)
    {
        Texture = texture;
        _regions = [];
    }

    public void AddRegion(string name, Rectangle textureSourceRect)
    {
        Sprite region = new(Texture, textureSourceRect);
        _regions.Add(name, region);
    }

    public Sprite GetRegion(string name)
    {
        return _regions[name];
    }

    public bool RemoveRegion(string name)
    {
        return _regions.Remove(name);
    }

    public void Clear()
    {
        _regions.Clear();
    }

    public static SpriteAtlas FromFile(ContentManager content, string fileName)
    {
        SpriteAtlas atlas = new();

        string filePath = Path.Combine(content.RootDirectory, fileName);

        using Stream stream = TitleContainer.OpenStream(filePath);
        using XmlReader reader = XmlReader.Create(stream);
        XDocument doc = XDocument.Load(reader);
        XElement root = doc.Root;

        string texturePath = root.Element("Texture").Value;
        atlas.Texture = content.Load<Texture2D>(texturePath);

        var regions = root.Element("Regions")?.Elements("Region");

        if (regions != null)
        {
            foreach (var region in regions)
            {
                string name = region.Attribute("name")?.Value;
                int x = int.Parse(region.Attribute("x")?.Value ?? "0");
                int y = int.Parse(region.Attribute("y")?.Value ?? "0");
                int width = int.Parse(region.Attribute("width")?.Value ?? "0");
                int height = int.Parse(region.Attribute("height")?.Value ?? "0");

                if (!string.IsNullOrEmpty(name))
                {
                    atlas.AddRegion(name, new Rectangle(x, y, width, height));
                }
            }
        }

        return atlas;
    }
}
