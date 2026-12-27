using System;
using System.Collections.Generic;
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
/// A token-themed time picker with a dropdown list of time options and keyboard support.
/// </summary>
[DebuggerStepThrough]
[ToolboxItem(true)]
[DefaultEvent("ValueChanged")]
[DefaultProperty("Value")]
[Description("A token-themed time picker with a dropdown list of time options.")]
public class ModernTimePicker : TokenControl
{
    private const int MaxOptions = 96;
    private TimeSpan? _value;
    private TimeSpan _interval = TimeSpan.FromMinutes(15);
    private TimeSpan _minimum = TimeSpan.Zero;
    private TimeSpan _maximum = new TimeSpan(23, 59, 0);
    private string _format = "hh\\:mm";
    private bool _syncing;
    private ToolStripDropDown? _dropDown;
    private ToolStripControlHost? _host;
    private TimeOptionListBox? _listBox;

    /// <summary>
    /// Initializes a new time picker.
    /// </summary>
    public ModernTimePicker()
    {
        TabStop = true;
        AccessibleRole = AccessibleRole.ComboBox;
        Size = new Size(160, 34);
    }

    /// <summary>
    /// Raised when the selected time changes.
    /// </summary>
    public event EventHandler? ValueChanged;

    /// <summary>
    /// Gets or sets the selected time, or null when no time is selected.
    /// </summary>
    [Category("Modern Time Picker")]
    [DefaultValue(null)]
    [Description("The selected time, or null when no time is selected.")]
    public TimeSpan? Value
    {
        get => _value;
        set
        {
            TimeSpan? next = value.HasValue ? ClampTime(value.Value) : (TimeSpan?)null;
            if (_value == next) return;
            _value = next;
            OnValueChanged(EventArgs.Empty);
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the interval between dropdown time options.
    /// </summary>
    [Category("Modern Time Picker")]
    [DefaultValue(900000000L)]
    [Description("Interval between dropdown time options.")]
    public TimeSpan Interval
    {
        get => _interval;
        set
        {
            TimeSpan clamped = value <= TimeSpan.Zero ? TimeSpan.FromMinutes(15) : value;
            if (_interval == clamped) return;
            _interval = clamped;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the minimum selectable time.
    /// </summary>
    [Category("Modern Time Picker")]
    [DefaultValue(false)]
    [Description("Minimum selectable time.")]
    public TimeSpan Minimum
    {
        get => _minimum;
        set
        {
            TimeSpan clamped = ClampTime(value);
            if (_minimum == clamped) return;
            _minimum = clamped;
            if (_maximum < _minimum) _maximum = _minimum;
            ClampValueToRange();
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the maximum selectable time.
    /// </summary>
    [Category("Modern Time Picker")]
    [DefaultValue(true)]
    [Description("Maximum selectable time.")]
    public TimeSpan Maximum
    {
        get => _maximum;
        set
        {
            TimeSpan clamped = ClampTime(value);
            if (_maximum == clamped) return;
            _maximum = clamped;
            if (_minimum > _maximum) _minimum = _maximum;
            ClampValueToRange();
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the time display format.
    /// </summary>
    [Category("Modern Time Picker")]
    [DefaultValue("hh\\:mm")]
    [Description("Time display format using standard time format specifiers.")]
    public string Format
    {
        get => _format;
        set
        {
            string next = string.IsNullOrEmpty(value) ? "hh\\:mm" : value;
            if (string.Equals(_format, next, StringComparison.Ordinal)) return;
            _format = next;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets whether the dropdown is currently open.
    /// </summary>
    [Browsable(false)]
    public bool DroppedDown => _dropDown != null && _dropDown.Visible;

    /// <summary>
    /// Raises the <see cref="ValueChanged"/> event.
    /// </summary>
    protected virtual void OnValueChanged(EventArgs e)
    {
        ValueChanged?.Invoke(this, e);
    }

    /// <summary>
    /// Opens the time options dropdown.
    /// </summary>
    public void OpenDropDown()
    {
        if (!Enabled || DroppedDown) return;
        EnsureDropDown();
        if (_listBox == null || _host == null || _dropDown == null) return;
        SyncListBox();
        int width = Math.Max(Width, MeasureDropdownWidth());
        int rowHeight = DpiHelper.Scale(this, 30);
        int height = Math.Min(DpiHelper.Scale(this, 220), Math.Max(rowHeight + DpiHelper.Scale(this, 8), OptionCount() * rowHeight + DpiHelper.Scale(this, 8)));
        _listBox.Size = new Size(width, height);
        _host.Size = _listBox.Size;
        _dropDown.Show(this, new Point(0, Height));
        _listBox.Focus();
        Invalidate();
    }

    /// <summary>
    /// Closes the dropdown if open.
    /// </summary>
    public void CloseDropDown()
    {
        if (_dropDown != null && _dropDown.Visible)
        {
            _dropDown.Close();
        }
        Invalidate();
    }

    /// <inheritdoc />
    public override Size GetPreferredSize(Size proposedSize)
    {
        string display = GetDisplayText();
        int textWidth = string.IsNullOrEmpty(display) ? 0 : TextRenderer.MeasureText(display, Font).Width;
        int width = Math.Max(DpiHelper.Scale(this, 100), textWidth + DpiHelper.Scale(this, 48));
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

        Color fill = !Enabled
            ? tokens.SurfaceDisabled
            : DroppedDown || State.Pressed
                ? tokens.SurfacePressed
                : State.Hovered ? tokens.SurfaceHover : tokens.Surface;
        Color border = !Enabled
            ? tokens.BorderDisabled
            : DroppedDown || State.Focused ? tokens.BorderFocus : State.Hovered ? tokens.BorderHover : tokens.Border;

        using (GraphicsPath path = GraphicsPathFactory.CreateRoundedRectangle(bounds, tokens.SmallCornerRadius))
        using (var fillBrush = new SolidBrush(fill))
        using (var borderPen = new Pen(border, DroppedDown || State.Focused ? 1.6f : 1f))
        {
            graphics.FillPath(fillBrush, path);
            graphics.DrawPath(borderPen, path);
        }

        int chevronSize = DpiHelper.Scale(this, 8);
        float cx = bounds.Right - DpiHelper.Scale(this, 14) - chevronSize / 2f;
        float cy = bounds.Top + bounds.Height / 2f;
        Color foreground = Enabled ? tokens.TextPrimary : tokens.TextDisabled;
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

        string display = GetDisplayText();
        Rectangle textBounds = new Rectangle(
            (int)bounds.Left + DpiHelper.Scale(this, 10),
            0,
            Math.Max(0, (int)bounds.Width - DpiHelper.Scale(this, 40)),
            Height);
        TextRenderer.DrawText(
            graphics,
            display,
            Font,
            textBounds,
            string.IsNullOrEmpty(display) && Enabled ? tokens.TextSecondary : foreground,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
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
        // Claim the keys that open/toggle the dropdown and step the value (F4, Alt+Down,
        // arrows, PageUp/PageDown, Space, Enter). Escape is handled by the dropdown.
        return KeyboardInput.KeyCode(keyData) == Keys.F4
            || KeyboardInput.IsNavigationKey(keyData)
            || KeyboardInput.IsActivationKey(keyData)
            || base.IsInputKey(keyData);
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!Enabled) return;
        if (e.KeyCode == Keys.F4 || (e.Alt && e.KeyCode == Keys.Down) || (!DroppedDown && (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)))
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
        else if (!DroppedDown)
        {
            switch (e.KeyCode)
            {
                case Keys.Up:
                    StepValue(1);
                    e.Handled = true;
                    break;
                case Keys.Down:
                    StepValue(-1);
                    e.Handled = true;
                    break;
                case Keys.PageUp:
                    StepValue(4);
                    e.Handled = true;
                    break;
                case Keys.PageDown:
                    StepValue(-4);
                    e.Handled = true;
                    break;
            }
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

    internal TimeSpan? GetOptionAt(int index)
    {
        int count = OptionCount();
        if (index < 0 || index >= count) return null;
        long ticks = _minimum.Ticks + (long)index * _interval.Ticks;
        if (ticks > _maximum.Ticks) return null;
        return new TimeSpan(ticks);
    }

    internal int OptionCount()
    {
        long rangeTicks = (_maximum - _minimum).Ticks;
        if (rangeTicks <= 0) return 1;
        return (int)Math.Min(MaxOptions, rangeTicks / _interval.Ticks + 1);
    }

    private void StepValue(int direction)
    {
        TimeSpan next = _value.HasValue
            ? _value.Value + TimeSpan.FromTicks(_interval.Ticks * direction)
            : (direction > 0 ? _minimum : _maximum);
        Value = next;
    }

    private void EnsureDropDown()
    {
        if (_dropDown != null) return;
        _listBox = new TimeOptionListBox
        {
            ThemeMode = EffectiveThemeMode,
            DesignStyle = EffectiveDesignStyle
        };
        _listBox.OptionSelected += index =>
        {
            if (_syncing) return;
            TimeSpan? option = GetOptionAt(index);
            if (option.HasValue)
            {
                Value = option.Value;
                CloseDropDown();
            }
        };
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
            if (!IsDisposed && Enabled && !ContainsFocus)
            {
                Focus();
            }
            Invalidate();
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
            _listBox.ItemHeight = 30;
            _listBox.Items.Clear();
            int count = OptionCount();
            int selectedIndex = -1;
            for (int i = 0; i < count; i++)
            {
                TimeSpan? option = GetOptionAt(i);
                if (!option.HasValue) break;
                _listBox.Items.Add(FormatTime(option.Value));
                if (_value.HasValue && option.Value == _value.Value)
                {
                    selectedIndex = i;
                }
            }
            _listBox.SelectedIndex = selectedIndex;
        }
        finally
        {
            _syncing = false;
        }
    }

    private void ClampValueToRange()
    {
        if (!_value.HasValue) return;
        TimeSpan clamped = ClampTime(_value.Value);
        if (_value == clamped) return;
        _value = clamped;
        OnValueChanged(EventArgs.Empty);
        Invalidate();
    }

    private TimeSpan ClampTime(TimeSpan value)
    {
        if (value < _minimum) return _minimum;
        if (value > _maximum) return _maximum;
        return value;
    }

    private string FormatTime(TimeSpan value)
    {
        try
        {
            return value.ToString(_format, CultureInfo.CurrentCulture);
        }
        catch (FormatException)
        {
            return value.ToString("hh\\:mm", CultureInfo.CurrentCulture);
        }
    }

    private string GetDisplayText()
    {
        return _value.HasValue ? FormatTime(_value.Value) : string.Empty;
    }

    private int MeasureDropdownWidth()
    {
        int max = Width;
        for (int i = 0; i < OptionCount(); i++)
        {
            TimeSpan? option = GetOptionAt(i);
            if (!option.HasValue) break;
            int measured = TextRenderer.MeasureText(FormatTime(option.Value), Font).Width + DpiHelper.Scale(this, 44);
            if (measured > max) max = measured;
        }
        return max;
    }

    private Color GetParentBackColor()
    {
        Color color = Parent?.BackColor ?? SystemColors.Control;
        return color.A == 0 ? SystemColors.Control : color;
    }

    private sealed class TimeOptionListBox : TokenControl
    {
        private readonly List<string> _items = new List<string>();
        private int _selectedIndex = -1;
        private int _hoverIndex = -1;
        private int _topIndex;
        private int _itemHeight = 30;

        public TimeOptionListBox()
        {
            TabStop = true;
            Size = new Size(160, 150);
        }

        public event Action<int>? OptionSelected;

        public List<string> Items => _items;

        public int SelectedIndex
        {
            get => _selectedIndex;
            set
            {
                int next = value < 0 || value >= _items.Count ? -1 : value;
                if (_selectedIndex == next) return;
                _selectedIndex = next;
                EnsureSelectionVisible();
                Invalidate();
            }
        }

        public int ItemHeight
        {
            get => _itemHeight;
            set
            {
                int clamped = Math.Max(18, value);
                if (_itemHeight == clamped) return;
                _itemHeight = clamped;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (e == null) throw new ArgumentNullException(nameof(e));
            base.OnPaint(e);

            Graphics graphics = e.Graphics;
            PrepareGraphics(graphics);
            graphics.Clear(GetParentBackColor());

            DesignTokens tokens = ResolveTokens();
            Rectangle bounds = new Rectangle(1, 1, Math.Max(0, Width - 3), Math.Max(0, Height - 3));
            if (bounds.Width <= 0 || bounds.Height <= 0) return;

            using (GraphicsPath path = GraphicsPathFactory.CreateRoundedRectangle(bounds, tokens.SmallCornerRadius))
            using (var fill = new SolidBrush(tokens.SurfaceElevated))
            using (var border = new Pen(tokens.Border, 1f))
            {
                graphics.FillPath(fill, path);
                graphics.DrawPath(border, path);
            }

            int rowHeight = DpiHelper.Scale(this, _itemHeight);
            int visibleCount = Math.Max(1, bounds.Height / rowHeight);
            int maxTop = Math.Max(0, _items.Count - visibleCount);
            _topIndex = Math.Max(0, Math.Min(_topIndex, maxTop));

            GraphicsState state = graphics.Save();
            graphics.SetClip(bounds);
            for (int row = 0; row < visibleCount; row++)
            {
                int index = _topIndex + row;
                if (index >= _items.Count) break;
                Rectangle rowRect = new Rectangle(bounds.Left, bounds.Top + row * rowHeight, bounds.Width, rowHeight);
                if (index == _selectedIndex || index == _hoverIndex)
                {
                    using var highlight = new SolidBrush(index == _selectedIndex ? tokens.Primary : tokens.SurfaceHover);
                    graphics.FillRectangle(highlight, rowRect);
                }
                Color textColor = index == _selectedIndex
                    ? tokens.OnPrimary
                    : tokens.TextPrimary;
                TextRenderer.DrawText(
                    graphics,
                    _items[index],
                    Font,
                    Rectangle.Inflate(rowRect, -DpiHelper.Scale(this, 10), 0),
                    textColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }
            graphics.Restore(state);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (!Enabled || e.Button != MouseButtons.Left) return;
            int index = HitTest(e.Location);
            if (index >= 0)
            {
                SelectedIndex = index;
                OptionSelected?.Invoke(index);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int index = HitTest(e.Location);
            if (_hoverIndex != index)
            {
                _hoverIndex = index;
                Invalidate();
            }
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if (!Enabled || e.Delta == 0 || _items.Count == 0) return;
            int rowHeight = DpiHelper.Scale(this, _itemHeight);
            int visibleCount = Math.Max(1, (Height - 2) / rowHeight);
            int maxTop = Math.Max(0, _items.Count - visibleCount);
            int next = e.Delta > 0 ? _topIndex - 1 : _topIndex + 1;
            next = Math.Max(0, Math.Min(next, maxTop));
            if (next != _topIndex)
            {
                _topIndex = next;
                Invalidate();
            }
        }

        protected override bool IsInputKey(Keys keyData)
        {
            // Claim navigation and activation keys so arrows move the selection and
            // Enter/Space confirm it instead of being filtered out for focus management.
            return KeyboardInput.IsNavigationKey(keyData) || KeyboardInput.IsActivationKey(keyData) || base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (!Enabled || _items.Count == 0) return;
            switch (e.KeyCode)
            {
                case Keys.Down:
                    SelectedIndex = Math.Min(_items.Count - 1, _selectedIndex + 1);
                    e.Handled = true;
                    break;
                case Keys.Up:
                    SelectedIndex = Math.Max(0, _selectedIndex - 1);
                    e.Handled = true;
                    break;
                case Keys.Enter:
                case Keys.Space:
                    if (_selectedIndex >= 0)
                    {
                        OptionSelected?.Invoke(_selectedIndex);
                    }
                    e.Handled = true;
                    break;
            }
        }

        private int HitTest(Point point)
        {
            if (!Enabled || _items.Count == 0) return -1;
            Rectangle bounds = new Rectangle(1, 1, Math.Max(0, Width - 3), Math.Max(0, Height - 3));
            if (!bounds.Contains(point)) return -1;
            int rowHeight = DpiHelper.Scale(this, _itemHeight);
            int row = (point.Y - bounds.Top) / rowHeight;
            int index = _topIndex + row;
            return index >= 0 && index < _items.Count ? index : -1;
        }

        private void EnsureSelectionVisible()
        {
            if (_selectedIndex < 0) return;
            int rowHeight = DpiHelper.Scale(this, _itemHeight);
            Rectangle bounds = new Rectangle(1, 1, Math.Max(0, Width - 3), Math.Max(0, Height - 3));
            int visibleCount = Math.Max(1, bounds.Height / rowHeight);
            if (_selectedIndex < _topIndex) _topIndex = _selectedIndex;
            if (_selectedIndex >= _topIndex + visibleCount) _topIndex = _selectedIndex - visibleCount + 1;
            _topIndex = Math.Max(0, Math.Min(_topIndex, Math.Max(0, _items.Count - visibleCount)));
        }

        private Color GetParentBackColor()
        {
            Color color = Parent?.BackColor ?? SystemColors.Control;
            return color.A == 0 ? SystemColors.Control : color;
        }
    }
}
