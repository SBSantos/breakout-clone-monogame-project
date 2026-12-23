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

    // public void Update()
    // {
    //     if (Run)
    //     {
    //         MoveSpeed = 160f;
    //         RotationSpeed += 0.3f;
    //         Position.X += Direction.X * MoveSpeed * Globals.Time;
    //         Position.Y -= Direction.Y * MoveSpeed * Globals.Time;
    //     }
    //     else
    //     {
    //         MoveSpeed = 300f;
    //         if (InputManager.IsKeyDown(Keys.D) || InputManager.IsKeyDown(Keys.Right)) { Position.X += MoveSpeed * Globals.Time; }
    //         if (InputManager.IsKeyDown(Keys.A) || InputManager.IsKeyDown(Keys.Left)) { Position.X -= MoveSpeed * Globals.Time; }
    //
    //         Position = Vector2.Clamp(Position, new Vector2(LeftSideWall - Texture.Width / 2, 0), new Vector2(RightSideWall - 48, (Globals.ScreenResolution.Y / 2) * 1.7f));
    //     }
    //
    //     CheckWallCollision();
    // }
    //
    // public void ResetBallDirection(Vector2 p)
    // {
    //     Random r = new();
    //     Position = p;
    //
    //     do
    //     {
    //         Direction.X = r.Next(2) == 0 ? 0.8f : -0.8f;
    //     } while (Direction.X == 0);
    //
    //     Direction.Y = 1;
    // }
    //
    // public void CheckWallCollision()
    // {
    //     var newRect = CalculateBound(Position);
    //     if (newRect.Right >= RightSideWall || newRect.Left <= LeftSideWall)
    //     {
    //         _soundManager[0].PlaySound(); ;
    //         Direction.X = -Direction.X;
    //     }
    //     if (Position.Y < -32)
    //     {
    //         Direction.Y = -Direction.Y;
    //     }
    //
    // }
    //
    // public Rectangle CalculateBound(Vector2 pos)
    // {
    //     return new Rectangle((int)(pos.X + Texture.Width - OFFSET / 2), (int)(pos.Y + Texture.Height - OFFSET / 2), OFFSET, OFFSET);
    // }
    //
    // public bool CheckBallOutsideOfTheScreen()
    // {
    //     if (Position.Y > Globals.ScreenResolution.Y) 
    //     {
    //         Lives--;
    //         _soundManager[1].PlaySound();
    //         return true;
    //     }
    //     return false;
    // }
    //
    // public bool CheckDefeat(GameManager gameManager)
    // {
    //     if (Lives < 0) 
    //     { 
    //         return gameManager.Defeat = true;
    //     }
    //     return false;
    // }
    //
    // public void FirstPaddleSound(Paddle paddle)
    // {
    //     if (paddle.Playing && Run) { paddle.SoundManager.PlaySound(); paddle.Playing = false; }
    // }
}
