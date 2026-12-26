using Podargus.UI.WinForms.Button.Enums;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

//namespace Podargus.UI.WinForms.Button
//{
//    [DebuggerStepThrough]
//    [ToolboxItem(true)]
//    [DefaultEvent("Click")]
//    [Description("A hardware-accelerated modern button with hover states and vector rendering.")]
//    public partial class ModernButton : System.Windows.Forms.Button
//    {
//        private ThemeMode _themeMode = ThemeMode.Dark;
//        private ButtonDesignStyle _controlStyle = ButtonDesignStyle.DashboardPremium;

//        private bool _isPrimary = true;
//        private bool _isHovered = false;
//        private bool _isPressed = false;
//        private int _borderRadius = 6;

//        // Custom Color Overrides
//        private Color _customPrimaryColor = Color.DodgerBlue;
//        private Color _customHoverColor = Color.RoyalBlue;
//        private Color _customPressedColor = Color.DarkBlue;
//        private Color _customTextColor = Color.White;

//        public ModernButton()
//        {
//            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw, true);
//            BackColor = Color.Transparent;
//            Font = new Font("Segoe UI Semibold", 9.5f);
//            Size = new Size(130, 40);
//            Cursor = Cursors.Hand;
//            FlatStyle = FlatStyle.Flat;
//            FlatAppearance.BorderSize = 0;
//        }

//        #region PROPERTIES

//        [Category("Modern Appearance")]
//        [DefaultValue(ThemeMode.Dark)]
//        public ThemeMode Theme { get => _themeMode; set { _themeMode = value; Invalidate(); } }

//        [Category("Modern Appearance")]
//        [DefaultValue(ButtonDesignStyle.DashboardPremium)]
//        [Description("Set to 'Custom' to unlock full manual color overrides.")]
//        public ButtonDesignStyle Style { get => _controlStyle; set { _controlStyle = value; Invalidate(); } }

//        [Category("Modern Appearance")]
//        [DefaultValue(true)]
//        [Description("If true, fills with accent color. If false, acts as a secondary/outline button.")]
//        public bool IsPrimary { get => _isPrimary; set { _isPrimary = value; Invalidate(); } }

//        [Category("Modern Appearance")]
//        [DefaultValue(6)]
//        public int BorderRadius { get => _borderRadius; set { _borderRadius = value; Invalidate(); } }

//        #endregion

//        #region CUSTOM COLOR OVERRIDES

//        [Category("Modern Custom Colors")]
//        [DefaultValue(typeof(Color), "DodgerBlue")]
//        [Description("The base background color when Style is set to Custom.")]
//        public Color CustomPrimaryColor { get => _customPrimaryColor; set { _customPrimaryColor = value; Invalidate(); } }

//        [Category("Modern Custom Colors")]
//        [DefaultValue(typeof(Color), "RoyalBlue")]
//        [Description("The background color during mouse hover when Style is set to Custom.")]
//        public Color CustomHoverColor { get => _customHoverColor; set { _customHoverColor = value; Invalidate(); } }

//        [Category("Modern Custom Colors")]
//        [DefaultValue(typeof(Color), "DarkBlue")]
//        [Description("The background color during mouse click when Style is set to Custom.")]
//        public Color CustomPressedColor { get => _customPressedColor; set { _customPressedColor = value; Invalidate(); } }

//        [Category("Modern Custom Colors")]
//        [DefaultValue(typeof(Color), "White")]
//        [Description("The text color when Style is set to Custom.")]
//        public Color CustomTextColor { get => _customTextColor; set { _customTextColor = value; Invalidate(); } }

//        #endregion

//        #region MOUSE EVENTS

//        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _isHovered = true; Invalidate(); }
//        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _isHovered = false; _isPressed = false; Invalidate(); }
//        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); _isPressed = true; Invalidate(); }
//        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); _isPressed = false; Invalidate(); }

//        #endregion

//        protected override void OnPaint(PaintEventArgs pevent)
//        {
//            Graphics g = pevent.Graphics;
//            g.SmoothingMode = SmoothingMode.AntiAlias;
//            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
//            g.Clear(Parent?.BackColor ?? Color.Transparent);

//            Rectangle rect = new Rectangle(1, 1, Width - 3, Height - 3);
//            int radius = _controlStyle == ButtonDesignStyle.Cyberpunk ? 0 : _borderRadius;

