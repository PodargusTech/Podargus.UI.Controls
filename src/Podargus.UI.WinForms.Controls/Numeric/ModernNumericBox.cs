using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using Podargus.UI.WinForms.Core.Dpi;
using Podargus.UI.WinForms.Core.Rendering;
using Podargus.UI.WinForms.Core.Theming;

namespace Podargus.UI.WinForms.Numeric;

/// <summary>
/// A theme-aware numeric input with keyboard stepping and mouse spinner buttons.
/// </summary>
[DebuggerStepThrough]
[ToolboxItem(true)]
[DefaultEvent("ValueChanged")]
[DefaultProperty("Value")]
[Description("A token-themed numeric input with increment/decrement buttons and keyboard stepping.")]
public class ModernNumericBox : TokenControl
{
    private readonly System.Windows.Forms.TextBox _editor;
    private decimal _minimum;
    private decimal _maximum = 100m;
    private decimal _value;
    private decimal _increment = 1m;
    private int _decimalPlaces;
    private bool _readOnly;
    private bool _updatingEditor;
    private int _hotButton = -1;

    /// <summary>
    /// Initializes a new numeric box.
    /// </summary>
    public ModernNumericBox()
    {
        SetStyle(ControlStyles.Selectable, true);

        _editor = new System.Windows.Forms.TextBox
        {
            BorderStyle = BorderStyle.None,
            AutoSize = false,
            TabStop = false,
            TextAlign = HorizontalAlignment.Left,
            Text = FormatValue()
        };
        _editor.KeyDown += Editor_KeyDown;
        _editor.LostFocus += Editor_LostFocus;
        _editor.Enter += Editor_Enter;
        _editor.Leave += Editor_Leave;
        Controls.Add(_editor);

        TabStop = true;
        AccessibleRole = AccessibleRole.SpinButton;
        Size = new Size(140, 32);
        Cursor = Cursors.IBeam;
    }

    /// <summary>
    /// Raised when <see cref="Value"/> changes.
    /// </summary>
    public event EventHandler? ValueChanged;

