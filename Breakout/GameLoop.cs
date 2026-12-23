using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Breakout.Manager;
using GameLib;

namespace Breakout;

public class GameLoop : Core
{
    // private bool _isResing;
    // private Matrix _scale;
    // // private int _virtualWidth = Globals.ScreenResolution.X;
    // // private int _virtualHeight = Globals.ScreenResolution.Y;
    // private Viewport _viewport;

    public GameLoop() : base("Breakout", 640, 480, false) {}

    protected override void Initialize()
    {
        base.Initialize();

        ExitOnEscape = true;

        ChangeScene(new GameManager());
    }

    protected override void LoadContent() { }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        base.Draw(gameTime);
    }

    // public void OnClientSizeChanged(object sender, EventArgs e)
    // {
    //     if (!_isResing && Window.ClientBounds.Width > 0 && Window.ClientBounds.Height > 0)
    //     {
    //         _isResing = true;
    //         UpdateScreenScaleMatrix();
    //         _isResing = false;
    //     }
    // }

    // public void UpdateScreenScaleMatrix()
    // {
    //     float screenWidth = GraphicsDevice.PresentationParameters.BackBufferWidth;
    //     float screenHeight = GraphicsDevice.PresentationParameters.BackBufferHeight;
    //
    //     if (screenWidth / Globals.ScreenResolution.X > screenHeight / Globals.ScreenResolution.Y)
    //     {
    //         float aspect = screenHeight / Globals.ScreenResolution.Y;
    //         _virtualWidth = (int)aspect * Globals.ScreenResolution.X;
    //         _virtualHeight = (int)screenHeight;
    //     }
    //     else
    //     {
    //         float aspect = screenWidth / Globals.ScreenResolution.X;
    //         _virtualWidth = (int)screenWidth;
    //         _virtualHeight = (int)aspect * Globals.ScreenResolution.Y;
    //     }
    //
    //     _scale = Matrix.CreateScale(_virtualWidth / Globals.ScreenResolution.X);
    //
    //     _viewport = new()
    //     {
    //         X = (int)(screenWidth / 2 - _virtualWidth / 2),
    //         Y = (int)(screenHeight / 2 - _virtualHeight / 2),
    //         Width = _virtualWidth,
    //         Height = _virtualHeight,
    //         MinDepth = 0,
    //         MaxDepth = 1
    //     };
    // }
}
