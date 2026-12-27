using System;
using System.Drawing;
using Podargus.UI.WinForms.Core.Rendering;
using Podargus.UI.WinForms.Theming;

namespace Podargus.UI.WinForms.Core.Theming;

/// <summary>
/// Resolves and caches semantic design tokens for every theme/style combination.
/// </summary>
public static partial class ThemeTokenResolver
{
    private const int AnimationDurationMs = 180;
    private static readonly object SyncRoot = new object();
    private static readonly DesignTokens?[,] Cache = new DesignTokens?[2, 6];
    private static readonly DataGridTokens?[,] DataGridCache = new DataGridTokens?[2, 6];

    public static DesignTokens Resolve(ThemeMode theme, DesignStyle style)
    {
        if (style == DesignStyle.Custom)
            style = DesignStyle.DashboardPremium;
        else if (style == DesignStyle.CyberpunkIndustrial)
            style = DesignStyle.Cyberpunk;

        int themeIndex = theme == ThemeMode.Dark ? 1 : 0;
        int styleIndex = (int)style;

        lock (SyncRoot)
        {
            var cached = Cache[themeIndex, styleIndex];
            if (cached != null) return cached;

            var tokens = BuildTokens(theme, style);
            Cache[themeIndex, styleIndex] = tokens;
            return tokens;
        }
    }

    public static DataGridTokens ResolveDataGrid(ThemeMode theme, DesignStyle style)
    {
        if (style == DesignStyle.Custom)
            style = DesignStyle.DashboardPremium;
        else if (style == DesignStyle.CyberpunkIndustrial)
            style = DesignStyle.Cyberpunk;

        int themeIndex = theme == ThemeMode.Dark ? 1 : 0;
        int styleIndex = (int)style;
        lock (SyncRoot)
        {
            var cached = DataGridCache[themeIndex, styleIndex];
            if (cached != null) return cached;

            var tokens = BuildDataGridTokens(theme, style);
            DataGridCache[themeIndex, styleIndex] = tokens;
            return tokens;
        }
    }

    private static DataGridTokens BuildDataGridTokens(ThemeMode theme, DesignStyle style)
    {
        bool dark = theme == ThemeMode.Dark;
        Color background;
        Color foreground;
        Color headerText;
        Color accent;
        switch (style)
        {
            case DesignStyle.FluentGlass:
                background = dark ? Color.FromArgb(28, 28, 32) : Color.FromArgb(243, 244, 246);
                foreground = dark ? Color.FromArgb(240, 240, 240) : Color.FromArgb(30, 30, 30);
                headerText = dark ? Color.FromArgb(160, 160, 160) : Color.FromArgb(100, 110, 120);
                accent = Color.FromArgb(0, 180, 255);
                break;
            case DesignStyle.MaterialFlat:
                background = dark ? Color.FromArgb(18, 18, 18) : Color.White;
                foreground = dark ? Color.FromArgb(240, 240, 240) : Color.FromArgb(30, 30, 30);
                headerText = dark ? Color.FromArgb(160, 160, 160) : Color.FromArgb(100, 110, 120);
                accent = Color.FromArgb(98, 0, 238);
                break;
            case DesignStyle.SoftNeumorphic:
                background = dark ? Color.FromArgb(32, 38, 48) : Color.FromArgb(224, 229, 236);
                foreground = dark ? Color.FromArgb(220, 230, 240) : Color.FromArgb(50, 60, 70);
                headerText = dark ? Color.FromArgb(160, 160, 160) : Color.FromArgb(100, 110, 120);
                accent = Color.FromArgb(255, 87, 51);
                break;
            case DesignStyle.Cyberpunk:
                background = Color.FromArgb(12, 12, 14);
                foreground = Color.FromArgb(230, 240, 255);
                headerText = Color.FromArgb(0, 255, 204);
                accent = Color.FromArgb(0, 255, 204);
                break;
            default:
                background = dark ? Color.FromArgb(22, 22, 26) : Color.FromArgb(248, 250, 252);
                foreground = dark ? Color.FromArgb(240, 240, 240) : Color.FromArgb(30, 30, 30);
                headerText = dark ? Color.FromArgb(160, 160, 160) : Color.FromArgb(100, 110, 120);
                accent = Color.FromArgb(0, 120, 212);
                break;
        }

        return new DataGridTokens(
            background,
            foreground,
            headerText,
            dark ? Color.FromArgb(40, 40, 40) : Color.FromArgb(220, 220, 220),
            accent,
            dark ? Color.FromArgb(48, 54, 64) : Color.FromArgb(255, 255, 255),
            dark ? Color.FromArgb(12, 18, 24) : Color.FromArgb(163, 177, 198));
    }