//            Color baseColor = _isPrimary ? GetAccentColor() : GetSecondaryColor();
//            Color bgColor = baseColor;

//            // Determine Text Color
//            Color textColor = _isPrimary || _controlStyle == ButtonDesignStyle.Cyberpunk ? Color.White : GetSecondaryTextColor();
//            if (_controlStyle == ButtonDesignStyle.Custom) textColor = _customTextColor;

//            // Handle Interaction States (Hover / Press)
//            if (_controlStyle == ButtonDesignStyle.Custom && _isPrimary)
//            {
//                if (_isPressed) bgColor = _customPressedColor;
//                else if (_isHovered) bgColor = _customHoverColor;
//            }
//            else
//            {
//                if (_isPressed) bgColor = ControlPaint.Dark(baseColor, 0.1f);
//                else if (_isHovered) bgColor = ControlPaint.Light(baseColor, 0.15f);
//            }

//            // Draw Background and Borders
//            using (GraphicsPath path = GetRoundedPath(rect, radius))
//            {
//                if (_isPrimary)
//                {
//                    using (SolidBrush bgBrush = new SolidBrush(bgColor))
//                        g.FillPath(bgBrush, path);

//                    if (_isHovered && _controlStyle == ButtonDesignStyle.Cyberpunk)
//                    {
//                        using (Pen glowPen = new Pen(Color.FromArgb(80, bgColor), 4))
//                            g.DrawPath(glowPen, path);
//                    }
//                }
//                else
//                {
//                    // Secondary Button (Outline Style)
//                    using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(15, bgColor)))
//                        g.FillPath(bgBrush, path);

//                    using (Pen borderPen = new Pen(bgColor, 1.5f))
//                        g.DrawPath(borderPen, path);
//                }
//            }

//            // Draw Text
//            using (SolidBrush textBrush = new SolidBrush(textColor))
//            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
//            {
//                Rectangle textRect = _isPressed ? new Rectangle(rect.X, rect.Y + 1, rect.Width, rect.Height) : rect;
//                g.DrawString(this.Text, this.Font, textBrush, textRect, sf);
//            }
//        }

//        #region COLORS & GEOMETRY

//        private Color GetAccentColor() { switch (_controlStyle) { case ButtonDesignStyle.Custom: return _customPrimaryColor; case ButtonDesignStyle.DashboardPremium: return Color.FromArgb(0, 120, 212); case ButtonDesignStyle.FluentGlass: return Color.FromArgb(0, 180, 255); case ButtonDesignStyle.MaterialFlat: return Color.FromArgb(98, 0, 238); case ButtonDesignStyle.SoftNeumorphic: return Color.FromArgb(255, 87, 51); case ButtonDesignStyle.Cyberpunk: return Color.FromArgb(0, 255, 204); default: return Color.Blue; } }
//        private Color GetSecondaryColor() { if (_controlStyle == ButtonDesignStyle.Custom) return _customPrimaryColor; return _themeMode == ThemeMode.Light ? Color.FromArgb(180, 185, 195) : Color.FromArgb(70, 75, 85); }
//        private Color GetSecondaryTextColor() { return _themeMode == ThemeMode.Light ? Color.FromArgb(40, 40, 40) : Color.FromArgb(230, 230, 230); }

//        private GraphicsPath GetRoundedPath(Rectangle rect, int radius) { GraphicsPath path = new GraphicsPath(); if (rect.Width <= 0 || rect.Height <= 0) return path; int r = Math.Max(0, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2)); if (r <= 0) { path.AddRectangle(rect); return path; } path.AddArc(rect.X, rect.Y, r * 2, r * 2, 180, 90); path.AddArc(rect.Right - r * 2, rect.Y, r * 2, r * 2, 270, 90); path.AddArc(rect.Right - r * 2, rect.Bottom - r * 2, r * 2, r * 2, 0, 90); path.AddArc(rect.X, rect.Bottom - r * 2, r * 2, r * 2, 90, 90); path.CloseFigure(); return path; }

//        #endregion
//    }
//}

















