using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Breakout.Objects.Entities;
using GameLib;
using GameLib.Scenes;
using GameLib.Graphics;

namespace Breakout.Manager;

public enum GameState
{
    Victory,
    Serving,
    Playing,
    Paused,
    Defeat
}

public class GameManager : Scene
{
    private Player _player;

    private Rectangle _roomBounds;

    private float _deltaT;

    private Tilemap _tilemap;

    private GameState _gameState;

    public override void Initialize()
    {
        base.Initialize();

        Core.ExitOnEscape = false;

        _roomBounds = Core.GraphicsDevice
                          .PresentationParameters
                          .Bounds;

        _roomBounds.Inflate(
            -_tilemap.TileWidth * 5,
            0f
        );

        InitializeGame();
    }

    private void InitializeGame()
    {
        Vector2 playerPos = new(
            _roomBounds.Width - _player.Paddle.Sprite.Width,
            _roomBounds.Height - (_tilemap.TileHeight * 2)
        );

        _player.Initialize(playerPos, 150f, 180f);

        _gameState = GameState.Serving;
    }

    public override void LoadContent()
    {
        TextureAtlas atlas = TextureAtlas.FromFile(
            Core.Content,
            "textures/atlas-definition.xml"
        );

        Sprite paddleSprite = atlas.CreateSprite("player-paddle");
        Sprite ballSprite = atlas.CreateSprite("player-ball");

        Paddle paddle = new(paddleSprite);
        Ball ball = new(ballSprite);

        _player = new(paddle, ball);

        _tilemap = Tilemap.FromFile(
            Core.Content,
            "textures/tilemap-definition.xml"
        );
    }

    public override void Update(GameTime gameTime)
    {
        _deltaT = (float)gameTime.ElapsedGameTime.TotalSeconds;

        _player.Update(_deltaT, ref _gameState);

        CheckCollisions();
    }

    public override void Draw(GameTime gameTime)
    {
        Core.GraphicsDevice.Clear(Color.Black);

        Core.SpriteBatch.Begin(samplerState: SamplerState.PointClamp);

        _tilemap.Draw(Core.SpriteBatch);
        _player.Draw();

        Core.SpriteBatch.End();
    }

    private void CheckCollisions()
    {
        Rectangle paddle = _player.Paddle.GetHitbox();
        Circle ball = _player.Ball.GetHitbox();

        bool overlapX, overlapY;

        // Paddle x Room
        if (paddle.Right > _roomBounds.Right)
        {
            if (_gameState == GameState.Serving)
            {
                _player.Ball.Position.X = _roomBounds.Right
                                            - (paddle.Width * 0.5f)
                                            - (_player.Ball.Sprite.Width * 0.5f);
            }

            _player.Paddle.Position.X = _roomBounds.Right - paddle.Width;
        }
        else if (paddle.Left < _roomBounds.Left)
        {
            if (_gameState == GameState.Serving)
            {
                _player.Ball.Position.X = _roomBounds.Left
                                            + (paddle.Width * 0.5f)
                                            - (_player.Ball.Sprite.Width * 0.5f);
            }

            _player.Paddle.Position.X = _roomBounds.Left;
        }

        // Ball x Room
        if (ball.Top < _roomBounds.Top)
        {
            _player.Ball.Ricochet(Vector2.UnitY);
        }

        if (ball.Right > _roomBounds.Right)
        {
            _player.Ball.Ricochet(-Vector2.UnitX);
        }
        else if (ball.Left < _roomBounds.Left)
        {
            _player.Ball.Ricochet(Vector2.UnitX);
        }

        // Ball x Paddle
        // It kinda does it's job, TODO: Improve later.
        overlapX = _player.Ball.Position.X > paddle.Left &&
                   _player.Ball.Position.X < paddle.Right;

        overlapY = _player.Ball.Position.Y > paddle.Top &&
                   _player.Ball.Position.Y < paddle.Bottom;

        if (_player.Ball.PreviousPosition.Y <= paddle.Top &&
            _player.Ball.Position.Y >= paddle.Top &&
            overlapX && _player.Ball.Velocity.Y > 0)
        {
            _player.Ball.Position.Y = paddle.Top - ball.Radius;
            _player.Ball.Ricochet(-Vector2.UnitY);
        }
        else if (_player.Ball.PreviousPosition.X <= paddle.Left &&
                 _player.Ball.Position.X >= paddle.Left &&
                 overlapY && _player.Ball.Velocity.X > 0)
        {
            _player.Ball.Position.X = paddle.Left - ball.Radius;
            _player.Ball.Ricochet(-Vector2.UnitX);
        }
        else if (_player.Ball.PreviousPosition.X >= paddle.Right &&
                 _player.Ball.Position.X <= paddle.Right &&
                 overlapY && _player.Ball.Velocity.X < 0)
        {
            _player.Ball.Position.X = paddle.Right + ball.Radius;
            _player.Ball.Ricochet(Vector2.UnitX);
        }
    }
}
