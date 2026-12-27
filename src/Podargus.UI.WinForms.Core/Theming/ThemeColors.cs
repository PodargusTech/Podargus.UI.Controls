using System;
using System.Drawing;

namespace Podargus.UI.WinForms.Theming;

/// <summary>
/// Convenience static accessors for common theme colors.
/// Use these in OnPaint/OnRender methods instead of string keys.
/// </summary>
public static class ThemeColors
{
    /// <summary>Primary surface/background color.</summary>
    public static Color Surface => ThemeManager.Instance.CurrentPalette[ThemeColorKeys.Surface];

    /// <summary>Surface color for hover state.</summary>
    public static Color SurfaceHover => ThemeManager.Instance.CurrentPalette[ThemeColorKeys.SurfaceHover];

    /// <summary>Surface color for pressed/active state.</summary>
    public static Color SurfacePressed => ThemeManager.Instance.CurrentPalette[ThemeColorKeys.SurfacePressed];

    /// <summary>Surface color for disabled state.</summary>
    public static Color SurfaceDisabled => ThemeManager.Instance.CurrentPalette[ThemeColorKeys.SurfaceDisabled];

    /// <summary>Elevated surface (cards, dropdowns, modals).</summary>
    public static Color SurfaceElevated => ThemeManager.Instance.CurrentPalette[ThemeColorKeys.SurfaceElevated];

    /// <summary>Main background color.</summary>
    public static Color Background => ThemeManager.Instance.CurrentPalette[ThemeColorKeys.Background];

    /// <summary>Secondary background (sidebars, panels).</summary>
    public static Color BackgroundSecondary => ThemeManager.Instance.CurrentPalette[ThemeColorKeys.BackgroundSecondary];

    /// <summary>Border color for default state.</summary>
    public static Color Border => ThemeManager.Instance.CurrentPalette[ThemeColorKeys.Border];

    /// <summary>Border color on hover.</summary>
    public static Color BorderHover => ThemeManager.Instance.CurrentPalette[ThemeColorKeys.BorderHover];

    /// <summary>Border color when focused.</summary>
    public static Color BorderFocus => ThemeManager.Instance.CurrentPalette[ThemeColorKeys.BorderFocus];

    /// <summary>Primary text color.</summary>
    public static Color TextPrimary => ThemeManager.Instance.CurrentPalette[ThemeColorKeys.TextPrimary];

    /// <summary>Secondary/muted text color.</summary>
    public static Color TextSecondary => ThemeManager.Instance.CurrentPalette[ThemeColorKeys.TextSecondary];

    /// <summary>Disabled text color.</summary>
    public static Color TextDisabled => ThemeManager.Instance.CurrentPalette[ThemeColorKeys.TextDisabled];

    /// <summary>Primary brand color.</summary>
    public static Color Primary => ThemeManager.Instance.CurrentPalette[ThemeColorKeys.Primary];

    /// <summary>Primary color on hover.</summary>
    public static Color PrimaryHover => ThemeManager.Instance.CurrentPalette[ThemeColorKeys.PrimaryHover];

    /// <summary>Primary color when pressed.</summary>
    public static Color PrimaryPressed => ThemeManager.Instance.CurrentPalette[ThemeColorKeys.PrimaryPressed];

    /// <summary>Text color on primary background.</summary>
    public static Color OnPrimary => ThemeManager.Instance.CurrentPalette[ThemeColorKeys.OnPrimary];

    /// <summary>Success/green color.</summary>
    public static Color Success => ThemeManager.Instance.CurrentPalette[ThemeColorKeys.Success];

    /// <summary>Warning/amber color.</summary>
    public static Color Warning => ThemeManager.Instance.CurrentPalette[ThemeColorKeys.Warning];

    /// <summary>Error/red color.</summary>
    public static Color Error => ThemeManager.Instance.CurrentPalette[ThemeColorKeys.Error];

    /// <summary>Focus ring color.</summary>
    public static Color FocusRing => ThemeManager.Instance.CurrentPalette[ThemeColorKeys.FocusRing];

    /// <summary>Shadow color for elevation.</summary>
    public static Color Shadow => ThemeManager.Instance.CurrentPalette[ThemeColorKeys.Shadow];

    /// <summary>Shadow color for hover elevation.</summary>
    public static Color ShadowHover => ThemeManager.Instance.CurrentPalette[ThemeColorKeys.ShadowHover];

    /// <summary>Selection highlight background.</summary>
    public static Color Selection => ThemeManager.Instance.CurrentPalette[ThemeColorKeys.Selection];

    /// <summary>Text color on selection background.</summary>
    public static Color SelectionText => ThemeManager.Instance.CurrentPalette[ThemeColorKeys.SelectionText];

    /// <summary>Divider/separator color.</summary>
    public static Color Divider => ThemeManager.Instance.CurrentPalette[ThemeColorKeys.Divider];

    /// <summary>
    /// Gets a color by key with a fallback.
    /// </summary>
    public static Color Get(string key, Color fallback = default)
    {
        return ThemeManager.Instance.CurrentPalette.TryGetValue(key, out var c) ? c : fallback;
    }

    /// <summary>
    /// Blends two theme colors with a ratio (0-1).
    /// </summary>
    public static Color Blend(string key1, string key2, float ratio)
    {
        var c1 = ThemeManager.Instance.CurrentPalette[key1];
        var c2 = ThemeManager.Instance.CurrentPalette[key2];
        return BlendColors(c1, c2, ratio);
    }

    /// <summary>
    /// Blends a theme color with a specific color.
    /// </summary>
    public static Color Blend(string key, Color color, float ratio)
    {
        var c1 = ThemeManager.Instance.CurrentPalette[key];
        return BlendColors(c1, color, ratio);
    }

    private static Color BlendColors(Color c1, Color c2, float ratio)
    {
        ratio = Compat.Clamp(ratio, 0f, 1f);
        float invRatio = 1f - ratio;
        int r = (int)(c1.R * invRatio + c2.R * ratio);
        int g = (int)(c1.G * invRatio + c2.G * ratio);
        int b = (int)(c1.B * invRatio + c2.B * ratio);
        int a = (int)(c1.A * invRatio + c2.A * ratio);
        return Color.FromArgb(a, r, g, b);
    }

    /// <summary>
    /// Creates a transparent version of a theme color.
    /// </summary>
    public static Color WithAlpha(string key, byte alpha)
    {
        var c = ThemeManager.Instance.CurrentPalette[key];
        return Color.FromArgb(alpha, c);
    }

    /// <summary>
    /// Creates a transparent version of a theme color.
    /// </summary>
    public static Color WithAlpha(Color color, byte alpha)
    {
        return Color.FromArgb(alpha, color);
    }
}
