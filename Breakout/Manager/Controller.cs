using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using GameLib;
using GameLib.Input;

namespace Breakout.Manager;

public static class Controller
{
    private static KeyboardInfo Keyboard => Core.Input.Keyboard;
    private static GamePadInfo GamePad => Core.Input.GamePads[(int)PlayerIndex.One];

    public static bool MoveLeft()
    {
        return Keyboard.IsKeyDown(Keys.A) ||
               Keyboard.IsKeyDown(Keys.Left) ||
               GamePad.IsButtonDown(Buttons.DPadLeft) ||
               GamePad.IsButtonDown(Buttons.LeftThumbstickLeft);
    }

    public static bool MoveRight()
    {
        return Keyboard.IsKeyDown(Keys.D) ||
               Keyboard.IsKeyDown(Keys.Right) ||
               GamePad.IsButtonDown(Buttons.DPadRight) ||
               GamePad.IsButtonDown(Buttons.LeftThumbstickRight);
    }

    public static bool Serve()
    {
        return Keyboard.WasKeyJustPressed(Keys.Space) ||
               GamePad.WasButtonJustPressed(Buttons.A);
    }
}
