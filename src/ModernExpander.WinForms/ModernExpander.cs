////using System;
////using System.Collections.Generic;
////using System.ComponentModel;
////using System.Data;
////using System.Drawing;
////using System.Linq;
////using System.Text;
////using System.Threading.Tasks;
////using System.Windows.Forms;

////namespace Podargus.UI.Controls.WinForms.ModernExpander
////{
////    public partial class ModernExpander : UserControl
////    {
////        public ModernExpander()
////        {
////            InitializeComponent();
////        }
////    }
////}












//using Podargus.UI.Controls.WinForms.ModernExpander.Enums;
//using System;
//using System.ComponentModel;
//using System.Diagnostics;
//using System.Drawing;
//using System.Drawing.Drawing2D;
//using System.Drawing.Text;
//using System.Windows.Forms;

//namespace Podargus.UI.Controls.WinForms.ModernExpander
//{
//    [DebuggerStepThrough]
//    [ToolboxItem(true)]
//    [DefaultEvent("ExpandedChanged")]
//    [Description("A hardware-accelerated collapsible panel with animated expansion and rotating chevron.")]
//    [Designer("System.Windows.Forms.Design.ParentControlDesigner, System.Design")] // CRITICAL: Allows dropping controls inside it
//    public partial class ModernExpander : Panel
//    {
//        private ThemeMode _themeMode = ThemeMode.Dark;
//        private ExpanderStyle _controlStyle = ExpanderStyle.DashboardPremium;

//        private string _primaryText = "Heading";
//        private string _secondaryText = "Description Of this";
//        private int _headerHeight = 45;
//        private int _expandedHeight = 200;
//        private int _borderRadius = 6;

//        private bool _isExpanded = true;
//        private bool _isHovered = false;

//        private Timer _animTimer;
//        private float _animProgress = 1f; // 1f = Expanded, 0f = Collapsed

//        public event EventHandler ExpandedChanged;

//        public ModernExpander()
//        {
//            SetStyle(ControlStyles.UserPaint |
//                     ControlStyles.AllPaintingInWmPaint |
//                     ControlStyles.OptimizedDoubleBuffer |
//                     ControlStyles.SupportsTransparentBackColor |
//                     ControlStyles.ResizeRedraw, true);

//            BackColor = Color.Transparent;
//            Font = new Font("Segoe UI", 10f, FontStyle.Regular);
//            Size = new Size(400, _expandedHeight);

//            // Force padding so dropped controls don't overlap the header
//            this.Padding = new Padding(2, _headerHeight + 2, 2, 2);

//            _animTimer = new Timer { Interval = 16 }; // 60 FPS
//            _animTimer.Tick += AnimTimer_Tick;
//        }

//        #region PROPERTIES

//        [Category("Modern Appearance")]
//        [DefaultValue(ThemeMode.Dark)]
//        public ThemeMode Theme { get => _themeMode; set { _themeMode = value; Invalidate(); } }

//        [Category("Modern Appearance")]
//        [DefaultValue(ExpanderStyle.DashboardPremium)]
//        public ExpanderStyle Style { get => _controlStyle; set { _controlStyle = value; ApplyStyleOverrides(); Invalidate(); } }

//        [Category("Modern Appearance")]
//        [DefaultValue("Heading")]
//        public string PrimaryText { get => _primaryText; set { _primaryText = value; Invalidate(); } }

//        [Category("Modern Appearance")]
//        [DefaultValue("Description Of this")]
//        public string SecondaryText { get => _secondaryText; set { _secondaryText = value; Invalidate(); } }

//        [Category("Modern Layout")]
//        [DefaultValue(45)]
//        public int HeaderHeight
//        {
//            get => _headerHeight;
//            set
//            {
//                _headerHeight = Math.Max(20, value);
//                this.Padding = new Padding(2, _headerHeight + 2, 2, 2);
//                if (!_isExpanded) this.Height = _headerHeight;
//                Invalidate();
//            }
//        }

