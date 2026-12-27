using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Podargus.UI.WinForms.Core.Dpi;
using Podargus.UI.WinForms.Core.Interaction;
using Podargus.UI.WinForms.Core.Rendering;
using Podargus.UI.WinForms.Core.Theming;
using Podargus.UI.WinForms.Lists;

namespace Podargus.UI.WinForms.Actions;

/// <summary>
/// A token-themed button that opens a selectable dropdown list.
/// </summary>
[DebuggerStepThrough]
[ToolboxItem(true)]
[DefaultEvent("ItemClicked")]
[DefaultProperty("Items")]
[Description("A token-themed button with a selectable dropdown list.")]
public class ModernDropDownButton : TokenControl
{
    private int _selectedIndex = -1;
    private bool _isPrimary;
    private bool _syncing;
    private ToolStripDropDown? _dropDown;
    private ToolStripControlHost? _host;
    private ModernListBox? _listBox;

    /// <summary>
    /// Initializes a new dropdown button.
    /// </summary>
    public ModernDropDownButton()
    {
        Items = new ObservableCollection<object>();
        Items.CollectionChanged += Items_CollectionChanged;
        TabStop = true;
        AccessibleRole = AccessibleRole.ComboBox;
        Size = new Size(180, 36);
        Cursor = Cursors.Hand;
    }

    /// <summary>
    /// Raised when a dropdown item is selected by the user.
    /// </summary>
    public event EventHandler? ItemClicked;

    /// <summary>
    /// Raised when <see cref="SelectedIndex"/> changes.
    /// </summary>
    public event EventHandler? SelectedIndexChanged;

    /// <summary>
    /// Gets the dropdown item collection.
    /// </summary>
    [Browsable(false)]
    public ObservableCollection<object> Items { get; }

