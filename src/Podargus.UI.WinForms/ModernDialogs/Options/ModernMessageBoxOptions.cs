using Podargus.UI.WinForms.ModernDialogs.Enums;
using System.Drawing;

namespace Podargus.UI.WinForms.ModernDialogs
{
    /// <summary>
    /// Customization options for <see cref="ModernMessageBox"/>.
    /// </summary>
    public sealed class ModernMessageBoxOptions : ModernDialogOptions
    {
        /// <summary>Placement behavior. Defaults to centering over the active owner.</summary>
        public ModernMessageBoxPlacement Placement { get; set; } = ModernMessageBoxPlacement.CenterParent;

        /// <summary>Explicit screen location used when <see cref="Placement"/> is <see cref="ModernMessageBoxPlacement.Manual"/>.</summary>
        public Point? Location { get; set; }
    }
}
