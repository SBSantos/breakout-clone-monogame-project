using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Breakout.Objects.Entities;
using GameLib;
using GameLib.Scenes;
using GameLib.Graphics;

namespace Breakout.Manager;

enum GameState
{
    Victory,
    Playing,
    Defeat
}

public class GameManager : Scene
{
    private Player _player;

    private Rectangle _roomBounds;

    private float _deltaT;

    private Tilemap _tilemap;

    public override void Initialize()
    {
        base.Initialize();

        Core.ExitOnEscape = false;

        Rectangle screenBounds = Core.GraphicsDevice
                                     .PresentationParameters
                                     .Bounds;

        _roomBounds = new(
            (int)_tilemap.TileWidth,
            (int)_tilemap.TileHeight,
            screenBounds.Width - ((int)_tilemap.TileWidth * 2),
            screenBounds.Height - ((int)_tilemap.TileWidth * 2)
        );

        InitializeGame();
    }

    private void InitializeGame()
    {
        _player.Initialize(_roomBounds, 150f);
    }

    public override void LoadContent()
    {
        TextureAtlas atlas = TextureAtlas.FromFile(Core.Content, "textures/atlas-definition.xml");

        Sprite paddleSprite = atlas.CreateSprite("player-paddle");
        Sprite ballSprite = atlas.CreateSprite("player-ball");

        Paddle paddle = new(paddleSprite);
        Ball ball = new(ballSprite);

        _player = new(paddle, ball);

        _tilemap = Tilemap.FromFile(Core.Content, "textures/tilemap-definition.xml");
    }

    public override void Update(GameTime gameTime)
    {
        _deltaT = (float)gameTime.ElapsedGameTime.TotalSeconds;

        _player.Update(_deltaT);
    }

    public override void Draw(GameTime gameTime)
    {
        Core.GraphicsDevice.Clear(Color.Black);

        Core.SpriteBatch.Begin(samplerState: SamplerState.PointClamp);

        _tilemap.Draw(Core.SpriteBatch);
        _player.Draw();

        Core.SpriteBatch.End();
    }
}
