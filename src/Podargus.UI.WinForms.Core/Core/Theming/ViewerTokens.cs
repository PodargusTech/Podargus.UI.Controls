using System.Drawing;

namespace Podargus.UI.WinForms.Core.Theming;

/// <summary>
/// Canonical visual styles supported by image-viewer tokens.
/// </summary>
public enum ViewerTokenStyle
{
    DashboardPremium = 1,
    FluentGlass = 2,
    MaterialFlat = 3,
    SoftNeumorphic = 4,
    Cyberpunk = 5,
    Plain = 6
}

/// <summary>
/// Immutable semantic tokens used by image viewer controls.
/// </summary>
public sealed class ViewerTokens
{
    public Color Canvas { get; internal set; }

    public Color BackdropGlow { get; internal set; }

    public Color ViewportFace { get; internal set; }

    public Color ViewportWell { get; internal set; }

    public Color Border { get; internal set; }

    public Color BorderHighlight { get; internal set; }

    public Color TextPrimary { get; internal set; }

    public Color TextSecondary { get; internal set; }

    public Color TextDim { get; internal set; }

    public Color Accent { get; internal set; }

    public Color AccentAlt { get; internal set; }

    public Color ZoneGood { get; internal set; }

    public Color ZoneWarn { get; internal set; }

    public Color ZoneHot { get; internal set; }

    public Color Grid { get; internal set; }

    public Color Tick { get; internal set; }

    public Color HudBack { get; internal set; }

    public Color HudBorder { get; internal set; }

    public Color HudFore { get; internal set; }

    public Color HudForeDim { get; internal set; }

    public Color Shadow { get; internal set; }

    public Color ShadowLight { get; internal set; }

    public Color ShadowDark { get; internal set; }

    public Color HoverOverlay { get; internal set; }

    public Color FocusRing { get; internal set; }
}
