using System;
using System.Diagnostics;
using System.Drawing;

namespace Podargus.UI.WinForms.ImageViewer.Models
{
    #region Palette & Event Args

    /// <summary>
    /// Contains the actively generated colors used by the current Theme and Style.
    /// </summary>
    [DebuggerStepThrough]
    public sealed class ViewerPalette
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

    /// <summary>
    /// Provides data for the OverlayPaint event, allowing external code to draw annotations over the image.
    /// </summary>
    [DebuggerStepThrough]
    public sealed class OverlayPaintEventArgs : EventArgs
    {
        internal OverlayPaintEventArgs(Graphics graphics, RectangleF imageBounds, float zoom, PointF pan, ViewerPalette palette)
        {
            Graphics = graphics;
            ImageBounds = imageBounds;
            Zoom = zoom;
            Pan = pan;
            Palette = palette;
        }

        /// <summary>The GDI+ drawing surface.</summary>
        public Graphics Graphics { get; private set; }

        /// <summary>The current on-screen boundaries of the image.</summary>
        public RectangleF ImageBounds { get; private set; }

        /// <summary>The current zoom multiplier (1.0 = 100%).</summary>
        public float Zoom { get; private set; }

        /// <summary>The current X,Y translation offset of the image.</summary>
        public PointF Pan { get; private set; }

        /// <summary>The color palette currently used by the viewer.</summary>
        public ViewerPalette Palette { get; private set; }
    }

    #endregion
}
