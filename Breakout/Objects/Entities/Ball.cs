using Microsoft.Xna.Framework;
using GameLib;
using GameLib.Graphics;

namespace Breakout.Objects.Entities;

public class Ball : Entity
{
    /// <summary>
    /// The sprite source of this ball.
    /// </summary>
    public Sprite Sprite;

    /// <summary>
    /// The direction of this ball.
    /// </summary>
    public Vector2 Direction;

    /// <summary>
    /// The rotation speed value.
    /// </summary>
    public float RotationSpeed;

    /// <summary>
    /// Create a new Ball using a specified sprite.
    /// </summary>
    /// <param name="sprite">The sprite to use.</param>
    public Ball(Sprite sprite)
    {
        Sprite = sprite;
    }

    public void Draw()
    {
        Sprite.Draw(Core.SpriteBatch, Direction);
    }

    public Circle GetHitbox()
    {
        return new(
            (int)(Direction.X + (Sprite.Width * 0.5f)),
            (int)(Direction.Y + (Sprite.Height * 0.5f)),
            (int)(Sprite.Width * 0.5f)
        );
    }
}