//        [Category("Modern Layout")]
//        [DefaultValue(200)]
//        [Description("The total height of the control when fully expanded.")]
//        public int ExpandedHeight
//        {
//            get => _expandedHeight;
//            set
//            {
//                _expandedHeight = Math.Max(_headerHeight + 10, value);
//                if (_isExpanded && !DesignMode) this.Height = _expandedHeight;
//                Invalidate();
//            }
//        }

//        [Category("Modern Behavior")]
//        [DefaultValue(true)]
//        public bool IsExpanded
//        {
//            get => _isExpanded;
//            set
//            {
//                if (_isExpanded == value) return;
//                _isExpanded = value;

//                if (DesignMode)
//                {
//                    _animProgress = _isExpanded ? 1f : 0f;
//                    this.Height = _isExpanded ? _expandedHeight : _headerHeight;
//                }
//                else
//                {
//                    if (_isExpanded) this.Height = _expandedHeight; // Snap container size instantly so contents appear, but mask hides them
//                    _animTimer.Start();
//                }

//                ExpandedChanged?.Invoke(this, EventArgs.Empty);
//            }
//        }

//        #endregion

//        private void ApplyStyleOverrides()
//        {
//            _borderRadius = _controlStyle == ExpanderStyle.Cyberpunk ? 0 : 6;
//            if (_controlStyle == ExpanderStyle.SoftNeumorphic) _borderRadius = 10;
//        }

//        #region INTERACTION & ANIMATION

//        protected override void OnMouseMove(MouseEventArgs e)
//        {
//            base.OnMouseMove(e);
//            bool hover = e.Y <= _headerHeight;
//            if (hover != _isHovered)
//            {
//                _isHovered = hover;
//                Cursor = hover ? Cursors.Hand : Cursors.Default;
//                Invalidate();
//            }
//        }

//        protected override void OnMouseLeave(EventArgs e)
//        {
//            base.OnMouseLeave(e);
//            _isHovered = false;
//            Cursor = Cursors.Default;
//            Invalidate();
//        }

//        protected override void OnMouseDown(MouseEventArgs e)
//        {
//            base.OnMouseDown(e);
//            if (e.Y <= _headerHeight)
//            {
//                if (DesignMode)
//                {
//                    // In designer, if they click the header, update the expected ExpandedHeight if it was resized
//                    if (_isExpanded) _expandedHeight = this.Height;
//                }
//                IsExpanded = !IsExpanded;
//            }
//        }

//        protected override void OnResize(EventArgs eventargs)
//        {
//            base.OnResize(eventargs);
//            // If the user manually resizes the control in the designer while expanded, record the new height!
//            if (DesignMode && _isExpanded && this.Height > _headerHeight)
//            {
//                _expandedHeight = this.Height;
//            }
//        }

//        private void AnimTimer_Tick(object sender, EventArgs e)
//        {
//            float target = _isExpanded ? 1f : 0f;
//            _animProgress += (target - _animProgress) * 0.25f; // Smooth Ease-Out

//            int currentHeight = _headerHeight + (int)((_expandedHeight - _headerHeight) * _animProgress);
//            this.Height = currentHeight;

//            if (Math.Abs(target - _animProgress) < 0.02f)
//            {
//                _animProgress = target;
//                this.Height = _isExpanded ? _expandedHeight : _headerHeight;
//                _animTimer.Stop();
//            }
//            Invalidate();
//        }

//        #endregion

//        #region PAINTING

//        protected override void OnPaint(PaintEventArgs e)
//        {
//            // Do not call base.OnPaint(e) to prevent default panel background drawing
//            Graphics g = e.Graphics;
//            g.SmoothingMode = SmoothingMode.AntiAlias;
//            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

//            // Clear to transparent so parent background shows around rounded corners
//            g.Clear(Parent?.BackColor ?? Color.Transparent);

//            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
//            Rectangle headerRect = new Rectangle(0, 0, Width - 1, _headerHeight);

//            Color bgColor = GetBackgroundColor();
//            Color borderColor = GetBorderColor();
//            Color headerColor = _isHovered ? GetHeaderHoverColor() : bgColor;

