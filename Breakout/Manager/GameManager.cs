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

        _player.Initialize(playerPos, 150f);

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

        _player.Update(_deltaT, _gameState);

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

        if (paddle.Right > _roomBounds.Right)
        {
            if (_gameState == GameState.Serving)
            {
                _player.Ball.Direction.X = _roomBounds.Right
                                            - (paddle.Width * 0.5f)
                                            - (_player.Ball.Sprite.Width * 0.5f);
            }

            _player.Paddle.Position.X = _roomBounds.Right - paddle.Width;
        }
        else if (paddle.Left < _roomBounds.Left)
        {
            if (_gameState == GameState.Serving)
            {
                _player.Ball.Direction.X = _roomBounds.Left
                                            + (paddle.Width * 0.5f)
                                            - (_player.Ball.Sprite.Width * 0.5f);
            }

            _player.Paddle.Position.X = _roomBounds.Left;
        }
    }
}
