using Godot;
using KingdomZombies.Application.Messages;

namespace KingdomZombies.Game.Hud;

/// <summary>Draws the player's body as seven blocks, each coloured by the health of that part.</summary>
public sealed partial class HealthPanel : Control
{
    // Head, thorax, stomach, left arm, right arm, left leg, right leg: the order of the body parts.
    private static readonly Rect2[] _blocks =
    [
        new(40f, 0f, 30f, 28f), new(30f, 32f, 50f, 44f), new(32f, 80f, 46f, 26f),
        new(84f, 34f, 18f, 62f), new(8f, 34f, 18f, 62f), new(58f, 110f, 22f, 62f), new(30f, 110f, 22f, 62f),
    ];

    private HealthData _health = new();

    public override void _Ready()
    {
        CustomMinimumSize = new Vector2(110f, 176f);
        MouseFilter = MouseFilterEnum.Ignore;
    }

    public void Show(HealthData health)
    {
        if (!ReferenceEquals(health, _health))
        {
            _health = health;
            QueueRedraw();
        }
    }

    public override void _Draw()
    {
        for (int part = 0; part < _blocks.Length && part < _health.Current.Count; part++)
        {
            float share = _health.Maximum[part] <= 0f ? 0f : _health.Current[part] / _health.Maximum[part];
            Color color = share <= 0f ? new Color(0.08f, 0.08f, 0.08f, 0.9f) : new Color(0.75f, 0.12f, 0.1f, 0.85f).Lerp(new Color(0.25f, 0.7f, 0.3f, 0.85f), share);
            DrawRect(_blocks[part], color);
            if (_health.Bleeding[part] > 0)
            {
                DrawRect(_blocks[part], new Color(1f, 0.1f, 0.1f), filled: false, width: _health.Bleeding[part] > 1 ? 4f : 2f);
            }

            if (_health.Fractured[part])
            {
                DrawLine(_blocks[part].Position, _blocks[part].End, new Color(1f, 0.9f, 0.3f), 2f);
            }
        }
    }
}
