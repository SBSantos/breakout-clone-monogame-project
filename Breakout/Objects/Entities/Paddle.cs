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

    // public void CheckPaddleBallCollision(Ball ball)
    // {
    //     var newRect = ball.CalculateBound(ball.Position);
    //     if (newRect.Intersects(HitboxRectangle))
    //     {
    //         SoundManager.PlaySound();
    //         ball.Direction.Y = -ball.Direction.Y;
    //     }
    // }

    // public override void Draw()
    // {
    //     base.Draw();
    //
    //     // Paddle hitbox.
    //     //var Texture = new Texture2D(Globals.GraphicsDevice, 1, 1);
    //     //Texture.SetData([new Color(Color.Red, 0.1f)]);
    //     //Globals.SpriteBatch.Draw(Texture, HitboxRectangle, null, Color.White, 0f, Vector2.Zero, SpriteEffects.None, 0.2f);
    // }

    // public override void Update()
    // {
    //     if (InputManager.IsKeyDown(Keys.A) || InputManager.IsKeyDown(Keys.Left))
    //     { 
    //         Position.X -= Speed * Globals.Time;
    //     }
    //     if (InputManager.IsKeyDown(Keys.D) || InputManager.IsKeyDown(Keys.Right))
    //     { 
    //         Position.X += Speed * Globals.Time; 
    //     }
    //
    //     Position = Vector2.Clamp(Position, new Vector2(LeftSideWall, 0), new(RightSideWall - Texture.Width, (Globals.ScreenResolution.Y / 2) * 1.7f));
    // }
}
