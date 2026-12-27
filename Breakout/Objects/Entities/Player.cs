using System;
using Microsoft.Xna.Framework;
using Breakout.Manager;

namespace Breakout.Objects.Entities;

public class Player
{
    /// <summary>
    /// The player's paddle.
    /// </summary>
    public Paddle Paddle;

    /// <summary>
    /// The player's smol ball.
    /// </summary>
    public Ball Ball;

    /// <summary>
    /// The player's lives.
    /// </summary>
    public int Lives;

    /// <summary>
    /// Create a new Player object using a paddle and ball sprite sources.
    /// </summary>
    /// <param name="paddle">The paddle class.</param>
    /// <param name="ball">The ball class.</param>
    public Player(Paddle paddle, Ball ball)
    {
        Paddle = paddle;
        Ball = ball;
    }

    /// <summary>
    /// Initializes the Player.
    /// </summary>
    /// <param name="playerPos">The player initial position.</param>
    /// <param name="paddleSpeed">The player paddle speed to be set.</param>
    /// <param name="ballSpeed">The player ball speed to be set.</param>
    public void Initialize(
        Vector2 playerPos,
        float paddleSpeed,
        float ballSpeed
    )
    {
        Paddle.Position.X = playerPos.X + (Paddle.Sprite.Width * 0.5f);
        Paddle.Position.Y = playerPos.Y;

        Ball.Position.X = playerPos.X - (Ball.Sprite.Width * 0.5f)
                          + Paddle.Sprite.Width;
        Ball.Position.Y = playerPos.Y - Paddle.Sprite.Height;

        Paddle.Speed = paddleSpeed;
        Ball.Speed = ballSpeed;

        Lives = 3;
    }

    /// <summary>
    /// Updates the Player.
    /// </summary>
    /// <param name="dt">Delta Time.</param>
    /// <param name="gameState">A specific state of the game</param>
    public void Update(float dt, ref GameState gameState)
    {
        PlayerInput(dt, ref gameState);
        Ball.Update(dt, gameState);
    }

    /// <summary>
    /// Draws the player object. This being the paddle and ball.
    /// </summary>
    public void Draw()
    {
        Paddle.Draw();
        Ball.Draw();
    }

    /// <summary>
    /// Handles the input of the paddle object.
    /// </summary>
    /// <param name="dt">Delta Time</param>
    /// <param name="gameState">A specific state of the game</param>
    private void PlayerInput(float dt, ref GameState gameState)
    {
        if (Controller.MoveLeft())
        {
            Paddle.Position.X -= Paddle.Speed * dt;

            if (gameState == GameState.Serving)
            {
                Ball.Position.X -= Paddle.Speed * dt;
            }
        }
        else if (Controller.MoveRight())
        {
            Paddle.Position.X += Paddle.Speed * dt;

            if (gameState == GameState.Serving)
            {
                Ball.Position.X += Paddle.Speed * dt;
            }
        }

        if (Controller.Serve() && gameState == GameState.Serving)
        {
            gameState = GameState.Playing;
            RandomDirection();
        }
    }

    public void RandomDirection()
    {
        float minAngle = Paddle.IsMoving ? 15f : 30f;
        float maxAngle = Paddle.IsMoving ? 45f : 60f;

        float angle = minAngle +
                      (float)(Random.Shared.NextDouble() *
                      (maxAngle - minAngle));

        // Left or right
        int side = Random.Shared.Next(0, 2);

        if (side == 0) { side = -1; }
        else { side = 1;}

        angle *= side;

        float radians = MathHelper.ToRadians(angle);

        Vector2 direction = new(
                MathF.Sin(radians),
                -MathF.Cos(radians)
        );

        direction.Normalize();

        Ball.Velocity = direction * Ball.Speed;
    }
}
