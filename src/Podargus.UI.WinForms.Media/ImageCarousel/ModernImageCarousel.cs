using System;
using System.Collections.Generic;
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

namespace Podargus.UI.WinForms.ImageCarousel;

/// <summary>
/// A token-themed image carousel with previous/next navigation and dot indicators.
/// </summary>
[DebuggerStepThrough]
[ToolboxItem(true)]
[DefaultEvent("SelectedIndexChanged")]
[Description("A token-themed image carousel with navigation buttons and dot indicators.")]
public class ModernImageCarousel : TokenControl
{
    private readonly List<Image> _images = new List<Image>();
    private int _selectedIndex = -1;
    private int _hoverButton = -1;

    /// <summary>
    /// Initializes a new image carousel.
    /// </summary>
    public ModernImageCarousel()
    {
        TabStop = true;
        AccessibleRole = AccessibleRole.Pane;
        Size = new Size(420, 280);
    }

    /// <summary>
    /// Raised when the selected image index changes.
    /// </summary>
    public event EventHandler? SelectedIndexChanged;

    /// <summary>
    /// Gets the carousel image collection.
    /// </summary>
    [Browsable(false)]
    public IList<Image> Images => _images;

    /// <summary>
    /// Gets or sets the selected image index, or -1 when no image is selected.
    /// </summary>
    [Category("Modern Image Carousel")]
    [DefaultValue(-1)]
    public int SelectedIndex
    {
        get => _selectedIndex;
        set
        {
            int next = value < 0 || _images.Count == 0 ? -1 : Math.Min(value, _images.Count - 1);
            if (_selectedIndex == next) return;
            _selectedIndex = next;
            OnSelectedIndexChanged(EventArgs.Empty);
            Invalidate();
        }
    }

    /// <summary>
    /// Gets the selected image, or null when no image is selected.
    /// </summary>
    [Browsable(false)]
    public Image? SelectedImage => _selectedIndex >= 0 && _selectedIndex < _images.Count ? _images[_selectedIndex] : null;

    /// <summary>
    /// Raises the <see cref="SelectedIndexChanged"/> event.
    /// </summary>
    protected virtual void OnSelectedIndexChanged(EventArgs e)
    {
        SelectedIndexChanged?.Invoke(this, e);
    }

    /// <summary>
    /// Adds an image to the carousel. The carousel does not own or dispose added images.
    /// </summary>
    public void AddImage(Image image)
    {
        if (image == null) throw new ArgumentNullException(nameof(image));
        _images.Add(image);
        if (_selectedIndex < 0)
        {
            _selectedIndex = 0;
        }
        Invalidate();
    }

    /// <summary>
    /// Removes all images from the carousel.
    /// </summary>
    public void ClearImages()
    {
        _images.Clear();
        _selectedIndex = -1;
        _hoverButton = -1;
        Invalidate();
    }

    /// <summary>
    /// Selects the previous image, wrapping to the last image when at the first.
    /// </summary>
    public void Previous()
    {
        if (_images.Count == 0) return;
        int next = _selectedIndex <= 0 ? _images.Count - 1 : _selectedIndex - 1;
        SelectedIndex = next;
    }

    /// <summary>
    /// Selects the next image, wrapping to the first image when at the last.
    /// </summary>
    public void Next()
    {
        if (_images.Count == 0) return;
        int next = _selectedIndex < 0 ? 0 : (_selectedIndex + 1) % _images.Count;
        SelectedIndex = next;
    }

