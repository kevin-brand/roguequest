using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RogueQuest.Engine.Graphics.Sprites;

namespace RogueQuest.App;

public class FNAGame : Game
{
    private GraphicsDeviceManager _graphicsDeviceManager;
    private SpriteBatch _spriteBatch;
    private Sprite _hero;

    private RenderTarget2D _nativeRenderTarget;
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

        _nativeRenderTarget = new(GraphicsDevice, _nativeWidth, _nativeHeight);

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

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
        GraphicsDevice.SetRenderTarget(_nativeRenderTarget);
        GraphicsDevice.Clear(Color.CornflowerBlue);
        _spriteBatch.Begin(
            SpriteSortMode.Deferred,
            BlendState.AlphaBlend,
            SamplerState.PointClamp,
            null,
            null
        );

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

        GraphicsDevice.SetRenderTarget(null);
        GraphicsDevice.Clear(Color.Black);

        _spriteBatch.Begin(
            SpriteSortMode.Deferred,
            BlendState.Opaque,
            SamplerState.PointClamp,
            null,
            null
        );

        _spriteBatch.Draw(_nativeRenderTarget, GraphicsDevice.Viewport.Bounds, Color.White);

        _spriteBatch.End();

        base.Draw(gameTime);
    }
}
