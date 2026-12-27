using Microsoft.Xna.Framework;
using GameLib;
using GameLib.Graphics;
using Breakout.Manager;

namespace Breakout.Objects.Entities;

public class Ball : Entity
{
    /// <summary>
    /// The sprite source of this ball.
    /// </summary>
    public Sprite Sprite;

    /// <summary>
    /// The ball position.
    /// </summary>
    public Vector2 Position;

    /// <summary>
    /// The previous position of the ball before it's last movement.
    /// </summary>
    public Vector2 PreviousPosition;

    /// <summary>
    /// The ball velocity.
    /// </summary>
    public Vector2 Velocity;

    /// <summary>
    /// The ball speed to be set.
    /// </summary>
    public float Speed;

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

    public void Update(float dt, GameState gameState)
    {
        PreviousPosition = Position;
        if (gameState == GameState.Playing)
        {
            Position += Velocity * dt;
        }
    }

    public void Draw()
    {
        Sprite.Draw(Core.SpriteBatch, Position);
    }

    public Circle GetHitbox()
    {
        return new(
            (int)(Position.X + (Sprite.Width * 0.5f)),
            (int)(Position.Y + (Sprite.Height * 0.5f)),
            (int)(Sprite.Width * 0.5f)
        );
    }

    public void Ricochet(Vector2 normal)
    {
        Vector2 newPos = Position;

        if (normal.X != 0)
        {
            newPos.X += normal.X * (Sprite.Width * 0.1f);
        }

        if (normal.Y != 0)
        {
            newPos.Y += normal.Y * (Sprite.Height * 0.1f);
        }

        Position = newPos;

        normal.Normalize();

        Velocity = Vector2.Reflect(Velocity, normal);
    }
}
