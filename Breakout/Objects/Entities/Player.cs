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
    /// The player's speed that affect the paddle and ball.
    /// </summary>
    public float Speed;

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
    /// <param name="playerSpeed">The player speed to be set, both paddle and ball.</param>
    public void Initialize(
        Vector2 playerPos,
        float playerSpeed
    )
    {
        Paddle.Position.X = playerPos.X + (Paddle.Sprite.Width * 0.5f);
        Paddle.Position.Y = playerPos.Y;

        Ball.Direction.X = playerPos.X - (Ball.Sprite.Width * 0.5f) + Paddle.Sprite.Width;
        Ball.Direction.Y = playerPos.Y - Paddle.Sprite.Height;

        Speed = playerSpeed;

        Lives = 3;
    }

    /// <summary>
    /// Updates the Player.
    /// </summary>
    /// <param name="dt">Delta Time.</param>
    /// <param name="gameState">A specific state of the game</param>
    public void Update(float dt, GameState gameState)
    {
        PlayerInput(dt, gameState);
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
    private void PlayerInput(float dt, GameState gameState)
    {
        // No space key pressed yet to release the ball.
        if (Controller.MoveLeft())
        {
            Paddle.Position.X -= Speed * dt;

            if (gameState == GameState.Serving)
            {
                Ball.Direction.X -= Speed * dt;
            }
        }
        else if (Controller.MoveRight())
        {
            Paddle.Position.X += Speed * dt;

            if (gameState == GameState.Serving)
            {
                Ball.Direction.X += Speed * dt;
            }
        }
    }
}
