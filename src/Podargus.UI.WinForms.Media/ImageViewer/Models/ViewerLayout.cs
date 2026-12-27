using System.Drawing;

namespace Podargus.UI.WinForms.ImageViewer.Models;

internal struct ViewerLayout
{
    public RectangleF View;
    public RectangleF Content;
    public float ViewRadius;
    public float ContentRadius;
    public float Dpi;
}

internal enum ChipAnchor
{
    TopLeft,
    BottomLeft,
    BottomRight
}