    public static SliderTokens ResolveSlider(SliderTheme theme)
    {
        switch (theme)
        {
            case SliderTheme.DarkMode:
                return new SliderTokens(
                    Color.FromArgb(64, 153, 255),
                    Color.FromArgb(0, 212, 255),
                    Color.FromArgb(50, 50, 50),
                    Color.FromArgb(30, 30, 30),
                    Color.FromArgb(0, 212, 255),
                    Color.White,
                    Color.Silver);
            case SliderTheme.LightMode:
                return new SliderTokens(
                    Color.FromArgb(100, 100, 100),
                    Color.FromArgb(150, 150, 150),
                    Color.FromArgb(230, 230, 230),
                    Color.White,
                    Color.FromArgb(100, 100, 100),
                    Color.Black,
                    Color.DimGray);
            case SliderTheme.NeonBlue:
                return new SliderTokens(
                    Color.FromArgb(0, 242, 254),
                    Color.FromArgb(79, 172, 254),
                    Color.FromArgb(30, 40, 50),
                    Color.White,
                    Color.FromArgb(0, 242, 254),
                    Color.FromArgb(0, 242, 254),
                    Color.LightSteelBlue);
            case SliderTheme.EmeraldGreen:
                return new SliderTokens(
                    Color.FromArgb(17, 153, 142),
                    Color.FromArgb(56, 239, 125),
                    Color.FromArgb(220, 235, 225),
                    Color.White,
                    Color.FromArgb(17, 153, 142),
                    Color.FromArgb(20, 100, 80),
                    Color.Gray);
            default:
                return new SliderTokens(
                    Color.FromArgb(218, 37, 29),
                    Color.FromArgb(255, 87, 34),
                    Color.FromArgb(220, 220, 225),
                    Color.White,
                    Color.FromArgb(218, 37, 29),
                    Color.FromArgb(40, 40, 40),
                    Color.Gray);
        }
    }

