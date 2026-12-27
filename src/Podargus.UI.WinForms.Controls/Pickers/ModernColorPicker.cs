using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Podargus.UI.WinForms.Core.Dpi;
using Podargus.UI.WinForms.Core.Interaction;
using Podargus.UI.WinForms.Core.Rendering;
using Podargus.UI.WinForms.Core.Theming;

namespace Podargus.UI.WinForms.Pickers;

/// <summary>
/// A token-themed color picker button that opens a swatch palette dropdown.
/// </summary>
[DebuggerStepThrough]
[ToolboxItem(true)]
[DefaultEvent("ColorChanged")]
[DefaultProperty("SelectedColor")]
[Description("A token-themed color picker with a swatch palette dropdown.")]
public class ModernColorPicker : TokenControl
{
    private const int MaxColumns = 8;
    private Color _selectedColor = Color.FromArgb(0, 120, 212);
    private int _hotIndex = -1;
    private ToolStripDropDown? _dropDown;
    private ToolStripControlHost? _host;
    private ColorSwatchPanel? _panel;

    /// <summary>
    /// Initializes a new color picker.
    /// </summary>
    public ModernColorPicker()
    {
        Palette = new ObservableCollection<Color>
        {
            Color.FromArgb(0, 120, 212),
            Color.FromArgb(16, 185, 129),
            Color.FromArgb(245, 158, 11),
            Color.FromArgb(239, 68, 68),
            Color.FromArgb(139, 92, 246),
            Color.FromArgb(236, 72, 153),
            Color.FromArgb(20, 20, 24),
            Color.FromArgb(245, 245, 245)
        };
        TabStop = true;
        AccessibleRole = AccessibleRole.PushButton;
        Size = new Size(160, 34);
    }

    /// <summary>
    /// Raised when the selected color changes.
    /// </summary>
    public event EventHandler<ColorChangedEventArgs>? ColorChanged;

    /// <summary>
    /// Gets the palette swatch collection.
    /// </summary>
    [Browsable(false)]
    public ObservableCollection<Color> Palette { get; }

    /// <summary>
    /// Gets or sets the selected color.
    /// </summary>
    [Category("Modern Color Picker")]
    [Description("The currently selected color.")]
    public Color SelectedColor
    {
        get => _selectedColor;
        set
        {
            if (_selectedColor == value) return;
            _selectedColor = value;
            OnColorChanged(new ColorChangedEventArgs(value));
            Invalidate();
        }
    }

    /// <summary>
    /// Gets whether the dropdown is currently open.
    /// </summary>
    [Browsable(false)]
    public bool DroppedDown => _dropDown != null && _dropDown.Visible;

    /// <summary>
    /// Raises the <see cref="ColorChanged"/> event.
    /// </summary>
    protected virtual void OnColorChanged(ColorChangedEventArgs e)
    {
        ColorChanged?.Invoke(this, e);
    }

    /// <summary>
    /// Opens the swatch palette dropdown.
    /// </summary>
    public void OpenDropDown()
    {
        if (!Enabled || DroppedDown || Palette.Count == 0) return;
        EnsureDropDown();
        if (_panel == null || _host == null || _dropDown == null) return;
        SyncPanel();
        _dropDown.Show(this, new Point(0, Height));
        _panel.Focus();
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
        _hotIndex = -1;
        Invalidate();
    }

