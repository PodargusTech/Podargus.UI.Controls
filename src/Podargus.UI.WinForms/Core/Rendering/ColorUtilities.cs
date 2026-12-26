using System;
using System.Drawing;

namespace Podargus.UI.WinForms.Core.Rendering;

/// <summary>
/// Color interpolation and contrast helpers shared by custom-painted controls.
/// </summary>
public static class ColorUtilities
{
    public static Color Blend(Color from, Color to, float amount)
    {
        amount = Clamp(amount, 0f, 1f);
        int a = (int)Math.Round(from.A + (to.A - from.A) * amount);
        int r = (int)Math.Round(from.R + (to.R - from.R) * amount);
        int g = (int)Math.Round(from.G + (to.G - from.G) * amount);
        int b = (int)Math.Round(from.B + (to.B - from.B) * amount);
        return Color.FromArgb(a, r, g, b);
    }

    public static Color WithAlpha(Color color, int alpha)
    {
        return Color.FromArgb(Clamp(alpha, 0, 255), color.R, color.G, color.B);
    }

    public static Color GetContrastText(Color background)
    {
        double luminance = (0.299 * background.R + 0.587 * background.G + 0.114 * background.B) / 255.0;
        return luminance > 0.58 ? Color.FromArgb(16, 20, 28) : Color.White;
    }

    public static float GetRelativeLuminance(Color color)
    {
        float r = Linearize(color.R / 255f);
        float g = Linearize(color.G / 255f);
        float b = Linearize(color.B / 255f);
        return 0.2126f * r + 0.7152f * g + 0.0722f * b;
    }

    public static float GetContrastRatio(Color foreground, Color background)
    {
        float l1 = GetRelativeLuminance(foreground);
        float l2 = GetRelativeLuminance(background);
        float lighter = Math.Max(l1, l2);
        float darker = Math.Min(l1, l2);
        return (lighter + 0.05f) / (darker + 0.05f);
    }

    private static float Linearize(float channel)
    {
        return channel <= 0.03928f ? channel / 12.92f : (float)Math.Pow((channel + 0.055f) / 1.055f, 2.4f);
    }

    private static int Clamp(int value, int min, int max)
    {
        return value < min ? min : value > max ? max : value;
    }

    private static float Clamp(float value, float min, float max)
    {
        return value < min ? min : value > max ? max : value;
    }
}
