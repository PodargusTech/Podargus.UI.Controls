using System;

namespace Podargus.UI.WinForms.Navigation;

/// <summary>
/// Provides data for menu item activation.
/// </summary>
public sealed class ModernMenuItemClickedEventArgs : EventArgs
{
    /// <summary>
    /// Initializes a new event args instance.
    /// </summary>
    public ModernMenuItemClickedEventArgs(int index, ModernMenuItem item)
    {
        Index = index;
        Item = item ?? throw new ArgumentNullException(nameof(item));
    }

    /// <summary>
    /// Gets the activated item index.
    /// </summary>
    public int Index { get; }

    /// <summary>
    /// Gets the activated menu item.
    /// </summary>
    public ModernMenuItem Item { get; }
}
