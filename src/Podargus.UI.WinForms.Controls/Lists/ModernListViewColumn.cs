using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Forms;

namespace Podargus.UI.WinForms.Lists;

/// <summary>
/// Describes a column in a <see cref="ModernListView"/>.
/// </summary>
[DebuggerStepThrough]
public sealed class ModernListViewColumn
{
    private string _text = string.Empty;
    private int _width = 120;
    private HorizontalAlignment _textAlign = HorizontalAlignment.Left;

    /// <summary>
    /// Initializes an empty column with the default width.
    /// </summary>
    public ModernListViewColumn()
    {
    }

    /// <summary>
    /// Initializes a column with the supplied text and width.
    /// </summary>
    public ModernListViewColumn(string text, int width = 120, HorizontalAlignment textAlign = HorizontalAlignment.Left)
    {
        _text = text ?? string.Empty;
        _width = System.Math.Max(20, width);
        _textAlign = textAlign;
    }

    /// <summary>
    /// Gets or sets the column header text.
    /// </summary>
    [DefaultValue("")]
    public string Text
    {
        get => _text;
        set => _text = value ?? string.Empty;
    }

    /// <summary>
    /// Gets or sets the logical column width.
    /// </summary>
    [DefaultValue(120)]
    public int Width
    {
        get => _width;
        set => _width = System.Math.Max(20, value);
    }

    /// <summary>
    /// Gets or sets the horizontal text alignment within the column.
    /// </summary>
    [DefaultValue(HorizontalAlignment.Left)]
    public HorizontalAlignment TextAlign
    {
        get => _textAlign;
        set => _textAlign = value;
    }
}
