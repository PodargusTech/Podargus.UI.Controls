using System;

namespace Podargus.UI.WinForms.DataGridView.Events;

/// <summary>
/// Event data for <see cref="ModernDataGridView.RetrieveVirtualItemRequested"/>.
/// </summary>
public sealed class VirtualItemRequestedEventArgs : EventArgs
{
    /// <summary>Initializes a new instance for the specified row index.</summary>
    public VirtualItemRequestedEventArgs(int rowIndex)
    {
        RowIndex = rowIndex;
    }

    /// <summary>Gets the zero-based row index requested.</summary>
    public int RowIndex { get; }

    /// <summary>Gets or sets the row values supplied by the consumer.</summary>
    public string[]? RowData { get; set; }
}
