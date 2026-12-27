using System;

namespace Podargus.UI.WinForms.DataGridView.Events;

/// <summary>
/// Event data for <see cref="ModernDataGridView.RowDetailsHeightRequested"/>.
/// </summary>
public sealed class RowDetailsHeightRequestedEventArgs : EventArgs
{
    /// <summary>Initializes a new instance for the specified row index.</summary>
    public RowDetailsHeightRequestedEventArgs(int rowIndex)
    {
        RowIndex = rowIndex;
    }

    /// <summary>Gets the zero-based row index whose details are being measured.</summary>
    public int RowIndex { get; }

    /// <summary>Gets or sets the extra details height in pixels.</summary>
    public int Height { get; set; }
}