namespace Podargus.UI.WinForms.Button
{
    [DebuggerStepThrough]
    [ToolboxItem(true)]
    [DefaultEvent("Click")]
    [Description("A hardware-accelerated modern button with 10 unique structural styles, layout engine, and vector rendering.")]
    public partial class ModernButton : System.Windows.Forms.Button
    {
        private ThemeMode _themeMode = ThemeMode.Dark;
        private ButtonDesignStyle _colorStyle = ButtonDesignStyle.DashboardPremium;
        private ButtonAppearanceStyle _shapeStyle = ButtonAppearanceStyle.Standard;

        private bool _isPrimary = true;
        private bool _isHovered = false;
        private bool _isPressed = false;

        // Global Shape & Outline Variables
        private int _borderRadius = 6;
        private float _borderWidth = 1.5f;

        // Custom Color Overrides - Extreme Configuration Variables
        private Color _customPrimaryColor = Color.DodgerBlue;
        private Color _customHoverColor = Color.RoyalBlue;
        private Color _customPressedColor = Color.DarkBlue;
        private Color _customDisabledColor = Color.FromArgb(204, 204, 204);

        private Color _customTextColor = Color.White;
        private Color _customHoverTextColor = Color.White;
        private Color _customPressedTextColor = Color.White;
        private Color _customDisabledTextColor = Color.FromArgb(160, 160, 160);

        private Color _customBorderColor = Color.DodgerBlue;
        private Color _customHoverBorderColor = Color.RoyalBlue;
        private Color _customPressedBorderColor = Color.DarkBlue;

        public ModernButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
            Font = new Font("Segoe UI Semibold", 9.5f);
            Disposed += (_, _) => Font?.Dispose();
            Size = new Size(130, 40);
            Cursor = Cursors.Hand;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            TextImageRelation = TextImageRelation.Overlay; // Default WinForms Behavior
        }

        #region PROPERTIES

        [Category("Modern Appearance")]
        [DefaultValue(ThemeMode.Dark)]
        public ThemeMode Theme { get => _themeMode; set { _themeMode = value; Invalidate(); } }

        [Category("Modern Appearance")]
        [DefaultValue(ButtonDesignStyle.DashboardPremium)]
        [Description("The color palette to use. Set to 'Custom' to unlock full manual color overrides.")]
        public ButtonDesignStyle ColorStyle { get => _colorStyle; set { _colorStyle = value; Invalidate(); } }

        [Category("Modern Appearance")]
        [DefaultValue(ButtonAppearanceStyle.Standard)]
        [Description("The physical shape, layout, and appearance behavior of the button.")]
        public ButtonAppearanceStyle Style { get => _shapeStyle; set { _shapeStyle = value; Invalidate(); } }

        [Category("Modern Appearance")]
        [DefaultValue(true)]
        [Description("If true, fills with accent color. If false, acts as a secondary/outline button.")]
        public bool IsPrimary { get => _isPrimary; set { _isPrimary = value; Invalidate(); } }

        [Category("Modern Appearance")]
        [DefaultValue(6)]
        [Description("The corner rounding radius. Applies universally to applicable shapes.")]
        public int BorderRadius { get => _borderRadius; set { _borderRadius = value; Invalidate(); } }

        [Category("Modern Appearance")]
        [DefaultValue(1.5f)]
        [Description("The thickness of the button's border. Applies to all styles unconditionally.")]
        public float BorderWidth { get => _borderWidth; set { _borderWidth = value; Invalidate(); } }

        #endregion

        #region CUSTOM COLOR OVERRIDES (EXTREME CONFIGURATION)

        [Category("Modern Custom States")]
        public Color CustomPrimaryColor { get => _customPrimaryColor; set { _customPrimaryColor = value; Invalidate(); } }
        [Category("Modern Custom States")]
        public Color CustomHoverColor { get => _customHoverColor; set { _customHoverColor = value; Invalidate(); } }
        [Category("Modern Custom States")]
        public Color CustomPressedColor { get => _customPressedColor; set { _customPressedColor = value; Invalidate(); } }
        [Category("Modern Custom States")]
        public Color CustomDisabledColor { get => _customDisabledColor; set { _customDisabledColor = value; Invalidate(); } }

        [Category("Modern Custom Text")]
        public Color CustomTextColor { get => _customTextColor; set { _customTextColor = value; Invalidate(); } }
        [Category("Modern Custom Text")]
        public Color CustomHoverTextColor { get => _customHoverTextColor; set { _customHoverTextColor = value; Invalidate(); } }
        [Category("Modern Custom Text")]
        public Color CustomPressedTextColor { get => _customPressedTextColor; set { _customPressedTextColor = value; Invalidate(); } }
        [Category("Modern Custom Text")]
        public Color CustomDisabledTextColor { get => _customDisabledTextColor; set { _customDisabledTextColor = value; Invalidate(); } }

