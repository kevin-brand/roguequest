using RogueQuest.Engine.Graphics.Animations;
using RogueQuest.Engine.Graphics.Sprites;

public sealed class SpriteAnimator(AnimationSet set)
{
    private readonly AnimationSet _set = set;
    private SpriteAnimation? _current;

    private float _timer;
    private int _frameIndex;

    public Sprite CurrentSprite => _current!.Frames[_frameIndex];

    public void Play(string name)
    {
        var anim = _set[name];

        if (_current == anim)
            return;

        _current = anim;
        _timer = 0f;
        _frameIndex = 0;
    }

    public void Update(float deltaTime)
    {
        if (_current == null)
            return;

        _timer += deltaTime;

        if (_timer >= _current.FrameDuration)
        {
            _timer -= _current.FrameDuration;
            _frameIndex++;

            if (_frameIndex >= _current.Frames.Count)
            {
                _frameIndex = _current.Looping ? 0 : _current.Frames.Count - 1;
            }
        }
    }
}
