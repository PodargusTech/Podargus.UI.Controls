using System;
using System.Drawing;
using Podargus.UI.WinForms.ImageViewer.Models;

namespace Podargus.UI.WinForms.ImageViewer.Engine;

internal static class ViewerLayoutEngine
{
    public static ViewerLayout Compute(float width, float height, float dpiScale, ViewerStyle style)
    {
        float dpi = Math.Max(1f, dpiScale);

        if (style == ViewerStyle.Plain)
        {
            RectangleF plain = new RectangleF(0f, 0f, width, height);
            return new ViewerLayout
            {
                View = plain,
                Content = plain,
                ViewRadius = 0f,
                ContentRadius = 0f,
                Dpi = dpi
            };
        }

        float padMul = style == ViewerStyle.MaterialFlat ? 1.45f : 1f;
        float basePad = Math.Min(width, height) * 0.035f;
        float pad = Math.Max(11f * dpi, Math.Min(26f * dpi, basePad)) * padMul;

        float maxPad = Math.Min(Math.Max(0f, (width - 2f) / 2f),
                                Math.Max(0f, (height - 2f) / 2f));
        pad = Math.Min(pad, maxPad);

        RectangleF view = RectangleF.FromLTRB(pad, pad,
            Math.Max(pad + 2f, width - pad),
            Math.Max(pad + 2f, height - pad));

        float radius;
        float inset;
        switch (style)
        {
            case ViewerStyle.FluentGlass: radius = 14f * dpi; inset = 1.5f * dpi; break;
            case ViewerStyle.MaterialFlat: radius = 3f * dpi; inset = 0.75f * dpi; break;
            case ViewerStyle.SoftNeumorphic: radius = 20f * dpi; inset = 11f * dpi; break;
            case ViewerStyle.Cyberpunk: radius = 8f * dpi; inset = 1.25f * dpi; break;
            default: radius = 10f * dpi; inset = 1.25f * dpi; break;
        }

        float maxInset = Math.Min(Math.Max(0f, (view.Width - 2f) / 2f),
                                  Math.Max(0f, (view.Height - 2f) / 2f));
        inset = Math.Min(inset, maxInset);

        float cr = Math.Max(1f, radius - inset - 0.5f);
        float minDim = Math.Min(view.Width, view.Height);
        if (cr * 2f > minDim) cr = minDim / 2f;

        return new ViewerLayout
        {
            View = view,
            Content = ViewerGeometry.Deflate(view, inset),
            ViewRadius = radius,
            ContentRadius = cr,
            Dpi = dpi
        };
    }
}