//            using (GraphicsPath path = GetRoundedPath(rect, _borderRadius))
//            {
//                // Fill Panel Background
//                using (SolidBrush bgBrush = new SolidBrush(bgColor)) g.FillPath(bgBrush, path);

//                // Fill Header Area
//                using (GraphicsPath headerPath = GetTopRoundedPath(headerRect, _borderRadius))
//                using (SolidBrush headerBrush = new SolidBrush(headerColor))
//                {
//                    g.FillPath(headerBrush, headerPath);
//                }

//                // Draw Separator Line under header if expanded
//                if (_animProgress > 0)
//                {
//                    using (Pen sepPen = new Pen(borderColor, 1))
//                        g.DrawLine(sepPen, 0, _headerHeight, Width, _headerHeight);
//                }

//                // Draw Outer Border
//                using (Pen borderPen = new Pen(borderColor, 1)) g.DrawPath(borderPen, path);
//            }

//            // Draw Texts
//            int textX = 15;
//            using (StringFormat sf = new StringFormat { LineAlignment = StringAlignment.Center })
//            {
//                // Primary Text
//                using (Font boldFont = new Font(this.Font.FontFamily, 11f, FontStyle.Regular)) // Or Bold depending on preference
//                using (SolidBrush textBrush = new SolidBrush(GetPrimaryTextColor()))
//                {
//                    g.DrawString(_primaryText, boldFont, textBrush, new RectangleF(textX, 0, Width, _headerHeight), sf);
//                    SizeF primarySize = g.MeasureString(_primaryText, boldFont);
//                    textX += (int)primarySize.Width + 10;
//                }

//                // Secondary Text
//                using (Font regFont = new Font(this.Font.FontFamily, 10f, FontStyle.Regular))
//                using (SolidBrush subBrush = new SolidBrush(GetSecondaryTextColor()))
//                {
//                    g.DrawString(_secondaryText, regFont, subBrush, new RectangleF(textX, 0, Width - textX - 40, _headerHeight), sf);
//                }
//            }

//            // Draw Animated Chevron
//            DrawChevron(g, new Point(Width - 25, _headerHeight / 2), _animProgress, GetPrimaryTextColor());
//        }

//        private void DrawChevron(Graphics g, Point center, float progress, Color color)
//        {
//            // progress = 0 (Collapsed, Pointing Down), progress = 1 (Expanded, Pointing Up)
//            float angle = progress * 180f; // 0 to 180 degrees
//            int size = 5;

//            using (Pen pen = new Pen(color, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
//            {
//                GraphicsState state = g.Save();
//                g.TranslateTransform(center.X, center.Y);
//                g.RotateTransform(angle); // Rotate dynamically

//                // Draw a simple "v" shape pointing DOWN by default
//                g.DrawLine(pen, -size, -size / 2, 0, size / 2);
//                g.DrawLine(pen, 0, size / 2, size, -size / 2);

//                g.Restore(state);
//            }
//        }

//        #endregion

//        #region COLORS & GEOMETRY