    /// <inheritdoc />
    public override Size GetPreferredSize(Size proposedSize)
    {
        int width = Math.Max(DpiHelper.Scale(this, 240), proposedSize.Width > 0 ? proposedSize.Width : DpiHelper.Scale(this, 240));
        int height = Math.Max(DpiHelper.Scale(this, 160), proposedSize.Height > 0 ? proposedSize.Height : DpiHelper.Scale(this, 160));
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
        Rectangle bounds = new Rectangle(1, 1, Math.Max(0, Width - 3), Math.Max(0, Height - 3));
        if (bounds.Width <= 0 || bounds.Height <= 0) return;

        using (GraphicsPath framePath = GraphicsPathFactory.CreateRoundedRectangle(bounds, tokens.CornerRadius))
        using (var fill = new SolidBrush(Enabled ? tokens.Surface : tokens.SurfaceDisabled))
        using (var border = new Pen(State.Focused ? tokens.BorderFocus : tokens.Border, State.Focused ? 1.6f : 1f))
        {
            graphics.FillPath(fill, framePath);
            graphics.DrawPath(border, framePath);
        }

        if (_images.Count == 0)
        {
            TextRenderer.DrawText(
                graphics,
                "No images",
                Font,
                bounds,
                Enabled ? tokens.TextSecondary : tokens.TextDisabled,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            return;
        }

        int buttonSize = DpiHelper.Scale(this, 32);
        int dotsHeight = DpiHelper.Scale(this, 18);
        Rectangle imageArea = new Rectangle(
            bounds.Left + buttonSize + DpiHelper.Scale(this, 12),
            bounds.Top + DpiHelper.Scale(this, 12),
            Math.Max(0, bounds.Width - (buttonSize + DpiHelper.Scale(this, 12)) * 2),
            Math.Max(0, bounds.Height - buttonSize - dotsHeight - DpiHelper.Scale(this, 24)));

        if (imageArea.Width > 0 && imageArea.Height > 0 && _selectedIndex >= 0 && _selectedIndex < _images.Count)
        {
            Image? image = _images[_selectedIndex];
            if (image != null)
            {
                Size fitted = FitImage(image.Size, imageArea.Size);
                Rectangle drawRect = new Rectangle(
                    imageArea.Left + (imageArea.Width - fitted.Width) / 2,
                    imageArea.Top + (imageArea.Height - fitted.Height) / 2,
                    fitted.Width,
                    fitted.Height);
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.DrawImage(image, drawRect);
            }
        }

        Rectangle prevBounds = GetPreviousButtonBounds();
        Rectangle nextBounds = GetNextButtonBounds();
        DrawNavButton(graphics, tokens, prevBounds, _hoverButton == 0, true);
        DrawNavButton(graphics, tokens, nextBounds, _hoverButton == 1, false);

        DrawDots(graphics, tokens, bounds, dotsHeight);
    }

    /// <inheritdoc />
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        int button = -1;
        if (Enabled)
        {
            if (GetPreviousButtonBounds().Contains(e.Location)) button = 0;
            else if (GetNextButtonBounds().Contains(e.Location)) button = 1;
        }
        if (_hoverButton != button)
        {
            _hoverButton = button;
            Cursor = button >= 0 ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (_hoverButton != -1)
        {
            _hoverButton = -1;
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
        if (GetPreviousButtonBounds().Contains(e.Location))
        {
            Previous();
        }
        else if (GetNextButtonBounds().Contains(e.Location))
        {
            Next();
        }
    }

    /// <inheritdoc />
    protected override bool IsInputKey(Keys keyData)
    {
        // Claim navigation keys so arrows/Home/End change the image instead of being
        // filtered out for focus management.
        return KeyboardInput.IsNavigationKey(keyData) || base.IsInputKey(keyData);
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!Enabled || _images.Count == 0) return;
        switch (e.KeyCode)
        {
            case Keys.Left:
            case Keys.Up:
                Previous();
                e.Handled = true;
                break;
            case Keys.Right:
            case Keys.Down:
                Next();
                e.Handled = true;
                break;
            case Keys.Home:
                SelectedIndex = 0;
                e.Handled = true;
                break;
            case Keys.End:
                SelectedIndex = _images.Count - 1;
                e.Handled = true;
                break;
        }
    }

    /// <inheritdoc />
    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        if (!Enabled)
        {
            _hoverButton = -1;
            Cursor = Cursors.Default;
        }
        Invalidate();
    }

    internal Rectangle GetPreviousButtonBounds()
    {
        int buttonSize = DpiHelper.Scale(this, 32);
        int centerY = 1 + (Height - 3 - buttonSize) / 2 - DpiHelper.Scale(this, 9);
        return new Rectangle(1 + DpiHelper.Scale(this, 10), centerY, buttonSize, buttonSize);
    }

