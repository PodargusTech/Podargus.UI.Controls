using System;
using System.Drawing;

namespace Podargus.UI.WinForms.Core.Theming;

public static partial class ThemeTokenResolver
{
    private static readonly ViewerTokens?[,] ViewerCache = new ViewerTokens?[2, 6];

    public static ViewerTokens ResolveViewer(ThemeMode theme, ViewerTokenStyle style)
    {
        int themeIndex = theme == ThemeMode.Dark ? 1 : 0;
        int styleIndex = Math.Max(0, Math.Min(5, (int)style - 1));
        lock (SyncRoot)
        {
            var cached = ViewerCache[themeIndex, styleIndex];
            if (cached != null) return cached;
            var tokens = BuildViewerTokens(theme, style);
            ViewerCache[themeIndex, styleIndex] = tokens;
            return tokens;
        }
    }

    private static ViewerTokens BuildViewerTokens(ThemeMode theme, ViewerTokenStyle style)
    {
        bool dark = theme == ThemeMode.Dark;
        switch (style)
        {
            case ViewerTokenStyle.Plain:
                {
                    ViewerTokens p = DashboardPalette(dark);
                    p.Canvas = dark ? C(0x121212) : C(0xFFFFFF);
                    p.ViewportFace = p.Canvas;
                    p.ViewportWell = p.Canvas;
                    p.BackdropGlow = Color.FromArgb(0, Color.Black);
                    p.Shadow = Color.FromArgb(0, Color.Black);
                    return p;
                }
            case ViewerTokenStyle.FluentGlass: return GlassPalette(dark);
            case ViewerTokenStyle.MaterialFlat: return MaterialPalette(dark);
            case ViewerTokenStyle.SoftNeumorphic: return NeumorphicPalette(dark);
            case ViewerTokenStyle.Cyberpunk: return CyberPalette();
            default: return DashboardPalette(dark);
        }
    }

    private static Color C(int rgb)
    { return Color.FromArgb(255, (rgb >> 16) & 0xFF, (rgb >> 8) & 0xFF, rgb & 0xFF); }

    private static ViewerTokens DashboardPalette(bool dark)
    {
        if (dark)
        {
            return new ViewerTokens
            {
                Canvas = C(0x0F1218),
                BackdropGlow = Color.FromArgb(0, Color.White),
                ViewportFace = C(0x151A22),
                ViewportWell = C(0x11151C),
                Border = C(0x28303E),
                BorderHighlight = Color.White,
                TextPrimary = C(0xE8EDF5),
                TextSecondary = C(0x97A3B5),
                TextDim = C(0x5E6A80),
                Accent = C(0x4C8DFF),
                AccentAlt = C(0x38BDF8),
                ZoneGood = C(0x2FBF71),
                ZoneWarn = C(0xF5A524),
                ZoneHot = C(0xEF4B4B),
                Grid = C(0x1B202A),
                Tick = C(0x7A87A0),
                HudBack = Color.FromArgb(190, C(0x0B0E14)),
                HudBorder = Color.FromArgb(60, Color.White),
                HudFore = C(0xE8EDF5),
                HudForeDim = C(0x97A3B5),
                Shadow = Color.FromArgb(150, Color.Black),
                ShadowLight = Color.FromArgb(0, Color.White),
                ShadowDark = Color.FromArgb(0, Color.Black),
                HoverOverlay = Color.White,
                FocusRing = C(0x4C8DFF)
            };
        }
        return new ViewerTokens
        {
            Canvas = C(0xF3F5F9),
            BackdropGlow = Color.FromArgb(0, Color.White),
            ViewportFace = C(0xFFFFFF),
            ViewportWell = C(0xFAFBFE),
            Border = C(0xDCE3EE),
            BorderHighlight = Color.White,
            TextPrimary = C(0x16202F),
            TextSecondary = C(0x5F6C7E),
            TextDim = C(0x9AA6B8),
            Accent = C(0x2563EB),
            AccentAlt = C(0x0EA5E9),
            ZoneGood = C(0x16A34A),
            ZoneWarn = C(0xD97706),
            ZoneHot = C(0xDC2626),
            Grid = C(0xE7ECF4),
            Tick = C(0xB9C4D4),
            HudBack = Color.FromArgb(172, C(0xF9FBFE)),
            HudBorder = Color.FromArgb(170, Color.White),
            HudFore = C(0x16202F),
            HudForeDim = C(0x5F6C7E),
            Shadow = Color.FromArgb(30, C(0x0E1626)),
            ShadowLight = Color.FromArgb(0, Color.White),
            ShadowDark = Color.FromArgb(0, Color.Black),
            HoverOverlay = Color.Black,
            FocusRing = C(0x2563EB)
        };
    }

