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
    /// <param name="roomBounds">The player initial position based on the room.</param>
    /// <param name="playerSpeed">The player speed to be set, both paddle and ball.</param>
    public void Initialize(
        Rectangle roomBounds,
        float playerSpeed
    )
    {
        float paddleX = (roomBounds.Width * 0.5f) - (Paddle.Sprite.Width * 0.5f);
        float paddleY = roomBounds.Height * 0.8f;

        float ballX = (roomBounds.Width * 0.5f) - (Ball.Sprite.Width * 0.5f);
        float ballY = (roomBounds.Height * 0.8f) - Paddle.Sprite.Height;

        Paddle.Position.X = paddleX;
        Paddle.Position.Y = paddleY;

        Ball.Direction.X = ballX;
        Ball.Direction.Y = ballY;

        Speed = playerSpeed;

        Lives = 3;
    }

    /// <summary>
    /// Updates the Player.
    /// </summary>
    /// <param name="dt">Delta Time.</param>
    public void Update(float dt)
    {
        PlayerInput(dt);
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
    private void PlayerInput(float dt)
    {
        // No space key pressed yet to release the ball.
        if (Controller.MoveLeft())
        {
            Paddle.Position.X -= Speed * dt;
            Ball.Direction.X -= Speed * dt;
        }
        else if (Controller.MoveRight())
        {
            Paddle.Position.X += Speed * dt;
            Ball.Direction.X += Speed * dt;
        }
    }
}