    internal Rectangle GetNextButtonBounds()
    {
        int buttonSize = DpiHelper.Scale(this, 32);
        int centerY = 1 + (Height - 3 - buttonSize) / 2 - DpiHelper.Scale(this, 9);
        return new Rectangle(Width - 2 - buttonSize - DpiHelper.Scale(this, 10), centerY, buttonSize, buttonSize);
    }

    private void DrawNavButton(Graphics graphics, DesignTokens tokens, Rectangle buttonBounds, bool hovered, bool isPrevious)
    {
        using GraphicsPath buttonPath = GraphicsPathFactory.CreateRoundedRectangle(buttonBounds, buttonBounds.Width / 2f);
        Color fill = !Enabled
            ? tokens.SurfaceDisabled
            : hovered ? tokens.Primary : tokens.SurfaceHover;
        using (var fillBrush = new SolidBrush(fill))
        using (var borderPen = new Pen(Enabled ? (hovered ? tokens.Primary : tokens.Border) : tokens.BorderDisabled, 1f))
        {
            graphics.FillPath(fillBrush, buttonPath);
            graphics.DrawPath(borderPen, buttonPath);
        }

        Color glyphColor = !Enabled ? tokens.TextDisabled : hovered ? tokens.OnPrimary : tokens.TextPrimary;
        float cx = buttonBounds.Left + buttonBounds.Width / 2f;
        float cy = buttonBounds.Top + buttonBounds.Height / 2f;
        float size = buttonBounds.Width * 0.22f;
        using var glyphPen = new Pen(glyphColor, Math.Max(1.4f, DpiHelper.Scale(this, 1.8f)))
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        };
        if (isPrevious)
        {
            graphics.DrawLines(glyphPen, new[]
            {
                new PointF(cx + size * 0.6f, cy - size),
                new PointF(cx - size * 0.6f, cy),
                new PointF(cx + size * 0.6f, cy + size)
            });
        }
        else
        {
            graphics.DrawLines(glyphPen, new[]
            {
                new PointF(cx - size * 0.6f, cy - size),
                new PointF(cx + size * 0.6f, cy),
                new PointF(cx - size * 0.6f, cy + size)
            });
        }
    }

    private void DrawDots(Graphics graphics, DesignTokens tokens, Rectangle bounds, int dotsHeight)
    {
        if (_images.Count == 0) return;
        int dotSize = DpiHelper.Scale(this, 8);
        int gap = DpiHelper.Scale(this, 6);
        int totalWidth = _images.Count * dotSize + Math.Max(0, _images.Count - 1) * gap;
        int x = bounds.Left + (bounds.Width - totalWidth) / 2;
        int y = bounds.Bottom - dotsHeight + (dotsHeight - dotSize) / 2;

        for (int i = 0; i < _images.Count; i++)
        {
            Rectangle dotBounds = new Rectangle(x + i * (dotSize + gap), y, dotSize, dotSize);
            bool selected = i == _selectedIndex;
            using GraphicsPath dotPath = GraphicsPathFactory.CreateRoundedRectangle(dotBounds, dotBounds.Width / 2f);
            using var dotBrush = new SolidBrush(selected
                ? (Enabled ? tokens.Primary : tokens.PrimaryDisabled)
                : (Enabled ? tokens.Border : tokens.BorderDisabled));
            graphics.FillPath(dotBrush, dotPath);
        }
    }

    private static Size FitImage(Size imageSize, Size areaSize)
    {
        if (imageSize.Width <= 0 || imageSize.Height <= 0) return areaSize;
        double scale = Math.Min((double)areaSize.Width / imageSize.Width, (double)areaSize.Height / imageSize.Height);
        scale = Math.Min(1d, scale);
        return new Size(
            Math.Max(1, (int)Math.Round(imageSize.Width * scale)),
            Math.Max(1, (int)Math.Round(imageSize.Height * scale)));
    }

    private Color GetParentBackColor()
    {
        Color color = Parent?.BackColor ?? SystemColors.Control;
        return color.A == 0 ? SystemColors.Control : color;
    }
}
