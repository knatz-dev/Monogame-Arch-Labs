using Microsoft.Xna.Framework.Input;

namespace GameLabs.Core.Screens;

/// <summary>One keyboard and one player’s gamepad, sampled by the host once per update.</summary>
public readonly record struct ScreenInput(KeyboardState Keyboard, GamePadState GamePad,
    KeyboardState PreviousKeyboard, GamePadState PreviousGamePad)
{
    public ScreenInput Next(KeyboardState keyboard, GamePadState gamePad) =>
        new(keyboard, gamePad, Keyboard, GamePad);

    public bool Pressed(Keys key) => Keyboard.IsKeyDown(key) && PreviousKeyboard.IsKeyUp(key);

    public bool Pressed(Buttons button) =>
        GamePad.IsButtonDown(button) && PreviousGamePad.IsButtonUp(button);
}
