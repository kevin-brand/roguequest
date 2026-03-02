using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RogueQuest.Engine.Graphics.Rendering;
using RogueQuest.Engine.Graphics.Sprites;

namespace RogueQuest.App;

public class FNAGame : Game
{
    private GraphicsDeviceManager _graphicsDeviceManager;
    private SpriteBatch _spriteBatch;
    private Sprite _heroSprite;
    private SpriteInstance _heroSpriteInstance;

    private PixelCanvas _pixelCanvas;
    private readonly int _nativeWidth = 320;
    private readonly int _nativeHeight = 180;

    private PixelRenderer _renderer;

    public FNAGame()
    {
        _graphicsDeviceManager = new(this);

        Content.RootDirectory = "Content";
    }

    protected override void Initialize()
    {
        _graphicsDeviceManager.PreferredBackBufferWidth = 1280;
        _graphicsDeviceManager.PreferredBackBufferHeight = 720;
        _graphicsDeviceManager.IsFullScreen = false;
        _graphicsDeviceManager.SynchronizeWithVerticalRetrace = true;

        _graphicsDeviceManager.ApplyChanges();

        Window.AllowUserResizing = true;
        Window.ClientSizeChanged += OnWindowSizeChanged;

        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _pixelCanvas = new(GraphicsDevice, _spriteBatch, _nativeWidth, _nativeHeight)
        {
            LetterboxColor = Color.CornflowerBlue,
        };

        _renderer = new(_spriteBatch);
        base.Initialize();
    }

    private void OnWindowSizeChanged(object? sender, EventArgs e)
    {
        _graphicsDeviceManager.ApplyChanges();
        _pixelCanvas.RecalculateDestination();
    }

    protected override void LoadContent()
    {
        Texture2D atlasTexture = Content.Load<Texture2D>("heroes");
        SpriteAtlas atlas = new(atlasTexture);
        atlas.AddRegion("hero_1", new Rectangle(0, 0, 16, 16));
        _heroSprite = atlas.GetRegion("hero_1");
        _heroSpriteInstance = new(_heroSprite);
    }

    protected override void UnloadContent()
    {
        // Clean up after yourself!
        base.UnloadContent();
    }

    protected override void Update(GameTime gameTime)
    {
        // Run game logic in here. Do NOT render anything here!
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        _pixelCanvas.Begin();

        _renderer.Begin();
        _renderer.Draw(_heroSpriteInstance, new Vector2(0, 0));
        _renderer.End();

        _pixelCanvas.End();

        _pixelCanvas.Present();
        base.Draw(gameTime);
    }
}
