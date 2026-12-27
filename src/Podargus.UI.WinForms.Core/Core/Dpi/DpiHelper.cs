using System;
using System.Windows.Forms;

namespace Podargus.UI.WinForms.Core.Dpi;

/// <summary>
/// DPI scaling helpers based on logical 96-DPI units.
/// </summary>
public static class DpiHelper
{
    public const float BaseDpi = 96f;

    public static float GetScale(Control control)
    {
        if (control == null) throw new ArgumentNullException(nameof(control));
        int dpi = control.DeviceDpi;
        return dpi > 0 ? dpi / BaseDpi : 1f;
    }

    public static int Scale(Control control, int logicalPixels)
    {
        return (int)Math.Round(logicalPixels * GetScale(control));
    }

    public static float Scale(Control control, float logicalPixels)
    {
        return logicalPixels * GetScale(control);
    }
}
