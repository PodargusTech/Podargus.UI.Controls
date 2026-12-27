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
/// A token-themed month calendar with keyboard and mouse date selection.
/// </summary>
[DebuggerStepThrough]
[ToolboxItem(true)]
[DefaultEvent("SelectedDateChanged")]
[DefaultProperty("SelectedDate")]
[Description("A token-themed month calendar supporting date selection and month navigation.")]
public class ModernCalendar : TokenControl
{
    private const int HeaderHeight = 36;
    private const int WeekdayHeight = 26;
    private const int CellRows = 6;

    private DateTime _displayMonth;
    private DateTime? _selectedDate;
    private DateTime _minDate = new DateTime(1900, 1, 1);
    private DateTime _maxDate = new DateTime(9999, 12, 31);
    private DayOfWeek _firstDayOfWeek = DayOfWeek.Sunday;
    private bool _showOutsideDays = true;
    private DateTime? _hoverDate;
    private int _hotNavigation;

    /// <summary>
    /// Initializes a new calendar displaying the current month.
    /// </summary>
    public ModernCalendar()
    {
        DateTime today = DateTime.Today;
        _displayMonth = new DateTime(today.Year, today.Month, 1);
        TabStop = true;
        AccessibleRole = AccessibleRole.Table;
        Size = new Size(300, 280);
        Cursor = Cursors.Default;
    }

    /// <summary>
    /// Raised when <see cref="SelectedDate"/> changes.
    /// </summary>
    public event EventHandler? SelectedDateChanged;

    /// <summary>
    /// Raised when <see cref="DisplayMonth"/> changes.
    /// </summary>
    public event EventHandler? DisplayMonthChanged;

