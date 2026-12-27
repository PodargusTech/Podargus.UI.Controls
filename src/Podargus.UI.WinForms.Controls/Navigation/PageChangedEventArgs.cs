using System;

namespace Podargus.UI.WinForms.Navigation;

/// <summary>
/// Provides data for pagination changes.
/// </summary>
public sealed class PageChangedEventArgs : EventArgs
{
    /// <summary>
    /// Initializes a new event args instance.
    /// </summary>
    public PageChangedEventArgs(int previousPage, int currentPage)
    {
        PreviousPage = previousPage;
        CurrentPage = currentPage;
    }

    /// <summary>
    /// Gets the page before the change.
    /// </summary>
    public int PreviousPage { get; }

    /// <summary>
    /// Gets the page after the change.
    /// </summary>
    public int CurrentPage { get; }
}
