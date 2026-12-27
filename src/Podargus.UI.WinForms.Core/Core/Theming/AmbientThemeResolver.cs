using System;
using System.Windows.Forms;
using DesignStyleValue = Podargus.UI.WinForms.Core.Theming.DesignStyle;
using GlobalThemeManager = Podargus.UI.WinForms.Theming.ThemeManager;
using GlobalThemeMode = Podargus.UI.WinForms.Theming.ThemeMode;
using ThemeModeValue = Podargus.UI.WinForms.Core.Theming.ThemeMode;

namespace Podargus.UI.WinForms.Core.Theming;

/// <summary>
/// Resolves theme precedence: local override, nearest ambient ancestor, global theme, then default.
/// </summary>
public static class AmbientThemeResolver
{
    /// <summary>
    /// Resolves the effective theme mode for a control.
    /// </summary>
    public static ThemeModeValue ResolveThemeMode(Control control, ThemeModeValue? localThemeMode)
    {
        if (control == null) throw new ArgumentNullException(nameof(control));
        if (localThemeMode.HasValue) return localThemeMode.Value;

        Control? current = control.Parent;
        while (current != null)
        {
            if (current is IAmbientThemeControl ambient && ambient.ThemeMode.HasValue)
                return ambient.ThemeMode.Value;
            current = current.Parent;
        }

        return GlobalThemeManager.Instance.CurrentMode == GlobalThemeMode.Dark
            ? ThemeModeValue.Dark
            : ThemeModeValue.Light;
    }

    /// <summary>
    /// Resolves the effective design preset for a control.
    /// </summary>
    public static DesignStyleValue ResolveDesignStyle(Control control, DesignStyleValue? localDesignStyle)
    {
        if (control == null) throw new ArgumentNullException(nameof(control));
        if (localDesignStyle.HasValue) return localDesignStyle.Value;

        Control? current = control.Parent;
        while (current != null)
        {
            if (current is IAmbientThemeControl ambient && ambient.DesignStyle.HasValue)
                return ambient.DesignStyle.Value;
            current = current.Parent;
        }

        return DesignStyleValue.DashboardPremium;
    }
}