    private static ViewerTokens GlassPalette(bool dark)
    {
        if (dark)
        {
            return new ViewerTokens
            {
                Canvas = C(0x171B24),
                BackdropGlow = Color.FromArgb(38, C(0x00C8FF)),
                ViewportFace = Color.FromArgb(46, C(0x2A3140)),
                ViewportWell = Color.FromArgb(235, C(0x1B2029)),
                Border = Color.FromArgb(0, Color.White),
                BorderHighlight = Color.White,
                TextPrimary = C(0xEBF1FB),
                TextSecondary = C(0x9BA8BD),
                TextDim = C(0x63718A),
                Accent = C(0x00C8FF),
                AccentAlt = C(0x7C6CFF),
                ZoneGood = C(0x1FBF6B),
                ZoneWarn = C(0xF5A524),
                ZoneHot = C(0xF4506C),
                Grid = Color.FromArgb(26, C(0x6E82A6)),
                Tick = Color.FromArgb(80, C(0x5D6F92)),
                HudBack = Color.FromArgb(125, C(0x0E1219)),
                HudBorder = Color.FromArgb(140, Color.White),
                HudFore = C(0xEBF1FB),
                HudForeDim = C(0x9BA8BD),
                Shadow = Color.FromArgb(80, Color.Black),
                ShadowLight = Color.FromArgb(0, Color.White),
                ShadowDark = Color.FromArgb(0, Color.Black),
                HoverOverlay = C(0x00C8FF),
                FocusRing = C(0x00C8FF)
            };
        }
        return new ViewerTokens
        {
            Canvas = C(0xE8EEF7),
            BackdropGlow = Color.FromArgb(70, Color.White),
            ViewportFace = Color.FromArgb(52, Color.White),
            ViewportWell = Color.FromArgb(150, Color.White),
            Border = Color.FromArgb(0, Color.White),
            BorderHighlight = Color.White,
            TextPrimary = C(0x0F2440),
            TextSecondary = C(0x5D6F8C),
            TextDim = C(0x8FA0B8),
            Accent = C(0x0A84FF),
            AccentAlt = C(0x7C5CFF),
            ZoneGood = C(0x0E9F6E),
            ZoneWarn = C(0xF0A63A),
            ZoneHot = C(0xE5484D),
            Grid = Color.FromArgb(24, C(0x2A3C5E)),
            Tick = Color.FromArgb(80, C(0x334666)),
            HudBack = Color.FromArgb(150, Color.White),
            HudBorder = Color.FromArgb(200, Color.White),
            HudFore = C(0x0F2440),
            HudForeDim = C(0x5D6F8C),
            Shadow = Color.FromArgb(55, C(0x1E2E4C)),
            ShadowLight = Color.FromArgb(0, Color.White),
            ShadowDark = Color.FromArgb(0, Color.Black),
            HoverOverlay = C(0x0A84FF),
            FocusRing = C(0x0A84FF)
        };
    }

    private static ViewerTokens MaterialPalette(bool dark)
    {
        if (dark)
        {
            return new ViewerTokens
            {
                Canvas = C(0x121212),
                BackdropGlow = Color.FromArgb(0, Color.White),
                ViewportFace = C(0x1E1E1E),
                ViewportWell = C(0x1A1A1A),
                Border = Color.FromArgb(0, Color.White),
                BorderHighlight = Color.FromArgb(0, Color.White),
                TextPrimary = C(0xF2F2F2),
                TextSecondary = C(0xB0B0B0),
                TextDim = C(0x8A8A8A),
                Accent = C(0xBB86FC),
                AccentAlt = C(0x03DAC6),
                ZoneGood = C(0x66BB6A),
                ZoneWarn = C(0xFFB74D),
                ZoneHot = C(0xEF5350),
                Grid = C(0x232323),
                Tick = C(0x2E2E2E),
                HudBack = C(0xBB86FC),
                HudBorder = Color.FromArgb(0, Color.White),
                HudFore = C(0x141218),
                HudForeDim = Color.FromArgb(150, C(0x141218)),
                Shadow = Color.FromArgb(0, Color.Black),
                ShadowLight = Color.FromArgb(0, Color.White),
                ShadowDark = Color.FromArgb(0, Color.Black),
                HoverOverlay = Color.White,
                FocusRing = C(0xBB86FC)
            };
        }
        return new ViewerTokens
        {
            Canvas = C(0xF5F5F5),
            BackdropGlow = Color.FromArgb(0, Color.White),
            ViewportFace = C(0xFFFFFF),
            ViewportWell = C(0xFFFFFF),
            Border = Color.FromArgb(0, Color.White),
            BorderHighlight = Color.FromArgb(0, Color.White),
            TextPrimary = C(0x212121),
            TextSecondary = C(0x757575),
            TextDim = C(0x9E9E9E),
            Accent = C(0x6200EE),
            AccentAlt = C(0x03DAC6),
            ZoneGood = C(0x2E7D32),
            ZoneWarn = C(0xEF6C00),
            ZoneHot = C(0xC62828),
            Grid = C(0xEEEEEE),
            Tick = C(0xE0E0E0),
            HudBack = C(0x6200EE),
            HudBorder = Color.FromArgb(0, Color.White),
            HudFore = Color.White,
            HudForeDim = Color.FromArgb(178, Color.White),
            Shadow = Color.FromArgb(0, Color.Black),
            ShadowLight = Color.FromArgb(0, Color.White),
            ShadowDark = Color.FromArgb(0, Color.Black),
            HoverOverlay = Color.Black,
            FocusRing = C(0x6200EE)
        };
    }

