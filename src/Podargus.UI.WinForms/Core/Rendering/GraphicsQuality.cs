using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace Podargus.UI.WinForms.Core.Rendering;

/// <summary>
/// Applies consistent anti-aliased rendering quality for custom-painted controls.
/// </summary>
public static class GraphicsQuality
{
    public static void Prepare(Graphics graphics)
    {
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
        graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
    }
}
