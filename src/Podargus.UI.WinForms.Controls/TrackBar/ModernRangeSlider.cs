using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Podargus.UI.WinForms.Core.Dpi;
using Podargus.UI.WinForms.Core.Interaction;
using Podargus.UI.WinForms.Core.Rendering;
using Podargus.UI.WinForms.Core.Theming;

namespace Podargus.UI.WinForms.TrackBar;

/// <summary>
/// A token-themed dual-thumb range slider for selecting a lower and upper bound.
/// </summary>
[DebuggerStepThrough]
[ToolboxItem(true)]
[DefaultEvent("RangeValueChanged")]
[Description("A token-themed dual-thumb range slider.")]
public class ModernRangeSlider : TokenControl
{
    private const int ThumbRadius = 9;
    private int _minimum;
    private int _maximum = 100;
    private int _lowerValue;
    private int _upperValue = 100;
    private int _activeThumb = 0;
    private bool _dragging;
    private int _largeChange = 10;

    /// <summary>
    /// Initializes a new range slider.
    /// </summary>
    public ModernRangeSlider()
    {
        TabStop = true;
        AccessibleRole = AccessibleRole.Slider;
        Size = new Size(240, 44);
    }

    /// <summary>
    /// Raised when the range values change.
    /// </summary>
    public event EventHandler<RangeSliderValueChangedEventArgs>? RangeValueChanged;