    /// <inheritdoc />
    public override Size GetPreferredSize(Size proposedSize)
    {
        int textWidth = TextRenderer.MeasureText(FormatColor(_selectedColor), Font).Width;
        int width = Math.Max(DpiHelper.Scale(this, 120), textWidth + DpiHelper.Scale(this, 64));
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
                : State.Hovered ? tokens.SurfaceHover : tokens.SurfaceElevated;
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

        int swatchSize = Math.Max(DpiHelper.Scale(this, 16), (int)bounds.Height - DpiHelper.Scale(this, 12));
        Rectangle swatchBounds = new Rectangle(
            (int)bounds.Left + DpiHelper.Scale(this, 8),
            (int)bounds.Top + ((int)bounds.Height - swatchSize) / 2,
            swatchSize,
            swatchSize);
        using (var swatchBrush = new SolidBrush(Enabled ? _selectedColor : ColorUtilities.Blend(_selectedColor, tokens.SurfaceDisabled, 0.6f)))
        using (var swatchPen = new Pen(tokens.Border, 1f))
        {
            graphics.FillRectangle(swatchBrush, swatchBounds);
            graphics.DrawRectangle(swatchPen, swatchBounds);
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

        int textLeft = swatchBounds.Right + DpiHelper.Scale(this, 8);
        int textRightReserve = DpiHelper.Scale(this, 30);
        Rectangle textBounds = new Rectangle(textLeft, 0, Math.Max(0, Width - textLeft - textRightReserve), Height);
        TextRenderer.DrawText(
            graphics,
            FormatColor(_selectedColor),
            Font,
            textBounds,
            foreground,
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
        // Claim the keys that open/toggle the dropdown (F4, Alt+Down, Space, Enter).
        // Escape and arrow navigation are handled by the hosted swatch panel/dropdown.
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
        else if (DroppedDown && _panel != null)
        {
            switch (e.KeyCode)
            {
                case Keys.Left:
                    MoveHot(-1);
                    e.Handled = true;
                    break;
                case Keys.Right:
                    MoveHot(1);
                    e.Handled = true;
                    break;
                case Keys.Up:
                    MoveHot(-_panel.ColumnCount);
                    e.Handled = true;
                    break;
                case Keys.Down:
                    MoveHot(_panel.ColumnCount);
                    e.Handled = true;
                    break;
                case Keys.Enter:
                case Keys.Space:
                    if (_hotIndex >= 0 && _hotIndex < Palette.Count)
                    {
                        SelectedColor = Palette[_hotIndex];
                        CloseDropDown();
                    }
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
            _panel = null;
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
        _panel = new ColorSwatchPanel();
        _panel.SwatchClicked += index =>
        {
            if (index >= 0 && index < Palette.Count)
            {
                SelectedColor = Palette[index];
                CloseDropDown();
            }
        };
        _host = new ToolStripControlHost(_panel)
        {
            AutoSize = false,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            Size = _panel.Size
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
            _hotIndex = -1;
            Invalidate();
        };
    }

    private void SyncPanel()
    {
        if (_panel == null) return;
        _panel.ThemeMode = EffectiveThemeMode;
        _panel.DesignStyle = EffectiveDesignStyle;
        _panel.SetSwatches(Palette, _selectedColor);
        _panel.Size = _panel.GetPreferredSize(Size.Empty);
        if (_host != null) _host.Size = _panel.Size;
    }

    private void MoveHot(int delta)
    {
        if (_panel == null || Palette.Count == 0) return;
        int next = _hotIndex < 0
            ? (delta > 0 ? 0 : Palette.Count - 1)
            : _hotIndex + delta;
        next = Math.Max(0, Math.Min(Palette.Count - 1, next));
        if (next == _hotIndex) return;
        _hotIndex = next;
        _panel.HotIndex = next;
    }

    internal static string FormatColor(Color color)
    {
        return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
    }

    private Color GetParentBackColor()
    {
        Color color = Parent?.BackColor ?? SystemColors.Control;
        return color.A == 0 ? SystemColors.Control : color;
    }

    private sealed class ColorSwatchPanel : TokenControl
    {
        private const int SwatchSize = 24;
        private const int Gap = 6;
        private const int SwatchPadding = 10;
        private IList<Color> _swatches = Array.Empty<Color>();
        private Color _selectedColor;
        private int _hotIndex = -1;

        public ColorSwatchPanel()
        {
            TabStop = true;
            Size = new Size(220, 60);
        }

        public event Action<int>? SwatchClicked;

        public int ColumnCount { get; private set; } = 1;

        public int HotIndex
        {
            get => _hotIndex;
            set
            {
                if (_hotIndex == value) return;
                _hotIndex = value;
                Invalidate();
            }
        }

        public void SetSwatches(IList<Color> swatches, Color selectedColor)
        {
            _swatches = swatches;
            _selectedColor = selectedColor;
            ColumnCount = Math.Max(1, Math.Min(MaxColumns, swatches.Count));
            Invalidate();
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            int columns = Math.Max(1, Math.Min(MaxColumns, _swatches.Count));
            int rows = _swatches.Count == 0 ? 1 : (_swatches.Count + columns - 1) / columns;
            int scaledSwatch = DpiHelper.Scale(this, SwatchSize);
            int scaledGap = DpiHelper.Scale(this, Gap);
            int scaledPadding = DpiHelper.Scale(this, SwatchPadding);
            int width = scaledPadding * 2 + columns * scaledSwatch + Math.Max(0, columns - 1) * scaledGap;
            int height = scaledPadding * 2 + rows * scaledSwatch + Math.Max(0, rows - 1) * scaledGap;
            return new Size(Math.Max(DpiHelper.Scale(this, 80), width), Math.Max(DpiHelper.Scale(this, 40), height));
        }

        internal Rectangle GetSwatchBounds(int index)
        {
            if (index < 0 || index >= _swatches.Count) return Rectangle.Empty;
            int scaledSwatch = DpiHelper.Scale(this, SwatchSize);
            int scaledGap = DpiHelper.Scale(this, Gap);
            int scaledPadding = DpiHelper.Scale(this, SwatchPadding);
            int row = index / ColumnCount;
            int column = index % ColumnCount;
            return new Rectangle(
                scaledPadding + column * (scaledSwatch + scaledGap),
                scaledPadding + row * (scaledSwatch + scaledGap),
                scaledSwatch,
                scaledSwatch);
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

            for (int i = 0; i < _swatches.Count; i++)
            {
                Rectangle swatch = GetSwatchBounds(i);
                if (swatch.Width <= 0) continue;
                bool selected = _swatches[i] == _selectedColor;
                bool hot = i == _hotIndex;
                using var brush = new SolidBrush(_swatches[i]);
                graphics.FillRectangle(brush, swatch);
                using var pen = new Pen(selected ? tokens.Primary : hot ? tokens.BorderHover : tokens.Border, selected ? 2f : 1f);
                graphics.DrawRectangle(pen, swatch);
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (!Enabled || e.Button != MouseButtons.Left) return;
            int index = HitTest(e.Location);
            if (index >= 0)
            {
                SwatchClicked?.Invoke(index);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int index = HitTest(e.Location);
            if (index != _hotIndex)
            {
                _hotIndex = index;
                Invalidate();
            }
        }

        /// <inheritdoc />
        protected override bool IsInputKey(Keys keyData)
        {
            // Claim navigation and activation keys so arrows move the hot swatch and
            // Enter/Space select it instead of being filtered out for focus management.
            return KeyboardInput.IsNavigationKey(keyData) || KeyboardInput.IsActivationKey(keyData) || base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (!Enabled || _swatches.Count == 0) return;
            switch (e.KeyCode)
            {
                case Keys.Left:
                    MoveHot(-1);
                    e.Handled = true;
                    break;
                case Keys.Right:
                    MoveHot(1);
                    e.Handled = true;
                    break;
                case Keys.Up:
                    MoveHot(-ColumnCount);
                    e.Handled = true;
                    break;
                case Keys.Down:
                    MoveHot(ColumnCount);
                    e.Handled = true;
                    break;
                case Keys.Home:
                    HotIndex = 0;
                    e.Handled = true;
                    break;
                case Keys.End:
                    HotIndex = _swatches.Count - 1;
                    e.Handled = true;
                    break;
                case Keys.Enter:
                case Keys.Space:
                    if (_hotIndex >= 0 && _hotIndex < _swatches.Count)
                    {
                        SwatchClicked?.Invoke(_hotIndex);
                    }
                    e.Handled = true;
                    break;
            }
        }

        private void MoveHot(int delta)
        {
            int next = _hotIndex < 0
                ? (delta > 0 ? 0 : _swatches.Count - 1)
                : _hotIndex + delta;
            next = Math.Max(0, Math.Min(_swatches.Count - 1, next));
            HotIndex = next;
        }

        private int HitTest(Point point)
        {
            for (int i = 0; i < _swatches.Count; i++)
            {
                if (GetSwatchBounds(i).Contains(point)) return i;
            }
            return -1;
        }

        private Color GetParentBackColor()
        {
            Color color = Parent?.BackColor ?? SystemColors.Control;
            return color.A == 0 ? SystemColors.Control : color;
        }
    }
}

/// <summary>
/// Provides data for color change events.
/// </summary>
public sealed class ColorChangedEventArgs : EventArgs
{
    /// <summary>
    /// Initializes a new event args instance.
    /// </summary>
    public ColorChangedEventArgs(Color color)
    {
        Color = color;
    }

    /// <summary>
    /// Gets the newly selected color.
    /// </summary>
    public Color Color { get; }
}