    /// <summary>
    /// Gets or sets the selected date, or null when no date is selected.
    /// </summary>
    [Category("Modern Calendar")]
    [DefaultValue(null)]
    [Description("Selected date, or null when no date is selected.")]
    public DateTime? SelectedDate
    {
        get => _selectedDate;
        set
        {
            DateTime? next = value.HasValue ? ClampDate(value.Value.Date) : (DateTime?)null;
            if (_selectedDate == next) return;
            _selectedDate = next;
            if (next.HasValue)
            {
                SetDisplayMonth(new DateTime(next.Value.Year, next.Value.Month, 1), notify: true);
            }
            OnSelectedDateChanged(EventArgs.Empty);
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the month shown by the calendar. The day is normalized to the first of the month.
    /// </summary>
    [Category("Modern Calendar")]
    [Description("Month shown by the calendar.")]
    public DateTime DisplayMonth
    {
        get => _displayMonth;
        set
        {
            SetDisplayMonth(new DateTime(value.Year, value.Month, 1), notify: true);
        }
    }

    /// <summary>
    /// Gets or sets the earliest selectable date.
    /// </summary>
    [Category("Modern Calendar")]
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
            DateTime? clamped = _selectedDate.HasValue ? ClampDate(_selectedDate.Value) : (DateTime?)null;
            bool selectionChanged = _selectedDate != clamped;
            _selectedDate = clamped;
            ClampDisplayMonth();
            if (selectionChanged) OnSelectedDateChanged(EventArgs.Empty);
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the latest selectable date.
    /// </summary>
    [Category("Modern Calendar")]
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
            DateTime? clamped = _selectedDate.HasValue ? ClampDate(_selectedDate.Value) : (DateTime?)null;
            bool selectionChanged = _selectedDate != clamped;
            _selectedDate = clamped;
            ClampDisplayMonth();
            if (selectionChanged) OnSelectedDateChanged(EventArgs.Empty);
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the first day of the week column.
    /// </summary>
    [Category("Modern Calendar")]
    [DefaultValue(DayOfWeek.Sunday)]
    [Description("First day of the week shown in the grid.")]
    public DayOfWeek FirstDayOfWeek
    {
        get => _firstDayOfWeek;
        set
        {
            if (_firstDayOfWeek == value) return;
            _firstDayOfWeek = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets whether dates outside <see cref="DisplayMonth"/> are painted.
    /// </summary>
    [Category("Modern Calendar")]
    [DefaultValue(true)]
    [Description("Whether adjacent-month days are painted in the grid.")]
    public bool ShowOutsideDays
    {
        get => _showOutsideDays;
        set
        {
            if (_showOutsideDays == value) return;
            _showOutsideDays = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Raises the <see cref="SelectedDateChanged"/> event.
    /// </summary>
    protected virtual void OnSelectedDateChanged(EventArgs e)
    {
        SelectedDateChanged?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the <see cref="DisplayMonthChanged"/> event.
    /// </summary>
    protected virtual void OnDisplayMonthChanged(EventArgs e)
    {
        DisplayMonthChanged?.Invoke(this, e);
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
        Rectangle bounds = new Rectangle(1, 1, Math.Max(0, Width - 3), Math.Max(0, Height - 3));
        if (bounds.Width <= 0 || bounds.Height <= 0) return;

        float radius = Math.Max(8f, tokens.SmallCornerRadius + 4f);
        Color borderColor = !Enabled
            ? tokens.BorderDisabled
            : State.Focused ? tokens.BorderFocus : tokens.Border;
        using (GraphicsPath path = GraphicsPathFactory.CreateRoundedRectangle(bounds, radius))
        using (var fill = new SolidBrush(Enabled ? tokens.Surface : tokens.SurfaceDisabled))
        using (var border = new Pen(borderColor, State.Focused ? 1.6f : 1f))
        {
            graphics.FillPath(fill, path);
            graphics.DrawPath(border, path);
        }

        DrawHeader(graphics, tokens);
        DrawWeekdays(graphics, tokens);
        DrawDays(graphics, tokens);
    }

    /// <inheritdoc />
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        int nav = HitTestNavigation(e.Location);
        DateTime? date = nav < 0 ? GetDateAt(e.Location) : null;
        if (nav != _hotNavigation || date != _hoverDate)
        {
            _hotNavigation = nav;
            _hoverDate = date;
            Cursor = nav >= 0 || date.HasValue ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (_hotNavigation >= 0 || _hoverDate.HasValue)
        {
            _hotNavigation = -1;
            _hoverDate = null;
            Cursor = Cursors.Default;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (!Enabled || e.Button != MouseButtons.Left) return;
        Focus();

        int nav = HitTestNavigation(e.Location);
        if (nav == 0)
        {
            ChangeMonth(-1);
            return;
        }
        if (nav == 1)
        {
            ChangeMonth(1);
            return;
        }

        DateTime? date = GetDateAt(e.Location);
        if (date.HasValue && IsDateInRange(date.Value))
        {
            SelectedDate = date.Value;
        }
    }

    /// <inheritdoc />
    protected override void OnMouseWheel(MouseEventArgs e)
    {
        base.OnMouseWheel(e);
        if (!Enabled || e.Delta == 0) return;
        ChangeMonth(e.Delta > 0 ? -1 : 1);
    }

    /// <inheritdoc />
    protected override bool IsInputKey(Keys keyData)
    {
        // Claim navigation and activation keys so arrows/PageUp/PageDown move the date
        // cursor and Enter/Space select instead of being filtered for focus management.
        return KeyboardInput.IsNavigationKey(keyData)
            || KeyboardInput.IsActivationKey(keyData)
            || base.IsInputKey(keyData);
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!Enabled) return;
        if (e.KeyCode == Keys.PageUp)
        {
            ChangeMonth(-1);
            e.Handled = true;
            return;
        }
        if (e.KeyCode == Keys.PageDown)
        {
            ChangeMonth(1);
            e.Handled = true;
            return;
        }

        int deltaDays = e.KeyCode == Keys.Left ? -1
            : e.KeyCode == Keys.Right ? 1
            : e.KeyCode == Keys.Up ? -7
            : e.KeyCode == Keys.Down ? 7
            : 0;
        if (deltaDays == 0)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
            {
                if (!SelectedDate.HasValue)
                {
                    DateTime today = ClampDate(DateTime.Today);
                    if (today.Year == _displayMonth.Year && today.Month == _displayMonth.Month)
                        SelectedDate = today;
                }
                e.Handled = true;
            }
            return;
        }

        DateTime baseDate = SelectedDate ?? new DateTime(_displayMonth.Year, _displayMonth.Month, 1);
        DateTime candidate = baseDate.AddDays(deltaDays);
        if (IsDateInRange(candidate))
        {
            SelectedDate = candidate;
        }
        e.Handled = true;
    }

    internal Rectangle GetDayBounds(DateTime date)
    {
        DateTime target = date.Date;
        DateTime gridStart = GetGridStart();
        int offset = (int)(target - gridStart).TotalDays;
        if (offset < 0 || offset >= CellRows * 7) return Rectangle.Empty;

        int row = offset / 7;
        int column = offset % 7;
        int gridTop = HeaderHeight + WeekdayHeight;
        int cellHeight = Math.Max(1, (Height - gridTop) / CellRows);
        int left = column * Width / 7;
        int right = (column + 1) * Width / 7;
        return new Rectangle(left, gridTop + row * cellHeight, Math.Max(1, right - left), cellHeight);
    }

    internal void ChangeMonth(int offset)
    {
        int minMonth = _minDate.Year * 12 + _minDate.Month;
        int maxMonth = _maxDate.Year * 12 + _maxDate.Month;
        int target = _displayMonth.Year * 12 + _displayMonth.Month + offset;
        int clamped = Math.Max(minMonth, Math.Min(maxMonth, target));
        int year = (clamped - 1) / 12;
        int month = clamped - year * 12;
        SetDisplayMonth(new DateTime(year, month, 1), notify: true);
    }

    private void DrawHeader(Graphics graphics, DesignTokens tokens)
    {
        Rectangle prev = GetNavigationBounds(0);
        Rectangle next = GetNavigationBounds(1);
        if (_hotNavigation == 0) DrawNavHover(graphics, tokens, prev);
        if (_hotNavigation == 1) DrawNavHover(graphics, tokens, next);

        Color navColor = Enabled ? tokens.TextSecondary : tokens.TextDisabled;
        using var navPen = new Pen(navColor, Math.Max(1.6f, DpiHelper.Scale(this, 1.8f)))
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        };
        DrawChevron(graphics, navPen, prev, -1f);
        DrawChevron(graphics, navPen, next, 1f);

        string monthText = _displayMonth.ToString("MMMM yyyy", CultureInfo.CurrentCulture);
        using var headerFont = new Font(Font, FontStyle.Bold);
        Rectangle titleBounds = new Rectangle(prev.Right + 4, 4, Math.Max(0, next.Left - prev.Right - 8), HeaderHeight - 8);
        TextRenderer.DrawText(
            graphics,
            monthText,
            headerFont,
            titleBounds,
            Enabled ? tokens.TextPrimary : tokens.TextDisabled,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }

    private void DrawWeekdays(Graphics graphics, DesignTokens tokens)
    {
        string[] names = CultureInfo.CurrentCulture.DateTimeFormat.AbbreviatedDayNames;
        int startIndex = (int)_firstDayOfWeek;
        for (int column = 0; column < 7; column++)
        {
            string label = names[(startIndex + column) % 7];
            int left = column * Width / 7;
            int right = (column + 1) * Width / 7;
            Rectangle bounds = new Rectangle(left, HeaderHeight, Math.Max(1, right - left), WeekdayHeight);
            TextRenderer.DrawText(
                graphics,
                label,
                Font,
                bounds,
                Enabled ? tokens.TextSecondary : tokens.TextDisabled,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }
    }

    private void DrawDays(Graphics graphics, DesignTokens tokens)
    {
        DateTime gridStart = GetGridStart();
        DateTime today = DateTime.Today;

        for (int i = 0; i < CellRows * 7; i++)
        {
            DateTime date = gridStart.AddDays(i);
            bool inMonth = date.Month == _displayMonth.Month && date.Year == _displayMonth.Year;
            if (!inMonth && !_showOutsideDays) continue;

            Rectangle cell = GetDayBounds(date);
            if (cell.Width <= 1 || cell.Height <= 1) continue;

            bool enabledDate = Enabled && IsDateInRange(date);
            bool selected = _selectedDate.HasValue && _selectedDate.Value.Date == date;
            bool isToday = date == today;
            bool hovered = _hoverDate.HasValue && _hoverDate.Value.Date == date && enabledDate;

            int diameter = Math.Max(18, Math.Min(cell.Width, cell.Height) - DpiHelper.Scale(this, 4));
            Rectangle dayRect = new Rectangle(
                cell.Left + (cell.Width - diameter) / 2,
                cell.Top + (cell.Height - diameter) / 2,
                diameter,
                diameter);

            if (hovered && !selected)
            {
                using var hoverPath = GraphicsPathFactory.CreateRoundedRectangle(dayRect, diameter / 2f);
                using var hoverBrush = new SolidBrush(tokens.SurfaceHover);
                graphics.FillPath(hoverBrush, hoverPath);
            }
            if (selected)
            {
                using var selectedPath = GraphicsPathFactory.CreateRoundedRectangle(dayRect, diameter / 2f);
                using var selectedBrush = new SolidBrush(Enabled ? tokens.Primary : tokens.PrimaryDisabled);
                graphics.FillPath(selectedBrush, selectedPath);
            }
            else if (isToday)
            {
                Rectangle ringRect = Rectangle.Inflate(dayRect, -1, -1);
                using var ringPath = GraphicsPathFactory.CreateRoundedRectangle(ringRect, Math.Max(1f, (ringRect.Width) / 2f));
                using var ringPen = new Pen(Enabled ? tokens.Primary : tokens.BorderDisabled, Math.Max(1.2f, DpiHelper.Scale(this, 1.3f)));
                graphics.DrawPath(ringPen, ringPath);
            }

            Color textColor;
            if (selected)
            {
                textColor = Enabled ? tokens.OnPrimary : tokens.TextDisabled;
            }
            else if (!enabledDate)
            {
                textColor = tokens.TextDisabled;
            }
            else if (!inMonth)
            {
                textColor = tokens.TextSecondary;
            }
            else
            {
                textColor = tokens.TextPrimary;
            }

            Rectangle textBounds = new Rectangle(cell.Left, cell.Top, cell.Width, cell.Height);
            TextRenderer.DrawText(
                graphics,
                date.Day.ToString(CultureInfo.CurrentCulture),
                Font,
                textBounds,
                textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }

        if (State.Focused && ShowFocusCues)
        {
            Rectangle focusRect = new Rectangle(3, 3, Math.Max(0, Width - 7), Math.Max(0, Height - 7));
            using var focusPath = GraphicsPathFactory.CreateRoundedRectangle(focusRect, Math.Max(6f, tokens.SmallCornerRadius + 2f));
            using var focusPen = new Pen(tokens.FocusRing, Math.Max(1f, DpiHelper.Scale(this, 1.4f)));
            graphics.DrawPath(focusPen, focusPath);
        }
    }

    private void DrawNavHover(Graphics graphics, DesignTokens tokens, Rectangle bounds)
    {
        using var brush = new SolidBrush(tokens.SurfaceHover);
        using var path = GraphicsPathFactory.CreateRoundedRectangle(bounds, Math.Max(4f, tokens.SmallCornerRadius));
        graphics.FillPath(brush, path);
    }

    private static void DrawChevron(Graphics graphics, Pen pen, Rectangle bounds, float direction)
    {
        float cx = bounds.Left + bounds.Width / 2f;
        float cy = bounds.Top + bounds.Height / 2f;
        float halfWidth = Math.Min(bounds.Width / 4f, 4f);
        float halfHeight = Math.Min(bounds.Height / 4f, 6f);
        PointF[] points =
        {
            new PointF(cx - direction * halfWidth, cy - halfHeight),
            new PointF(cx + direction * halfWidth, cy),
            new PointF(cx - direction * halfWidth, cy + halfHeight)
        };
        graphics.DrawLines(pen, points);
    }

    private Rectangle GetNavigationBounds(int index)
    {
        return index == 0
            ? new Rectangle(8, 6, 28, HeaderHeight - 12)
            : new Rectangle(Math.Max(8, Width - 36), 6, 28, HeaderHeight - 12);
    }

    private int HitTestNavigation(Point point)
    {
        if (GetNavigationBounds(0).Contains(point)) return 0;
        if (GetNavigationBounds(1).Contains(point)) return 1;
        return -1;
    }

    private DateTime? GetDateAt(Point point)
    {
        int gridTop = HeaderHeight + WeekdayHeight;
        if (point.X < 0 || point.Y < gridTop || point.X >= Width || point.Y >= Height) return null;
        int cellHeight = Math.Max(1, (Height - gridTop) / CellRows);
        int row = Math.Min(CellRows - 1, (point.Y - gridTop) / cellHeight);
        int column = Math.Max(0, Math.Min(6, point.X * 7 / Math.Max(1, Width)));
        return GetGridStart().AddDays(row * 7 + column);
    }

    private DateTime GetGridStart()
    {
        DateTime first = new DateTime(_displayMonth.Year, _displayMonth.Month, 1);
        int offset = ((int)first.DayOfWeek - (int)_firstDayOfWeek + 7) % 7;
        return first.AddDays(-offset);
    }

    private void SetDisplayMonth(DateTime value, bool notify)
    {
        int minMonth = _minDate.Year * 12 + _minDate.Month;
        int maxMonth = _maxDate.Year * 12 + _maxDate.Month;
        int target = value.Year * 12 + value.Month;
        int clamped = Math.Max(minMonth, Math.Min(maxMonth, target));
        int year = (clamped - 1) / 12;
        int month = clamped - year * 12;
        DateTime normalized = new DateTime(year, month, 1);
        if (_displayMonth == normalized) return;
        _displayMonth = normalized;
        if (notify) OnDisplayMonthChanged(EventArgs.Empty);
        Invalidate();
    }

    private void ClampDisplayMonth()
    {
        SetDisplayMonth(_displayMonth, notify: true);
    }

    private DateTime ClampDate(DateTime value)
    {
        if (value < _minDate) return _minDate;
        if (value > _maxDate) return _maxDate;
        return value;
    }

    private bool IsDateInRange(DateTime value)
    {
        DateTime date = value.Date;
        return date >= _minDate && date <= _maxDate;
    }

    private Color GetParentBackColor()
    {
        Color color = Parent?.BackColor ?? SystemColors.Control;
        return color.A == 0 ? SystemColors.Control : color;
    }
}
