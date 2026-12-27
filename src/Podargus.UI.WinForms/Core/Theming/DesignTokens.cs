using System;
using System.Drawing;
using Podargus.UI.WinForms.Theming;

namespace Podargus.UI.WinForms.Core.Theming;

/// <summary>
/// Immutable semantic tokens resolved for a specific <see cref="ThemeMode"/> and <see cref="DesignStyle"/>.
/// Controls should consume these roles instead of hardcoding RGB tables.
/// </summary>
public sealed class DesignTokens
{
    private readonly ThemePalette _palette;

    internal DesignTokens(
        ThemeMode theme,
        DesignStyle style,
        ThemePalette palette,
        Color trackOff,
        Color trackOffHover,
        Color thumb,
        Color thumbDisabled,
        int cornerRadius,
        int smallCornerRadius,
        bool useGlow,
        int animationDurationMs,
        Color panelBackground,
        Color panelHeaderHover,
        Color panelBorder,
        Color panelPrimaryText,
        Color panelSecondaryText,
        Color overlaySurface,
        ProgressTokens progress,
        NavigationTokens navigation)
    {
        Theme = theme;
        Style = style;
        _palette = palette;
        TrackOff = trackOff;
        TrackOffHover = trackOffHover;
        Thumb = thumb;
        ThumbDisabled = thumbDisabled;
        CornerRadius = cornerRadius;
        SmallCornerRadius = smallCornerRadius;
        UseGlow = useGlow;
        AnimationDurationMs = animationDurationMs;
        PanelBackground = panelBackground;
        PanelHeaderHover = panelHeaderHover;
        PanelBorder = panelBorder;
        PanelPrimaryText = panelPrimaryText;
        PanelSecondaryText = panelSecondaryText;
        OverlaySurface = overlaySurface;
        Progress = progress;
        Navigation = navigation;
    }

    public ThemeMode Theme { get; }

    public DesignStyle Style { get; }

    public ThemePalette Palette => _palette;

    public Color Surface => Get(ThemeColorKeys.Surface);

    public Color SurfaceHover => Get(ThemeColorKeys.SurfaceHover);

    public Color SurfacePressed => Get(ThemeColorKeys.SurfacePressed);

    public Color SurfaceDisabled => Get(ThemeColorKeys.SurfaceDisabled);

    public Color SurfaceElevated => Get(ThemeColorKeys.SurfaceElevated);

    public Color Background => Get(ThemeColorKeys.Background);

    public Color BackgroundSecondary => Get(ThemeColorKeys.BackgroundSecondary);

    public Color BackgroundTertiary => Get(ThemeColorKeys.BackgroundTertiary);

    public Color Border => Get(ThemeColorKeys.Border);

    public Color BorderHover => Get(ThemeColorKeys.BorderHover);

    public Color BorderFocus => Get(ThemeColorKeys.BorderFocus);

    public Color BorderDisabled => Get(ThemeColorKeys.BorderDisabled);

    public Color TextPrimary => Get(ThemeColorKeys.TextPrimary);

    public Color TextSecondary => Get(ThemeColorKeys.TextSecondary);

    public Color TextDisabled => Get(ThemeColorKeys.TextDisabled);

    public Color TextOnPrimary => Get(ThemeColorKeys.TextOnPrimary);

    public Color TextOnSurface => Get(ThemeColorKeys.TextOnSurface);

    public Color Primary => Get(ThemeColorKeys.Primary);

    public Color PrimaryHover => Get(ThemeColorKeys.PrimaryHover);

    public Color PrimaryPressed => Get(ThemeColorKeys.PrimaryPressed);

    public Color PrimaryDisabled => Get(ThemeColorKeys.PrimaryDisabled);

    public Color OnPrimary => Get(ThemeColorKeys.OnPrimary);

    public Color Secondary => Get(ThemeColorKeys.Secondary);

    public Color SecondaryHover => Get(ThemeColorKeys.SecondaryHover);

    public Color Success => Get(ThemeColorKeys.Success);

    public Color Warning => Get(ThemeColorKeys.Warning);

    public Color Error => Get(ThemeColorKeys.Error);

    public Color Info => Get(ThemeColorKeys.Info);

    public Color Shadow => Get(ThemeColorKeys.Shadow);

    public Color FocusRing => Get(ThemeColorKeys.FocusRing);

    public Color Selection => Get(ThemeColorKeys.Selection);

    public Color SelectionText => Get(ThemeColorKeys.SelectionText);

    public Color ScrollbarTrack => Get(ThemeColorKeys.ScrollbarTrack);

    public Color ScrollbarThumb => Get(ThemeColorKeys.ScrollbarThumb);

    public Color TrackOff { get; }

    public Color TrackOffHover { get; }

    public Color Thumb { get; }

    public Color ThumbDisabled { get; }

    public int CornerRadius { get; }

    public int SmallCornerRadius { get; }

    public bool UseGlow { get; }

    public int AnimationDurationMs { get; }

    public Color PanelBackground { get; }

    public Color PanelHeaderHover { get; }

    public Color PanelBorder { get; }

    public Color PanelPrimaryText { get; }

    public Color PanelSecondaryText { get; }

    public Color OverlaySurface { get; }

    public ProgressTokens Progress { get; }

    public NavigationTokens Navigation { get; }

    private Color Get(string key)
    {
        return _palette.TryGetValue(key, out var color) ? color : Color.Magenta;
    }
}
