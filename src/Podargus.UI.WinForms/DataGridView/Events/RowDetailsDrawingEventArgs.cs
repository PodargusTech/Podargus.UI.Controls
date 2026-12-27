using System;
using System.Drawing;

namespace Podargus.UI.WinForms.DataGridView.Events;

/// <summary>
/// Event data for <see cref="ModernDataGridView.RowDetailsDrawing"/>.
/// </summary>
public sealed class RowDetailsDrawingEventArgs : EventArgs
{
    /// <summary>Initializes a new instance for the row details paint callback.</summary>
    public RowDetailsDrawingEventArgs(Graphics graphics, Rectangle bounds, int rowIndex)
    {
        Graphics = graphics;
        Bounds = bounds;
        RowIndex = rowIndex;
    }

    /// <summary>Gets the drawing surface.</summary>
    public Graphics Graphics { get; }

    /// <summary>Gets the bounds of the row details area.</summary>
    public Rectangle Bounds { get; }

    /// <summary>Gets the zero-based row index being painted.</summary>
    public int RowIndex { get; }
}
