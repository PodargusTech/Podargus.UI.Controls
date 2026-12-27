using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Podargus.UI.WinForms.ImageViewer.Engine
{
    internal static class ViewerGeometry
    {
        public static GraphicsPath BuildRoundedPath(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();

            float w = rect.Width;
            float h = rect.Height;
            if (float.IsNaN(w) || float.IsNaN(h) || float.IsInfinity(w) || float.IsInfinity(h))
                return path;
            if (w < 0f) w = 0f;
            if (h < 0f) h = 0f;
            if (float.IsNaN(radius) || radius < 0f) radius = 0f;
            if (w < 0.5f || h < 0.5f) return path;

            rect = new RectangleF(rect.X, rect.Y, w, h);

            float maxR = Math.Min(w, h) / 2f;
            if (radius < 0.5f) { path.AddRectangle(rect); return path; }
            if (radius > maxR) radius = maxR;

            float d = radius * 2f;
            path.AddArc(rect.X, rect.Y, d, d, 180f, 90f);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270f, 90f);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0f, 90f);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90f, 90f);
            path.CloseFigure();
            return path;
        }

        public static RectangleF Deflate(RectangleF r, float v)
        { return new RectangleF(r.X + v, r.Y + v, r.Width - 2f * v, r.Height - 2f * v); }

        public static RectangleF Expand(RectangleF r, float v)
        { return new RectangleF(r.X - v, r.Y - v, r.Width + 2f * v, r.Height + 2f * v); }

        public static RectangleF OffsetRect(RectangleF r, float dx, float dy)
        { return new RectangleF(r.X + dx, r.Y + dy, r.Width, r.Height); }

        public static Color Lerp(Color a, Color b, float t)
        {
            return Color.FromArgb(
                a.R + (int)((b.R - a.R) * t),
                a.G + (int)((b.G - a.G) * t),
                a.B + (int)((b.B - a.B) * t));
        }

        public static Color AlphaScale(Color c, int percent)
        {
            int a = (int)(c.A * percent / 100.0);
            if (a > 255) a = 255;
            return Color.FromArgb(a, c);
        }

        public static float ClampF(float v, float lo, float hi)
        {
            if (float.IsNaN(v)) return lo;
            return v < lo ? lo : (v > hi ? hi : v);
        }
    }
}
