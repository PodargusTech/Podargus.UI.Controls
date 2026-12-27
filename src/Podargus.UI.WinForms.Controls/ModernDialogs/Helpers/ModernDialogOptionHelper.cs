using Podargus.UI.WinForms.ModernDialogs;
using System;
using System.Drawing;

namespace Podargus.UI.WinForms.ModernDialogs.Helpers
{
    internal static class ModernDialogOptionHelper
    {
        private const float MinFontSize = 6f;
        private const float MaxFontSize = 72f;

        public static Font CreateBodyFont(ModernDialogOptions? options, string defaultFamily, float defaultSize)
        {
            string family = ResolveFontFamily(options?.FontFamily, defaultFamily);
            float size = defaultSize;
            if (options?.FontSize is float requestedSize && !float.IsNaN(requestedSize) && !float.IsInfinity(requestedSize))
                size = Math.Max(MinFontSize, Math.Min(MaxFontSize, requestedSize));

            FontStyle style = options?.FontStyle ?? FontStyle.Regular;
            try
            {
                return new Font(family, size, style);
            }
            catch (ArgumentException)
            {
                try
                {
                    return new Font(ResolveFontFamily(null, defaultFamily), defaultSize, style);
                }
                catch (ArgumentException)
                {
                    return new Font(FontFamily.GenericSansSerif, defaultSize, style);
                }
            }
        }

        public static Font CreateTitleFont(Font bodyFont, ModernDialogOptions? options, FontStyle defaultStyle)
        {
            FontStyle style = options?.TitleFontStyle ?? defaultStyle;
            try
            {
                return new Font(bodyFont, style);
            }
            catch (ArgumentException)
            {
                return new Font(bodyFont, defaultStyle);
            }
        }

        private static string ResolveFontFamily(string? requested, string defaultFamily)
        {
            if (!string.IsNullOrWhiteSpace(requested))
            {
                try
                {
                    using (FontFamily family = new FontFamily(requested))
                        return family.Name;
                }
                catch (ArgumentException)
                {
                    // Fall through to the default family when the requested font is unavailable.
                }
            }

            try
            {
                using (FontFamily family = new FontFamily(defaultFamily))
                    return family.Name;
            }
            catch (ArgumentException)
            {
                return FontFamily.GenericSansSerif.Name;
            }
        }
    }
}