//        private Color GetBackgroundColor() { switch (_controlStyle) { case ExpanderStyle.DashboardPremium: return _themeMode == ThemeMode.Light ? Color.FromArgb(248, 250, 252) : Color.FromArgb(24, 24, 30); case ExpanderStyle.FluentGlass: return _themeMode == ThemeMode.Light ? Color.FromArgb(243, 244, 246) : Color.FromArgb(32, 32, 40); case ExpanderStyle.MaterialFlat: return _themeMode == ThemeMode.Light ? Color.FromArgb(255, 255, 255) : Color.FromArgb(18, 18, 18); case ExpanderStyle.SoftNeumorphic: return _themeMode == ThemeMode.Light ? Color.FromArgb(224, 229, 236) : Color.FromArgb(32, 38, 48); case ExpanderStyle.Cyberpunk: return Color.FromArgb(12, 12, 14); default: return Color.White; } }
//        private Color GetHeaderHoverColor() { switch (_controlStyle) { case ExpanderStyle.DashboardPremium: return _themeMode == ThemeMode.Light ? Color.FromArgb(235, 240, 245) : Color.FromArgb(32, 32, 40); case ExpanderStyle.FluentGlass: return _themeMode == ThemeMode.Light ? Color.FromArgb(230, 235, 240) : Color.FromArgb(40, 40, 48); case ExpanderStyle.MaterialFlat: return _themeMode == ThemeMode.Light ? Color.FromArgb(245, 245, 245) : Color.FromArgb(24, 24, 24); case ExpanderStyle.SoftNeumorphic: return _themeMode == ThemeMode.Light ? Color.FromArgb(215, 220, 230) : Color.FromArgb(40, 45, 55); case ExpanderStyle.Cyberpunk: return Color.FromArgb(20, 20, 22); default: return Color.LightGray; } }
//        private Color GetBorderColor() { return _themeMode == ThemeMode.Light ? Color.FromArgb(210, 215, 220) : Color.FromArgb(50, 55, 65); }
//        private Color GetPrimaryTextColor() { return _themeMode == ThemeMode.Light ? Color.FromArgb(40, 40, 40) : Color.FromArgb(240, 240, 240); }
//        private Color GetSecondaryTextColor() { return _themeMode == ThemeMode.Light ? Color.FromArgb(120, 130, 140) : Color.FromArgb(140, 145, 160); }

//        private GraphicsPath GetRoundedPath(Rectangle rect, int radius) { GraphicsPath path = new GraphicsPath(); if (rect.Width <= 0 || rect.Height <= 0) return path; int r = Math.Max(0, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2)); if (r <= 0) { path.AddRectangle(rect); return path; } path.AddArc(rect.X, rect.Y, r * 2, r * 2, 180, 90); path.AddArc(rect.Right - r * 2, rect.Y, r * 2, r * 2, 270, 90); path.AddArc(rect.Right - r * 2, rect.Bottom - r * 2, r * 2, r * 2, 0, 90); path.AddArc(rect.X, rect.Bottom - r * 2, r * 2, r * 2, 90, 90); path.CloseFigure(); return path; }
//        private GraphicsPath GetTopRoundedPath(Rectangle rect, int radius) { GraphicsPath path = new GraphicsPath(); if (rect.Width <= 0 || rect.Height <= 0) return path; int r = Math.Max(0, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2)); if (r <= 0) { path.AddRectangle(rect); return path; } path.AddArc(rect.X, rect.Y, r * 2, r * 2, 180, 90); path.AddArc(rect.Right - r * 2, rect.Y, r * 2, r * 2, 270, 90); path.AddLine(rect.Right, rect.Bottom, rect.X, rect.Bottom); path.CloseFigure(); return path; }

//        protected override void Dispose(bool disposing) { if (disposing) { _animTimer?.Stop(); _animTimer?.Dispose(); } base.Dispose(disposing); }
//        #endregion
//    }
//}


































