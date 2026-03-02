using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace RogueQuest.Engine.Graphics.Rendering;

public sealed class PixelCanvas
{
    private readonly GraphicsDevice _graphicsDevice;
    private readonly SpriteBatch _spriteBatch;

    private readonly RenderTarget2D _renderTarget;
    private Rectangle _destinationRect;

    public int VirtualWidth { get; }
    public int VirtualHeight { get; }

    public Color CanvasClearColor { get; set; } = Color.Black;
    public Color LetterboxColor { get; set; } = Color.Black;

    public PixelCanvas(
        GraphicsDevice graphicsDevice,
        SpriteBatch spriteBatch,
        int virtualWidth,
        int virtualHeight
    )
    {
        _graphicsDevice = graphicsDevice;
        _spriteBatch = spriteBatch;
        VirtualWidth = virtualWidth;
        VirtualHeight = virtualHeight;

        _renderTarget = CreateRenderTarget();
        RecalculateDestination();
    }

    private RenderTarget2D CreateRenderTarget()
    {
        return new RenderTarget2D(
            _graphicsDevice,
            VirtualWidth,
            VirtualHeight,
            false,
            SurfaceFormat.Color,
            DepthFormat.None,
            0,
            RenderTargetUsage.DiscardContents
        );
    }

    public void Begin()
    {
        _graphicsDevice.SetRenderTarget(_renderTarget);
        _graphicsDevice.Clear(CanvasClearColor);
    }

    public void End()
    {
        _graphicsDevice.SetRenderTarget(null);
    }

    public void Present()
    {
        _graphicsDevice.Clear(LetterboxColor);
        _spriteBatch.Begin(SamplerState.PointClamp, BlendState.AlphaBlend);
        _spriteBatch.Draw(_renderTarget, _destinationRect, Color.White);
        _spriteBatch.End();
    }

    public void RecalculateDestination()
    {
        var backBuffer = _graphicsDevice.PresentationParameters;

        int windowWidth = backBuffer.BackBufferWidth;
        int windowHeight = backBuffer.BackBufferHeight;

        int scaleX = windowWidth / VirtualWidth;
        int scaleY = windowHeight / VirtualHeight;

        int scale = Math.Max(1, Math.Min(scaleX, scaleY));

        int width = VirtualWidth * scale;
        int height = VirtualHeight * scale;

        int x = (windowWidth - width) / 2;
        int y = (windowHeight - height) / 2;

        _destinationRect = new Rectangle(x, y, width, height);
    }
}
