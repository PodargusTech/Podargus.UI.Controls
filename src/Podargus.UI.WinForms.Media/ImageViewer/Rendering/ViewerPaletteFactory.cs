using System.Drawing;
using Podargus.UI.WinForms.Core.Theming;
using Podargus.UI.WinForms.ImageViewer.Models;

using CoreThemeMode = Podargus.UI.WinForms.Core.Theming.ThemeMode;
using ViewerThemeMode = Podargus.UI.WinForms.ImageViewer.ThemeMode;

namespace Podargus.UI.WinForms.ImageViewer.Rendering;

internal static class ViewerPaletteFactory
{
    public static ViewerPalette Build(ViewerThemeMode theme, ViewerStyle style)
    {
        ViewerTokens t = ThemeTokenResolver.ResolveViewer(
            theme == ViewerThemeMode.Dark ? CoreThemeMode.Dark : CoreThemeMode.Light,
            MapStyle(style));

        return new ViewerPalette
        {
            Canvas = t.Canvas,
            BackdropGlow = t.BackdropGlow,
            ViewportFace = t.ViewportFace,
            ViewportWell = t.ViewportWell,
            Border = t.Border,
            BorderHighlight = t.BorderHighlight,
            TextPrimary = t.TextPrimary,
            TextSecondary = t.TextSecondary,
            TextDim = t.TextDim,
            Accent = t.Accent,
            AccentAlt = t.AccentAlt,
            ZoneGood = t.ZoneGood,
            ZoneWarn = t.ZoneWarn,
            ZoneHot = t.ZoneHot,
            Grid = t.Grid,
            Tick = t.Tick,
            HudBack = t.HudBack,
            HudBorder = t.HudBorder,
            HudFore = t.HudFore,
            HudForeDim = t.HudForeDim,
            Shadow = t.Shadow,
            ShadowLight = t.ShadowLight,
            ShadowDark = t.ShadowDark,
            HoverOverlay = t.HoverOverlay,
            FocusRing = t.FocusRing
        };
    }

    private static ViewerTokenStyle MapStyle(ViewerStyle style)
    {
        switch (style)
        {
            case ViewerStyle.FluentGlass: return ViewerTokenStyle.FluentGlass;
            case ViewerStyle.MaterialFlat: return ViewerTokenStyle.MaterialFlat;
            case ViewerStyle.SoftNeumorphic: return ViewerTokenStyle.SoftNeumorphic;
            case ViewerStyle.Cyberpunk: return ViewerTokenStyle.Cyberpunk;
            case ViewerStyle.Plain: return ViewerTokenStyle.Plain;
            default: return ViewerTokenStyle.DashboardPremium;
        }
    }
}