        [Category("Modern Custom Borders")]
        public Color CustomBorderColor { get => _customBorderColor; set { _customBorderColor = value; Invalidate(); } }
        [Category("Modern Custom Borders")]
        public Color CustomHoverBorderColor { get => _customHoverBorderColor; set { _customHoverBorderColor = value; Invalidate(); } }
        [Category("Modern Custom Borders")]
        public Color CustomPressedBorderColor { get => _customPressedBorderColor; set { _customPressedBorderColor = value; Invalidate(); } }

        #endregion

        #region EVENT OVERRIDES

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _isHovered = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _isHovered = false; _isPressed = false; Invalidate(); }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); if (!Enabled) return; _isPressed = true; Invalidate(); }
        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); _isPressed = false; Invalidate(); }
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }

        #endregion

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(Parent?.BackColor ?? Color.Transparent);

            Rectangle rect = new Rectangle(1, 1, Width - 3, Height - 3);

            Color baseColor = _isPrimary ? GetAccentColor() : GetSecondaryColor();
            Color bgColor = baseColor;
            Color textColor = _isPrimary || _colorStyle == ButtonDesignStyle.Cyberpunk ? Color.White : GetSecondaryTextColor();
            Color borderColor = baseColor;

            bool isGhost = (_shapeStyle == ButtonAppearanceStyle.Ghost);
            bool isUnderline = (_shapeStyle == ButtonAppearanceStyle.Underline);

            // 1. RESOLVE STATE COLORS
            if (!this.Enabled)
            {
                if (_colorStyle == ButtonDesignStyle.Custom) { bgColor = _customDisabledColor; textColor = _customDisabledTextColor; borderColor = _customDisabledColor; }
                else { bgColor = _themeMode == ThemeMode.Light ? Color.FromArgb(204, 204, 204) : Color.FromArgb(60, 60, 60); textColor = _themeMode == ThemeMode.Light ? Color.FromArgb(160, 160, 160) : Color.FromArgb(120, 120, 120); borderColor = bgColor; }
            }
            else
            {
                if (_colorStyle == ButtonDesignStyle.Custom)
                {
                    if (_isPressed) { bgColor = _customPressedColor; textColor = _customPressedTextColor; borderColor = _customPressedBorderColor; }
                    else if (_isHovered) { bgColor = _customHoverColor; textColor = _customHoverTextColor; borderColor = _customHoverBorderColor; }
                    else { bgColor = _customPrimaryColor; textColor = _customTextColor; borderColor = _customBorderColor; }
                }
                else
                {
                    if (isGhost)
                    {
                        if (_isPressed) { bgColor = ControlPaint.Dark(baseColor, 0.1f); textColor = Color.White; }
                        else if (_isHovered) { bgColor = ControlPaint.Light(baseColor, 0.15f); textColor = Color.White; }
                        else { bgColor = Color.Transparent; textColor = baseColor; borderColor = baseColor; }
                    }
                    else if (isUnderline) { bgColor = Color.Transparent; textColor = _isHovered ? ControlPaint.Light(baseColor) : (_themeMode == ThemeMode.Light ? Color.Black : Color.White); }
                    else
                    {
                        if (_isPressed) bgColor = ControlPaint.Dark(baseColor, 0.1f);
                        else if (_isHovered) bgColor = ControlPaint.Light(baseColor, 0.15f);
                    }
                }

                if (_colorStyle == ButtonDesignStyle.Custom)
                {
                    if (isGhost && !_isPressed && !_isHovered) bgColor = Color.Transparent;
                    if (isUnderline) bgColor = Color.Transparent;
                }
            }

            // 2. DRAW BACKGROUND, IMAGES, & BORDERS
            float bWidth = _borderWidth;

            using (GraphicsPath path = GetButtonPath(rect))
            {
                if (isUnderline)
                {
                    RenderBackgroundImageInsidePath(g, path, rect); // Render BackgroundImage if any

                    Color ulColor = _isHovered ? ControlPaint.Light(baseColor) : baseColor;
                    if (_isPressed) ulColor = ControlPaint.Dark(baseColor);
                    float thickness = _isHovered ? Math.Max(4f, bWidth * 2) : Math.Max(2f, bWidth);
                    using (Pen ulPen = new Pen(ulColor, thickness))
                        g.DrawLine(ulPen, rect.X, rect.Bottom - thickness, rect.Right, rect.Bottom - thickness);
                }
                else
                {
                    // 2a. Solid Background Fills
                    if (_isPrimary || isGhost)
                    {
                        if (bgColor != Color.Transparent)
                            using (SolidBrush bgBrush = new SolidBrush(bgColor)) g.FillPath(bgBrush, path);
                    }
                    else
                    {
                        using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(15, bgColor))) g.FillPath(bgBrush, path);
                    }

                    // 2b. Background Image Support (Clips perfectly to the shape)
                    RenderBackgroundImageInsidePath(g, path, rect);

                    // 2c. Outline logic
                    if (_isPrimary || isGhost)
                    {
                        float activeBorderWidth = bWidth;
                        if (isGhost && !_isHovered && !_isPressed && this.Enabled && activeBorderWidth <= 0)
                            activeBorderWidth = 1.5f;

                        if (activeBorderWidth > 0)
                        {
                            using (Pen borderPen = new Pen(borderColor, activeBorderWidth)) g.DrawPath(borderPen, path);
                        }

                        if (_shapeStyle == ButtonAppearanceStyle.Elevated3D && this.Enabled && bgColor != Color.Transparent)
                        {
                            using (Pen lightPen = new Pen(Color.FromArgb(90, Color.White), 2f))
                            using (Pen darkPen = new Pen(Color.FromArgb(90, Color.Black), 2f))
                            {
                                g.DrawLine(lightPen, rect.X + 2, rect.Bottom - 2, rect.X + 2, rect.Y + 2);
                                g.DrawLine(lightPen, rect.X + 2, rect.Y + 2, rect.Right - 2, rect.Y + 2);
                                g.DrawLine(darkPen, rect.Right - 2, rect.Y + 2, rect.Right - 2, rect.Bottom - 2);
                                g.DrawLine(darkPen, rect.Right - 2, rect.Bottom - 2, rect.X + 2, rect.Bottom - 2);
                            }
                        }

                        if (_isHovered && this.Enabled && _colorStyle == ButtonDesignStyle.Cyberpunk)
                            using (Pen glowPen = new Pen(Color.FromArgb(80, bgColor), 4)) g.DrawPath(glowPen, path);
                    }
                    else
                    {
                        if (bWidth > 0) using (Pen borderPen = new Pen(borderColor, bWidth)) g.DrawPath(borderPen, path);
                    }
                }
            }

            // 3. TEXTIMAGERELATION LAYOUT ENGINE
            CalculateImageAndTextBounds(g, rect, out Rectangle imgRect, out Rectangle textRect);

            if (_isPressed && this.Enabled)
            {
                int pushOffset = (_shapeStyle == ButtonAppearanceStyle.Elevated3D) ? 2 : 1;
                imgRect.Y += pushOffset;
                textRect.Y += pushOffset;
            }

            // 4. DRAW FOREGROUND IMAGE
            if (this.Image != null)
            {
                if (!this.Enabled) ControlPaint.DrawImageDisabled(g, this.Image, imgRect.X, imgRect.Y, bgColor);
                else g.DrawImage(this.Image, imgRect);
            }

            // 5. DRAW TEXT (Respecting AutoEllipsis)
            using (SolidBrush textBrush = new SolidBrush(textColor))
            using (StringFormat sf = GetStringFormat(this.TextAlign, this.AutoEllipsis))
            {
                if (this.TextImageRelation != TextImageRelation.Overlay && this.Image != null)
                {
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                }
                g.DrawString(this.Text, this.Font, textBrush, textRect, sf);
            }
        }

        #region BACKGROUND IMAGE RENDERER

        private void RenderBackgroundImageInsidePath(Graphics g, GraphicsPath path, Rectangle rect)
        {
            if (this.BackgroundImage == null) return;

            Region originalClip = g.Clip;
            g.SetClip(path, CombineMode.Intersect);

            switch (this.BackgroundImageLayout)
            {
                case ImageLayout.None:
                    g.DrawImageUnscaled(this.BackgroundImage, rect.X, rect.Y);
                    break;
                case ImageLayout.Tile:
                    using (TextureBrush brush = new TextureBrush(this.BackgroundImage))
                    {
                        brush.TranslateTransform(rect.X, rect.Y);
                        g.FillRectangle(brush, rect);
                    }
                    break;
                case ImageLayout.Center:
                    Rectangle centerRect = new Rectangle(
                        rect.X + (rect.Width - this.BackgroundImage.Width) / 2,
                        rect.Y + (rect.Height - this.BackgroundImage.Height) / 2,
                        this.BackgroundImage.Width, this.BackgroundImage.Height);
                    g.DrawImageUnscaled(this.BackgroundImage, centerRect);
                    break;
                case ImageLayout.Stretch:
                    g.DrawImage(this.BackgroundImage, rect);
                    break;
                case ImageLayout.Zoom:
                    float ratio = Math.Min((float)rect.Width / this.BackgroundImage.Width, (float)rect.Height / this.BackgroundImage.Height);
                    int nw = (int)(this.BackgroundImage.Width * ratio);
                    int nh = (int)(this.BackgroundImage.Height * ratio);
                    Rectangle zoomRect = new Rectangle(
                        rect.X + (rect.Width - nw) / 2,
                        rect.Y + (rect.Height - nh) / 2,
                        nw, nh);
                    g.DrawImage(this.BackgroundImage, zoomRect);
                    break;
            }

            // Apply a slight translucent overlay if hovered/pressed so hover effects are not totally invisible
            if (this.Enabled && (_isHovered || _isPressed))
            {
                Color overlayColor = _isPressed ? Color.FromArgb(60, Color.Black) : Color.FromArgb(30, Color.White);
                using (SolidBrush overlayBrush = new SolidBrush(overlayColor)) g.FillPath(overlayBrush, path);
            }

            g.Clip = originalClip;
        }

        #endregion

        #region GEOMETRY ENGINE (10 UNIQUE SHAPES)

        private GraphicsPath GetButtonPath(Rectangle rect)
        {
            GraphicsPath path = new GraphicsPath();
            if (rect.Width <= 0 || rect.Height <= 0) return path;

            int r = Math.Max(0, Math.Min(_borderRadius, Math.Min(rect.Width, rect.Height) / 2));
            int c = 12;

            switch (_shapeStyle)
            {
                case ButtonAppearanceStyle.Pill: r = rect.Height / 2; path.AddArc(rect.X, rect.Y, r * 2, r * 2, 90, 180); path.AddArc(rect.Right - r * 2, rect.Y, r * 2, r * 2, 270, 180); path.CloseFigure(); break;
                case ButtonAppearanceStyle.Leaf: if (r == 0) r = 12; path.AddArc(rect.X, rect.Y, r * 2, r * 2, 180, 90); path.AddLine(rect.X + r, rect.Y, rect.Right, rect.Y); path.AddArc(rect.Right - r * 2, rect.Bottom - r * 2, r * 2, r * 2, 0, 90); path.AddLine(rect.Right - r, rect.Bottom, rect.X, rect.Bottom); path.CloseFigure(); break;
                case ButtonAppearanceStyle.CutCorners: path.AddPolygon(new Point[] { new Point(rect.X + c, rect.Y), new Point(rect.Right - c, rect.Y), new Point(rect.Right, rect.Y + c), new Point(rect.Right, rect.Bottom - c), new Point(rect.Right - c, rect.Bottom), new Point(rect.X + c, rect.Bottom), new Point(rect.X, rect.Bottom - c), new Point(rect.X, rect.Y + c) }); break;
                case ButtonAppearanceStyle.Hexagon: c = rect.Height / 3; path.AddPolygon(new Point[] { new Point(rect.X + c, rect.Y), new Point(rect.Right - c, rect.Y), new Point(rect.Right, rect.Y + (rect.Height / 2)), new Point(rect.Right - c, rect.Bottom), new Point(rect.X + c, rect.Bottom), new Point(rect.X, rect.Y + (rect.Height / 2)) }); break;
                case ButtonAppearanceStyle.TearDrop: if (r == 0) r = 14; path.AddLine(rect.X, rect.Y, rect.Right - r, rect.Y); path.AddArc(rect.Right - r * 2, rect.Y, r * 2, r * 2, 270, 90); path.AddArc(rect.Right - r * 2, rect.Bottom - r * 2, r * 2, r * 2, 0, 90); path.AddArc(rect.X, rect.Bottom - r * 2, r * 2, r * 2, 90, 90); path.CloseFigure(); break;
                case ButtonAppearanceStyle.Trapezoid: int slant = rect.Height / 3; path.AddPolygon(new Point[] { new Point(rect.X + slant, rect.Y), new Point(rect.Right - slant, rect.Y), new Point(rect.Right, rect.Bottom), new Point(rect.X, rect.Bottom) }); break;
                case ButtonAppearanceStyle.Standard:
                case ButtonAppearanceStyle.Underline:
                case ButtonAppearanceStyle.Ghost:
                case ButtonAppearanceStyle.Elevated3D:
                default: if (r <= 0) { path.AddRectangle(rect); return path; } path.AddArc(rect.X, rect.Y, r * 2, r * 2, 180, 90); path.AddArc(rect.Right - r * 2, rect.Y, r * 2, r * 2, 270, 90); path.AddArc(rect.Right - r * 2, rect.Bottom - r * 2, r * 2, r * 2, 0, 90); path.AddArc(rect.X, rect.Bottom - r * 2, r * 2, r * 2, 90, 90); path.CloseFigure(); break;
            }
            return path;
        }

        #endregion

        #region LAYOUT & STRING FORMATTERS

        private void CalculateImageAndTextBounds(Graphics g, Rectangle rect, out Rectangle imgRect, out Rectangle txtRect)
        {
            if (this.Image == null)
            {
                imgRect = Rectangle.Empty;
                txtRect = rect;
                return;
            }

            Size imgSize = this.Image.Size;
            SizeF measuredSize = g.MeasureString(this.Text, this.Font);
            Size txtSize = new Size((int)Math.Ceiling(measuredSize.Width), (int)Math.Ceiling(measuredSize.Height));
            int spacing = 6;

            if (this.TextImageRelation == TextImageRelation.Overlay || string.IsNullOrEmpty(this.Text))
            {
                imgRect = AlignRectangle(rect, imgSize, this.ImageAlign);
                txtRect = rect;

                // Force Trimming Box 
                txtRect.Intersect(rect);
                return;
            }

            Size combinedSize = Size.Empty;
            switch (this.TextImageRelation)
            {
                case TextImageRelation.ImageBeforeText:
                case TextImageRelation.TextBeforeImage:
                    combinedSize = new Size(imgSize.Width + spacing + txtSize.Width, Math.Max(imgSize.Height, txtSize.Height));
                    break;
                case TextImageRelation.ImageAboveText:
                case TextImageRelation.TextAboveImage:
                    combinedSize = new Size(Math.Max(imgSize.Width, txtSize.Width), imgSize.Height + spacing + txtSize.Height);
                    break;
            }

            Rectangle combinedRect = AlignRectangle(rect, combinedSize, this.TextAlign);

            switch (this.TextImageRelation)
            {
                case TextImageRelation.ImageBeforeText:
                    imgRect = new Rectangle(combinedRect.X, combinedRect.Y + (combinedRect.Height - imgSize.Height) / 2, imgSize.Width, imgSize.Height);
                    txtRect = new Rectangle(imgRect.Right + spacing, combinedRect.Y, txtSize.Width, combinedRect.Height);
                    break;
                case TextImageRelation.TextBeforeImage:
                    txtRect = new Rectangle(combinedRect.X, combinedRect.Y, txtSize.Width, combinedRect.Height);
                    imgRect = new Rectangle(txtRect.Right + spacing, combinedRect.Y + (combinedRect.Height - imgSize.Height) / 2, imgSize.Width, imgSize.Height);
                    break;
                case TextImageRelation.ImageAboveText:
                    imgRect = new Rectangle(combinedRect.X + (combinedRect.Width - imgSize.Width) / 2, combinedRect.Y, imgSize.Width, imgSize.Height);
                    txtRect = new Rectangle(combinedRect.X, imgRect.Bottom + spacing, combinedRect.Width, txtSize.Height);
                    break;
                case TextImageRelation.TextAboveImage:
                    txtRect = new Rectangle(combinedRect.X, combinedRect.Y, combinedRect.Width, txtSize.Height);
                    imgRect = new Rectangle(combinedRect.X + (combinedRect.Width - imgSize.Width) / 2, txtRect.Bottom + spacing, imgSize.Width, imgSize.Height);
                    break;
                default:
                    imgRect = Rectangle.Empty;
                    txtRect = rect;
                    break;
            }

            // Crucial for AutoEllipsis: Prevent text boundaries from exceeding physical bounds!
            txtRect.Intersect(rect);
        }

        private Rectangle AlignRectangle(Rectangle container, Size item, ContentAlignment alignment)
        {
            int x = container.X, y = container.Y;

            if (alignment == ContentAlignment.TopCenter || alignment == ContentAlignment.MiddleCenter || alignment == ContentAlignment.BottomCenter) x += (container.Width - item.Width) / 2;
            else if (alignment == ContentAlignment.TopRight || alignment == ContentAlignment.MiddleRight || alignment == ContentAlignment.BottomRight) x += container.Width - item.Width;

            if (alignment == ContentAlignment.MiddleLeft || alignment == ContentAlignment.MiddleCenter || alignment == ContentAlignment.MiddleRight) y += (container.Height - item.Height) / 2;
            else if (alignment == ContentAlignment.BottomLeft || alignment == ContentAlignment.BottomCenter || alignment == ContentAlignment.BottomRight) y += container.Height - item.Height;

            return new Rectangle(x, y, item.Width, item.Height);
        }

        private StringFormat GetStringFormat(ContentAlignment alignment, bool applyEllipsis)
        {
            StringFormat sf = new StringFormat();
            switch (alignment)
            {
                case ContentAlignment.TopLeft: sf.Alignment = StringAlignment.Near; sf.LineAlignment = StringAlignment.Near; break;
                case ContentAlignment.TopCenter: sf.Alignment = StringAlignment.Center; sf.LineAlignment = StringAlignment.Near; break;
                case ContentAlignment.TopRight: sf.Alignment = StringAlignment.Far; sf.LineAlignment = StringAlignment.Near; break;
                case ContentAlignment.MiddleLeft: sf.Alignment = StringAlignment.Near; sf.LineAlignment = StringAlignment.Center; break;
                case ContentAlignment.MiddleCenter: sf.Alignment = StringAlignment.Center; sf.LineAlignment = StringAlignment.Center; break;
                case ContentAlignment.MiddleRight: sf.Alignment = StringAlignment.Far; sf.LineAlignment = StringAlignment.Center; break;
                case ContentAlignment.BottomLeft: sf.Alignment = StringAlignment.Near; sf.LineAlignment = StringAlignment.Far; break;
                case ContentAlignment.BottomCenter: sf.Alignment = StringAlignment.Center; sf.LineAlignment = StringAlignment.Far; break;
                case ContentAlignment.BottomRight: sf.Alignment = StringAlignment.Far; sf.LineAlignment = StringAlignment.Far; break;
            }

            if (applyEllipsis)
            {
                sf.Trimming = StringTrimming.EllipsisCharacter;
                sf.FormatFlags |= StringFormatFlags.LineLimit;
            }
            else
            {
                sf.Trimming = StringTrimming.None;
            }

            return sf;
        }

        #endregion

        #region COLORS LOOKUP

        private Color GetAccentColor() { switch (_colorStyle) { case ButtonDesignStyle.Custom: return _customPrimaryColor; case ButtonDesignStyle.DashboardPremium: return Color.FromArgb(0, 120, 212); case ButtonDesignStyle.FluentGlass: return Color.FromArgb(0, 180, 255); case ButtonDesignStyle.MaterialFlat: return Color.FromArgb(98, 0, 238); case ButtonDesignStyle.SoftNeumorphic: return Color.FromArgb(255, 87, 51); case ButtonDesignStyle.Cyberpunk: return Color.FromArgb(0, 255, 204); default: return Color.Blue; } }
        private Color GetSecondaryColor() { if (_colorStyle == ButtonDesignStyle.Custom) return _customPrimaryColor; return _themeMode == ThemeMode.Light ? Color.FromArgb(180, 185, 195) : Color.FromArgb(70, 75, 85); }
        private Color GetSecondaryTextColor() { return _themeMode == ThemeMode.Light ? Color.FromArgb(40, 40, 40) : Color.FromArgb(230, 230, 230); }

        #endregion
    }
}
