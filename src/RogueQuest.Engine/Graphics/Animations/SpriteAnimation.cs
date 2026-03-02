using System.Collections.Generic;
using RogueQuest.Engine.Graphics.Sprites;

namespace RogueQuest.Engine.Graphics.Animations;

public sealed class SpriteAnimation(
    IReadOnlyList<Sprite> frames,
    float frameDuration,
    bool looping = false
)
{
    public IReadOnlyList<Sprite> Frames { get; } = frames;
    public float FrameDuration { get; } = frameDuration;
    public bool Looping { get; } = looping;

    public static SpriteAnimation FromFPS(
        IReadOnlyList<Sprite> frames,
        float fps,
        bool looping = true
    )
    {
        return new SpriteAnimation(frames, 1f / fps, looping);
    }
}