    private static ViewerTokens NeumorphicPalette(bool dark)
    {
        if (dark)
        {
            return new ViewerTokens
            {
                Canvas = C(0x2A2F3A),
                BackdropGlow = Color.FromArgb(0, Color.White),
                ViewportFace = C(0x2A2F3A),
                ViewportWell = C(0x252A33),
                Border = Color.FromArgb(0, Color.White),
                BorderHighlight = Color.FromArgb(30, Color.White),
                TextPrimary = C(0xD6DCE8),
                TextSecondary = C(0x8791A6),
                TextDim = C(0x5F6879),
                Accent = C(0x7C8CF8),
                AccentAlt = C(0x9EA8FA),
                ZoneGood = C(0x58B87E),
                ZoneWarn = C(0xC9A55A),
                ZoneHot = C(0xC96A5E),
                Grid = Color.FromArgb(24, C(0x6A748C)),
                Tick = Color.FromArgb(60, C(0x6A748C)),
                HudBack = C(0x2A2F3A),
                HudBorder = Color.FromArgb(0, Color.White),
                HudFore = C(0xD6DCE8),
                HudForeDim = C(0x8791A6),
                Shadow = Color.FromArgb(70, C(0x1C2028)),
                ShadowLight = Color.FromArgb(130, C(0x3B4250)),
                ShadowDark = Color.FromArgb(160, C(0x1C2028)),
                HoverOverlay = Color.White,
                FocusRing = C(0x7C8CF8)
            };
        }
        return new ViewerTokens
        {
            Canvas = C(0xE4E9F1),
            BackdropGlow = Color.FromArgb(0, Color.White),
            ViewportFace = C(0xE4E9F1),
            ViewportWell = C(0xDCE2EC),
            Border = Color.FromArgb(0, Color.White),
            BorderHighlight = Color.White,
            TextPrimary = C(0x47536E),
            TextSecondary = C(0x8B96AD),
            TextDim = C(0xA9B3C7),
            Accent = C(0x6C7BF2),
            AccentAlt = C(0x9BA6F5),
            ZoneGood = C(0x6FBF8E),
            ZoneWarn = C(0xD2A24C),
            ZoneHot = C(0xD26A5C),
            Grid = Color.FromArgb(26, C(0x9FACC6)),
            Tick = Color.FromArgb(60, C(0x9FACC6)),
            HudBack = C(0xE4E9F1),
            HudBorder = Color.FromArgb(0, Color.White),
            HudFore = C(0x47536E),
            HudForeDim = C(0x8B96AD),
            Shadow = Color.FromArgb(60, C(0xC3CDDF)),
            ShadowLight = Color.FromArgb(210, Color.White),
            ShadowDark = Color.FromArgb(170, C(0xC3CDDF)),
            HoverOverlay = Color.White,
            FocusRing = C(0x6C7BF2)
        };
    }

    private static ViewerTokens CyberPalette()
    {
        return new ViewerTokens
        {
            Canvas = C(0x05070A),
            BackdropGlow = Color.FromArgb(22, C(0x00E5FF)),
            ViewportFace = C(0x0A0D13),
            ViewportWell = C(0x080A10),
            Border = C(0x00E5FF),
            BorderHighlight = Color.FromArgb(0, Color.White),
            TextPrimary = C(0xD9F5FF),
            TextSecondary = C(0x6E8CA0),
            TextDim = C(0x45586A),
            Accent = C(0x00E5FF),
            AccentAlt = C(0xFF2E97),
            ZoneGood = C(0x00FFA3),
            ZoneWarn = C(0xFFE066),
            ZoneHot = C(0xFF3860),
            Grid = Color.FromArgb(22, C(0x00E5FF)),
            Tick = Color.FromArgb(80, C(0x00E5FF)),
            HudBack = Color.FromArgb(200, C(0x05080E)),
            HudBorder = Color.FromArgb(90, C(0x00E5FF)),
            HudFore = C(0xD9F5FF),
            HudForeDim = C(0x5E7E93),
            Shadow = Color.FromArgb(140, Color.Black),
            ShadowLight = Color.FromArgb(0, Color.White),
            ShadowDark = Color.FromArgb(0, Color.Black),
            HoverOverlay = C(0x00E5FF),
            FocusRing = C(0xFF2E97)
        };
    }
}
