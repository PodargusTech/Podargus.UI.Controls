using System.Drawing;

namespace Podargus.UI.WinForms.ModernDialogs
{
    /// <summary>
    /// Common appearance and layout customization for modern dialogs and toasts.
    /// Null properties keep the active theme/style defaults.
    /// </summary>
    public abstract class ModernDialogOptions
    {
        /// <summary>Overrides the dialog background color.</summary>
        public Color? BackgroundColor { get; set; }

        /// <summary>Overrides the primary text color. Also applies to secondary text unless <see cref="SecondaryTextColor"/> is set.</summary>
        public Color? ForegroundColor { get; set; }

        /// <summary>Overrides the secondary (message) text color.</summary>
        public Color? SecondaryTextColor { get; set; }

        /// <summary>Draws a custom border around the dialog using this color.</summary>
        public Color? BorderColor { get; set; }

        /// <summary>Overrides the accent color used for icons, primary buttons and accent bars.</summary>
        public Color? AccentColor { get; set; }

        /// <summary>Explicit dialog width in pixels. When null, width is calculated or uses the default.</summary>
        public int? Width { get; set; }

        /// <summary>Explicit dialog height in pixels. When null, height is calculated or uses the default.</summary>
        public int? Height { get; set; }

        /// <summary>When true, the dialog grows automatically to fit its content.</summary>
        public bool AutoSize { get; set; } = true;

        /// <summary>When true, text wraps to the available width. When false, text is single-line with ellipsis.</summary>
        public bool WrapText { get; set; } = true;

        /// <summary>Optional installed font family name.</summary>
        public string? FontFamily { get; set; }

        /// <summary>Optional font size in points (clamped between 6 and 72).</summary>
        public float? FontSize { get; set; }

        /// <summary>Optional body text font style.</summary>
        public FontStyle? FontStyle { get; set; }

        /// <summary>Optional title font style. Defaults to Bold.</summary>
        public FontStyle? TitleFontStyle { get; set; }
    }
}
