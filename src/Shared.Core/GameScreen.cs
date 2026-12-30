using Microsoft.Xna.Framework;

namespace GameLabs.Core.Screens;

public abstract class GameScreen
{
    internal bool Attached { get; set; }
    internal bool Exiting { get; private set; }

    public bool IsPopup { get; protected init; }
    public TimeSpan TransitionOn { get; protected init; }
    public TimeSpan TransitionOff { get; protected init; }
    public float Opacity { get; private set; }

    /// <summary>Begin leaving on the next update. Removal follows the fade.</summary>
    public void Exit() => Exiting = true;

    protected internal virtual void OnAdded() { }
    protected internal virtual void OnRemoved() { }
    protected internal virtual void HandleInput(ScreenInput input) { }

    /// <summary>Called while visible. Gate gameplay simulation on hasFocus.</summary>
    protected internal abstract void Update(GameTime time, bool hasFocus);
    protected internal abstract void Draw(GameTime time);

    internal void Advance(TimeSpan elapsed, bool visible)
    {
        TimeSpan duration = visible ? TransitionOn : TransitionOff;
        float step = duration <= TimeSpan.Zero ? 1f : (float)(elapsed / duration);
        Opacity = Math.Clamp(Opacity + (visible ? step : -step), 0f, 1f);
    }

    internal void ResetAttachment()
    {
        Attached = false;
        Exiting = false;
        Opacity = 0;
    }

    internal void Detach()
    {
        ResetAttachment();
        OnRemoved();
    }
}

