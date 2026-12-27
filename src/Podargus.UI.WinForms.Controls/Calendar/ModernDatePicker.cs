using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using Podargus.UI.WinForms.Core.Dpi;
using Podargus.UI.WinForms.Core.Interaction;
using Podargus.UI.WinForms.Core.Rendering;
using Podargus.UI.WinForms.Core.Theming;

namespace Podargus.UI.WinForms.Calendar;

/// <summary>
/// A token-themed date input that opens a <see cref="ModernCalendar"/> dropdown.
/// </summary>
[DebuggerStepThrough]
[ToolboxItem(true)]
[DefaultEvent("ValueChanged")]
[DefaultProperty("Value")]
[Description("A token-themed date picker with a dropdown calendar.")]
public class ModernDatePicker : TokenControl
{
    private DateTime? _value;
    private DateTime _minDate = new DateTime(1900, 1, 1);
    private DateTime _maxDate = new DateTime(9999, 12, 31);
    private string _format = "d";
    private string _placeholderText = "Select date";
    private ToolStripDropDown? _dropDown;
    private ModernCalendar? _calendar;
    private bool _syncing;

    /// <summary>
    /// Initializes a new date picker.
    /// </summary>
    public ModernDatePicker()
    {
        TabStop = true;
        AccessibleRole = AccessibleRole.ComboBox;
        Size = new Size(190, 34);
        Cursor = Cursors.Hand;
    }

    /// <summary>
    /// Raised when <see cref="Value"/> changes.
    /// </summary>
    public event EventHandler? ValueChanged;