    /// <summary>
    /// Gets or sets the selected item index, or -1 when nothing is selected.
    /// </summary>
    [Category("Modern DropDown Button")]
    [DefaultValue(-1)]
    public int SelectedIndex
    {
        get => _selectedIndex;
        set
        {
            int next = value < 0 || Items.Count == 0 ? -1 : Math.Min(value, Items.Count - 1);
            if (_selectedIndex == next) return;
            _selectedIndex = next;
            OnSelectedIndexChanged(EventArgs.Empty);
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the selected item, or null when nothing is selected.
    /// </summary>
    [Browsable(false)]
    public object? SelectedItem
    {
        get => _selectedIndex >= 0 && _selectedIndex < Items.Count ? Items[_selectedIndex] : null;
        set => SelectedIndex = value == null ? -1 : Items.IndexOf(value);
    }

    /// <summary>
    /// Gets or sets whether the button uses the primary accent fill.
    /// </summary>
    [Category("Modern DropDown Button")]
    [DefaultValue(false)]
    public bool IsPrimary
    {
        get => _isPrimary;
        set
        {
            if (_isPrimary == value) return;
            _isPrimary = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets whether the dropdown is currently open.
    /// </summary>
    [Browsable(false)]
    public bool DroppedDown => _dropDown != null && _dropDown.Visible;

    /// <summary>
    /// Opens the dropdown list.
    /// </summary>
    public void OpenDropDown()
    {
        if (!Enabled || DroppedDown || Items.Count == 0) return;
        EnsureDropDown();
        if (_listBox == null || _host == null || _dropDown == null) return;
        SyncListBox();

        int width = Math.Max(Width, MeasureDropdownWidth());
        int rowHeight = DpiHelper.Scale(this, 30);
        int height = Math.Min(DpiHelper.Scale(this, 220), Math.Max(rowHeight + DpiHelper.Scale(this, 8), Items.Count * rowHeight + DpiHelper.Scale(this, 8)));
        _listBox.ItemHeight = 30;
        _listBox.Size = new Size(width, height);
        _host.Size = _listBox.Size;
        _dropDown.Show(this, new Point(0, Height));
        _listBox.Focus();
        Invalidate();
    }

    /// <summary>
    /// Closes the dropdown list if open.
    /// </summary>
    public void CloseDropDown()
    {
        if (_dropDown != null && _dropDown.Visible)
        {
            _dropDown.Close();
        }
        Invalidate();
    }

    /// <summary>
    /// Raises the <see cref="ItemClicked"/> event.
    /// </summary>
    protected virtual void OnItemClicked(EventArgs e)
    {
        ItemClicked?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the <see cref="SelectedIndexChanged"/> event.
    /// </summary>
    protected virtual void OnSelectedIndexChanged(EventArgs e)
    {
        SelectedIndexChanged?.Invoke(this, e);
    }

    /// <inheritdoc />
    public override Size GetPreferredSize(Size proposedSize)
    {
        string display = GetDisplayText();
        int textWidth = string.IsNullOrEmpty(display) ? 0 : TextRenderer.MeasureText(display, Font).Width;
        int width = Math.Max(DpiHelper.Scale(this, 90), textWidth + DpiHelper.Scale(this, 48));
        int height = Math.Max(DpiHelper.Scale(this, 32), Font.Height + DpiHelper.Scale(this, 16));
        return new Size(width, height);
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        if (e == null) throw new ArgumentNullException(nameof(e));
        base.OnPaint(e);

        Graphics graphics = e.Graphics;
        PrepareGraphics(graphics);
        graphics.Clear(GetParentBackColor());

        DesignTokens tokens = ResolveTokens();
        RectangleF bounds = new RectangleF(1f, 1f, Math.Max(0f, Width - 3f), Math.Max(0f, Height - 3f));
        if (bounds.Width <= 0f || bounds.Height <= 0f) return;

        Color fill;
        Color border;
        Color foreground;
        if (!Enabled)
        {
            fill = tokens.SurfaceDisabled;
            border = tokens.BorderDisabled;
            foreground = tokens.TextDisabled;
        }
        else if (_isPrimary)
        {
            fill = DroppedDown || State.Pressed
                ? tokens.PrimaryPressed
                : State.Hovered ? tokens.PrimaryHover : tokens.Primary;
            border = fill;
            foreground = tokens.OnPrimary;
        }
        else
        {
            fill = DroppedDown || State.Pressed
                ? tokens.SurfacePressed
                : State.Hovered ? tokens.SurfaceHover : tokens.SurfaceElevated;
            border = DroppedDown || State.Focused ? tokens.BorderFocus : State.Hovered ? tokens.BorderHover : tokens.Border;
            foreground = tokens.TextPrimary;
        }

        using (GraphicsPath path = GraphicsPathFactory.CreateRoundedRectangle(bounds, tokens.SmallCornerRadius))
        using (var fillBrush = new SolidBrush(fill))
        using (var borderPen = new Pen(border, DroppedDown || State.Focused ? 1.6f : 1f))
        {
            graphics.FillPath(fillBrush, path);
            graphics.DrawPath(borderPen, path);
        }

        int chevronSize = DpiHelper.Scale(this, 8);
        int chevronRight = DpiHelper.Scale(this, 14);
        float cx = Width - chevronRight - chevronSize / 2f;
        float cy = Height / 2f;
        using (var chevronPen = new Pen(foreground, Math.Max(1.4f, DpiHelper.Scale(this, 1.6f)))
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        })
        {
            graphics.DrawLines(chevronPen, new[]
            {
                new PointF(cx - chevronSize / 2f, cy - chevronSize / 4f),
                new PointF(cx, cy + chevronSize / 4f),
                new PointF(cx + chevronSize / 2f, cy - chevronSize / 4f)
            });
        }

        int textLeft = DpiHelper.Scale(this, 12);
        int textRightReserve = DpiHelper.Scale(this, 32);
        Rectangle textBounds = new Rectangle(textLeft, 0, Math.Max(0, Width - textLeft - textRightReserve), Height);
        TextRenderer.DrawText(
            graphics,
            GetDisplayText(),
            Font,
            textBounds,
            foreground,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }

    /// <inheritdoc />
    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (!Enabled || e.Button != MouseButtons.Left) return;
        Focus();
        if (DroppedDown) CloseDropDown();
        else OpenDropDown();
    }

    /// <inheritdoc />
    protected override bool IsInputKey(Keys keyData)
    {
        // Claim the keys that open/toggle the dropdown (F4, Alt+Down, Space, Enter, Down).
        Keys keyCode = KeyboardInput.KeyCode(keyData);
        return keyCode == Keys.F4
            || keyCode == Keys.Down
            || KeyboardInput.IsActivationKey(keyData)
            || base.IsInputKey(keyData);
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!Enabled) return;
        if (e.KeyCode == Keys.F4 || (e.Alt && e.KeyCode == Keys.Down))
        {
            if (DroppedDown) CloseDropDown();
            else OpenDropDown();
            e.Handled = true;
        }
        else if (e.KeyCode == Keys.Escape && DroppedDown)
        {
            CloseDropDown();
            e.Handled = true;
        }
        else if ((e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter || e.KeyCode == Keys.Down) && !DroppedDown)
        {
            OpenDropDown();
            e.Handled = true;
        }
    }

    /// <inheritdoc />
    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        if (!Enabled) CloseDropDown();
        Invalidate();
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (_listBox != null)
            {
                _listBox.SelectedIndexChanged -= ListBox_SelectedIndexChanged;
            }
            ToolStripDropDown? dropDown = _dropDown;
            _dropDown = null;
            _host = null;
            _listBox = null;
            if (dropDown != null)
            {
                dropDown.Dispose();
            }
        }
        base.Dispose(disposing);
    }

    private void EnsureDropDown()
    {
        if (_dropDown != null) return;
        _listBox = new ModernListBox
        {
            ItemHeight = 30,
            ThemeMode = EffectiveThemeMode,
            DesignStyle = EffectiveDesignStyle
        };
        _listBox.SelectedIndexChanged += ListBox_SelectedIndexChanged;
        _host = new ToolStripControlHost(_listBox)
        {
            AutoSize = false,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            Size = _listBox.Size
        };
        _dropDown = new ToolStripDropDown
        {
            AutoSize = true,
            Padding = Padding.Empty,
            Margin = Padding.Empty,
            DropShadowEnabled = true
        };
        _dropDown.Items.Add(_host);
        _dropDown.Closed += (_, _) =>
        {
            Invalidate();
            if (!IsDisposed && Enabled && !ContainsFocus)
            {
                Focus();
            }
        };
    }

    private void SyncListBox()
    {
        if (_listBox == null) return;
        _syncing = true;
        try
        {
            _listBox.ThemeMode = EffectiveThemeMode;
            _listBox.DesignStyle = EffectiveDesignStyle;
            _listBox.Items.Clear();
            for (int i = 0; i < Items.Count; i++)
            {
                _listBox.Items.Add(Items[i]);
            }
            _listBox.SelectedIndex = _selectedIndex;
        }
        finally
        {
            _syncing = false;
        }
    }

    private void Items_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (_selectedIndex >= Items.Count)
        {
            _selectedIndex = -1;
            OnSelectedIndexChanged(EventArgs.Empty);
        }
        Invalidate();
    }

    private void ListBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_syncing || _listBox == null || !DroppedDown) return;
        int index = _listBox.SelectedIndex;
        if (index < 0) return;
        SelectedIndex = index;
        CloseDropDown();
        OnItemClicked(EventArgs.Empty);
    }

    private int MeasureDropdownWidth()
    {
        int max = Width;
        for (int i = 0; i < Items.Count; i++)
        {
            string text = Items[i]?.ToString() ?? string.Empty;
            int measured = TextRenderer.MeasureText(text, Font).Width + DpiHelper.Scale(this, 44);
            if (measured > max) max = measured;
        }
        return max;
    }

    private string GetDisplayText()
    {
        if (!string.IsNullOrEmpty(Text)) return Text;
        return SelectedItem?.ToString() ?? string.Empty;
    }

    private Color GetParentBackColor()
    {
        Color color = Parent?.BackColor ?? SystemColors.Control;
        return color.A == 0 ? SystemColors.Control : color;
    }
}