    /// <summary>
    /// Gets or sets the minimum value of the range.
    /// </summary>
    [Category("Modern Range Slider")]
    [DefaultValue(0)]
    public int Minimum
    {
        get => _minimum;
        set
        {
            int clamped = Math.Min(value, _maximum);
            if (_minimum == clamped) return;
            _minimum = clamped;
            ClampValues();
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the maximum value of the range.
    /// </summary>
    [Category("Modern Range Slider")]
    [DefaultValue(100)]
    public int Maximum
    {
        get => _maximum;
        set
        {
            int clamped = Math.Max(value, _minimum);
            if (_maximum == clamped) return;
            _maximum = clamped;
            ClampValues();
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the lower thumb value.
    /// </summary>
    [Category("Modern Range Slider")]
    [DefaultValue(0)]
    public int LowerValue
    {
        get => _lowerValue;
        set
        {
            int clamped = Math.Max(_minimum, Math.Min(value, _upperValue));
            if (_lowerValue == clamped) return;
            _lowerValue = clamped;
            OnRangeValueChanged(EventArgs.Empty);
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the upper thumb value.
    /// </summary>
    [Category("Modern Range Slider")]
    [DefaultValue(100)]
    public int UpperValue
    {
        get => _upperValue;
        set
        {
            int clamped = Math.Max(_lowerValue, Math.Min(value, _maximum));
            if (_upperValue == clamped) return;
            _upperValue = clamped;
            OnRangeValueChanged(EventArgs.Empty);
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the value change step for large keyboard changes.
    /// </summary>
    [Category("Modern Range Slider")]
    [DefaultValue(10)]
    public int LargeChange
    {
        get => _largeChange;
        set
        {
            int clamped = Math.Max(1, value);
            if (_largeChange == clamped) return;
            _largeChange = clamped;
        }
    }

    /// <summary>
    /// Gets or sets which thumb the keyboard controls (0 = lower, 1 = upper).
    /// </summary>
    [Browsable(false)]
    public int ActiveThumb
    {
        get => _activeThumb;
        set
        {
            int clamped = value == 1 ? 1 : 0;
            if (_activeThumb == clamped) return;
            _activeThumb = clamped;
            Invalidate();
        }
    }

    /// <summary>
    /// Raises the <see cref="RangeValueChanged"/> event.
    /// </summary>
    protected virtual void OnRangeValueChanged(EventArgs e)
    {
        RangeValueChanged?.Invoke(this, new RangeSliderValueChangedEventArgs(_lowerValue, _upperValue));
    }

    /// <inheritdoc />
    public override Size GetPreferredSize(Size proposedSize)
    {
        int width = Math.Max(DpiHelper.Scale(this, 160), proposedSize.Width > 0 ? proposedSize.Width : DpiHelper.Scale(this, 160));
        int height = Math.Max(DpiHelper.Scale(this, 36), Font.Height + DpiHelper.Scale(this, 20));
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
        Rectangle bounds = new Rectangle(0, 0, Width, Height);
        if (bounds.Width <= 0 || bounds.Height <= 0) return;

        Rectangle track = GetTrackBounds();
        int trackHeight = DpiHelper.Scale(this, 4);
        Rectangle trackRect = new Rectangle(track.X, track.Y + (track.Height - trackHeight) / 2, track.Width, trackHeight);

        using (GraphicsPath trackPath = GraphicsPathFactory.CreateRoundedRectangle(trackRect, trackHeight / 2f))
        using (var trackBrush = new SolidBrush(Enabled ? tokens.SurfaceHover : tokens.SurfaceDisabled))
        {
            graphics.FillPath(trackBrush, trackPath);
        }

        int lowerX = ValueToPixel(_lowerValue, track);
        int upperX = ValueToPixel(_upperValue, track);
        Rectangle fillRect = new Rectangle(lowerX, trackRect.Y, Math.Max(0, upperX - lowerX), trackRect.Height);
        if (fillRect.Width > 0)
        {
            using GraphicsPath fillPath = GraphicsPathFactory.CreateRoundedRectangle(fillRect, trackHeight / 2f);
            using var fillBrush = new SolidBrush(Enabled ? tokens.Primary : tokens.PrimaryDisabled);
            graphics.FillPath(fillBrush, fillPath);
        }

        DrawThumb(graphics, tokens, lowerX, track, 0);
        DrawThumb(graphics, tokens, upperX, track, 1);

        if (State.Focused && ShowFocusCues)
        {
            int focusX = _activeThumb == 0 ? lowerX : upperX;
            int radius = DpiHelper.Scale(this, ThumbRadius) + DpiHelper.Scale(this, 4);
            Rectangle focusRect = new Rectangle(focusX - radius, track.Y + track.Height / 2 - radius, radius * 2, radius * 2);
            using GraphicsPath focusPath = GraphicsPathFactory.CreateRoundedRectangle(focusRect, focusRect.Height / 2f);
            using var focusPen = new Pen(tokens.FocusRing, Math.Max(1f, DpiHelper.Scale(this, 1.4f)));
            graphics.DrawPath(focusPen, focusPath);
        }
    }

    /// <inheritdoc />
    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (!Enabled || e.Button != MouseButtons.Left) return;
        Focus();
        Rectangle track = GetTrackBounds();
        int lowerX = ValueToPixel(_lowerValue, track);
        int upperX = ValueToPixel(_upperValue, track);
        int hitRadius = DpiHelper.Scale(this, ThumbRadius) + DpiHelper.Scale(this, 6);
        int centerY = track.Y + track.Height / 2;

        if (Math.Abs(e.Y - centerY) <= hitRadius)
        {
            // Prefer the thumb closest to the click; ties go to the upper thumb.
            int lowerDistance = Math.Abs(e.X - lowerX);
            int upperDistance = Math.Abs(e.X - upperX);
            _activeThumb = upperDistance <= lowerDistance ? 1 : 0;
            _dragging = true;
            Capture = true;
            UpdateValueFromPixel(e.X, track);
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (!Enabled) return;
        if (_dragging)
        {
            UpdateValueFromPixel(e.X, GetTrackBounds());
            return;
        }

        Rectangle track = GetTrackBounds();
        int hitRadius = DpiHelper.Scale(this, ThumbRadius) + DpiHelper.Scale(this, 6);
        int centerY = track.Y + track.Height / 2;
        bool overThumb = Math.Abs(e.Y - centerY) <= hitRadius &&
            (Math.Abs(e.X - ValueToPixel(_lowerValue, track)) <= hitRadius ||
             Math.Abs(e.X - ValueToPixel(_upperValue, track)) <= hitRadius);
        Cursor = overThumb ? Cursors.Hand : Cursors.Default;
    }

    /// <inheritdoc />
    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (_dragging)
        {
            _dragging = false;
            Capture = false;
        }
    }

    /// <inheritdoc />
    protected override bool IsInputKey(Keys keyData)
    {
        // Claim navigation keys so arrows/PageUp/PageDown/Home/End move the active thumb
        // instead of being filtered out for focus management. Tab is left for traversal.
        return KeyboardInput.IsNavigationKey(keyData) || base.IsInputKey(keyData);
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!Enabled) return;
        int step = e.Control ? _largeChange : 1;
        switch (e.KeyCode)
        {
            case Keys.Left:
            case Keys.Down:
                MoveActiveThumb(-step);
                e.Handled = true;
                break;
            case Keys.Right:
            case Keys.Up:
                MoveActiveThumb(step);
                e.Handled = true;
                break;
            case Keys.PageDown:
                MoveActiveThumb(-_largeChange);
                e.Handled = true;
                break;
            case Keys.PageUp:
                MoveActiveThumb(_largeChange);
                e.Handled = true;
                break;
            case Keys.Home:
                SetActiveThumbValue(_minimum);
                e.Handled = true;
                break;
            case Keys.End:
                SetActiveThumbValue(_maximum);
                e.Handled = true;
                break;
            case Keys.Tab:
                if (!e.Shift)
                {
                    ActiveThumb = _activeThumb == 0 ? 1 : 0;
                    e.Handled = true;
                }
                break;
        }
    }

    /// <inheritdoc />
    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        if (!Enabled)
        {
            _dragging = false;
            Capture = false;
            Cursor = Cursors.Default;
        }
        Invalidate();
    }

    internal Rectangle GetTrackBounds()
    {
        int inset = DpiHelper.Scale(this, ThumbRadius) + DpiHelper.Scale(this, 4);
        int centerY = Height / 2;
        int width = Math.Max(0, Width - inset * 2);
        return new Rectangle(inset, centerY - DpiHelper.Scale(this, 2), width, DpiHelper.Scale(this, 4));
    }

    internal int ValueToPixel(int value, Rectangle track)
    {
        int range = _maximum - _minimum;
        if (range <= 0 || track.Width <= 0) return track.Left;
        return track.Left + (int)Math.Round((double)(value - _minimum) / range * track.Width);
    }

    internal int PixelToValue(int x, Rectangle track)
    {
        int range = _maximum - _minimum;
        if (track.Width <= 0) return _minimum;
        double ratio = (double)(x - track.Left) / track.Width;
        ratio = Math.Max(0d, Math.Min(1d, ratio));
        return _minimum + (int)Math.Round(ratio * range);
    }

    private void DrawThumb(Graphics graphics, DesignTokens tokens, int x, Rectangle track, int thumbIndex)
    {
        int radius = DpiHelper.Scale(this, ThumbRadius);
        int centerY = track.Y + track.Height / 2;
        Rectangle thumbRect = new Rectangle(x - radius, centerY - radius, radius * 2, radius * 2);
        bool active = _activeThumb == thumbIndex;

        using (GraphicsPath thumbPath = GraphicsPathFactory.CreateRoundedRectangle(thumbRect, thumbRect.Width / 2f))
        using (var thumbBrush = new SolidBrush(Enabled ? tokens.SurfaceElevated : tokens.SurfaceDisabled))
        using (var thumbPen = new Pen(Enabled ? (active ? tokens.Primary : tokens.Border) : tokens.BorderDisabled, active ? 2f : 1.4f))
        {
            graphics.FillPath(thumbBrush, thumbPath);
            graphics.DrawPath(thumbPen, thumbPath);
        }
    }

    private void UpdateValueFromPixel(int x, Rectangle track)
    {
        int value = PixelToValue(x, track);
        if (_activeThumb == 0)
        {
            LowerValue = value;
        }
        else
        {
            UpperValue = value;
        }
    }

    private void MoveActiveThumb(int delta)
    {
        if (_activeThumb == 0)
        {
            LowerValue = _lowerValue + delta;
        }
        else
        {
            UpperValue = _upperValue + delta;
        }
    }

    private void SetActiveThumbValue(int value)
    {
        if (_activeThumb == 0)
        {
            LowerValue = value;
        }
        else
        {
            UpperValue = value;
        }
    }

    private void ClampValues()
    {
        int oldLower = _lowerValue;
        int oldUpper = _upperValue;
        _lowerValue = Math.Max(_minimum, Math.Min(_lowerValue, _upperValue));
        _upperValue = Math.Max(_lowerValue, Math.Min(_upperValue, _maximum));
        if (oldLower != _lowerValue || oldUpper != _upperValue)
        {
            OnRangeValueChanged(EventArgs.Empty);
        }
    }

    private Color GetParentBackColor()
    {
        Color color = Parent?.BackColor ?? SystemColors.Control;
        return color.A == 0 ? SystemColors.Control : color;
    }
}

/// <summary>
/// Provides data for range slider value change events.
/// </summary>
public sealed class RangeSliderValueChangedEventArgs : EventArgs
{
    /// <summary>
    /// Initializes a new event args instance.
    /// </summary>
    public RangeSliderValueChangedEventArgs(int lowerValue, int upperValue)
    {
        LowerValue = lowerValue;
        UpperValue = upperValue;
    }

    /// <summary>
    /// Gets the new lower value.
    /// </summary>
    public int LowerValue { get; }

    /// <summary>
    /// Gets the new upper value.
    /// </summary>
    public int UpperValue { get; }
}