    /// <summary>
    /// Gets or sets the inclusive minimum value.
    /// </summary>
    [Category("Modern Numeric")]
    [DefaultValue(typeof(decimal), "0")]
    [Description("Inclusive minimum value.")]
    public decimal Minimum
    {
        get => _minimum;
        set
        {
            if (_minimum == value) return;
            _minimum = value;
            if (_maximum < _minimum) _maximum = _minimum;
            Value = _value;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the inclusive maximum value.
    /// </summary>
    [Category("Modern Numeric")]
    [DefaultValue(typeof(decimal), "100")]
    [Description("Inclusive maximum value.")]
    public decimal Maximum
    {
        get => _maximum;
        set
        {
            if (_maximum == value) return;
            _maximum = value;
            if (_minimum > _maximum) _minimum = _maximum;
            Value = _value;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the current clamped value.
    /// </summary>
    [Category("Modern Numeric")]
    [DefaultValue(typeof(decimal), "0")]
    [Description("Current value, clamped to Minimum and Maximum.")]
    public decimal Value
    {
        get => _value;
        set
        {
            decimal clamped = ClampValue(value);
            bool changed = _value != clamped;
            _value = clamped;
            UpdateEditorText();
            if (changed)
            {
                OnValueChanged(EventArgs.Empty);
            }
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the amount added or subtracted by a step.
    /// </summary>
    [Category("Modern Numeric")]
    [DefaultValue(typeof(decimal), "1")]
    [Description("Step amount. Non-positive values are replaced with 1.")]
    public decimal Increment
    {
        get => _increment;
        set
        {
            decimal next = value > 0m ? value : 1m;
            if (_increment == next) return;
            _increment = next;
        }
    }

    /// <summary>
    /// Gets or sets the number of fractional digits shown.
    /// </summary>
    [Category("Modern Numeric")]
    [DefaultValue(0)]
    [Description("Number of fractional digits (0-6).")]
    public int DecimalPlaces
    {
        get => _decimalPlaces;
        set
        {
            int clamped = Math.Max(0, Math.Min(6, value));
            if (_decimalPlaces == clamped) return;
            _decimalPlaces = clamped;
            Value = _value;
        }
    }

    /// <summary>
    /// Gets or sets whether the value can be edited or stepped.
    /// </summary>
    [Category("Modern Numeric")]
    [DefaultValue(false)]
    [Description("When true, typing and stepping are disabled.")]
    public bool ReadOnly
    {
        get => _readOnly;
        set
        {
            if (_readOnly == value) return;
            _readOnly = value;
            _editor.ReadOnly = value;
            Invalidate();
        }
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

        bool active = Enabled && !_readOnly;
        Color fill = Enabled ? tokens.SurfaceElevated : tokens.SurfaceDisabled;
        Color border = !Enabled
            ? tokens.BorderDisabled
            : (_editor.Focused ? tokens.BorderFocus : State.Hovered ? tokens.BorderHover : tokens.Border);
        float radius = tokens.SmallCornerRadius;

        using (GraphicsPath path = GraphicsPathFactory.CreateRoundedRectangle(bounds, radius))
        using (var fillBrush = new SolidBrush(fill))
        using (var borderPen = new Pen(border, _editor.Focused ? 1.6f : 1f))
        {
            graphics.FillPath(fillBrush, path);
            graphics.DrawPath(borderPen, path);
        }

        int buttonWidth = DpiHelper.Scale(this, 24);
        int buttonLeft = Width - buttonWidth - 2;
        int dividerX = buttonLeft;
        using (var dividerPen = new Pen(tokens.Border, 1f))
        {
            graphics.DrawLine(dividerPen, dividerX, 6, dividerX, Math.Max(7, Height - 7));
        }

        Rectangle upRect = new Rectangle(buttonLeft, 2, buttonWidth, Math.Max(1, (Height - 4) / 2));
        Rectangle downRect = new Rectangle(buttonLeft, upRect.Bottom, buttonWidth, Math.Max(1, (Height - 4) - upRect.Height));
        if (active && _hotButton == 0) PaintButtonHover(graphics, tokens, upRect);
        if (active && _hotButton == 1) PaintButtonHover(graphics, tokens, downRect);

        Color glyphColor = active ? tokens.TextSecondary : tokens.TextDisabled;
        using var glyphPen = new Pen(glyphColor, Math.Max(1.4f, DpiHelper.Scale(this, 1.5f)))
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        };
        DrawChevron(graphics, glyphPen, upRect, -1f);
        DrawChevron(graphics, glyphPen, downRect, 1f);
    }

    /// <inheritdoc />
    protected override void OnThemeChanged()
    {
        UpdateEditorColors();
        base.OnThemeChanged();
    }

    /// <inheritdoc />
    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        UpdateEditorColors();
        LayoutEditor();
    }

    /// <inheritdoc />
    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        LayoutEditor();
    }

    /// <inheritdoc />
    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        _editor.Enabled = Enabled;
        UpdateEditorColors();
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnGotFocus(EventArgs e)
    {
        base.OnGotFocus(e);
        _editor.Focus();
    }

    /// <inheritdoc />
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        int hot = HitTestButton(e.Location);
        if (hot != _hotButton)
        {
            _hotButton = hot;
            Cursor = hot >= 0 ? Cursors.Hand : Cursors.IBeam;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (_hotButton != -1)
        {
            _hotButton = -1;
            Cursor = Cursors.IBeam;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (!Enabled || e.Button != MouseButtons.Left) return;
        int button = HitTestButton(e.Location);
        if (button < 0) return;
        _editor.Focus();
        Step(button == 0 ? 1 : -1);
    }

    /// <inheritdoc />
    protected override void OnMouseWheel(MouseEventArgs e)
    {
        base.OnMouseWheel(e);
        if (!Enabled || _readOnly || e.Delta == 0) return;
        Step(e.Delta > 0 ? 1 : -1);
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _editor.KeyDown -= Editor_KeyDown;
            _editor.LostFocus -= Editor_LostFocus;
            _editor.Enter -= Editor_Enter;
            _editor.Leave -= Editor_Leave;
        }
        base.Dispose(disposing);
    }

    private void Editor_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            CommitEditorText();
            _editor.SelectAll();
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
        else if (e.KeyCode == Keys.Escape)
        {
            UpdateEditorText();
            _editor.SelectAll();
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
        else if (e.KeyCode == Keys.Up)
        {
            Step(1);
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
        else if (e.KeyCode == Keys.Down)
        {
            Step(-1);
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
    }

    private void Editor_LostFocus(object? sender, EventArgs e)
    {
        CommitEditorText();
        Invalidate();
    }

    private void Editor_Enter(object? sender, EventArgs e)
    {
        Invalidate();
    }

    private void Editor_Leave(object? sender, EventArgs e)
    {
        Invalidate();
    }

    private void Step(int direction)
    {
        if (!Enabled || _readOnly) return;
        CommitEditorText();
        Value = _value + (_increment * direction);
    }

    private void CommitEditorText()
    {
        if (_updatingEditor || !_editor.Modified) return;
        string text = _editor.Text.Trim();
        if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal parsed))
        {
            Value = parsed;
        }
        else
        {
            UpdateEditorText();
        }
    }

    private void UpdateEditorText()
    {
        _updatingEditor = true;
        _editor.Text = FormatValue();
        _editor.Modified = false;
        _updatingEditor = false;
    }

    private string FormatValue()
    {
        return _value.ToString("F" + _decimalPlaces.ToString(CultureInfo.InvariantCulture), CultureInfo.CurrentCulture);
    }

    private decimal ClampValue(decimal value)
    {
        if (value < _minimum) return _minimum;
        if (value > _maximum) return _maximum;
        return value;
    }

    private void UpdateEditorColors()
    {
        DesignTokens tokens = ResolveTokens();
        _editor.BackColor = Enabled ? tokens.SurfaceElevated : tokens.SurfaceDisabled;
        _editor.ForeColor = Enabled ? tokens.TextPrimary : tokens.TextDisabled;
    }

    private void LayoutEditor()
    {
        int buttonWidth = DpiHelper.Scale(this, 24);
        int left = DpiHelper.Scale(this, 8);
        int right = Width - buttonWidth - DpiHelper.Scale(this, 6);
        int editorHeight = Math.Min(Math.Max(_editor.PreferredHeight, DpiHelper.Scale(this, 16)), Math.Max(1, Height - 6));
        int top = Math.Max(2, (Height - editorHeight) / 2);
        _editor.SetBounds(left, top, Math.Max(0, right - left), editorHeight);
    }

    private int HitTestButton(Point point)
    {
        int buttonWidth = DpiHelper.Scale(this, 24);
        int buttonLeft = Width - buttonWidth - 2;
        if (point.X < buttonLeft || point.X > buttonLeft + buttonWidth) return -1;
        if (point.Y < 2 || point.Y > Height - 2) return -1;
        return point.Y < Height / 2 ? 0 : 1;
    }

    private static void PaintButtonHover(Graphics graphics, DesignTokens tokens, Rectangle bounds)
    {
        using var brush = new SolidBrush(Color.FromArgb(28, tokens.TextPrimary));
        using GraphicsPath path = GraphicsPathFactory.CreateRoundedRectangle(bounds, 4f);
        graphics.FillPath(brush, path);
    }

    private static void DrawChevron(Graphics graphics, Pen pen, Rectangle bounds, float direction)
    {
        float cx = bounds.Left + bounds.Width / 2f;
        float cy = bounds.Top + bounds.Height / 2f;
        float halfWidth = Math.Min(bounds.Width / 2f - 3f, 4f);
        float halfHeight = Math.Min(bounds.Height / 2f - 2f, 2.5f);
        PointF[] points =
        {
            new PointF(cx - halfWidth, cy - direction * halfHeight),
            new PointF(cx, cy + direction * halfHeight),
            new PointF(cx + halfWidth, cy - direction * halfHeight)
        };
        graphics.DrawLines(pen, points);
    }

    private Color GetParentBackColor()
    {
        Color color = Parent?.BackColor ?? SystemColors.Control;
        return color.A == 0 ? SystemColors.Control : color;
    }
}
