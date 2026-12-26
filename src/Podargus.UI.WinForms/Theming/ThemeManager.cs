using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.Win32;

namespace Podargus.UI.WinForms.Theming;

/// <summary>
/// Centralized theme manager providing global theme state, runtime switching,
/// and automatic control updates. Implements singleton pattern for app-wide access.
/// </summary>
public sealed class ThemeManager : INotifyPropertyChanged
{
    private static readonly Lazy<ThemeManager> _instance = new Lazy<ThemeManager>(() => new ThemeManager());
    private ThemePalette _currentPalette;
    private ThemeMode _currentMode = ThemeMode.Light;
    private HighContrastMode _highContrastMode = HighContrastMode.Off;
    private readonly HashSet<IThemableControl> _registeredControls = new HashSet<IThemableControl>();
    private readonly object _lock = new object();

    private ThemeManager()
    {
        _currentPalette = ThemePresets.Light;
        SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;
    }

    /// <summary>
    /// Singleton instance.
    /// </summary>
    public static ThemeManager Instance => _instance.Value;

    /// <summary>
    /// Current theme mode (Light/Dark).
    /// </summary>
    public ThemeMode CurrentMode
    {
        get => _currentMode;
        set
        {
            if (_currentMode == value) return;
            _currentMode = value;
            _currentPalette = value == ThemeMode.Dark ? ThemePresets.Dark : ThemePresets.Light;
            ApplyHighContrastIfEnabled();
            OnPropertyChanged();
            NotifyControls();
        }
    }

    /// <summary>
    /// Current high contrast mode.
    /// </summary>
    public HighContrastMode HighContrastMode
    {
        get => _highContrastMode;
        set
        {
            if (_highContrastMode == value) return;
            _highContrastMode = value;
            ApplyHighContrastIfEnabled();
            OnPropertyChanged(nameof(HighContrastMode));
            NotifyControls();
        }
    }

    /// <summary>
    /// Current active color palette.
    /// </summary>
    public ThemePalette CurrentPalette => _currentPalette;

    /// <summary>
    /// Sets a completely custom palette (bypasses Light/Dark presets).
    /// </summary>
    public void SetCustomPalette(ThemePalette palette)
    {
        lock (_lock)
        {
            _currentPalette = palette;
            _currentMode = ThemeMode.Custom;
            OnPropertyChanged(nameof(CurrentMode));
            OnPropertyChanged(nameof(CurrentPalette));
            NotifyControls();
        }
    }

    /// <summary>
    /// Registers a themable control for automatic updates.
    /// </summary>
    public void Register(IThemableControl control)
    {
        lock (_lock)
        {
            _registeredControls.Add(control);
            control.ApplyTheme(_currentPalette);
        }
    }

    /// <summary>
    /// Unregisters a control.
    /// </summary>
    public void Unregister(IThemableControl control)
    {
        lock (_lock)
        {
            _registeredControls.Remove(control);
        }
    }

    /// <summary>
    /// Notifies all registered controls of theme change.
    /// </summary>
    public void NotifyControls()
    {
        lock (_lock)
        {
            foreach (var control in _registeredControls.ToList())
            {
                try
                {
                    if (!control.IsDisposed)
                    {
                        control.ApplyTheme(_currentPalette);
                    }
                    else
                    {
                        _registeredControls.Remove(control);
                    }
                }
                catch
                {
                    // Ignore individual control errors
                }
            }
        }
    }

    /// <summary>
    /// Forces all registered controls to repaint.
    /// </summary>
    public void InvalidateAll()
    {
        lock (_lock)
        {
            foreach (var control in _registeredControls)
            {
                try
                {
                    if (!control.IsDisposed && control is Control c)
                    {
                        c.Invalidate();
                    }
                }
                catch { }
            }
        }
    }

    private void ApplyHighContrastIfEnabled()
    {
        if (_highContrastMode != HighContrastMode.Off)
        {
            _currentPalette = _highContrastMode == HighContrastMode.WhiteOnBlack
                ? ThemePresets.HighContrastWhiteOnBlack
                : ThemePresets.HighContrastBlackOnWhite;
        }
        else
        {
            _currentPalette = _currentMode == ThemeMode.Dark ? ThemePresets.Dark : ThemePresets.Light;
        }
    }

