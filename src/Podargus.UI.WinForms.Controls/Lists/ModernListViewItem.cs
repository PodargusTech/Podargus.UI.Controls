using System.Collections.Generic;
using System.Diagnostics;

namespace Podargus.UI.WinForms.Lists;

/// <summary>
/// Represents a row in a <see cref="ModernListView"/>.
/// </summary>
[DebuggerStepThrough]
public sealed class ModernListViewItem
{
    /// <summary>
    /// Initializes an empty row.
    /// </summary>
    public ModernListViewItem()
    {
        Text = string.Empty;
    }

    /// <summary>
    /// Initializes a row with its primary cell text.
    /// </summary>
    public ModernListViewItem(string text)
    {
        Text = text ?? string.Empty;
    }

    /// <summary>
    /// Initializes a row with primary text and additional column values.
    /// </summary>
    public ModernListViewItem(string text, params string[] subItems)
    {
        Text = text ?? string.Empty;
        if (subItems != null)
        {
            SubItems.AddRange(subItems);
        }
    }

    /// <summary>
    /// Gets or sets the first column text.
    /// </summary>
    public string Text { get; set; }

    /// <summary>
    /// Gets the additional column values.
    /// </summary>
    public List<string> SubItems { get; } = new List<string>();

    /// <summary>
    /// Gets or sets optional user data associated with the row.
    /// </summary>
    public object? Tag { get; set; }

    /// <summary>
    /// Gets or sets whether the row checkbox is checked.
    /// </summary>
    public bool Checked { get; set; }
}
