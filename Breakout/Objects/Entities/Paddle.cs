using Microsoft.Xna.Framework;
using GameLib;
using GameLib.Graphics;

namespace Breakout.Objects.Entities;

public class Paddle : Entity
{
    /// <summary>
    /// The sprite source of this paddle.
    /// </summary>
    public Sprite Sprite;

    /// <summary>
    /// The paddle position.
    /// </summary>
    public Vector2 Position;

    /// <summary>
    /// Create a new paddle using a specific sprite.
    /// </summary>
    /// <param name="sprite">The paddle sprite source.</param>
    public Paddle(Sprite sprite)
    {
        Sprite = sprite;
    }

    /// <summary>
    /// Draws the paddle.
    /// </summary>
    public void Draw()
    {
        if (IsActive) Sprite.Draw(Core.SpriteBatch, Position);
    }

    /// <summary>
    /// Rectangle hitbox of this paddle.
    /// </summary>
    /// <returns>Returns a new Rectangle of this paddle.</returns>
    public Rectangle GetHitbox()
    {
        return new(
            (int)Position.X,
            (int)Position.Y,
            (int)Sprite.Width,
            (int)Sprite.Height
        );
    }
}