    private static DesignTokens BuildTokens(ThemeMode theme, DesignStyle style)
    {
        bool dark = theme == ThemeMode.Dark;
        Color accent;
        Color surface;
        Color surfaceHover;
        Color surfacePressed;
        Color surfaceDisabled;
        Color background;
        Color backgroundSecondary;
        Color backgroundTertiary;
        Color textPrimary;
        Color textSecondary;
        Color textDisabled;
        int cornerRadius;
        bool useGlow;

        switch (style)
        {
            case DesignStyle.FluentGlass:
                accent = Color.FromArgb(0, 180, 255);
                surface = dark ? Color.FromArgb(40, 40, 48) : Color.FromArgb(243, 244, 246);
                surfaceHover = dark ? Color.FromArgb(48, 48, 58) : Color.FromArgb(234, 236, 240);
                surfacePressed = dark ? Color.FromArgb(56, 56, 68) : Color.FromArgb(224, 228, 234);
                surfaceDisabled = dark ? Color.FromArgb(30, 30, 36) : Color.FromArgb(246, 247, 249);
                background = dark ? Color.FromArgb(28, 28, 34) : Color.FromArgb(248, 249, 251);
                backgroundSecondary = dark ? Color.FromArgb(34, 34, 42) : Color.FromArgb(240, 242, 245);
                backgroundTertiary = dark ? Color.FromArgb(40, 40, 48) : Color.FromArgb(232, 235, 240);
                textPrimary = dark ? Color.White : Color.Black;
                textSecondary = dark ? Color.FromArgb(190, 195, 205) : Color.FromArgb(100, 110, 120);
                textDisabled = dark ? Color.FromArgb(95, 100, 112) : Color.FromArgb(160, 166, 178);
                cornerRadius = 8;
                useGlow = false;
                break;
            case DesignStyle.MaterialFlat:
                accent = Color.FromArgb(98, 0, 238);
                surface = dark ? Color.FromArgb(24, 24, 24) : Color.White;
                surfaceHover = dark ? Color.FromArgb(34, 34, 34) : Color.FromArgb(245, 245, 247);
                surfacePressed = dark ? Color.FromArgb(44, 44, 44) : Color.FromArgb(236, 236, 240);
                surfaceDisabled = dark ? Color.FromArgb(18, 18, 18) : Color.FromArgb(245, 245, 245);
                background = dark ? Color.FromArgb(18, 18, 18) : Color.FromArgb(250, 250, 250);
                backgroundSecondary = dark ? Color.FromArgb(24, 24, 24) : Color.FromArgb(245, 245, 245);
                backgroundTertiary = dark ? Color.FromArgb(30, 30, 30) : Color.FromArgb(238, 238, 238);
                textPrimary = dark ? Color.White : Color.Black;
                textSecondary = dark ? Color.FromArgb(180, 180, 180) : Color.FromArgb(100, 105, 118);
                textDisabled = dark ? Color.FromArgb(95, 95, 95) : Color.FromArgb(170, 170, 170);
                cornerRadius = 4;
                useGlow = false;
                break;
            case DesignStyle.SoftNeumorphic:
                accent = Color.FromArgb(255, 87, 51);
                surface = dark ? Color.FromArgb(32, 38, 48) : Color.FromArgb(224, 229, 236);
                surfaceHover = dark ? Color.FromArgb(38, 44, 56) : Color.FromArgb(232, 236, 242);
                surfacePressed = dark ? Color.FromArgb(44, 52, 64) : Color.FromArgb(216, 221, 229);
                surfaceDisabled = dark ? Color.FromArgb(26, 30, 38) : Color.FromArgb(232, 235, 240);
                background = dark ? Color.FromArgb(26, 30, 38) : Color.FromArgb(230, 234, 240);
                backgroundSecondary = dark ? Color.FromArgb(32, 38, 48) : Color.FromArgb(224, 229, 236);
                backgroundTertiary = dark ? Color.FromArgb(38, 44, 56) : Color.FromArgb(216, 221, 229);
                textPrimary = dark ? Color.FromArgb(220, 230, 240) : Color.FromArgb(50, 60, 70);
                textSecondary = dark ? Color.FromArgb(160, 170, 180) : Color.FromArgb(100, 110, 120);
                textDisabled = dark ? Color.FromArgb(90, 98, 110) : Color.FromArgb(155, 164, 176);
                cornerRadius = 10;
                useGlow = false;
                break;
            case DesignStyle.Cyberpunk:
                accent = Color.FromArgb(0, 255, 204);
                surface = Color.FromArgb(12, 12, 14);
                surfaceHover = Color.FromArgb(22, 25, 28);
                surfacePressed = Color.FromArgb(30, 34, 38);
                surfaceDisabled = Color.FromArgb(20, 22, 24);
                background = Color.FromArgb(8, 8, 10);
                backgroundSecondary = Color.FromArgb(12, 12, 14);
                backgroundTertiary = Color.FromArgb(18, 18, 22);
                textPrimary = Color.FromArgb(230, 240, 255);
                textSecondary = Color.FromArgb(100, 120, 140);
                textDisabled = Color.FromArgb(70, 90, 100);
                cornerRadius = 0;
                useGlow = true;
                break;
            default:
                accent = Color.FromArgb(0, 120, 212);
                surface = dark ? Color.FromArgb(32, 32, 38) : Color.FromArgb(248, 250, 252);
                surfaceHover = dark ? Color.FromArgb(40, 42, 50) : Color.FromArgb(240, 244, 250);
                surfacePressed = dark ? Color.FromArgb(48, 50, 60) : Color.FromArgb(232, 238, 247);
                surfaceDisabled = dark ? Color.FromArgb(22, 22, 26) : Color.FromArgb(232, 236, 242);
                background = dark ? Color.FromArgb(22, 22, 26) : Color.FromArgb(248, 250, 252);
                backgroundSecondary = dark ? Color.FromArgb(28, 28, 34) : Color.FromArgb(241, 245, 249);
                backgroundTertiary = dark ? Color.FromArgb(38, 38, 46) : Color.FromArgb(226, 232, 240);
                textPrimary = dark ? Color.FromArgb(240, 244, 250) : Color.FromArgb(30, 35, 45);
                textSecondary = dark ? Color.FromArgb(160, 165, 180) : Color.FromArgb(95, 105, 120);
                textDisabled = dark ? Color.FromArgb(95, 100, 115) : Color.FromArgb(160, 166, 178);
                cornerRadius = 6;
                useGlow = false;
                break;
        }

        Color baseSurface = dark ? ThemePresets.Dark[ThemeColorKeys.Surface] : ThemePresets.Light[ThemeColorKeys.Surface];
        var palette = ThemePalette.CreateBuilder()
            .CopyFrom(dark ? ThemePresets.Dark : ThemePresets.Light)
            .Set(ThemeColorKeys.Surface, surface)
            .Set(ThemeColorKeys.SurfaceHover, surfaceHover)
            .Set(ThemeColorKeys.SurfacePressed, surfacePressed)
            .Set(ThemeColorKeys.SurfaceDisabled, surfaceDisabled)
            .Set(ThemeColorKeys.SurfaceElevated, surface)
            .Set(ThemeColorKeys.Background, background)
            .Set(ThemeColorKeys.BackgroundSecondary, backgroundSecondary)
            .Set(ThemeColorKeys.BackgroundTertiary, backgroundTertiary)
            .Set(ThemeColorKeys.Border, ColorUtilities.Blend(surface, dark ? Color.White : Color.FromArgb(30, 35, 45), 0.16f))
            .Set(ThemeColorKeys.BorderHover, ColorUtilities.Blend(surface, accent, 0.5f))
            .Set(ThemeColorKeys.BorderFocus, accent)
            .Set(ThemeColorKeys.BorderDisabled, ColorUtilities.Blend(surfaceDisabled, baseSurface, 0.25f))
            .Set(ThemeColorKeys.TextPrimary, textPrimary)
            .Set(ThemeColorKeys.TextSecondary, textSecondary)
            .Set(ThemeColorKeys.TextDisabled, textDisabled)
            .Set(ThemeColorKeys.TextOnPrimary, ColorUtilities.GetContrastText(accent))
            .Set(ThemeColorKeys.TextOnSurface, textPrimary)
            .Set(ThemeColorKeys.Primary, accent)
            .Set(ThemeColorKeys.PrimaryHover, ColorUtilities.Blend(accent, dark ? Color.White : Color.Black, dark ? 0.15f : 0.12f))
            .Set(ThemeColorKeys.PrimaryPressed, ColorUtilities.Blend(accent, dark ? Color.Black : Color.Black, 0.18f))
            .Set(ThemeColorKeys.PrimaryDisabled, ColorUtilities.Blend(accent, surfaceDisabled, 0.65f))
            .Set(ThemeColorKeys.OnPrimary, ColorUtilities.GetContrastText(accent))
            .Set(ThemeColorKeys.Secondary, ColorUtilities.Blend(accent, surface, 0.35f))
            .Set(ThemeColorKeys.SecondaryHover, ColorUtilities.Blend(accent, surface, 0.2f))
            .Set(ThemeColorKeys.Shadow, Color.FromArgb(dark ? 90 : 45, 0, 0, 0))
            .Set(ThemeColorKeys.FocusRing, accent)
            .Set(ThemeColorKeys.Selection, accent)
            .Set(ThemeColorKeys.SelectionText, ColorUtilities.GetContrastText(accent))
            .Set(ThemeColorKeys.ScrollbarTrack, ColorUtilities.Blend(surface, textPrimary, 0.10f))
            .Set(ThemeColorKeys.ScrollbarThumb, ColorUtilities.Blend(surface, accent, 0.55f))
            .Build();

        Color trackOff = style == DesignStyle.Cyberpunk
            ? Color.FromArgb(42, 46, 52)
            : dark ? Color.FromArgb(60, 65, 75) : Color.FromArgb(200, 205, 212);
        Color trackOffHover = ColorUtilities.Blend(trackOff, accent, 0.18f);
        Color thumb = style == DesignStyle.Cyberpunk && dark ? Color.FromArgb(220, 245, 240) : Color.White;

        Color panelBackground;
        Color panelHeaderHover;
        switch (style)
        {
            case DesignStyle.DashboardPremium:
                panelBackground = dark ? Color.FromArgb(24, 24, 30) : Color.FromArgb(248, 250, 252);
                panelHeaderHover = dark ? Color.FromArgb(32, 32, 40) : Color.FromArgb(235, 240, 245);
                break;
            case DesignStyle.FluentGlass:
                panelBackground = dark ? Color.FromArgb(32, 32, 40) : Color.FromArgb(243, 244, 246);
                panelHeaderHover = dark ? Color.FromArgb(40, 40, 48) : Color.FromArgb(230, 235, 240);
                break;
            case DesignStyle.MaterialFlat:
                panelBackground = dark ? Color.FromArgb(18, 18, 18) : Color.FromArgb(255, 255, 255);
                panelHeaderHover = dark ? Color.FromArgb(24, 24, 24) : Color.FromArgb(245, 245, 245);
                break;
            case DesignStyle.SoftNeumorphic:
                panelBackground = dark ? Color.FromArgb(32, 38, 48) : Color.FromArgb(224, 229, 236);
                panelHeaderHover = dark ? Color.FromArgb(40, 45, 55) : Color.FromArgb(215, 220, 230);
                break;
            case DesignStyle.Cyberpunk:
                panelBackground = Color.FromArgb(12, 12, 14);
                panelHeaderHover = Color.FromArgb(20, 20, 22);
                break;
            default:
                panelBackground = dark ? Color.FromArgb(24, 24, 30) : Color.FromArgb(248, 250, 252);
                panelHeaderHover = dark ? Color.FromArgb(32, 32, 40) : Color.FromArgb(235, 240, 245);
                break;
        }

        Color panelBorder = dark ? Color.FromArgb(50, 55, 65) : Color.FromArgb(210, 215, 220);
        Color panelPrimaryText = dark ? Color.FromArgb(240, 240, 240) : Color.FromArgb(40, 40, 40);
        Color panelSecondaryText = dark ? Color.FromArgb(140, 145, 160) : Color.FromArgb(120, 130, 140);

        Color overlaySurface;
        switch (style)
        {
            case DesignStyle.FluentGlass:
                overlaySurface = dark ? Color.FromArgb(44, 44, 52) : Color.White;
                break;
            case DesignStyle.MaterialFlat:
                overlaySurface = dark ? Color.FromArgb(20, 20, 20) : Color.White;
                break;
            case DesignStyle.SoftNeumorphic:
                overlaySurface = dark ? Color.FromArgb(36, 42, 52) : Color.FromArgb(236, 240, 246);
                break;
            case DesignStyle.Cyberpunk:
                overlaySurface = Color.FromArgb(10, 12, 16);
                break;
            default:
                overlaySurface = dark ? Color.FromArgb(28, 28, 34) : Color.White;
                break;
        }

        ProgressTokens progress;
        switch (style)
        {
            case DesignStyle.FluentGlass:
                progress = new ProgressTokens(
                    dark ? Color.FromArgb(40, 45, 60) : Color.FromArgb(235, 240, 248),
                    Color.FromArgb(0, 240, 255),
                    Color.FromArgb(120, 100, 255),
                    dark ? Color.White : Color.FromArgb(20, 25, 35),
                    System.Drawing.Drawing2D.LineCap.Round);
                break;
            case DesignStyle.MaterialFlat:
                progress = new ProgressTokens(
                    dark ? Color.FromArgb(25, 25, 25) : Color.FromArgb(230, 230, 230),
                    Color.FromArgb(98, 0, 238),
                    Color.FromArgb(98, 0, 238),
                    dark ? Color.White : Color.FromArgb(30, 30, 30),
                    System.Drawing.Drawing2D.LineCap.Flat);
                break;
            case DesignStyle.SoftNeumorphic:
                progress = new ProgressTokens(
                    dark ? Color.FromArgb(35, 40, 52) : Color.FromArgb(220, 226, 235),
                    Color.FromArgb(255, 87, 34),
                    Color.FromArgb(255, 171, 64),
                    dark ? Color.FromArgb(230, 235, 245) : Color.FromArgb(45, 55, 65),
                    System.Drawing.Drawing2D.LineCap.Round);
                break;
            case DesignStyle.Cyberpunk:
                progress = new ProgressTokens(
                    Color.FromArgb(16, 18, 22),
                    Color.FromArgb(0, 255, 204),
                    Color.FromArgb(0, 255, 204),
                    Color.FromArgb(0, 255, 204),
                    System.Drawing.Drawing2D.LineCap.Flat);
                break;
            default:
                progress = new ProgressTokens(
                    dark ? Color.FromArgb(32, 36, 48) : Color.FromArgb(226, 232, 240),
                    Color.FromArgb(0, 120, 212),
                    Color.FromArgb(0, 220, 255),
                    dark ? Color.FromArgb(240, 244, 250) : Color.FromArgb(30, 35, 45),
                    System.Drawing.Drawing2D.LineCap.Round);
                break;
        }

        NavigationTokens navigation;
        Color navigationHeader;
        switch (style)
        {
            case DesignStyle.DashboardPremium:
                navigationHeader = dark ? Color.FromArgb(18, 18, 22) : Color.FromArgb(240, 243, 246);
                break;
            case DesignStyle.FluentGlass:
                navigationHeader = dark ? Color.FromArgb(32, 32, 40) : Color.FromArgb(245, 245, 248);
                break;
            case DesignStyle.MaterialFlat:
                navigationHeader = dark ? Color.FromArgb(18, 18, 18) : Color.White;
                break;
            case DesignStyle.SoftNeumorphic:
                navigationHeader = dark ? Color.FromArgb(32, 38, 48) : Color.FromArgb(224, 229, 236);
                break;
            case DesignStyle.Cyberpunk:
                navigationHeader = Color.FromArgb(12, 12, 14);
                break;
            default:
                navigationHeader = dark ? Color.FromArgb(18, 18, 22) : Color.FromArgb(240, 243, 246);
                break;
        }
        navigation = new NavigationTokens(
            dark ? Color.FromArgb(24, 24, 30) : Color.FromArgb(248, 250, 252),
            navigationHeader,
            dark ? Color.FromArgb(220, 220, 220) : Color.FromArgb(40, 45, 55),
            dark ? Color.FromArgb(20, 255, 255, 255) : Color.FromArgb(20, 0, 0, 0),
            dark ? Color.FromArgb(40, 40, 45) : Color.FromArgb(220, 220, 225));

        return new DesignTokens(
            theme,
            style,
            palette,
            trackOff,
            trackOffHover,
            thumb,
            ColorUtilities.Blend(thumb, surfaceDisabled, 0.55f),
            cornerRadius,
            Math.Max(2, cornerRadius - 2),
            useGlow,
            AnimationDurationMs,
            panelBackground,
            panelHeaderHover,
            panelBorder,
            panelPrimaryText,
            panelSecondaryText,
            overlaySurface,
            progress,
            navigation);
    }
}
