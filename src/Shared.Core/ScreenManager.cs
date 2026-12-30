using Microsoft.Xna.Framework;

namespace GameLabs.Core.Screens;

public sealed class ScreenManager
{
    private readonly List<GameScreen> _screens = [];
    private readonly Queue<GameScreen> _pending = new();
    private bool _busy;

    /// <summary>Queue a screen for the start of the next update, including from callbacks.</summary>
    public void Push(GameScreen screen)
    {
        ArgumentNullException.ThrowIfNull(screen);
        if (screen.Attached)
        {
            throw new InvalidOperationException("Screen already belongs to a manager.");
        }

        screen.Attached = true;
        _pending.Enqueue(screen);
    }

    public void Update(GameTime time, ScreenInput input = default, bool isActive = true)
    {
        ArgumentNullException.ThrowIfNull(time);
        BeginPass();
        try
        {
            for (int remaining = _pending.Count; remaining > 0; remaining--)
            {
                GameScreen added = _pending.Dequeue();
                _screens.Add(added);
                added.OnAdded();
            }

            bool covered = false;
            for (int i = _screens.Count - 1; i >= 0; i--)
            {
                GameScreen screen = _screens[i];
                bool visible = !covered && !screen.Exiting;
                screen.Advance(time.ElapsedGameTime, visible);
                if (!visible && screen.Opacity == 0)
                {
                    if (screen.Exiting)
                    {
                        _screens.RemoveAt(i);
                        screen.Detach();
                    }

                    continue;
                }

                bool focused = isActive && visible;
                screen.Update(time, focused);
                if (focused && !screen.Exiting)
                {
                    screen.HandleInput(input);
                }

                isActive = false;
                covered |= visible && !screen.IsPopup;
            }
        }
        finally
        {
            _busy = false;
        }
    }

    public void Draw(GameTime time)
    {
        ArgumentNullException.ThrowIfNull(time);
        BeginPass();
        try
        {
            foreach (GameScreen screen in _screens)
            {
                if (screen.Opacity > 0)
                {
                    screen.Draw(time);
                }
            }
        }
        finally
        {
            _busy = false;
        }
    }

    /// <summary>Release loaded screens and discard queued additions during shutdown.</summary>
    public void Clear()
    {
        BeginPass();
        try
        {
            while (_screens.Count > 0)
            {
                GameScreen screen = _screens[^1];
                _screens.RemoveAt(_screens.Count - 1);
                screen.Detach();
            }

            while (_pending.TryDequeue(out GameScreen? pending))
            {
                pending.ResetAttachment();
            }
        }
        finally
        {
            _busy = false;
        }
    }

    private void BeginPass()
    {
        if (_busy)
        {
            throw new InvalidOperationException("Cannot nest screen manager passes.");
        }

        _busy = true;
    }
}

