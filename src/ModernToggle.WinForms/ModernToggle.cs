//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace Podargus.UI.Controls.WinForms.ModernToggle
//{
//    public partial class ModernToggle : UserControl
//    {
//        public ModernToggle()
//        {
//            InitializeComponent();
//        }
//    }
//}




using Podargus.UI.Controls.WinForms.ModernToggle.Enums;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Podargus.UI.Controls.WinForms.ModernToggle
{
    [DebuggerStepThrough]
    [ToolboxItem(true)]
    [DefaultEvent("CheckedChanged")]
    [DefaultProperty("Checked")]
    [Description("An animated, hardware-accelerated toggle switch replacement for CheckBox.")]
    public partial class ModernToggle : CheckBox
    {
        private ThemeMode _themeMode = ThemeMode.Dark;
        private ToggleStyle _controlStyle = ToggleStyle.DashboardPremium;

        private readonly Timer _animTimer;
        private float _animValue = 0f; // 0.0 (Off) to 1.0 (On)
        private bool _isHovered = false;

        // Custom Color Overrides
        private Color _customOnColor = Color.DodgerBlue;
        private Color _customOffColor = Color.FromArgb(60, 65, 75);
        private Color _customThumbColor = Color.White;

        public ModernToggle()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.SupportsTransparentBackColor |
                     ControlStyles.ResizeRedraw, true);

            BackColor = Color.Transparent;
            AutoSize = false;
            Size = new Size(52, 28);
            Cursor = Cursors.Hand;
            Text = string.Empty;

            _animTimer = new Timer { Interval = 16 }; // ~60 FPS
            _animTimer.Tick += AnimTimer_Tick;

            _animValue = this.Checked ? 1f : 0f;
        }

        #region PROPERTIES

        [Category("Modern Appearance")]
        [DefaultValue(ThemeMode.Dark)]
        public ThemeMode Theme { get => _themeMode; set { _themeMode = value; Invalidate(); } }

        [Category("Modern Appearance")]
        [DefaultValue(ToggleStyle.DashboardPremium)]
        [Description("Set to 'Custom' to unlock full manual color overrides.")]
        public ToggleStyle Style { get => _controlStyle; set { _controlStyle = value; Invalidate(); } }

        [Category("Modern Custom Colors")]
        [DefaultValue(typeof(Color), "DodgerBlue")]
        [Description("Active ON color when Style is set to Custom.")]
        public Color CustomOnColor { get => _customOnColor; set { _customOnColor = value; Invalidate(); } }

        [Category("Modern Custom Colors")]
        [DefaultValue(typeof(Color), "60, 65, 75")]
        [Description("Inactive OFF color when Style is set to Custom.")]
        public Color CustomOffColor { get => _customOffColor; set { _customOffColor = value; Invalidate(); } }

        [Category("Modern Custom Colors")]
        [DefaultValue(typeof(Color), "White")]
        [Description("Thumb knob color when Style is set to Custom.")]
        public Color CustomThumbColor { get => _customThumbColor; set { _customThumbColor = value; Invalidate(); } }

        #endregion

        #region ANIMATION & EVENTS

        protected override void OnCheckedChanged(EventArgs e)
        {
            base.OnCheckedChanged(e);
            if (DesignMode)
            {
                _animValue = Checked ? 1f : 0f;
                Invalidate();
            }
            else
            {
                _animTimer.Start();
            }
        }

        protected override void OnMouseEnter(EventArgs eventargs) { base.OnMouseEnter(eventargs); _isHovered = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs eventargs) { base.OnMouseLeave(eventargs); _isHovered = false; Invalidate(); }

        private void AnimTimer_Tick(object sender, EventArgs e)
        {
            float target = Checked ? 1f : 0f;
            _animValue += (target - _animValue) * 0.32f; // Smooth ease-out

            if (Math.Abs(target - _animValue) < 0.01f)
            {
                _animValue = target;
                _animTimer.Stop();
            }
            Invalidate();
        }

        #endregion

        #region PAINTING

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent?.BackColor ?? Color.Transparent);

            int trackHeight = Height - 3;
            int trackWidth = Width - 3;
            if (trackHeight <= 0 || trackWidth <= 0) return;

            int thumbSize = trackHeight - 4;
            int radius = _controlStyle == ToggleStyle.Cyberpunk ? 0 : trackHeight / 2;

            Rectangle trackRect = new Rectangle(1, 1, trackWidth, trackHeight);
            Color currentColor = InterpolateColor(GetTrackOffColor(), GetAccentColor(), _animValue);

            // 1. Draw Track
            using (GraphicsPath trackPath = GetRoundedPath(trackRect, radius))
            {
                using (SolidBrush trackBrush = new SolidBrush(currentColor))
                    g.FillPath(trackBrush, trackPath);

                if (_controlStyle == ToggleStyle.Cyberpunk)
                {
                    using (Pen glowPen = new Pen(Color.FromArgb((int)(120 * _animValue), GetAccentColor()), 2))
                        g.DrawPath(glowPen, trackPath);
                }
                else if (_isHovered)
                {
                    using (Pen hoverPen = new Pen(Color.FromArgb(40, 255, 255, 255), 2))
                        g.DrawPath(hoverPen, trackPath);
                }
            }

            // 2. Draw Sliding Thumb
            float thumbOffX = 3;
            float thumbOnX = trackWidth - thumbSize - 1;
            float currentThumbX = thumbOffX + ((thumbOnX - thumbOffX) * _animValue);
            RectangleF thumbRect = new RectangleF(currentThumbX, 3, thumbSize, thumbSize);

            using (GraphicsPath thumbPath = GetRoundedPath(Rectangle.Round(thumbRect), radius == 0 ? 0 : thumbSize / 2))
            using (SolidBrush thumbBrush = new SolidBrush(GetThumbColor()))
            {
                if (_controlStyle != ToggleStyle.Cyberpunk)
                {
                    // Subtle drop shadow
                    using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(35, 0, 0, 0)))
                        g.FillEllipse(shadowBrush, thumbRect.X + 1, thumbRect.Y + 2, thumbSize, thumbSize);
                }
                g.FillPath(thumbBrush, thumbPath);
            }
        }

        #endregion

        #region COLORS & GEOMETRY

        private Color GetAccentColor()
        {
            switch (_controlStyle)
            {
                case ToggleStyle.Custom: return _customOnColor;
                case ToggleStyle.DashboardPremium: return Color.FromArgb(0, 120, 212);
                case ToggleStyle.FluentGlass: return Color.FromArgb(0, 180, 255);
                case ToggleStyle.MaterialFlat: return Color.FromArgb(98, 0, 238);
                case ToggleStyle.SoftNeumorphic: return Color.FromArgb(255, 87, 51);
                case ToggleStyle.Cyberpunk: return Color.FromArgb(0, 255, 204);
                default: return Color.Blue;
            }
        }

        private Color GetTrackOffColor()
        {
            if (_controlStyle == ToggleStyle.Custom) return _customOffColor;
            return _themeMode == ThemeMode.Light ? Color.FromArgb(200, 205, 212) : Color.FromArgb(60, 65, 75);
        }

        private Color GetThumbColor()
        {
            if (_controlStyle == ToggleStyle.Custom) return _customThumbColor;
            return _controlStyle == ToggleStyle.Cyberpunk && !Checked ? Color.FromArgb(80, 80, 90) : Color.White;
        }

        private Color InterpolateColor(Color c1, Color c2, float frac)
        {
            frac = Math.Max(0f, Math.Min(1f, frac));
            return Color.FromArgb(
                (byte)((c2.R - c1.R) * frac + c1.R),
                (byte)((c2.G - c1.G) * frac + c1.G),
                (byte)((c2.B - c1.B) * frac + c1.B));
        }

        private GraphicsPath GetRoundedPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            if (rect.Width <= 0 || rect.Height <= 0) return path;
            int r = Math.Max(0, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2));
            if (r <= 0) { path.AddRectangle(rect); return path; }
            path.AddArc(rect.X, rect.Y, r * 2, r * 2, 180, 90);
            path.AddArc(rect.Right - r * 2, rect.Y, r * 2, r * 2, 270, 90);
            path.AddArc(rect.Right - r * 2, rect.Bottom - r * 2, r * 2, r * 2, 0, 90);
            path.AddArc(rect.X, rect.Bottom - r * 2, r * 2, r * 2, 90, 90);
            path.CloseFigure();
            return path;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _animTimer?.Stop();
                _animTimer?.Dispose();
            }
            base.Dispose(disposing);
        }

        #endregion
    }
}
