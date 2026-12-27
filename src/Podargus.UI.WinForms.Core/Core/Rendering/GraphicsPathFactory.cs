using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Podargus.UI.WinForms.Core.Rendering;

/// <summary>
/// Factory helpers for reusable anti-aliased GDI+ geometry. Callers own returned paths.
/// </summary>
public static class GraphicsPathFactory
{
    public static GraphicsPath CreateRoundedRectangle(Rectangle bounds, int radius)
    {
        return CreateRoundedRectangle(new RectangleF(bounds.X, bounds.Y, bounds.Width, bounds.Height), radius);
    }

    public static GraphicsPath CreateRoundedRectangle(RectangleF bounds, float radius)
    {
        var path = new GraphicsPath();
        if (bounds.Width <= 0f || bounds.Height <= 0f) return path;

        float r = Math.Max(0f, Math.Min(radius, Math.Min(bounds.Width, bounds.Height) / 2f));
        if (r <= 0.01f)
        {
            path.AddRectangle(bounds);
            path.CloseFigure();
            return path;
        }

        float d = r * 2f;
        path.AddArc(bounds.X, bounds.Y, d, d, 180f, 90f);
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270f, 90f);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0f, 90f);
        path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90f, 90f);
        path.CloseFigure();
        return path;
    }

    public static GraphicsPath CreateRoundedRectangle(Rectangle bounds, float radius)
    {
        return CreateRoundedRectangle(new RectangleF(bounds.X, bounds.Y, bounds.Width, bounds.Height), radius);
    }

    public static GraphicsPath CreateTopRoundedRectangle(RectangleF bounds, float radius)
    {
        var path = new GraphicsPath();
        if (bounds.Width <= 0f || bounds.Height <= 0f) return path;

        float r = Math.Max(0f, Math.Min(radius, Math.Min(bounds.Width, bounds.Height) / 2f));
        if (r <= 0.01f)
        {
            path.AddRectangle(bounds);
            path.CloseFigure();
            return path;
        }

        float d = r * 2f;
        path.AddArc(bounds.X, bounds.Y, d, d, 180f, 90f);
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270f, 90f);
        path.AddLine(bounds.Right, bounds.Bottom, bounds.X, bounds.Bottom);
        path.CloseFigure();
        return path;
    }

    public static GraphicsPath CreateTopRoundedRectangle(Rectangle bounds, int radius)
    {
        return CreateTopRoundedRectangle(new RectangleF(bounds.X, bounds.Y, bounds.Width, bounds.Height), radius);
    }
}
