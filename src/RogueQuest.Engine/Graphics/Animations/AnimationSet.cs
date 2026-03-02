using System.Collections.Generic;

namespace RogueQuest.Engine.Graphics.Animations;

public sealed class AnimationSet(Dictionary<string, SpriteAnimation> animations)
{
    private readonly Dictionary<string, SpriteAnimation> _animations = animations;

    public SpriteAnimation this[string name] => _animations[name];
}
