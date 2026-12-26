using System.Windows.Forms;

namespace Podargus.UI.WinForms.Core.Accessibility;

/// <summary>
/// Shared helpers for producing consistent MSAA state flags.
/// </summary>
public static class AccessibleStateHelper
{
    public static AccessibleStates GetCommonStates(bool enabled, bool focused, bool pressed)
    {
        AccessibleStates states = AccessibleStates.None;
        if (!enabled)
        {
            states |= AccessibleStates.Unavailable;
        }
        else
        {
            states |= AccessibleStates.Focusable | AccessibleStates.Selectable;
        }
        if (focused) states |= AccessibleStates.Focused;
        if (pressed) states |= AccessibleStates.Pressed;
        return states;
    }
}
