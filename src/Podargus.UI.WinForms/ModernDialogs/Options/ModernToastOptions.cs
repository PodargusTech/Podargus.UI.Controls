using Podargus.UI.WinForms.ModernDialogs.Enums;
using System.Drawing;

namespace Podargus.UI.WinForms.ModernDialogs
{
    /// <summary>
    /// Customization options for <see cref="ModernToast"/>.
    /// </summary>
    public sealed class ModernToastOptions : ModernDialogOptions
    {
        public ModernToastOptions()
        {
            AutoSize = false;
        }

        /// <summary>Corner placement behavior. Defaults to bottom-right.</summary>
        public ModernToastPlacement Placement { get; set; } = ModernToastPlacement.BottomRight;

        /// <summary>Explicit screen location used when <see cref="Placement"/> is <see cref="ModernToastPlacement.Manual"/>.</summary>
        public Point? Location { get; set; }
    }
}
