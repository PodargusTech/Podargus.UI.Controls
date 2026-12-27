using System;

namespace Podargus.UI.WinForms.Core.Interaction;

/// <summary>
/// Tracks common pointer/focus/disabled state transitions so controls share identical behavior.
/// </summary>
public sealed class ControlStateTracker
{
    public bool Hovered { get; private set; }

    public bool Pressed { get; private set; }

    public bool Focused { get; private set; }

    public bool IsEnabled { get; private set; } = true;

    public event EventHandler? StateChanged;

    public void SetHovered(bool value)
    {
        if (Hovered == value) return;
        Hovered = value;
        OnStateChanged();
    }

    public void SetPressed(bool value)
    {
        if (Pressed == value) return;
        Pressed = value;
        OnStateChanged();
    }

    public void SetFocused(bool value)
    {
        if (Focused == value) return;
        Focused = value;
        OnStateChanged();
    }

    public void SetEnabled(bool value)
    {
        if (IsEnabled == value) return;
        IsEnabled = value;
        if (!value) Pressed = false;
        OnStateChanged();
    }

    public void ResetTransient()
    {
        bool changed = Hovered || Pressed;
        Hovered = false;
        Pressed = false;
        if (changed) OnStateChanged();
    }

    private void OnStateChanged()
    {
        StateChanged?.Invoke(this, EventArgs.Empty);
    }
}