    private void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
    {
        if (e.Category == UserPreferenceCategory.VisualStyle || e.Category == UserPreferenceCategory.Accessibility)
        {
            // Optionally auto-detect OS theme/high contrast
            // For now, just notify - app can decide to auto-switch
            OnPropertyChanged(nameof(CurrentMode));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

/// <summary>
/// Theme mode enumeration.
/// </summary>
public enum ThemeMode
{
    Light,
    Dark,
    Custom
}

/// <summary>
/// High contrast accessibility modes.
/// </summary>
public enum HighContrastMode
{
    Off,
    WhiteOnBlack,
    BlackOnWhite
}

/// <summary>
/// Interface for controls that can receive theme updates.
/// </summary>
public interface IThemableControl
{
    bool IsDisposed { get; }
    void ApplyTheme(ThemePalette palette);
}

/// <summary>
/// Preset theme palettes.
/// </summary>
public static class ThemePresets
{
    public static readonly ThemePalette Light = CreateLightPalette();
    public static readonly ThemePalette Dark = CreateDarkPalette();
    public static readonly ThemePalette HighContrastWhiteOnBlack = CreateHighContrastWhiteOnBlack();
    public static readonly ThemePalette HighContrastBlackOnWhite = CreateHighContrastBlackOnWhite();

    private static ThemePalette CreateLightPalette()
    {
        var b = ThemePalette.CreateBuilder();

        // Surfaces
        b.Set(ThemeColorKeys.Surface, "#FFFFFF")
         .Set(ThemeColorKeys.SurfaceHover, "#F3F4F6")
         .Set(ThemeColorKeys.SurfacePressed, "#E5E7EB")
         .Set(ThemeColorKeys.SurfaceDisabled, "#F9FAFB")
         .Set(ThemeColorKeys.SurfaceElevated, "#FFFFFF");

        // Backgrounds
        b.Set(ThemeColorKeys.Background, "#F8FAFC")
         .Set(ThemeColorKeys.BackgroundSecondary, "#F1F5F9")
         .Set(ThemeColorKeys.BackgroundTertiary, "#E2E8F0");

        // Borders
        b.Set(ThemeColorKeys.Border, "#D1D5DB")
         .Set(ThemeColorKeys.BorderHover, "#9CA3AF")
         .Set(ThemeColorKeys.BorderFocus, "#3B82F6")
         .Set(ThemeColorKeys.BorderDisabled, "#E5E7EB");

        // Text
        b.Set(ThemeColorKeys.TextPrimary, "#111827")
         .Set(ThemeColorKeys.TextSecondary, "#4B5563")
         .Set(ThemeColorKeys.TextDisabled, "#9CA3AF")
         .Set(ThemeColorKeys.TextOnPrimary, "#FFFFFF")
         .Set(ThemeColorKeys.TextOnSurface, "#1F2937");

        // Primary
        b.Set(ThemeColorKeys.Primary, "#2563EB")
         .Set(ThemeColorKeys.PrimaryHover, "#1D4ED8")
         .Set(ThemeColorKeys.PrimaryPressed, "#1E40AF")
         .Set(ThemeColorKeys.PrimaryDisabled, "#93C5FD")
         .Set(ThemeColorKeys.OnPrimary, "#FFFFFF");

        // Secondary
        b.Set(ThemeColorKeys.Secondary, "#6366F1")
         .Set(ThemeColorKeys.SecondaryHover, "#4F46E5");

        // State
        b.Set(ThemeColorKeys.Success, "#10B981")
         .Set(ThemeColorKeys.Warning, "#F59E0B")
         .Set(ThemeColorKeys.Error, "#EF4444")
         .Set(ThemeColorKeys.Info, "#3B82F6");

        // Shadows
        b.Set(ThemeColorKeys.Shadow, "#0000001A")
         .Set(ThemeColorKeys.ShadowHover, "#00000033")
         .Set(ThemeColorKeys.ShadowPressed, "#0000004D");

        // Focus
        b.Set(ThemeColorKeys.FocusRing, "#3B82F6")
         .Set(ThemeColorKeys.FocusRingOffset, "#FFFFFF");

        // Scrollbar
        b.Set(ThemeColorKeys.ScrollbarTrack, "#F3F4F6")
         .Set(ThemeColorKeys.ScrollbarThumb, "#D1D5DB")
         .Set(ThemeColorKeys.ScrollbarThumbHover, "#9CA3AF");

        // Selection
        b.Set(ThemeColorKeys.Selection, "#DBEAFE")
         .Set(ThemeColorKeys.SelectionText, "#1E40AF");

        // Divider
        b.Set(ThemeColorKeys.Divider, "#E5E7EB");

        // Tooltip
        b.Set(ThemeColorKeys.TooltipBg, "#1F2937")
         .Set(ThemeColorKeys.TooltipText, "#FFFFFF");

        // Overlay/Modal
        b.Set(ThemeColorKeys.Overlay, "#00000080")
         .Set(ThemeColorKeys.ModalBg, "#FFFFFF");

        // Skeleton
        b.Set(ThemeColorKeys.Skeleton, "#E5E7EB")
         .Set(ThemeColorKeys.SkeletonHighlight, "#F3F4F6");

        return b.Build();
    }

    private static ThemePalette CreateDarkPalette()
    {
        var b = ThemePalette.CreateBuilder();

        // Surfaces
        b.Set(ThemeColorKeys.Surface, "#1F2937")
         .Set(ThemeColorKeys.SurfaceHover, "#374151")
         .Set(ThemeColorKeys.SurfacePressed, "#4B5563")
         .Set(ThemeColorKeys.SurfaceDisabled, "#111827")
         .Set(ThemeColorKeys.SurfaceElevated, "#374151");

        // Backgrounds
        b.Set(ThemeColorKeys.Background, "#0F172A")
         .Set(ThemeColorKeys.BackgroundSecondary, "#1E293B")
         .Set(ThemeColorKeys.BackgroundTertiary, "#334155");

        // Borders
        b.Set(ThemeColorKeys.Border, "#374151")
         .Set(ThemeColorKeys.BorderHover, "#4B5563")
         .Set(ThemeColorKeys.BorderFocus, "#60A5FA")
         .Set(ThemeColorKeys.BorderDisabled, "#1F2937");

        // Text
        b.Set(ThemeColorKeys.TextPrimary, "#F9FAFB")
         .Set(ThemeColorKeys.TextSecondary, "#D1D5DB")
         .Set(ThemeColorKeys.TextDisabled, "#6B7280")
         .Set(ThemeColorKeys.TextOnPrimary, "#1E3A8A")
         .Set(ThemeColorKeys.TextOnSurface, "#F3F4F6");

        // Primary
        b.Set(ThemeColorKeys.Primary, "#3B82F6")
         .Set(ThemeColorKeys.PrimaryHover, "#60A5FA")
         .Set(ThemeColorKeys.PrimaryPressed, "#2563EB")
         .Set(ThemeColorKeys.PrimaryDisabled, "#1E3A8A")
         .Set(ThemeColorKeys.OnPrimary, "#FFFFFF");

        // Secondary
        b.Set(ThemeColorKeys.Secondary, "#818CF8")
         .Set(ThemeColorKeys.SecondaryHover, "#A5B4FC");

        // State
        b.Set(ThemeColorKeys.Success, "#34D399")
         .Set(ThemeColorKeys.Warning, "#FBBF24")
         .Set(ThemeColorKeys.Error, "#F87171")
         .Set(ThemeColorKeys.Info, "#60A5FA");

        // Shadows
        b.Set(ThemeColorKeys.Shadow, "#0000004D")
         .Set(ThemeColorKeys.ShadowHover, "#00000066")
         .Set(ThemeColorKeys.ShadowPressed, "#00000080");

        // Focus
        b.Set(ThemeColorKeys.FocusRing, "#60A5FA")
         .Set(ThemeColorKeys.FocusRingOffset, "#1F2937");

        // Scrollbar
        b.Set(ThemeColorKeys.ScrollbarTrack, "#1F2937")
         .Set(ThemeColorKeys.ScrollbarThumb, "#4B5563")
         .Set(ThemeColorKeys.ScrollbarThumbHover, "#6B7280");

        // Selection
        b.Set(ThemeColorKeys.Selection, "#1E3A8A")
         .Set(ThemeColorKeys.SelectionText, "#DBEAFE");

        // Divider
        b.Set(ThemeColorKeys.Divider, "#374151");

        // Tooltip
        b.Set(ThemeColorKeys.TooltipBg, "#374151")
         .Set(ThemeColorKeys.TooltipText, "#F9FAFB");

        // Overlay/Modal
        b.Set(ThemeColorKeys.Overlay, "#000000CC")
         .Set(ThemeColorKeys.ModalBg, "#1F2937");

        // Skeleton
        b.Set(ThemeColorKeys.Skeleton, "#374151")
         .Set(ThemeColorKeys.SkeletonHighlight, "#4B5563");

        return b.Build();
    }

    private static ThemePalette CreateHighContrastWhiteOnBlack()
    {
        var b = ThemePalette.CreateBuilder();

        b.Set(ThemeColorKeys.Surface, "#000000")
         .Set(ThemeColorKeys.SurfaceHover, "#1A1A1A")
         .Set(ThemeColorKeys.SurfacePressed, "#333333")
         .Set(ThemeColorKeys.SurfaceDisabled, "#000000")
         .Set(ThemeColorKeys.SurfaceElevated, "#1A1A1A")

         .Set(ThemeColorKeys.Background, "#000000")
         .Set(ThemeColorKeys.BackgroundSecondary, "#0A0A0A")
         .Set(ThemeColorKeys.BackgroundTertiary, "#141414")

         .Set(ThemeColorKeys.Border, "#FFFFFF")
         .Set(ThemeColorKeys.BorderHover, "#CCCCCC")
         .Set(ThemeColorKeys.BorderFocus, "#FFFF00")
         .Set(ThemeColorKeys.BorderDisabled, "#444444")

         .Set(ThemeColorKeys.TextPrimary, "#FFFFFF")
         .Set(ThemeColorKeys.TextSecondary, "#CCCCCC")
         .Set(ThemeColorKeys.TextDisabled, "#666666")
         .Set(ThemeColorKeys.TextOnPrimary, "#000000")
         .Set(ThemeColorKeys.TextOnSurface, "#FFFFFF")

         .Set(ThemeColorKeys.Primary, "#00FFFF")
         .Set(ThemeColorKeys.PrimaryHover, "#00CCCC")
         .Set(ThemeColorKeys.PrimaryPressed, "#009999")
         .Set(ThemeColorKeys.PrimaryDisabled, "#444444")
         .Set(ThemeColorKeys.OnPrimary, "#000000")

         .Set(ThemeColorKeys.Secondary, "#FFFF00")
         .Set(ThemeColorKeys.SecondaryHover, "#CCCC00")

         .Set(ThemeColorKeys.Success, "#00FF00")
         .Set(ThemeColorKeys.Warning, "#FFFF00")
         .Set(ThemeColorKeys.Error, "#FF0000")
         .Set(ThemeColorKeys.Info, "#00FFFF")

         .Set(ThemeColorKeys.Shadow, "#FFFFFF33")
         .Set(ThemeColorKeys.ShadowHover, "#FFFFFF66")
         .Set(ThemeColorKeys.ShadowPressed, "#FFFFFF99")

         .Set(ThemeColorKeys.FocusRing, "#FFFF00")
         .Set(ThemeColorKeys.FocusRingOffset, "#000000")

         .Set(ThemeColorKeys.ScrollbarTrack, "#000000")
         .Set(ThemeColorKeys.ScrollbarThumb, "#FFFFFF")
         .Set(ThemeColorKeys.ScrollbarThumbHover, "#CCCCCC")

         .Set(ThemeColorKeys.Selection, "#FFFF00")
         .Set(ThemeColorKeys.SelectionText, "#000000")

         .Set(ThemeColorKeys.Divider, "#FFFFFF")

         .Set(ThemeColorKeys.TooltipBg, "#FFFFFF")
         .Set(ThemeColorKeys.TooltipText, "#000000")

         .Set(ThemeColorKeys.Overlay, "#000000CC")
         .Set(ThemeColorKeys.ModalBg, "#000000")

         .Set(ThemeColorKeys.Skeleton, "#333333")
         .Set(ThemeColorKeys.SkeletonHighlight, "#555555");

        return b.Build();
    }

    private static ThemePalette CreateHighContrastBlackOnWhite()
    {
        var b = ThemePalette.CreateBuilder();

        b.Set(ThemeColorKeys.Surface, "#FFFFFF")
         .Set(ThemeColorKeys.SurfaceHover, "#F0F0F0")
         .Set(ThemeColorKeys.SurfacePressed, "#E0E0E0")
         .Set(ThemeColorKeys.SurfaceDisabled, "#FFFFFF")
         .Set(ThemeColorKeys.SurfaceElevated, "#FFFFFF")

         .Set(ThemeColorKeys.Background, "#FFFFFF")
         .Set(ThemeColorKeys.BackgroundSecondary, "#FAFAFA")
         .Set(ThemeColorKeys.BackgroundTertiary, "#F0F0F0")

         .Set(ThemeColorKeys.Border, "#000000")
         .Set(ThemeColorKeys.BorderHover, "#333333")
         .Set(ThemeColorKeys.BorderFocus, "#0000FF")
         .Set(ThemeColorKeys.BorderDisabled, "#CCCCCC")

         .Set(ThemeColorKeys.TextPrimary, "#000000")
         .Set(ThemeColorKeys.TextSecondary, "#333333")
         .Set(ThemeColorKeys.TextDisabled, "#999999")
         .Set(ThemeColorKeys.TextOnPrimary, "#FFFFFF")
         .Set(ThemeColorKeys.TextOnSurface, "#000000")

         .Set(ThemeColorKeys.Primary, "#0000FF")
         .Set(ThemeColorKeys.PrimaryHover, "#3333FF")
         .Set(ThemeColorKeys.PrimaryPressed, "#0000CC")
         .Set(ThemeColorKeys.PrimaryDisabled, "#CCCCCC")
         .Set(ThemeColorKeys.OnPrimary, "#FFFFFF")

         .Set(ThemeColorKeys.Secondary, "#008000")
         .Set(ThemeColorKeys.SecondaryHover, "#006600")

         .Set(ThemeColorKeys.Success, "#008000")
         .Set(ThemeColorKeys.Warning, "#FF8C00")
         .Set(ThemeColorKeys.Error, "#FF0000")
         .Set(ThemeColorKeys.Info, "#0000FF")

         .Set(ThemeColorKeys.Shadow, "#00000033")
         .Set(ThemeColorKeys.ShadowHover, "#00000066")
         .Set(ThemeColorKeys.ShadowPressed, "#00000099")

         .Set(ThemeColorKeys.FocusRing, "#0000FF")
         .Set(ThemeColorKeys.FocusRingOffset, "#FFFFFF")

         .Set(ThemeColorKeys.ScrollbarTrack, "#FFFFFF")
         .Set(ThemeColorKeys.ScrollbarThumb, "#000000")
         .Set(ThemeColorKeys.ScrollbarThumbHover, "#333333")

         .Set(ThemeColorKeys.Selection, "#0000FF")
         .Set(ThemeColorKeys.SelectionText, "#FFFFFF")

         .Set(ThemeColorKeys.Divider, "#000000")

         .Set(ThemeColorKeys.TooltipBg, "#000000")
         .Set(ThemeColorKeys.TooltipText, "#FFFFFF")

         .Set(ThemeColorKeys.Overlay, "#000000CC")
         .Set(ThemeColorKeys.ModalBg, "#FFFFFF")

         .Set(ThemeColorKeys.Skeleton, "#CCCCCC")
         .Set(ThemeColorKeys.SkeletonHighlight, "#AAAAAA");

        return b.Build();
    }
}
