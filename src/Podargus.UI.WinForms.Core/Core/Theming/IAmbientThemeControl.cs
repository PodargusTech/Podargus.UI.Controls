using DesignStyleValue = Podargus.UI.WinForms.Core.Theming.DesignStyle;
using ThemeModeValue = Podargus.UI.WinForms.Core.Theming.ThemeMode;

namespace Podargus.UI.WinForms.Core.Theming;

/// <summary>
/// Implemented by themed controls so descendants can inherit local theme overrides.
/// </summary>
public interface IAmbientThemeControl
{
    /// <summary>
    /// Gets the local theme override, or null when the control inherits its theme.
    /// </summary>
    ThemeModeValue? ThemeMode { get; }

    /// <summary>
    /// Gets the local design preset override, or null when the control inherits its preset.
    /// </summary>
    DesignStyleValue? DesignStyle { get; }
}
