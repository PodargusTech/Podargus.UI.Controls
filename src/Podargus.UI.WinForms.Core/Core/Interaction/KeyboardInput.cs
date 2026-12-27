using System.Windows.Forms;

namespace Podargus.UI.WinForms.Core.Interaction;

/// <summary>
/// Shared helpers for custom-painted controls that consume navigation and activation keys.
/// </summary>
/// <remarks>
/// WinForms filters "bare" arrow, Home, End, PageUp, and PageDown keys out of a custom
/// <see cref="Control"/>'s key processing and routes them to focus management instead, so
/// they never reach <see cref="Control.OnKeyDown"/>. A control that navigates with those
/// keys must claim them by returning <c>true</c> from <see cref="Control.IsInputKey"/>.
/// These helpers keep the claimed key sets consistent across the suite.
/// </remarks>
internal static class KeyboardInput
{
    /// <summary>
    /// Returns true for the arrow, Home, End, PageUp, and PageDown keys that navigable
    /// controls consume to move a selection or focus highlight.
    /// </summary>
    /// <param name="keyData">The key data passed to <see cref="Control.IsInputKey"/>.</param>
    /// <returns>true when the key is a navigation key, ignoring modifier flags.</returns>
    public static bool IsNavigationKey(Keys keyData)
    {
        switch (keyData & Keys.KeyCode)
        {
            case Keys.Up:
            case Keys.Down:
            case Keys.Left:
            case Keys.Right:
            case Keys.Home:
            case Keys.End:
            case Keys.PageUp:
            case Keys.PageDown:
                return true;
            default:
                return false;
        }
    }

    /// <summary>
    /// Returns true for the Enter and Space activation keys that interactive controls
    /// consume to confirm or toggle the current item.
    /// </summary>
    /// <param name="keyData">The key data passed to <see cref="Control.IsInputKey"/>.</param>
    /// <returns>true when the key is an activation key, ignoring modifier flags.</returns>
    public static bool IsActivationKey(Keys keyData)
    {
        switch (keyData & Keys.KeyCode)
        {
            case Keys.Enter:
            case Keys.Space:
                return true;
            default:
                return false;
        }
    }

    /// <summary>
    /// Returns the key code of <paramref name="keyData"/> with modifier flags removed.
    /// </summary>
    /// <param name="keyData">The key data passed to <see cref="Control.IsInputKey"/>.</param>
    /// <returns>The bare key code.</returns>
    public static Keys KeyCode(Keys keyData)
    {
        return keyData & Keys.KeyCode;
    }
}
