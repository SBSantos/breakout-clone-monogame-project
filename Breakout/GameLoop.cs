using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Breakout.Manager;
using GameLib;

namespace Breakout;

public class GameLoop : Core
{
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
}
