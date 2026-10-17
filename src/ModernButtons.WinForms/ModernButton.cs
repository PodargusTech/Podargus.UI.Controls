//using Podargus.UI.Controls.WinForms.ModernButtons.Enums;
//using System;
//using System.ComponentModel;
//using System.Diagnostics;
//using System.Drawing;
//using System.Drawing.Drawing2D;
//using System.Drawing.Text;
//using System.Windows.Forms;

//namespace Podargus.UI.Controls.WinForms.ModernButtons
//{
//    [DebuggerStepThrough]
//    [ToolboxItem(true)]
//    [DefaultEvent("Click")]
//    [Description("A hardware-accelerated modern button with hover states and vector rendering.")]
//    public partial class ModernButton : Button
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
















using Podargus.UI.Controls.WinForms.ModernButtons.Enums;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace Podargus.UI.Controls.WinForms.ModernButtons
{
    [DebuggerStepThrough]
    [ToolboxItem(true)]
    [DefaultEvent("Click")]
    [Description("A hardware-accelerated modern button with hover states and vector rendering.")]
    public partial class ModernButton : Button
    {
        private ThemeMode _themeMode = ThemeMode.Dark;
        private ButtonDesignStyle _controlStyle = ButtonDesignStyle.DashboardPremium;

        private bool _isPrimary = true;
        private bool _isHovered = false;
        private bool _isPressed = false;
        private int _borderRadius = 6;

        // Custom Color Overrides
        private Color _customPrimaryColor = Color.DodgerBlue;
        private Color _customHoverColor = Color.RoyalBlue;
        private Color _customPressedColor = Color.DarkBlue;
        private Color _customTextColor = Color.White;

        public ModernButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
            Font = new Font("Segoe UI Semibold", 9.5f);
            Size = new Size(130, 40);
            Cursor = Cursors.Hand;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
        }

        #region PROPERTIES

        [Category("Modern Appearance")]
        [DefaultValue(ThemeMode.Dark)]
        public ThemeMode Theme { get => _themeMode; set { _themeMode = value; Invalidate(); } }

        [Category("Modern Appearance")]
        [DefaultValue(ButtonDesignStyle.DashboardPremium)]
        [Description("Set to 'Custom' to unlock full manual color overrides.")]
        public ButtonDesignStyle Style { get => _controlStyle; set { _controlStyle = value; Invalidate(); } }

        [Category("Modern Appearance")]
        [DefaultValue(true)]
        [Description("If true, fills with accent color. If false, acts as a secondary/outline button.")]
        public bool IsPrimary { get => _isPrimary; set { _isPrimary = value; Invalidate(); } }

        [Category("Modern Appearance")]
        [DefaultValue(6)]
        public int BorderRadius { get => _borderRadius; set { _borderRadius = value; Invalidate(); } }

        #endregion

        #region CUSTOM COLOR OVERRIDES

        [Category("Modern Custom Colors")]
        [DefaultValue(typeof(Color), "DodgerBlue")]
        [Description("The base background color when Style is set to Custom.")]
        public Color CustomPrimaryColor { get => _customPrimaryColor; set { _customPrimaryColor = value; Invalidate(); } }

        [Category("Modern Custom Colors")]
        [DefaultValue(typeof(Color), "RoyalBlue")]
        [Description("The background color during mouse hover when Style is set to Custom.")]
        public Color CustomHoverColor { get => _customHoverColor; set { _customHoverColor = value; Invalidate(); } }

        [Category("Modern Custom Colors")]
        [DefaultValue(typeof(Color), "DarkBlue")]
        [Description("The background color during mouse click when Style is set to Custom.")]
        public Color CustomPressedColor { get => _customPressedColor; set { _customPressedColor = value; Invalidate(); } }

        [Category("Modern Custom Colors")]
        [DefaultValue(typeof(Color), "White")]
        [Description("The text color when Style is set to Custom.")]
        public Color CustomTextColor { get => _customTextColor; set { _customTextColor = value; Invalidate(); } }

        #endregion

        #region EVENT OVERRIDES (MOUSE & STATE)

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _isHovered = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _isHovered = false; _isPressed = false; Invalidate(); }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); _isPressed = true; Invalidate(); }
        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); _isPressed = false; Invalidate(); }

        // Added this so the control immediately redraws itself when Enabled/Disabled
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }

        #endregion

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(Parent?.BackColor ?? Color.Transparent);

            Rectangle rect = new Rectangle(1, 1, Width - 3, Height - 3);
            int radius = _controlStyle == ButtonDesignStyle.Cyberpunk ? 0 : _borderRadius;

            Color baseColor = _isPrimary ? GetAccentColor() : GetSecondaryColor();
            Color bgColor = baseColor;

            // Determine Text Color
            Color textColor = _isPrimary || _controlStyle == ButtonDesignStyle.Cyberpunk ? Color.White : GetSecondaryTextColor();
            if (_controlStyle == ButtonDesignStyle.Custom) textColor = _customTextColor;

            // 1. HANDLE DISABLED STATE VISUALS
            if (!this.Enabled)
            {
                if (_themeMode == ThemeMode.Light)
                {
                    bgColor = Color.FromArgb(204, 204, 204); // Light Gray
                    textColor = Color.FromArgb(160, 160, 160);
                }
                else
                {
                    bgColor = Color.FromArgb(60, 60, 60);    // Dark Gray
                    textColor = Color.FromArgb(120, 120, 120);
                }
            }
            else
            {
                // Handle Interaction States (Hover / Press)
                if (_controlStyle == ButtonDesignStyle.Custom && _isPrimary)
                {
                    if (_isPressed) bgColor = _customPressedColor;
                    else if (_isHovered) bgColor = _customHoverColor;
                }
                else
                {
                    if (_isPressed) bgColor = ControlPaint.Dark(baseColor, 0.1f);
                    else if (_isHovered) bgColor = ControlPaint.Light(baseColor, 0.15f);
                }
            }

            // Draw Background and Borders
            using (GraphicsPath path = GetRoundedPath(rect, radius))
            {
                if (_isPrimary)
                {
                    using (SolidBrush bgBrush = new SolidBrush(bgColor))
                        g.FillPath(bgBrush, path);

                    if (_isHovered && this.Enabled && _controlStyle == ButtonDesignStyle.Cyberpunk)
                    {
                        using (Pen glowPen = new Pen(Color.FromArgb(80, bgColor), 4))
                            g.DrawPath(glowPen, path);
                    }
                }
                else
                {
                    // Secondary Button (Outline Style)
                    using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(15, bgColor)))
                        g.FillPath(bgBrush, path);

                    using (Pen borderPen = new Pen(bgColor, 1.5f))
                        g.DrawPath(borderPen, path);
                }
            }

            // 2. HANDLE IMAGE RENDERING
            if (this.Image != null)
            {
                Rectangle imgRect = new Rectangle(0, 0, this.Image.Width, this.Image.Height);

                // Align Image based on standard ImageAlign property
                switch (this.ImageAlign)
                {
                    case ContentAlignment.TopLeft: imgRect.X = rect.X + 8; imgRect.Y = rect.Y + 8; break;
                    case ContentAlignment.TopCenter: imgRect.X = rect.X + (rect.Width - imgRect.Width) / 2; imgRect.Y = rect.Y + 8; break;
                    case ContentAlignment.TopRight: imgRect.X = rect.Right - imgRect.Width - 8; imgRect.Y = rect.Y + 8; break;
                    case ContentAlignment.MiddleLeft: imgRect.X = rect.X + 8; imgRect.Y = rect.Y + (rect.Height - imgRect.Height) / 2; break;
                    case ContentAlignment.MiddleCenter: imgRect.X = rect.X + (rect.Width - imgRect.Width) / 2; imgRect.Y = rect.Y + (rect.Height - imgRect.Height) / 2; break;
                    case ContentAlignment.MiddleRight: imgRect.X = rect.Right - imgRect.Width - 8; imgRect.Y = rect.Y + (rect.Height - imgRect.Height) / 2; break;
                    case ContentAlignment.BottomLeft: imgRect.X = rect.X + 8; imgRect.Y = rect.Bottom - imgRect.Height - 8; break;
                    case ContentAlignment.BottomCenter: imgRect.X = rect.X + (rect.Width - imgRect.Width) / 2; imgRect.Y = rect.Bottom - imgRect.Height - 8; break;
                    case ContentAlignment.BottomRight: imgRect.X = rect.Right - imgRect.Width - 8; imgRect.Y = rect.Bottom - imgRect.Height - 8; break;
                    default: imgRect.X = rect.X + (rect.Width - imgRect.Width) / 2; imgRect.Y = rect.Y + (rect.Height - imgRect.Height) / 2; break;
                }

                // Add pressing shift effect
                if (_isPressed && this.Enabled) imgRect.Y += 1;

                if (!this.Enabled)
                {
                    // Natively draws a disabled (grayed out) version of the image
                    ControlPaint.DrawImageDisabled(g, this.Image, imgRect.X, imgRect.Y, bgColor);
                }
                else
                {
                    g.DrawImage(this.Image, imgRect);
                }
            }

            // Draw Text
            using (SolidBrush textBrush = new SolidBrush(textColor))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                Rectangle textRect = (_isPressed && this.Enabled) ? new Rectangle(rect.X, rect.Y + 1, rect.Width, rect.Height) : rect;
                g.DrawString(this.Text, this.Font, textBrush, textRect, sf);
            }
        }

        #region COLORS & GEOMETRY

        private Color GetAccentColor() { switch (_controlStyle) { case ButtonDesignStyle.Custom: return _customPrimaryColor; case ButtonDesignStyle.DashboardPremium: return Color.FromArgb(0, 120, 212); case ButtonDesignStyle.FluentGlass: return Color.FromArgb(0, 180, 255); case ButtonDesignStyle.MaterialFlat: return Color.FromArgb(98, 0, 238); case ButtonDesignStyle.SoftNeumorphic: return Color.FromArgb(255, 87, 51); case ButtonDesignStyle.Cyberpunk: return Color.FromArgb(0, 255, 204); default: return Color.Blue; } }
        private Color GetSecondaryColor() { if (_controlStyle == ButtonDesignStyle.Custom) return _customPrimaryColor; return _themeMode == ThemeMode.Light ? Color.FromArgb(180, 185, 195) : Color.FromArgb(70, 75, 85); }
        private Color GetSecondaryTextColor() { return _themeMode == ThemeMode.Light ? Color.FromArgb(40, 40, 40) : Color.FromArgb(230, 230, 230); }

        private GraphicsPath GetRoundedPath(Rectangle rect, int radius) { GraphicsPath path = new GraphicsPath(); if (rect.Width <= 0 || rect.Height <= 0) return path; int r = Math.Max(0, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2)); if (r <= 0) { path.AddRectangle(rect); return path; } path.AddArc(rect.X, rect.Y, r * 2, r * 2, 180, 90); path.AddArc(rect.Right - r * 2, rect.Y, r * 2, r * 2, 270, 90); path.AddArc(rect.Right - r * 2, rect.Bottom - r * 2, r * 2, r * 2, 0, 90); path.AddArc(rect.X, rect.Bottom - r * 2, r * 2, r * 2, 90, 90); path.CloseFigure(); return path; }

        #endregion
    }
}