    /// <summary>
    /// Gets or sets the selected date, or null when no date is selected.
    /// </summary>
    [Category("Modern Date Picker")]
    [DefaultValue(null)]
    [Description("Selected date, or null when no date is selected.")]
    public DateTime? Value
    {
        get => _value;
        set
        {
            DateTime? next = value.HasValue ? ClampDate(value.Value.Date) : (DateTime?)null;
            if (_value == next) return;
            _value = next;
            SyncCalendar();
            OnValueChanged(EventArgs.Empty);
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the earliest selectable date.
    /// </summary>
    [Category("Modern Date Picker")]
    [Description("Earliest selectable date.")]
    public DateTime MinDate
    {
        get => _minDate;
        set
        {
            DateTime next = value.Date;
            if (_minDate == next) return;
            _minDate = next;
            if (_maxDate < _minDate) _maxDate = _minDate;
            bool valueChanged = ClampValue();
            SyncCalendar();
            if (valueChanged) OnValueChanged(EventArgs.Empty);
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the latest selectable date.
    /// </summary>
    [Category("Modern Date Picker")]
    [Description("Latest selectable date.")]
    public DateTime MaxDate
    {
        get => _maxDate;
        set
        {
            DateTime next = value.Date;
            if (_maxDate == next) return;
            _maxDate = next;
            if (_minDate > _maxDate) _minDate = _maxDate;
            bool valueChanged = ClampValue();
            SyncCalendar();
            if (valueChanged) OnValueChanged(EventArgs.Empty);
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the date display format string.
    /// </summary>
    [Category("Modern Date Picker")]
    [DefaultValue("d")]
    [Description("Date display format string.")]
    public string Format
    {
        get => _format;
        set
        {
            string next = string.IsNullOrWhiteSpace(value) ? "d" : value;
            if (string.Equals(_format, next, StringComparison.Ordinal)) return;
            _format = next;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the text shown when no date is selected.
    /// </summary>
    [Category("Modern Date Picker")]
    [DefaultValue("Select date")]
    [Description("Placeholder text shown when no date is selected.")]
    public string PlaceholderText
    {
        get => _placeholderText;
        set
        {
            string next = value ?? string.Empty;
            if (string.Equals(_placeholderText, next, StringComparison.Ordinal)) return;
            _placeholderText = next;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets whether the calendar dropdown is currently open.
    /// </summary>
    [Browsable(false)]
    public bool DroppedDown => _dropDown != null && _dropDown.Visible;

    /// <summary>
    /// Opens the calendar dropdown.
    /// </summary>
    public void OpenCalendar()
    {
        if (!Enabled || DroppedDown) return;
        EnsureDropDown();
        SyncCalendar();
        if (_dropDown != null)
        {
            _dropDown.Show(this, new Point(0, Height));
            Invalidate();
        }
    }

    /// <summary>
    /// Closes the calendar dropdown if open.
    /// </summary>
    public void CloseCalendar()
    {
        if (_dropDown != null && _dropDown.Visible)
        {
            _dropDown.Close();
        }
        Invalidate();
    }

    /// <summary>
    /// Raises the <see cref="ValueChanged"/> event.
    /// </summary>
    protected virtual void OnValueChanged(EventArgs e)
    {
        ValueChanged?.Invoke(this, e);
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

        bool active = Enabled;
        Color fill = active ? tokens.SurfaceElevated : tokens.SurfaceDisabled;
        Color border = !active
            ? tokens.BorderDisabled
            : (DroppedDown ? tokens.BorderFocus : State.Focused ? tokens.BorderFocus : State.Hovered ? tokens.BorderHover : tokens.Border);

        using (GraphicsPath path = GraphicsPathFactory.CreateRoundedRectangle(bounds, tokens.SmallCornerRadius))
        using (var fillBrush = new SolidBrush(fill))
        using (var borderPen = new Pen(border, DroppedDown || State.Focused ? 1.6f : 1f))
        {
            graphics.FillPath(fillBrush, path);
            graphics.DrawPath(borderPen, path);
        }

        int iconSize = DpiHelper.Scale(this, 16);
        int iconLeft = Width - iconSize - DpiHelper.Scale(this, 12);
        Rectangle iconRect = new Rectangle(iconLeft, (Height - iconSize) / 2, iconSize, iconSize);
        Color iconColor = active ? tokens.TextSecondary : tokens.TextDisabled;
        using (var iconPen = new Pen(iconColor, Math.Max(1.3f, DpiHelper.Scale(this, 1.4f))))
        {
            graphics.DrawRectangle(iconPen, iconRect.X, iconRect.Y + 2, iconRect.Width, iconRect.Height - 2);
            graphics.DrawLine(iconPen, iconRect.Left + 1, iconRect.Top + 7, iconRect.Right - 1, iconRect.Top + 7);
            graphics.DrawLine(iconPen, iconRect.Left + 4, iconRect.Top, iconRect.Left + 4, iconRect.Top + 4);
            graphics.DrawLine(iconPen, iconRect.Right - 4, iconRect.Top, iconRect.Right - 4, iconRect.Top + 4);
        }

        string display = _value.HasValue
            ? _value.Value.ToString(_format, CultureInfo.CurrentCulture)
            : _placeholderText;
        Rectangle textBounds = new Rectangle(
            DpiHelper.Scale(this, 10),
            0,
            Math.Max(0, iconLeft - DpiHelper.Scale(this, 16)),
            Height);
        TextRenderer.DrawText(
            graphics,
            display,
            Font,
            textBounds,
            _value.HasValue && active ? tokens.TextPrimary : (active ? tokens.TextSecondary : tokens.TextDisabled),
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }

    /// <inheritdoc />
    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (!Enabled || e.Button != MouseButtons.Left) return;
        Focus();
        if (DroppedDown) CloseCalendar();
        else OpenCalendar();
    }

    /// <inheritdoc />
    protected override bool IsInputKey(Keys keyData)
    {
        // Claim the keys that open/toggle the dropdown (F4, Alt+Down, Space, Enter).
        // Escape and date navigation are handled by the hosted calendar dropdown.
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
            if (DroppedDown) CloseCalendar();
            else OpenCalendar();
            e.Handled = true;
        }
        else if (e.KeyCode == Keys.Escape && DroppedDown)
        {
            CloseCalendar();
            e.Handled = true;
        }
        else if ((e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space) && !DroppedDown)
        {
            OpenCalendar();
            e.Handled = true;
        }
    }

    /// <inheritdoc />
    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        if (!Enabled) CloseCalendar();
        Invalidate();
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (_calendar != null)
            {
                _calendar.SelectedDateChanged -= Calendar_SelectedDateChanged;
                _calendar.DisplayMonthChanged -= Calendar_DisplayMonthChanged;
            }
            _dropDown?.Dispose();
            _dropDown = null;
            _calendar = null;
        }
        base.Dispose(disposing);
    }

    private void EnsureDropDown()
    {
        if (_dropDown != null) return;
        _calendar = new ModernCalendar
        {
            Size = new Size(300, 280),
            MinDate = _minDate,
            MaxDate = _maxDate
        };
        _calendar.SelectedDateChanged += Calendar_SelectedDateChanged;
        _calendar.DisplayMonthChanged += Calendar_DisplayMonthChanged;

        var host = new ToolStripControlHost(_calendar)
        {
            AutoSize = false,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            Size = _calendar.Size
        };
        _dropDown = new ToolStripDropDown
        {
            AutoSize = true,
            Padding = Padding.Empty,
            Margin = Padding.Empty,
            DropShadowEnabled = true
        };
        _dropDown.Items.Add(host);
        _dropDown.Closed += (_, _) =>
        {
            Invalidate();
            if (!IsDisposed && Enabled && !ContainsFocus) Focus();
        };
    }

    private void SyncCalendar()
    {
        if (_calendar == null) return;
        _syncing = true;
        try
        {
            _calendar.MinDate = _minDate;
            _calendar.MaxDate = _maxDate;
            _calendar.SelectedDate = _value;
            if (_value.HasValue)
            {
                _calendar.DisplayMonth = _value.Value;
            }
        }
        finally
        {
            _syncing = false;
        }
    }

    private void Calendar_SelectedDateChanged(object? sender, EventArgs e)
    {
        if (_syncing || _calendar == null) return;
        DateTime? selected = _calendar.SelectedDate;
        Value = selected;
        if (selected.HasValue) CloseCalendar();
    }

    private void Calendar_DisplayMonthChanged(object? sender, EventArgs e)
    {
        // The calendar manages its own displayed month while open.
    }

    private bool ClampValue()
    {
        if (!_value.HasValue) return false;
        DateTime clamped = ClampDate(_value.Value);
        if (clamped == _value.Value) return false;
        _value = clamped;
        return true;
    }

    private DateTime ClampDate(DateTime value)
    {
        if (value < _minDate) return _minDate;
        if (value > _maxDate) return _maxDate;
        return value;
    }

    private Color GetParentBackColor()
    {
        Color color = Parent?.BackColor ?? SystemColors.Control;
        return color.A == 0 ? SystemColors.Control : color;
    }
}