using Podargus.UI.Controls.WinForms.ModernExpander.Enums;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace Podargus.UI.Controls.WinForms.ModernExpander
{
    [DebuggerStepThrough]
    [ToolboxItem(true)]
    [DefaultEvent("ExpandedChanged")]
    [Description("A hardware-accelerated collapsible panel with animated expansion, rotating chevron, and action footer.")]
    [Designer("System.Windows.Forms.Design.ParentControlDesigner, System.Design")]
    public partial class ModernExpander : Panel
    {
        private ThemeMode _themeMode = ThemeMode.Dark;
        private ExpanderStyle _controlStyle = ExpanderStyle.DashboardPremium;

        private string _primaryText = "Heading";
        private string _secondaryText = "Description Of this";
        private int _headerHeight = 45;
        private int _expandedHeight = 220;
        private int _borderRadius = 6;

        // Footer Action Properties
        private bool _showActionFooter = true;
        private string _actionSaveText = "Apply";
        private string _actionCancelText = "Cancel";
        private bool _collapseOnSave = true;

        private bool _isExpanded = true;
        private bool _isHovered = false;

        // Interactive Button States
        private Rectangle _saveBtnBounds;
        private Rectangle _cancelBtnBounds;
        private int _hoveredButton = 0; // 0 = None, 1 = Save, 2 = Cancel
        private int _pressedButton = 0;

        private Timer _animTimer;
        private float _animProgress = 1f; // 1f = Expanded, 0f = Collapsed

        // Events
        public event EventHandler ExpandedChanged;
        public event EventHandler SaveClicked;
        public event EventHandler CancelClicked;

        public ModernExpander()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.SupportsTransparentBackColor |
                     ControlStyles.ResizeRedraw, true);

            DoubleBuffered = true;
            BackColor = Color.Transparent;
            Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            Size = new Size(400, _expandedHeight);

            _animTimer = new Timer { Interval = 16 }; // 60 FPS
            _animTimer.Tick += AnimTimer_Tick;

            UpdatePadding();
        }

        #region WIN32 MAGIC (Eliminates Child Flickering)
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                // WS_EX_COMPOSITED: Paints all descendants in a double-buffer before rendering to screen.
                // This 100% eliminates the violent flickering of textboxes/buttons during the height animation.
                cp.ExStyle |= 0x02000000;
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
        public string PrimaryText { get => _primaryText; set { _primaryText = value; Invalidate(); } }

        [Category("Modern Appearance")]
        [DefaultValue("Description Of this")]
        public string SecondaryText { get => _secondaryText; set { _secondaryText = value; Invalidate(); } }

        [Category("Modern Layout")]
        [DefaultValue(45)]
        public int HeaderHeight
        {
            get => _headerHeight;
            set
            {
                _headerHeight = Math.Max(20, value);
                UpdatePadding();
                if (!_isExpanded) this.Height = _headerHeight;
                Invalidate();
            }
        }

        [Category("Modern Layout")]
        [DefaultValue(220)]
        [Description("The total height of the control when fully expanded.")]
        public int ExpandedHeight
        {
            get => _expandedHeight;
            set
            {
                _expandedHeight = Math.Max(_headerHeight + (_showActionFooter ? 60 : 10), value);
                if (_isExpanded && !DesignMode) this.Height = _expandedHeight;
                Invalidate();
            }
        }

        [Category("Modern Behavior")]
        [DefaultValue(true)]
        public bool IsExpanded
        {
            get => _isExpanded;
            set
            {
                if (_isExpanded == value) return;
                _isExpanded = value;

                if (DesignMode)
                {
                    _animProgress = _isExpanded ? 1f : 0f;
                    this.Height = _isExpanded ? _expandedHeight : _headerHeight;
                }
                else
                {
                    if (_isExpanded) this.Height = _expandedHeight;
                    _animTimer.Start();
                }

                ExpandedChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        #endregion

        #region ACTION FOOTER PROPERTIES

        [Category("Modern Actions")]
        [DefaultValue(true)]
        [Description("Shows a footer at the bottom containing Save/Apply and Cancel buttons.")]
        public bool ShowActionFooter
        {
            get => _showActionFooter;
            set
            {
                _showActionFooter = value;
                UpdatePadding();
                Invalidate();
            }
        }

        [Category("Modern Actions")]
        [DefaultValue("Apply")]
        public string ActionSaveText { get => _actionSaveText; set { _actionSaveText = value; Invalidate(); } }

        [Category("Modern Actions")]
        [DefaultValue("Cancel")]
        public string ActionCancelText { get => _actionCancelText; set { _actionCancelText = value; Invalidate(); } }

        [Category("Modern Actions")]
        [DefaultValue(true)]
        [Description("Automatically collapses the panel when the Save/Apply button is clicked.")]
        public bool CollapseOnSave { get => _collapseOnSave; set => _collapseOnSave = value; }

        #endregion

        private void ApplyStyleOverrides()
        {
            _borderRadius = _controlStyle == ExpanderStyle.Cyberpunk ? 0 : 6;
            if (_controlStyle == ExpanderStyle.SoftNeumorphic) _borderRadius = 10;
        }

        private void UpdatePadding()
        {
            // Protect internal controls from overlapping the header OR the bottom action buttons!
            int bottomPad = _showActionFooter ? 55 : 2;
            this.Padding = new Padding(2, _headerHeight + 2, 2, bottomPad);
        }

        #region INTERACTION & ANIMATION

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            // Determine if hovering Header or Footer Buttons
            bool hoverHeader = e.Y <= _headerHeight;
            int hoverBtn = 0;

            if (_showActionFooter && _animProgress > 0.8f)
            {
                if (_saveBtnBounds.Contains(e.Location)) hoverBtn = 1;
                else if (_cancelBtnBounds.Contains(e.Location)) hoverBtn = 2;
            }

            if (hoverHeader != _isHovered || hoverBtn != _hoveredButton)
            {
                _isHovered = hoverHeader;
                _hoveredButton = hoverBtn;
                Cursor = (hoverHeader || hoverBtn > 0) ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _isHovered = false;
            _hoveredButton = 0;
            _pressedButton = 0;
            Cursor = Cursors.Default;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (_hoveredButton > 0)
            {
                _pressedButton = _hoveredButton;
                Invalidate();
                return;
            }

            if (e.Y <= _headerHeight)
            {
                if (DesignMode && _isExpanded) _expandedHeight = this.Height;
                IsExpanded = !IsExpanded;
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);

            if (_pressedButton > 0)
            {
                if (_pressedButton == 1 && _saveBtnBounds.Contains(e.Location))
                {
                    SaveClicked?.Invoke(this, EventArgs.Empty);
                    if (_collapseOnSave) IsExpanded = false;
                }
                else if (_pressedButton == 2 && _cancelBtnBounds.Contains(e.Location))
                {
                    CancelClicked?.Invoke(this, EventArgs.Empty);
                    IsExpanded = false;
                }
            }

            _pressedButton = 0;
            Invalidate();
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            if (DesignMode && _isExpanded && this.Height > _headerHeight)
                _expandedHeight = this.Height;
        }

        private void AnimTimer_Tick(object sender, EventArgs e)
        {
            float target = _isExpanded ? 1f : 0f;
            _animProgress += (target - _animProgress) * 0.25f; // Smooth Ease-Out

            int currentHeight = _headerHeight + (int)((_expandedHeight - _headerHeight) * _animProgress);
            this.Height = currentHeight;

            if (Math.Abs(target - _animProgress) < 0.01f)
            {
                _animProgress = target;
                this.Height = _isExpanded ? _expandedHeight : _headerHeight;
                _animTimer.Stop();
            }
            Invalidate();
        }

        #endregion

        #region PAINTING

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            // Clear precisely with Parent color to prevent white artifacting on rounded corners
            Color parentBg = Parent != null ? Parent.BackColor : Color.White;
            g.Clear(parentBg);

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            Rectangle headerRect = new Rectangle(0, 0, Width - 1, _headerHeight);

            Color bgColor = GetBackgroundColor();
            Color borderColor = GetBorderColor();
            Color headerColor = _isHovered ? GetHeaderHoverColor() : bgColor;

            using (GraphicsPath path = GetRoundedPath(rect, _borderRadius))
            {
                // Fill Panel Background
                using (SolidBrush bgBrush = new SolidBrush(bgColor)) g.FillPath(bgBrush, path);

                // Fill Header Area
                using (GraphicsPath headerPath = GetTopRoundedPath(headerRect, _borderRadius))
                using (SolidBrush headerBrush = new SolidBrush(headerColor))
                {
                    g.FillPath(headerBrush, headerPath);
                }

                // Draw Separator Line under header if expanded
                if (_animProgress > 0)
                {
                    using (Pen sepPen = new Pen(borderColor, 1))
                        g.DrawLine(sepPen, 0, _headerHeight, Width, _headerHeight);
                }

                // Draw Outer Border
                using (Pen borderPen = new Pen(borderColor, 1)) g.DrawPath(borderPen, path);
            }

            // Draw Header Texts
            int textX = 15;
            using (StringFormat sf = new StringFormat { LineAlignment = StringAlignment.Center })
            {
                using (Font boldFont = new Font(this.Font, FontStyle.Bold))
                using (SolidBrush textBrush = new SolidBrush(GetPrimaryTextColor()))
                {
                    g.DrawString(_primaryText, boldFont, textBrush, new RectangleF(textX, 0, Width, _headerHeight), sf);
                    SizeF primarySize = g.MeasureString(_primaryText, boldFont);
                    textX += (int)primarySize.Width + 10;
                }

                using (Font regFont = new Font(this.Font, FontStyle.Regular))
                using (SolidBrush subBrush = new SolidBrush(GetSecondaryTextColor()))
                {
                    g.DrawString(_secondaryText, regFont, subBrush, new RectangleF(textX, 0, Width - textX - 40, _headerHeight), sf);
                }
            }

            // Draw Animated Chevron
            DrawChevron(g, new Point(Width - 25, _headerHeight / 2), _animProgress, GetPrimaryTextColor());

            // Draw Action Footer (Only if expanded enough)
            if (_showActionFooter && this.Height > _headerHeight + 50)
            {
                DrawActionFooter(g, borderColor);
            }
        }

        private void DrawActionFooter(Graphics g, Color borderColor)
        {
            int footerH = 45;
            int footerY = this.Height - footerH;

            // Draw Separator Line above buttons
            using (Pen sepPen = new Pen(borderColor, 1))
                g.DrawLine(sepPen, 0, footerY, Width, footerY);

            // Calculate Button Positions
            int btnWidth = 90;
            int btnHeight = 28;
            int btnY = footerY + (footerH - btnHeight) / 2;

            _saveBtnBounds = new Rectangle(Width - btnWidth - 15, btnY, btnWidth, btnHeight);
            _cancelBtnBounds = new Rectangle(_saveBtnBounds.X - btnWidth - 10, btnY, btnWidth, btnHeight);

            // Draw Save Button (Primary Accent)
            Color saveBg = GetAccentColor();
            if (_pressedButton == 1) saveBg = ControlPaint.Dark(saveBg, 0.1f);
            else if (_hoveredButton == 1) saveBg = ControlPaint.Light(saveBg, 0.1f);

            using (GraphicsPath savePath = GetRoundedPath(_saveBtnBounds, _borderRadius == 0 ? 0 : 4))
            using (SolidBrush saveBrush = new SolidBrush(saveBg))
            using (SolidBrush textBrush = new SolidBrush(Color.White))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.FillPath(saveBrush, savePath);
                g.DrawString(_actionSaveText, new Font(this.Font, FontStyle.Bold), textBrush, _saveBtnBounds, sf);
            }

            // Draw Cancel Button (Secondary Outline)
            Color cancelBg = GetBackgroundColor();
            Color cancelText = GetPrimaryTextColor();
            if (_pressedButton == 2) cancelBg = ControlPaint.Dark(cancelBg, 0.05f);
            else if (_hoveredButton == 2) cancelBg = ControlPaint.Light(borderColor, 0.1f);

            using (GraphicsPath cancelPath = GetRoundedPath(_cancelBtnBounds, _borderRadius == 0 ? 0 : 4))
            using (SolidBrush cancelBrush = new SolidBrush(cancelBg))
            using (Pen cancelPen = new Pen(borderColor, 1))
            using (SolidBrush textBrush = new SolidBrush(cancelText))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.FillPath(cancelBrush, cancelPath);
                g.DrawPath(cancelPen, cancelPath);
                g.DrawString(_actionCancelText, this.Font, textBrush, _cancelBtnBounds, sf);
            }
        }

        private void DrawChevron(Graphics g, Point center, float progress, Color color)
        {
            float angle = progress * 180f;
            int size = 5;

            using (Pen pen = new Pen(color, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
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

        private Color GetBackgroundColor() { switch (_controlStyle) { case ExpanderStyle.DashboardPremium: return _themeMode == ThemeMode.Light ? Color.FromArgb(248, 250, 252) : Color.FromArgb(24, 24, 30); case ExpanderStyle.FluentGlass: return _themeMode == ThemeMode.Light ? Color.FromArgb(243, 244, 246) : Color.FromArgb(32, 32, 40); case ExpanderStyle.MaterialFlat: return _themeMode == ThemeMode.Light ? Color.FromArgb(255, 255, 255) : Color.FromArgb(18, 18, 18); case ExpanderStyle.SoftNeumorphic: return _themeMode == ThemeMode.Light ? Color.FromArgb(224, 229, 236) : Color.FromArgb(32, 38, 48); case ExpanderStyle.Cyberpunk: return Color.FromArgb(12, 12, 14); default: return Color.White; } }
        private Color GetHeaderHoverColor() { switch (_controlStyle) { case ExpanderStyle.DashboardPremium: return _themeMode == ThemeMode.Light ? Color.FromArgb(235, 240, 245) : Color.FromArgb(32, 32, 40); case ExpanderStyle.FluentGlass: return _themeMode == ThemeMode.Light ? Color.FromArgb(230, 235, 240) : Color.FromArgb(40, 40, 48); case ExpanderStyle.MaterialFlat: return _themeMode == ThemeMode.Light ? Color.FromArgb(245, 245, 245) : Color.FromArgb(24, 24, 24); case ExpanderStyle.SoftNeumorphic: return _themeMode == ThemeMode.Light ? Color.FromArgb(215, 220, 230) : Color.FromArgb(40, 45, 55); case ExpanderStyle.Cyberpunk: return Color.FromArgb(20, 20, 22); default: return Color.LightGray; } }
        private Color GetBorderColor() { return _themeMode == ThemeMode.Light ? Color.FromArgb(210, 215, 220) : Color.FromArgb(50, 55, 65); }
        private Color GetPrimaryTextColor() { return _themeMode == ThemeMode.Light ? Color.FromArgb(40, 40, 40) : Color.FromArgb(240, 240, 240); }
        private Color GetSecondaryTextColor() { return _themeMode == ThemeMode.Light ? Color.FromArgb(120, 130, 140) : Color.FromArgb(140, 145, 160); }
        private Color GetAccentColor() { switch (_controlStyle) { case ExpanderStyle.DashboardPremium: return Color.FromArgb(0, 120, 212); case ExpanderStyle.FluentGlass: return Color.FromArgb(0, 180, 255); case ExpanderStyle.MaterialFlat: return Color.FromArgb(98, 0, 238); case ExpanderStyle.SoftNeumorphic: return Color.FromArgb(255, 87, 51); case ExpanderStyle.Cyberpunk: return Color.FromArgb(0, 255, 204); default: return Color.Blue; } }

        private GraphicsPath GetRoundedPath(Rectangle rect, int radius) { GraphicsPath path = new GraphicsPath(); if (rect.Width <= 0 || rect.Height <= 0) return path; int r = Math.Max(0, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2)); if (r <= 0) { path.AddRectangle(rect); return path; } path.AddArc(rect.X, rect.Y, r * 2, r * 2, 180, 90); path.AddArc(rect.Right - r * 2, rect.Y, r * 2, r * 2, 270, 90); path.AddArc(rect.Right - r * 2, rect.Bottom - r * 2, r * 2, r * 2, 0, 90); path.AddArc(rect.X, rect.Bottom - r * 2, r * 2, r * 2, 90, 90); path.CloseFigure(); return path; }
        private GraphicsPath GetTopRoundedPath(Rectangle rect, int radius) { GraphicsPath path = new GraphicsPath(); if (rect.Width <= 0 || rect.Height <= 0) return path; int r = Math.Max(0, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2)); if (r <= 0) { path.AddRectangle(rect); return path; } path.AddArc(rect.X, rect.Y, r * 2, r * 2, 180, 90); path.AddArc(rect.Right - r * 2, rect.Y, r * 2, r * 2, 270, 90); path.AddLine(rect.Right, rect.Bottom, rect.X, rect.Bottom); path.CloseFigure(); return path; }

        protected override void Dispose(bool disposing) { if (disposing) { _animTimer?.Stop(); _animTimer?.Dispose(); } base.Dispose(disposing); }
        #endregion
    }
}