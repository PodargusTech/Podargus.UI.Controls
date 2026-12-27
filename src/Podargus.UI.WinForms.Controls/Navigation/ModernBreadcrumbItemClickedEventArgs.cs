using System;

namespace Podargus.UI.WinForms.Navigation;

/// <summary>
/// Provides data for breadcrumb item activation.
/// </summary>
public sealed class ModernBreadcrumbItemClickedEventArgs : EventArgs
{
    /// <summary>
    /// Initializes a new event args instance.
    /// </summary>
    public ModernBreadcrumbItemClickedEventArgs(int index, string text)
    {
        Index = index;
        Text = text ?? string.Empty;
    }

    /// <summary>
    /// Gets the clicked item index.
    /// </summary>
    public int Index { get; }

    /// <summary>
    /// Gets the clicked item text.
    /// </summary>
    public string Text { get; }
}
