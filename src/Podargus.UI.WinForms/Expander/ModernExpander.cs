using Podargus.UI.WinForms.Expander.Enums;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace Podargus.UI.WinForms.Expander
{
    [DebuggerStepThrough]
    [ToolboxItem(true)]
    [DefaultEvent("ExpandedChanged")]
    [DefaultProperty("PrimaryText")]
    [Description("A hardware-smooth collapsible panel with 60 FPS animated expansion, rotating chevron, Dark/Light themes and 6 design styles.")]
    [Designer("System.Windows.Forms.Design.ParentControlDesigner, System.Design")] // Drag-and-drop child hosting in the VS Designer
    public partial class ModernExpander : Panel
    {
        // ---------- State ----------
        private ThemeMode _themeMode = ThemeMode.Dark;
        private ExpanderStyle _controlStyle = ExpanderStyle.DashboardPremium;

        private string _primaryText = "Heading";
        private string _secondaryText = "Subtitle";
        private int _headerHeight = 45;
        private int _expandedHeight = 200;
        private int _borderRadius = 6;
        private int _animationDuration = 250;

        private bool _isExpanded = true;
        private bool _isHovered;

        // ---------- Brand & Custom palette ----------
        private Color _accentColor = Color.FromArgb(0, 240, 255); // #00F0FF

        private Color _customBackColor = Color.FromArgb(24, 24, 30);
        private Color _customHeaderHoverColor = Color.FromArgb(32, 32, 40);
        private Color _customBorderColor = Color.FromArgb(50, 55, 65);
        private Color _customPrimaryTextColor = Color.FromArgb(240, 240, 240);
        private Color _customSecondaryTextColor = Color.FromArgb(140, 145, 160);

        // ---------- Animation ----------
        private Timer _animTimer;
        private float _animProgress = 1f; // 1 = expanded, 0 = collapsed

        // ---------- Cached GDI resources (zero per-frame allocations) ----------
        private Font? _boldFont;
        private Font? _regFont;

        public event EventHandler? ExpandedChanged;

        public ModernExpander()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.SupportsTransparentBackColor |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.Selectable, true);

            DoubleBuffered = true;
            BackColor = Color.Transparent;
            Font = new Font("Segoe UI", 10f, FontStyle.Regular);
            Size = new Size(400, _expandedHeight);
            TabStop = true;
            AccessibleRole = AccessibleRole.Grouping;

            UpdateLayoutAndPadding();

            _animTimer = new Timer { Interval = 16 }; // ~60 FPS
            _animTimer.Tick += AnimTimer_Tick;

            ApplyStyleOverrides();
        }

        #region WIN32: Flicker Eradication
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000; // WS_EX_COMPOSITED — double-buffers the entire child tree
                cp.Style |= 0x02000000;   // WS_CLIPCHILDREN  — parent never paints over children
                return cp;
            }
        }
        #endregion

        #region PROPERTIES

        [Category("Modern Appearance")]
        [DefaultValue(ThemeMode.Dark)]
        public ThemeMode Theme { get => _themeMode; set { _themeMode = value; Invalidate(); } }

        [Category("Modern Appearance")]
        [DefaultValue(ExpanderStyle.DashboardPremium)]
        public ExpanderStyle Style { get => _controlStyle; set { _controlStyle = value; ApplyStyleOverrides(); Invalidate(); } }

        [Category("Modern Appearance")]
        [DefaultValue("Heading")]
        public string PrimaryText { get => _primaryText; set { _primaryText = value ?? string.Empty; Invalidate(); } }

        [Category("Modern Appearance")]
        [DefaultValue("Subtitle")]
        public string SecondaryText { get => _secondaryText; set { _secondaryText = value ?? string.Empty; Invalidate(); } }

        [Category("Modern Appearance")]
        [DefaultValue(typeof(Color), "0, 240, 255")]
        [Description("Brand accent used for the chevron glow and hover separator (#00F0FF).")]
        public Color AccentColor { get => _accentColor; set { _accentColor = value; Invalidate(); } }

        [Category("Modern Layout")]
        [DefaultValue(45)]
        public int HeaderHeight
        {
            get => _headerHeight;
            set
            {
                _headerHeight = Math.Max(20, value);
                UpdateLayoutAndPadding();
                if (!_isExpanded) Height = _headerHeight;
                Invalidate();
            }
        }

        [Category("Modern Layout")]
        [DefaultValue(200)]
        public int ExpandedHeight
        {
            get => _expandedHeight;
            set
            {
                _expandedHeight = Math.Max(_headerHeight + 10, value);
                if (_isExpanded && !DesignMode) Height = _expandedHeight;
                Invalidate();
            }
        }

        [Category("Modern Layout")]
        [DefaultValue(6)]
        public int BorderRadius { get => _borderRadius; set { _borderRadius = Math.Max(0, Math.Min(30, value)); Invalidate(); } }

        [Category("Modern Behavior")]
        [DefaultValue(true)]
        public bool IsExpanded
        {
            get => _isExpanded;
            set
            {
                if (_isExpanded == value) return;
                _isExpanded = value;

                if (DesignMode || !IsHandleCreated)
                {
                    // Designer surface or InitializeComponent: snap instantly, never animate.
                    _animProgress = _isExpanded ? 1f : 0f;
                    Height = _isExpanded ? _expandedHeight : _headerHeight;
                }
                else
                {
                    _animTimer.Start();
                }

                ExpandedChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        [Category("Modern Behavior")]
        [DefaultValue(250)]
        [Description("Expand/collapse animation length in milliseconds (50 - 2000).")]
        public int AnimationDuration
        {
            get => _animationDuration;
            set => _animationDuration = Math.Max(50, Math.Min(2000, value));
        }

        // ---------- Custom palette (active only when Style == ExpanderStyle.Custom) ----------

        [Category("Modern Custom Style")]
        [Description("Panel background color. Used only when Style is Custom.")]
        [DefaultValue(typeof(Color), "24, 24, 30")]
        public Color CustomBackColor { get => _customBackColor; set { _customBackColor = value; Invalidate(); } }

        [Category("Modern Custom Style")]
        [Description("Header background while hovered. Used only when Style is Custom.")]
        [DefaultValue(typeof(Color), "32, 32, 40")]
        public Color CustomHeaderHoverColor { get => _customHeaderHoverColor; set { _customHeaderHoverColor = value; Invalidate(); } }

        [Category("Modern Custom Style")]
        [Description("Border and separator color. Used only when Style is Custom.")]
        [DefaultValue(typeof(Color), "50, 55, 65")]
        public Color CustomBorderColor { get => _customBorderColor; set { _customBorderColor = value; Invalidate(); } }

        [Category("Modern Custom Style")]
        [Description("Primary (bold) text color. Used only when Style is Custom.")]
        [DefaultValue(typeof(Color), "240, 240, 240")]
        public Color CustomPrimaryTextColor { get => _customPrimaryTextColor; set { _customPrimaryTextColor = value; Invalidate(); } }

        [Category("Modern Custom Style")]
        [Description("Secondary (muted) text color. Used only when Style is Custom.")]
        [DefaultValue(typeof(Color), "140, 145, 160")]
        public Color CustomSecondaryTextColor { get => _customSecondaryTextColor; set { _customSecondaryTextColor = value; Invalidate(); } }

        // Padding is owned by the control (it routes dropped children below the header).
        // Hidden from the Designer to prevent conflicting serialized state.
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new Padding Padding { get => base.Padding; set => base.Padding = value; }

        #endregion

        private void ApplyStyleOverrides()
        {
            if (_controlStyle == ExpanderStyle.Custom) return; // full user control over radius + palette

            switch (_controlStyle)
            {
                case ExpanderStyle.Cyberpunk: _borderRadius = 0; break;
                case ExpanderStyle.SoftNeumorphic: _borderRadius = 10; break;
                default: _borderRadius = 6; break;
            }
        }

        private void UpdateLayoutAndPadding()
        {
            // Ensures any controls dropped inside the expander stay below the header.
            Padding = new Padding(2, _headerHeight + 2, 2, 2);
        }

        #region INTERACTION & ANIMATION

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            bool hoverHeader = e.Y >= 0 && e.Y <= _headerHeight;
            if (hoverHeader != _isHovered)
            {
                _isHovered = hoverHeader;
                Cursor = hoverHeader ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_isHovered)
            {
                _isHovered = false;
                Cursor = Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left && e.Y <= _headerHeight)
            {
                if (DesignMode && _isExpanded) _expandedHeight = Height;
                IsExpanded = !IsExpanded;
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
            {
                IsExpanded = !IsExpanded;
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            UpdateLayoutAndPadding();

            // Capture the true expanded height when the host layout sizes the control
            // (e.g. InitializeComponent). Never capture mid-animation.
            if (_isExpanded && (_animTimer == null || !_animTimer.Enabled) && Height > _headerHeight)
            {
                _expandedHeight = Height;
            }
        }

        private void AnimTimer_Tick(object? sender, EventArgs e)
        {
            float target = _isExpanded ? 1f : 0f;

            // Exponential ease-out. Step size derived from AnimationDuration:
            // reaches 99% of the transition in exactly that many milliseconds.
            float step = 1f - (float)Math.Pow(0.01, 16.0 / _animationDuration);
            _animProgress += (target - _animProgress) * step;

            int currentHeight = _headerHeight + (int)Math.Round((_expandedHeight - _headerHeight) * _animProgress);
            Height = currentHeight;

            if (Math.Abs(target - _animProgress) < 0.01f)
            {
                _animProgress = target;
                Height = _isExpanded ? _expandedHeight : _headerHeight;
                _animTimer.Stop();
            }

            Invalidate();
        }

        #endregion

        #region PAINTING

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            // Intentionally empty: the full surface (background included) is painted in a
            // single pass in OnPaint. The default pass would force the PARENT to repaint
            // into our buffer on every animation frame — pure waste at 60 FPS.
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            // Paint the surround color so rounded corners never show artifacts.
            Color parentBg = Parent != null && Parent.BackColor != Color.Transparent ? Parent.BackColor : GetBackgroundColor();
            g.Clear(parentBg);

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            Rectangle headerRect = new Rectangle(0, 0, Width - 1, _headerHeight);

            Color bgColor = GetBackgroundColor();
            Color borderColor = GetBorderColor();
            Color headerColor = _isHovered ? GetHeaderHoverColor() : bgColor;

            using (GraphicsPath path = GetRoundedPath(rect, _borderRadius))
            {
                using (SolidBrush bgBrush = new SolidBrush(bgColor)) g.FillPath(bgBrush, path);

                using (GraphicsPath headerPath = GetTopRoundedPath(headerRect, _borderRadius))
                using (SolidBrush headerBrush = new SolidBrush(headerColor))
                {
                    g.FillPath(headerBrush, headerPath);
                }

                if (_animProgress > 0)
                {
                    using (Pen sepPen = new Pen(_isHovered ? _accentColor : borderColor, 1))
                        g.DrawLine(sepPen, 0, _headerHeight, Width, _headerHeight);
                }

                using (Pen borderPen = new Pen(borderColor, 1)) g.DrawPath(borderPen, path);
            }

            // ----- Dual-text header -----
            int textX = 15;
            int textRight = Width - 45; // stay clear of the chevron

            using (StringFormat sf = new StringFormat
            {
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            })
            {
                using (SolidBrush textBrush = new SolidBrush(GetPrimaryTextColor()))
                {
                    g.DrawString(_primaryText, BoldFont, textBrush,
                        new RectangleF(textX, 0, Math.Max(10, textRight - textX), _headerHeight), sf);

                    SizeF primarySize = g.MeasureString(_primaryText, BoldFont);
                    textX += (int)Math.Ceiling(primarySize.Width) + 10;
                }

                if (!string.IsNullOrEmpty(_secondaryText) && Width - textX - 45 > 10)
                {
                    using (SolidBrush subBrush = new SolidBrush(GetSecondaryTextColor()))
                    {
                        g.DrawString(_secondaryText, RegFont, subBrush,
                            new RectangleF(textX, 0, Width - textX - 45, _headerHeight), sf);
                    }
                }
            }

            // ----- Chevron: electric cyan glow on hover (always on for Cyberpunk) -----
            Color chevronColor = (_isHovered || _controlStyle == ExpanderStyle.Cyberpunk)
                ? _accentColor
                : GetPrimaryTextColor();

            DrawChevron(g, new Point(Width - 25, _headerHeight / 2), _animProgress, chevronColor);
        }

        private void DrawChevron(Graphics g, Point center, float progress, Color color)
        {
            float angle = progress * 180f;
            int size = 5;

            using (Pen pen = new Pen(color, 2f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            })
            {
                GraphicsState state = g.Save();
                g.TranslateTransform(center.X, center.Y);
                g.RotateTransform(angle);
                g.DrawLine(pen, -size, -size / 2, 0, size / 2);
                g.DrawLine(pen, 0, size / 2, size, -size / 2);
                g.Restore(state);
            }
        }

        #endregion

        #region COLORS & GEOMETRY

        private Color GetBackgroundColor()
        {
            switch (_controlStyle)
            {
                case ExpanderStyle.DashboardPremium: return _themeMode == ThemeMode.Light ? Color.FromArgb(248, 250, 252) : Color.FromArgb(24, 24, 30);
                case ExpanderStyle.FluentGlass: return _themeMode == ThemeMode.Light ? Color.FromArgb(243, 244, 246) : Color.FromArgb(32, 32, 40);
                case ExpanderStyle.MaterialFlat: return _themeMode == ThemeMode.Light ? Color.FromArgb(255, 255, 255) : Color.FromArgb(18, 18, 18);
                case ExpanderStyle.SoftNeumorphic: return _themeMode == ThemeMode.Light ? Color.FromArgb(224, 229, 236) : Color.FromArgb(32, 38, 48);
                case ExpanderStyle.Cyberpunk: return Color.FromArgb(12, 12, 14);
                case ExpanderStyle.Custom: return _customBackColor;
                default: return _themeMode == ThemeMode.Light ? Color.White : Color.FromArgb(24, 24, 30);
            }
        }

        private Color GetHeaderHoverColor()
        {
            switch (_controlStyle)
            {
                case ExpanderStyle.DashboardPremium: return _themeMode == ThemeMode.Light ? Color.FromArgb(235, 240, 245) : Color.FromArgb(32, 32, 40);
                case ExpanderStyle.FluentGlass: return _themeMode == ThemeMode.Light ? Color.FromArgb(230, 235, 240) : Color.FromArgb(40, 40, 48);
                case ExpanderStyle.MaterialFlat: return _themeMode == ThemeMode.Light ? Color.FromArgb(245, 245, 245) : Color.FromArgb(24, 24, 24);
                case ExpanderStyle.SoftNeumorphic: return _themeMode == ThemeMode.Light ? Color.FromArgb(215, 220, 230) : Color.FromArgb(40, 45, 55);
                case ExpanderStyle.Cyberpunk: return Color.FromArgb(20, 20, 22);
                case ExpanderStyle.Custom: return _customHeaderHoverColor;
                default: return Color.LightGray;
            }
        }

        private Color GetBorderColor()
        {
            switch (_controlStyle)
            {
                case ExpanderStyle.Custom: return _customBorderColor;
                default: return _themeMode == ThemeMode.Light ? Color.FromArgb(210, 215, 220) : Color.FromArgb(50, 55, 65);
            }
        }

        private Color GetPrimaryTextColor()
        {
            switch (_controlStyle)
            {
                case ExpanderStyle.Custom: return _customPrimaryTextColor;
                default: return _themeMode == ThemeMode.Light ? Color.FromArgb(40, 40, 40) : Color.FromArgb(240, 240, 240);
            }
        }

        private Color GetSecondaryTextColor()
        {
            switch (_controlStyle)
            {
                case ExpanderStyle.Custom: return _customSecondaryTextColor;
                default: return _themeMode == ThemeMode.Light ? Color.FromArgb(120, 130, 140) : Color.FromArgb(140, 145, 160);
            }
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

        private GraphicsPath GetTopRoundedPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            if (rect.Width <= 0 || rect.Height <= 0) return path;

            int r = Math.Max(0, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2));
            if (r <= 0) { path.AddRectangle(rect); return path; }

            path.AddArc(rect.X, rect.Y, r * 2, r * 2, 180, 90);
            path.AddArc(rect.Right - r * 2, rect.Y, r * 2, r * 2, 270, 90);
            path.AddLine(rect.Right, rect.Bottom, rect.X, rect.Bottom);
            path.CloseFigure();
            return path;
        }

        #endregion

        #region FONT CACHE & DISPOSAL

        private Font BoldFont => _boldFont ?? (_boldFont = new Font(Font, FontStyle.Bold));
        private Font RegFont => _regFont ?? (_regFont = new Font(Font, FontStyle.Regular));

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            DisposeCachedFonts();
            Invalidate();
        }

        private void DisposeCachedFonts()
        {
            if (_boldFont != null) { _boldFont.Dispose(); _boldFont = null; }
            if (_regFont != null) { _regFont.Dispose(); _regFont = null; }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _animTimer?.Stop();
                _animTimer?.Dispose();
                DisposeCachedFonts();
                Font?.Dispose();
            }
            base.Dispose(disposing);
        }

        #endregion
    }
}
