using Podargus.UI.WinForms.TrackBar.Enums;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace Podargus.UI.WinForms.TrackBar
{
    [DebuggerStepThrough]
    [DefaultEvent("ValueChanged")]
    [DefaultProperty("Value")]
    [ToolboxItem(true)]
    [Description("A polished, customizable, hardware-accelerated WinForms Slider / TrackBar control.")]
    public partial class ModernTrackBar : UserControl
    {
        private ThemeMode _themeMode = ThemeMode.PodargusSpecial;
        private TrackBarAppearanceStyle _shapeStyle = TrackBarAppearanceStyle.Standard;
        private TrackBarLayoutMode _layoutMode = TrackBarLayoutMode.Expanded;

        // Data Logic Variables
        private double _minimum = 0.0;
        private double _maximum = 100.0;
        private double _value = 0.0;
        private bool _isRoundOfValue = false;
        private bool _inverted = false;
        private double _smallChange = 1.0;
        private double _largeChange = 5.0;

        // Label Logic Variables
        private string _unit = string.Empty;
        private bool _showConversion = true;
        private bool _showValueLabel = true;
        private bool _showMinMaxLabels = true;
        private double _conversionAbsVal = 2475.0;
        private double _conversionDivFact = 17.0;

        // Dimensional & Structural Variables
        private int _borderRadius = 4;
        private float _borderWidth = 1.5f;
        private int _trackThickness = 6;
        private int _thumbSize = 20;

        // Interaction Variables
        private bool _isDragging = false;
        private bool _isHovered = false;
        private Rectangle _currentTrackRect;
        private Rectangle _currentThumbRect;

        // Internal Fonts
        private Font _valFont = new Font("Segoe UI", 10, FontStyle.Bold);
        private Font _minMaxFont = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        private Font _titleFont = new Font("Segoe UI", 10, FontStyle.Regular);

        // Extreme Configuration Variables
        private Color _customTrackerGradientStart = Color.FromArgb(218, 37, 29);
        private Color _customTrackerGradientEnd = Color.FromArgb(255, 87, 34);
        private Color _customTrackEmptyColor = Color.FromArgb(220, 220, 225);
        private Color _customThumbColor = Color.White;
        private Color _customThumbHoverColor = Color.LightGray;
        private Color _customThumbPressedColor = Color.DarkGray;
        private Color _customThumbBorderColor = Color.FromArgb(218, 37, 29);
        private Color _customTextColor = Color.FromArgb(40, 40, 40);
        private Color _customMinMaxTextColor = Color.Gray;
        private Color _customDisabledColor = Color.FromArgb(160, 160, 160);

        public event EventHandler? ValueChanged;

        public ModernTrackBar()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
            Size = new Size(280, 85);
            Cursor = Cursors.Hand;
        }

        #region PROPERTIES: DATA BINDING

        // Unhiding the native Text property for Compact Mode titles
        [Browsable(true)]
        [EditorBrowsable(EditorBrowsableState.Always)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [Bindable(true)]
        [Category("Modern Data"), Description("The text displayed on the left side when in Compact layout.")]
        public override string Text
        {
            get => base.Text;
#nullable disable
            set
            {
                if (value != null) base.Text = value; else base.Text = string.Empty;
                Invalidate();
            }
#nullable restore
        }

        [Category("Modern Data"), DefaultValue(0.0)]
        public double Minimum { get => _minimum; set { _minimum = value; if (_minimum > _maximum) _maximum = _minimum; Value = _value; Invalidate(); } }

        [Category("Modern Data"), DefaultValue(100.0)]
        public double Maximum { get => _maximum; set { _maximum = value; if (_maximum < _minimum) _minimum = _maximum; Value = _value; Invalidate(); } }

        [Category("Modern Data"), DefaultValue(0.0)]
        public double Value
        {
            get => _value;
            set
            {
                double clamped = Math.Max(_minimum, Math.Min(_maximum, value));
                if (_isRoundOfValue) clamped = Math.Round(clamped, MidpointRounding.AwayFromZero);

                if (Math.Abs(_value - clamped) > double.Epsilon)
                {
                    _value = clamped;
                    ValueChanged?.Invoke(this, EventArgs.Empty);
                    Invalidate();
                }
            }
        }

        [Category("Modern Data"), DefaultValue(false)]
        public bool IsRoundOfValue { get => _isRoundOfValue; set { _isRoundOfValue = value; Value = _value; } }

        [Category("Modern Data"), DefaultValue("")]
        public string Unit { get => _unit; set { _unit = value ?? string.Empty; Invalidate(); } }

        [Category("Modern Data"), DefaultValue(true)]
        public bool ShowConverSion { get => _showConversion; set { _showConversion = value; Invalidate(); } }

        [Browsable(false)]
        public double ConverSionVal => ConvertkPaToInt(Value, ConversionAbsVal, ConversionDivFact);

        [Category("Modern Data"), DefaultValue(2475.0)]
        public double ConversionAbsVal { get => _conversionAbsVal; set { _conversionAbsVal = value; Invalidate(); } }

        [Category("Modern Data"), DefaultValue(17.0)]
        public double ConversionDivFact { get => _conversionDivFact; set { _conversionDivFact = value; Invalidate(); } }

        [Category("Modern Keyboard"), DefaultValue(1.0)]
        public double SmallChange { get => _smallChange; set => _smallChange = value; }

        [Category("Modern Keyboard"), DefaultValue(5.0)]
        public double LargeChange { get => _largeChange; set => _largeChange = value; }

        #endregion

        #region PROPERTIES: UI & DIMENSIONS

        [Category("Modern Appearance")]
        [DefaultValue(TrackBarLayoutMode.Expanded)]
        [Description("Expanded provides a detailed view. Compact provides a single-line inline layout.")]
        public TrackBarLayoutMode LayoutMode
        {
            get => _layoutMode;
            set
            {
                _layoutMode = value;
                Height = (_layoutMode == TrackBarLayoutMode.Compact) ? 35 : 85;
                Invalidate();
            }
        }

        [Category("Modern Appearance")]
        [DefaultValue(ThemeMode.PodargusSpecial)]
        public ThemeMode Theme { get => _themeMode; set { _themeMode = value; Invalidate(); } }

        [Category("Modern Appearance")]
        [DefaultValue(TrackBarAppearanceStyle.Standard)]
        public TrackBarAppearanceStyle Style { get => _shapeStyle; set { _shapeStyle = value; Invalidate(); } }

        [Category("Modern Dimensions")]
        [DefaultValue(6)]
        [Description("The height/thickness of the track line.")]
        public int TrackThickness { get => _trackThickness; set { _trackThickness = Math.Max(2, value); Invalidate(); } }

        [Category("Modern Dimensions")]
        [DefaultValue(20)]
        [Description("The width and height of the draggable thumb.")]
        public int ThumbSize { get => _thumbSize; set { _thumbSize = Math.Max(8, value); Invalidate(); } }

        [Category("Modern Visibility")]
        [DefaultValue(true)]
        public bool ShowValueLabel { get => _showValueLabel; set { _showValueLabel = value; Invalidate(); } }

        [Category("Modern Visibility")]
        [DefaultValue(true)]
        public bool ShowMinMaxLabels { get => _showMinMaxLabels; set { _showMinMaxLabels = value; Invalidate(); } }

        [Category("Modern Appearance")]
        [DefaultValue(false)]
        public bool Inverted { get => _inverted; set { _inverted = value; Invalidate(); } }

        [Category("Modern Appearance")]
        [DefaultValue(4)]
        public int BorderRadius { get => _borderRadius; set { _borderRadius = value; Invalidate(); } }

        [Category("Modern Appearance")]
        [DefaultValue(1.5f)]
        public float BorderWidth { get => _borderWidth; set { _borderWidth = value; Invalidate(); } }

        #endregion

        #region EXTREME CUSTOMIZATION 

        [Category("Modern Custom Track")] public Color TrackerGradientStart { get => _customTrackerGradientStart; set { _customTrackerGradientStart = value; _themeMode = ThemeMode.Custom; Invalidate(); } }
        [Category("Modern Custom Track")] public Color TrackerGradientEnd { get => _customTrackerGradientEnd; set { _customTrackerGradientEnd = value; _themeMode = ThemeMode.Custom; Invalidate(); } }
        [Category("Modern Custom Track")] public Color TrackEmptyColor { get => _customTrackEmptyColor; set { _customTrackEmptyColor = value; _themeMode = ThemeMode.Custom; Invalidate(); } }
        [Category("Modern Custom Thumb")] public Color ThumbColor { get => _customThumbColor; set { _customThumbColor = value; _themeMode = ThemeMode.Custom; Invalidate(); } }
        [Category("Modern Custom Thumb")] public Color ThumbBorderColor { get => _customThumbBorderColor; set { _customThumbBorderColor = value; _themeMode = ThemeMode.Custom; Invalidate(); } }
        [Category("Modern Custom Text")] public Color ValueTextColor { get => _customTextColor; set { _customTextColor = value; _themeMode = ThemeMode.Custom; Invalidate(); } }
        [Category("Modern Custom Text")] public Color MinMaxTextColor { get => _customMinMaxTextColor; set { _customMinMaxTextColor = value; _themeMode = ThemeMode.Custom; Invalidate(); } }

        #endregion

        public double ConvertkPaToInt(double intParamRegVal, double intPramAbsVal, double intDivisionfac)
        {
            if (Math.Abs(intDivisionfac) < double.Epsilon) return 0;
            return Math.Round((intParamRegVal - intPramAbsVal) / intDivisionfac, 2);
        }

        #region MOUSE & KEYBOARD EVENT ENGINES

        protected override bool IsInputKey(Keys keyData)
        {
            switch (keyData) { case Keys.Left: case Keys.Right: case Keys.Up: case Keys.Down: return true; }
            return base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (!this.Enabled) return;

            if (Inverted)
            {
                if (e.KeyCode == Keys.Left || e.KeyCode == Keys.Up) Value += SmallChange;
                else if (e.KeyCode == Keys.Right || e.KeyCode == Keys.Down) Value -= SmallChange;
                else if (e.KeyCode == Keys.PageUp) Value += LargeChange;
                else if (e.KeyCode == Keys.PageDown) Value -= LargeChange;
                else if (e.KeyCode == Keys.Home) Value = Maximum;
                else if (e.KeyCode == Keys.End) Value = Minimum;
            }
            else
            {
                if (e.KeyCode == Keys.Left || e.KeyCode == Keys.Down) Value -= SmallChange;
                else if (e.KeyCode == Keys.Right || e.KeyCode == Keys.Up) Value += SmallChange;
                else if (e.KeyCode == Keys.PageDown) Value -= LargeChange;
                else if (e.KeyCode == Keys.PageUp) Value += LargeChange;
                else if (e.KeyCode == Keys.Home) Value = Minimum;
                else if (e.KeyCode == Keys.End) Value = Maximum;
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                this.Focus();
                _isDragging = true;
                Capture = true;
                UpdateValueFromMouse(e.X);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            bool wasHovered = _isHovered;
            _isHovered = _currentThumbRect.Contains(e.Location);
            if (_isHovered != wasHovered) Invalidate();

            if (_isDragging) UpdateValueFromMouse(e.X);
        }

        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); _isDragging = false; Capture = false; Invalidate(); }
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }
        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }

        private void UpdateValueFromMouse(int mouseX)
        {
            if (_currentTrackRect.Width <= 0) return;

            float percent = (float)(mouseX - _currentTrackRect.X) / _currentTrackRect.Width;
            percent = Math.Max(0f, Math.Min(1f, percent));

            if (Inverted)
                Value = _maximum - percent * (_maximum - _minimum);
            else
                Value = _minimum + percent * (_maximum - _minimum);
        }

        #endregion

        #region GDI+ RENDER ENGINE & DYNAMIC LAYOUT

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(Parent?.BackColor ?? Color.Transparent);

            // 1. Resolve State Colors
            var colors = GetThemeColors();
            Color startCol = colors.start;
            Color endCol = colors.end;
            Color emptyTrack = colors.empty;
            Color thumbBg = colors.thumb;
            Color thumbBorder = colors.border;
            Color textCol = colors.text;
            Color minMaxCol = colors.minMax;

            bool isGhost = (_shapeStyle == TrackBarAppearanceStyle.Ghost);

            if (!this.Enabled)
            {
                startCol = endCol = thumbBorder = Color.FromArgb(160, 160, 160);
                thumbBg = emptyTrack = Color.FromArgb(220, 220, 220);
                textCol = minMaxCol = _customDisabledColor;
            }
            else
            {
                if (_isDragging) thumbBg = ControlPaint.Dark(thumbBg, 0.1f);
                else if (_isHovered) thumbBg = ControlPaint.Light(thumbBg, 0.15f);

                if (isGhost && !_isDragging && !_isHovered) thumbBg = Color.Transparent;
            }

            // 2. DYNAMIC LAYOUT CALCULATIONS
            string valText = GetValueText();
            SizeF valSize = g.MeasureString(valText, _valFont);
            SizeF titleSize = string.IsNullOrEmpty(this.Text) ? SizeF.Empty : g.MeasureString(this.Text, _titleFont);
            int thumbHalf = _thumbSize / 2;

            Rectangle titleRect = Rectangle.Empty;
            Rectangle valueRect = Rectangle.Empty;

            if (_layoutMode == TrackBarLayoutMode.Compact)
            {
                int currentX = 0;
                int spacing = 10;

                // Title (Left)
                if (titleSize.Width > 0)
                {
                    titleRect = new Rectangle(0, 0, (int)titleSize.Width + 2, Height);
                    currentX = titleRect.Right + spacing;
                }

                // Value (Right)
                int rightLimit = Width;
                if (_showValueLabel && valSize.Width > 0)
                {
                    valueRect = new Rectangle(Width - (int)valSize.Width - 4, 0, (int)valSize.Width + 4, Height);
                    rightLimit = valueRect.Left - spacing;
                }

                // Track Math (Middle)
                int trackX = currentX + thumbHalf;
                int trackW = Math.Max(10, (rightLimit - thumbHalf) - trackX);
                int trackY = (Height - _trackThickness) / 2;

                _currentTrackRect = new Rectangle(trackX, trackY, trackW, _trackThickness);
            }
            else // Expanded Layout
            {
                int trackMargin = Math.Max(16, thumbHalf);
                int trackY = (Height / 2) + 5;
                int trackW = Width - (trackMargin * 2);

                _currentTrackRect = new Rectangle(trackMargin, trackY, trackW, _trackThickness);

                if (_showValueLabel) valueRect = new Rectangle(0, 0, Width, trackY - 10);
                if (titleSize.Width > 0) titleRect = new Rectangle(5, 5, (int)titleSize.Width + 5, 25);
            }

            // Thumb Math
            double range = _maximum - _minimum;
            double percent = range > 0 ? (_value - _minimum) / range : 0;
            if (Inverted) percent = 1.0 - percent;

            int thumbX = _currentTrackRect.X + (int)(percent * _currentTrackRect.Width) - thumbHalf;
            int thumbY = _currentTrackRect.Y + (_currentTrackRect.Height / 2) - thumbHalf;

            // Adjust visual pop for dragging
            int activeThumbSize = (_isDragging || _isHovered) ? _thumbSize + 2 : _thumbSize;
            if (activeThumbSize != _thumbSize)
            {
                thumbX -= 1; thumbY -= 1;
            }
            _currentThumbRect = new Rectangle(thumbX, thumbY, activeThumbSize, activeThumbSize);
            int centerThumb = _currentThumbRect.X + (_currentThumbRect.Width / 2);

            // 3. DRAW TEXT LABELS
            using (SolidBrush textBrush = new SolidBrush(textCol))
            {
                if (_layoutMode == TrackBarLayoutMode.Compact)
                {
                    if (titleRect.Width > 0)
                        using (StringFormat sfTitle = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center })
                            g.DrawString(this.Text, _titleFont, textBrush, titleRect, sfTitle);

                    if (_showValueLabel)
                        using (StringFormat sfVal = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
                            g.DrawString(valText, _valFont, textBrush, valueRect, sfVal);
                }
                else // Expanded Text
                {
                    if (titleRect.Width > 0)
                        using (StringFormat sfTitle = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Near })
                            g.DrawString(this.Text, _titleFont, textBrush, titleRect, sfTitle);

                    if (_showValueLabel)
                        using (StringFormat sfVal = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Far })
                            g.DrawString(valText, _valFont, textBrush, valueRect, sfVal);

                    if (_showMinMaxLabels)
                    {
                        using (SolidBrush minMaxBrush = new SolidBrush(minMaxCol))
                        {
                            using (StringFormat sfMin = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Near })
                                g.DrawString(Inverted ? Maximum.ToString("0.##") : Minimum.ToString("0.##"), _minMaxFont, minMaxBrush, new Rectangle(_currentTrackRect.X, _currentTrackRect.Bottom + 10, Width / 2, 20), sfMin);
                            using (StringFormat sfMax = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Near })
                                g.DrawString(Inverted ? Minimum.ToString("0.##") : Maximum.ToString("0.##"), _minMaxFont, minMaxBrush, new Rectangle(Width / 2, _currentTrackRect.Bottom + 10, (Width / 2) - _currentTrackRect.X, 20), sfMax);
                        }
                    }
                }
            }

            if (_currentTrackRect.Width <= 0) return;

            // 4. DRAW TRACK
            using (GraphicsPath trackPath = GetRoundedPath(_currentTrackRect, _trackThickness / 2))
            {
                using (SolidBrush emptyBrush = new SolidBrush(emptyTrack)) g.FillPath(emptyBrush, trackPath);

                Rectangle filledRect = _currentTrackRect;
                if (Inverted)
                {
                    filledRect.X = centerThumb;
                    filledRect.Width = _currentTrackRect.Right - centerThumb;
                }
                else
                {
                    filledRect.Width = centerThumb - _currentTrackRect.X;
                }

                if (filledRect.Width > 0 && this.Enabled)
                {
                    using (Region clipRegion = new Region(trackPath))
                    {
                        g.SetClip(clipRegion, CombineMode.Replace);
                        using (LinearGradientBrush fillBrush = new LinearGradientBrush(_currentTrackRect, startCol, endCol, LinearGradientMode.Horizontal))
                            g.FillRectangle(fillBrush, filledRect);
                        g.ResetClip();
                    }
                }
                else if (filledRect.Width > 0 && !this.Enabled)
                {
                    using (SolidBrush disabledFill = new SolidBrush(startCol)) g.FillPath(disabledFill, trackPath);
                }
            }

            // 5. DRAW THUMB FOCUS GLOW
            if (this.Focused && this.Enabled)
            {
                int glowSize = _currentThumbRect.Width + 6;
                Rectangle glowRect = new Rectangle(_currentThumbRect.X - 3, _currentThumbRect.Y - 3, glowSize, glowSize);
                using (SolidBrush focusBrush = new SolidBrush(Color.FromArgb(80, endCol))) g.FillEllipse(focusBrush, glowRect);
            }

            // 6. DRAW THUMB
            using (GraphicsPath thumbPath = GetThumbPath(_currentThumbRect))
            {
                if (thumbBg != Color.Transparent)
                    using (SolidBrush thumbBrush = new SolidBrush(thumbBg)) g.FillPath(thumbBrush, thumbPath);

                float bWidth = _isDragging ? _borderWidth + 1f : _borderWidth;
                if (isGhost && !_isDragging && !_isHovered && this.Enabled && bWidth <= 0) bWidth = 1.5f;

                if (bWidth > 0)
                    using (Pen borderPen = new Pen(thumbBorder, bWidth)) g.DrawPath(borderPen, thumbPath);
            }
        }

        #endregion

        #region GEOMETRY ENGINE (10 UNIQUE SHAPES)

        private GraphicsPath GetThumbPath(Rectangle rect)
        {
            GraphicsPath path = new GraphicsPath();
            if (rect.Width <= 0 || rect.Height <= 0) return path;

            int r = Math.Max(0, Math.Min(_borderRadius, Math.Min(rect.Width, rect.Height) / 2));
            int c = rect.Width / 3;

            switch (_shapeStyle)
            {
                case TrackBarAppearanceStyle.Pill: r = rect.Width / 2; path.AddArc(rect.X, rect.Y, r * 2, r * 2, 180, 180); path.AddArc(rect.X, rect.Bottom - r * 2, r * 2, r * 2, 0, 180); path.CloseFigure(); break;
                case TrackBarAppearanceStyle.Leaf: if (r == 0) r = 6; path.AddArc(rect.X, rect.Y, r * 2, r * 2, 180, 90); path.AddLine(rect.X + r, rect.Y, rect.Right, rect.Y); path.AddArc(rect.Right - r * 2, rect.Bottom - r * 2, r * 2, r * 2, 0, 90); path.AddLine(rect.Right - r, rect.Bottom, rect.X, rect.Bottom); path.CloseFigure(); break;
                case TrackBarAppearanceStyle.CutCorners: path.AddPolygon(new Point[] { new Point(rect.X + c, rect.Y), new Point(rect.Right - c, rect.Y), new Point(rect.Right, rect.Y + c), new Point(rect.Right, rect.Bottom - c), new Point(rect.Right - c, rect.Bottom), new Point(rect.X + c, rect.Bottom), new Point(rect.X, rect.Bottom - c), new Point(rect.X, rect.Y + c) }); break;
                case TrackBarAppearanceStyle.Hexagon: c = rect.Height / 4; path.AddPolygon(new Point[] { new Point(rect.X + (rect.Width / 2), rect.Y), new Point(rect.Right, rect.Y + c), new Point(rect.Right, rect.Bottom - c), new Point(rect.X + (rect.Width / 2), rect.Bottom), new Point(rect.X, rect.Bottom - c), new Point(rect.X, rect.Y + c) }); break;
                case TrackBarAppearanceStyle.TearDrop: r = rect.Width / 2; path.AddArc(rect.X, rect.Y, r * 2, r * 2, 135, 270); path.AddLine(rect.Right, rect.Y + r, rect.X + r, rect.Bottom); path.AddLine(rect.X + r, rect.Bottom, rect.X, rect.Y + r); path.CloseFigure(); break;
                case TrackBarAppearanceStyle.Trapezoid: int slant = rect.Width / 4; path.AddPolygon(new Point[] { new Point(rect.X + slant, rect.Y), new Point(rect.Right - slant, rect.Y), new Point(rect.Right, rect.Bottom), new Point(rect.X, rect.Bottom) }); break;
                case TrackBarAppearanceStyle.Standard:
                case TrackBarAppearanceStyle.Underline:
                case TrackBarAppearanceStyle.Ghost:
                case TrackBarAppearanceStyle.Elevated3D:
                default: if (r <= 0) { path.AddRectangle(rect); return path; } path.AddArc(rect.X, rect.Y, r * 2, r * 2, 180, 90); path.AddArc(rect.Right - r * 2, rect.Y, r * 2, r * 2, 270, 90); path.AddArc(rect.Right - r * 2, rect.Bottom - r * 2, r * 2, r * 2, 0, 90); path.AddArc(rect.X, rect.Bottom - r * 2, r * 2, r * 2, 90, 90); path.CloseFigure(); break;
            }
            return path;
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

        #endregion

        #region COLORS LOOKUP & FORMATTERS

        private string GetValueText()
        {
            if (string.Equals(_unit, "kPa", StringComparison.OrdinalIgnoreCase) && _showConversion)
                return $"{Value.ToString("0.##")} ({ConverSionVal} {_unit})";
            if (!string.IsNullOrEmpty(_unit))
                return $"{Value.ToString("0.##")} {_unit}".Trim();
            return Value.ToString("0.##");
        }

        private (Color start, Color end, Color empty, Color thumb, Color border, Color text, Color minMax) GetThemeColors()
        {
            if (_themeMode == ThemeMode.Custom)
                return (_customTrackerGradientStart, _customTrackerGradientEnd, _customTrackEmptyColor, _customThumbColor, _customThumbBorderColor, _customTextColor, _customMinMaxTextColor);

            switch (_themeMode)
            {
                case ThemeMode.PodargusSpecial: return (Color.FromArgb(218, 37, 29), Color.FromArgb(255, 87, 34), Color.FromArgb(220, 220, 225), Color.White, Color.FromArgb(218, 37, 29), Color.FromArgb(40, 40, 40), Color.Gray);
                case ThemeMode.DarkMode: return (Color.FromArgb(64, 153, 255), Color.FromArgb(0, 212, 255), Color.FromArgb(50, 50, 50), Color.FromArgb(30, 30, 30), Color.FromArgb(0, 212, 255), Color.White, Color.Silver);
                case ThemeMode.LightMode: return (Color.FromArgb(100, 100, 100), Color.FromArgb(150, 150, 150), Color.FromArgb(230, 230, 230), Color.White, Color.FromArgb(100, 100, 100), Color.Black, Color.DimGray);
                case ThemeMode.NeonBlue: return (Color.FromArgb(0, 242, 254), Color.FromArgb(79, 172, 254), Color.FromArgb(30, 40, 50), Color.White, Color.FromArgb(0, 242, 254), Color.FromArgb(0, 242, 254), Color.LightSteelBlue);
                case ThemeMode.EmeraldGreen: return (Color.FromArgb(17, 153, 142), Color.FromArgb(56, 239, 125), Color.FromArgb(220, 235, 225), Color.White, Color.FromArgb(17, 153, 142), Color.FromArgb(20, 100, 80), Color.Gray);
                default: return (Color.DodgerBlue, Color.RoyalBlue, Color.LightGray, Color.White, Color.DodgerBlue, Color.Black, Color.Gray);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { _valFont?.Dispose(); _minMaxFont?.Dispose(); _titleFont?.Dispose(); }
            base.Dispose(disposing);
        }

        #endregion
    }
}
