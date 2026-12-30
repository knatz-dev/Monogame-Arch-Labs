using GameLabs.Core.Screens;
using Microsoft.Xna.Framework;

namespace ScreenChecks;

internal sealed class Probe : GameScreen
{
    private readonly string _name;
    private readonly List<string> _draws;

    internal Probe(string name, List<string> draws, bool popup = false)
    {
        _name = name;
        _draws = draws;
        IsPopup = popup;
        TransitionOff = TimeSpan.FromMilliseconds(100);
    }

    internal int Inputs { get; private set; }
    internal bool Removed { get; private set; }
    internal Action? Action { get; set; }

    protected override void HandleInput(ScreenInput input)
    {
        Inputs++;
        Action?.Invoke();
        Action = null;
    }

    protected override void Update(GameTime time, bool hasFocus) { }
    protected override void Draw(GameTime time) => _draws.Add(_name);
    protected override void OnRemoved() => Removed = true;
}

