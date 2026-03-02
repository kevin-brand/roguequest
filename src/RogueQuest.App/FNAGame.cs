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
    private Sprite _hero;

    private PixelCanvas _pixelCanvas;
    private readonly int _nativeWidth = 320;
    private readonly int _nativeHeight = 180;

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
        _hero = atlas.GetRegion("hero_1");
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

        _spriteBatch.Begin(SamplerState.PointClamp);
        _hero.Draw(
            _spriteBatch,
            Vector2.Zero,
            Color.White,
            0f,
            Vector2.One,
            Vector2.One,
            SpriteEffects.None,
            0.0f
        );
        _spriteBatch.End();

        _pixelCanvas.End();
        _pixelCanvas.Present();
        base.Draw(gameTime);
    }
}
