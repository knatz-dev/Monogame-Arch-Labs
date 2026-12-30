using ScreenChecks;
using GameLabs.Core.Screens;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

var manager = new ScreenManager();
var frame = new GameTime(TimeSpan.Zero, TimeSpan.FromMilliseconds(50));
var draws = new List<string>();
var play = new Probe("play", draws);
var pause = new Probe("pause", draws, true);
var input = default(ScreenInput).Next(new KeyboardState(Keys.Space), default);
Check(input.Pressed(Keys.Space) && !input.Next(input.Keyboard, default).Pressed(Keys.Space));

play.Action = () => manager.Push(pause);
manager.Push(play);
manager.Update(frame);
Check(play.Inputs == 1 && pause.Inputs == 0);
manager.Update(frame);
manager.Draw(frame);
Check(draws.SequenceEqual(["play", "pause"]) && play.Inputs == 1 && pause.Inputs == 1);
pause.Exit();
manager.Update(frame);
Check(Math.Abs(pause.Opacity - 0.5f) < 0.001f && play.Inputs == 1);
manager.Update(frame);
Check(pause.Removed && play.Inputs == 2);
manager.Update(frame, isActive: false);
Check(play.Inputs == 2);
manager.Push(new Probe("menu", draws));
manager.Update(frame);
manager.Update(frame);
draws.Clear();
manager.Draw(frame);
Check(draws.SequenceEqual(["menu"]));
manager.Clear();
Check(play.Removed);


static void Check(bool condition, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(condition))] string? expression = null)
{
    if (!condition)
    {
        throw new InvalidOperationException(expression);
    }
}
