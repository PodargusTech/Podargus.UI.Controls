//using Podargus.UI.WinForms.TrackBar.Controls;
//using Podargus.UI.WinForms.TrackBar.Enums;
//using System;
//using System.ComponentModel;
//using System.Diagnostics;
//using System.Drawing;
//using System.Windows.Forms;

//namespace Podargus.UI.WinForms.TrackBar
//{
//    [DebuggerStepThrough]
//    [DefaultEvent("ValueChanged")]
//    [DefaultProperty("Value")]
//    [ToolboxItem(true)]
//    [Description("A polished, customizable WinForms Slider / TrackBar control.")]
//    public partial class ModernTrackBar : UserControl
//    {
//        private TableLayoutPanel layout;
//        private Label lblValue;
//        private Label lblMin;
//        private Label lblMax;
//        private FlatSlider slider;

//        private string _unit = string.Empty;
//        private ThemeMode _theme = ThemeMode.PodargusSpecial;

//        public event EventHandler ValueChanged;

//        public ModernTrackBar()
//        {
//            SetStyle(ControlStyles.SupportsTransparentBackColor |
//                     ControlStyles.ResizeRedraw |
//                     ControlStyles.OptimizedDoubleBuffer, true);
//            BackColor = Color.Transparent;

//            InitializeCom();
//            ApplyTheme(_theme);
//            UpdateLabels(); // CRUCIAL FIX: Renders the text immediately at design time!
//        }

//        private void InitializeCom()
//        {
//            this.Size = new Size(280, 85);

//            layout = new TableLayoutPanel
//            {
//                Dock = DockStyle.Fill,
//                RowCount = 3,
//                ColumnCount = 2,
//                Margin = new Padding(0),
//                BackColor = Color.Transparent
//            };
//            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
//            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
//            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
//            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
//            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

//            lblValue = new Label
//            {
//                Dock = DockStyle.Fill,
//                TextAlign = ContentAlignment.MiddleCenter,
//                Font = new Font("Segoe UI", 11, FontStyle.Bold),
//                AutoSize = true,
//                Padding = new Padding(0, 0, 0, 5),
//                BackColor = Color.Transparent
//            };

//            lblMin = new Label
//            {
//                Dock = DockStyle.Left,
//                TextAlign = ContentAlignment.BottomLeft,
//                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
//                AutoSize = true,
//                BackColor = Color.Transparent
//            };

//            lblMax = new Label
//            {
//                Dock = DockStyle.Right,
//                TextAlign = ContentAlignment.BottomRight,
//                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
//                AutoSize = true,
//                BackColor = Color.Transparent
//            };

//            slider = new FlatSlider
//            {
//                Dock = DockStyle.Fill,
//                Margin = new Padding(8, 5, 8, 5)
//            };

//            slider.ValueChanged += (s, e) =>
//            {
//                UpdateLabels();
//                ValueChanged?.Invoke(this, e);
//            };

//            layout.Controls.Add(lblValue, 0, 0);
//            layout.SetColumnSpan(lblValue, 2);

//            layout.Controls.Add(slider, 0, 1);
//            layout.SetColumnSpan(slider, 2);

//            layout.Controls.Add(lblMin, 0, 2);
//            layout.Controls.Add(lblMax, 1, 2);

//            this.Controls.Add(layout);
//        }

//        #region PROPERTIES: DATA BINDING & KEYBOARD

//        [Category("Modern Data"), DefaultValue(0.0), Description("The minimum value of the trackbar.")]
//        public double Minimum { get => slider.Minimum; set { slider.Minimum = value; UpdateLabels(); } }

//        [Category("Modern Data"), DefaultValue(100.0), Description("The maximum value of the trackbar.")]
//        public double Maximum { get => slider.Maximum; set { slider.Maximum = value; UpdateLabels(); } }

//        [Category("Modern Data"), DefaultValue(0.0), Description("The current value of the trackbar.")]
//        public double Value { get => slider.Value; set { slider.Value = value; UpdateLabels(); } }

//        [Category("Modern Data"), DefaultValue(false), Description("If true, rounds the value to a whole number when dragging or using keys.")]
//        public bool IsRoundOfValue
//        {
//            get => slider.IsRoundOfValue;
//            set
//            {
//                slider.IsRoundOfValue = value;
//                slider.Value = slider.Value;
//                UpdateLabels();
//            }
//        }

//        [Category("Modern Data"), DefaultValue(""), Description("The unit string to display next to the value (e.g., kPa, ms).")]
//        public string Unit
//        {
//            get => _unit;
//            set
//            {
//                _unit = value ?? string.Empty;
//                UpdateLabels();
//            }
//        }

//        [Category("Modern Data"), DefaultValue(true), Description("Shows the conversion formula if unit is kPa")]
//        public bool ShowConverSion { get; set; } = true;

//        [Browsable(false)]
//        public double ConverSionVal { get; private set; } = 0;

//        [Category("Modern Data"), DefaultValue(2475.0), Description("Absolute value for kPa calculation.")]
//        public double ConversionAbsVal { get; set; } = 2475.0;

//        [Category("Modern Data"), DefaultValue(17.0), Description("Division factor for kPa calculation.")]
//        public double ConversionDivFact { get; set; } = 17.0;

//        [Category("Modern Keyboard"), DefaultValue(1.0), Description("Amount to change when using Arrow Keys.")]
//        public double SmallChange { get => slider.SmallChange; set => slider.SmallChange = value; }

//        [Category("Modern Keyboard"), DefaultValue(5.0), Description("Amount to change when using Page Up/Page Down.")]
//        public double LargeChange { get => slider.LargeChange; set => slider.LargeChange = value; }

//        #endregion

//        #region PROPERTIES: UI & STYLING

//        [Category("Modern Styling"), DefaultValue(ThemeMode.PodargusSpecial), Description("Choose a preset color theme, or select Custom to build your own.")]
//        public ThemeMode Theme
//        {
//            get => _theme;
//            set { ApplyTheme(value); }
//        }

//        [Category("Modern Styling"), DefaultValue(false), Description("Inverts the slider so Maximum is on the Left and Minimum is on the Right.")]
//        public bool Inverted
//        {
//            get => slider.Inverted;
//            set
//            {
//                slider.Inverted = value;
//                UpdateLabels();
//                slider.Invalidate();
//            }
//        }

//        [Category("Modern Styling - Colors")]
//        public Color TrackerGradientStart { get => slider.TrackerGradientStart; set { slider.TrackerGradientStart = value; _theme = ThemeMode.Custom; } }

//        [Category("Modern Styling - Colors")]
//        public Color TrackerGradientEnd { get => slider.TrackerGradientEnd; set { slider.TrackerGradientEnd = value; _theme = ThemeMode.Custom; } }

//        [Category("Modern Styling - Colors")]
//        public Color TrackEmptyColor { get => slider.TrackEmptyColor; set { slider.TrackEmptyColor = value; _theme = ThemeMode.Custom; } }

//        [Category("Modern Styling - Colors")]
//        public Color ThumbColor { get => slider.ThumbColor; set { slider.ThumbColor = value; _theme = ThemeMode.Custom; } }

//        [Category("Modern Styling - Colors")]
//        public Color ThumbBorderColor { get => slider.ThumbBorderColor; set { slider.ThumbBorderColor = value; _theme = ThemeMode.Custom; } }

//        [Category("Modern Styling - Colors")]
//        public Color ValueTextColor { get => lblValue.ForeColor; set { lblValue.ForeColor = value; _theme = ThemeMode.Custom; } }

//        [Category("Modern Styling - Colors")]
//        public Color MinMaxTextColor { get => lblMin.ForeColor; set { lblMin.ForeColor = value; lblMax.ForeColor = value; _theme = ThemeMode.Custom; } }

//        #endregion

//        public double ConvertkPaToInt(double intParamRegVal, double intPramAbsVal, double intDivisionfac)
//        {
//            if (Math.Abs(intDivisionfac) < double.Epsilon) return 0; // Prevent divide-by-zero crash
//            double CalVal = intParamRegVal - intPramAbsVal;
//            double DivVal = CalVal / intDivisionfac;
//            return Math.Round(DivVal, 2);
//        }

//        private void UpdateLabels()
//        {
//            if (lblMin == null || lblMax == null || lblValue == null || slider == null) return;

//            if (slider.Inverted)
//            {
//                lblMin.Text = Maximum.ToString("0.##");
//                lblMax.Text = Minimum.ToString("0.##");
//            }
//            else
//            {
//                lblMin.Text = Minimum.ToString("0.##");
//                lblMax.Text = Maximum.ToString("0.##");
//            }

//            ConverSionVal = ConvertkPaToInt(Value, ConversionAbsVal, ConversionDivFact);

//            if (string.Equals(_unit, "kPa", StringComparison.OrdinalIgnoreCase) && ShowConverSion)
//            {
//                lblValue.Text = $"{Value.ToString("0.##")} ({ConverSionVal} {_unit})";
//            }
//            else if (!string.IsNullOrEmpty(_unit))
//            {
//                lblValue.Text = $"{Value.ToString("0.##")} {_unit}".Trim();
//            }
//            else
//            {
//                lblValue.Text = Value.ToString("0.##");
//            }
//        }

//        private void ApplyTheme(ThemeMode theme)
//        {
//            _theme = theme;
//            if (theme == ThemeMode.Custom) return;

//            // Apply directly to underlying elements so _theme does not reset to ThemeMode.Custom
//            switch (theme)
//            {
//                case ThemeMode.PodargusSpecial:
//                    slider.TrackerGradientStart = Color.FromArgb(218, 37, 29);
//                    slider.TrackerGradientEnd = Color.FromArgb(255, 87, 34);
//                    slider.TrackEmptyColor = Color.FromArgb(220, 220, 225);
//                    slider.ThumbColor = Color.White;
//                    slider.ThumbBorderColor = Color.FromArgb(218, 37, 29);
//                    lblValue.ForeColor = Color.FromArgb(40, 40, 40);
//                    lblMin.ForeColor = lblMax.ForeColor = Color.Gray;
//                    break;
//                case ThemeMode.DarkMode:
//                    slider.TrackerGradientStart = Color.FromArgb(64, 153, 255);
//                    slider.TrackerGradientEnd = Color.FromArgb(0, 212, 255);
//                    slider.TrackEmptyColor = Color.FromArgb(50, 50, 50);
//                    slider.ThumbColor = Color.FromArgb(30, 30, 30);
//                    slider.ThumbBorderColor = Color.FromArgb(0, 212, 255);
//                    lblValue.ForeColor = Color.White;
//                    lblMin.ForeColor = lblMax.ForeColor = Color.Silver;
//                    break;
//                case ThemeMode.LightMode:
//                    slider.TrackerGradientStart = Color.FromArgb(100, 100, 100);
//                    slider.TrackerGradientEnd = Color.FromArgb(150, 150, 150);
//                    slider.TrackEmptyColor = Color.FromArgb(230, 230, 230);
//                    slider.ThumbColor = Color.White;
//                    slider.ThumbBorderColor = Color.FromArgb(100, 100, 100);
//                    lblValue.ForeColor = Color.Black;
//                    lblMin.ForeColor = lblMax.ForeColor = Color.DimGray;
//                    break;
//                case ThemeMode.NeonBlue:
//                    slider.TrackerGradientStart = Color.FromArgb(0, 242, 254);
//                    slider.TrackerGradientEnd = Color.FromArgb(79, 172, 254);
//                    slider.TrackEmptyColor = Color.FromArgb(30, 40, 50);
//                    slider.ThumbColor = Color.White;
//                    slider.ThumbBorderColor = Color.FromArgb(0, 242, 254);
//                    lblValue.ForeColor = Color.FromArgb(0, 242, 254);
//                    lblMin.ForeColor = lblMax.ForeColor = Color.LightSteelBlue;
//                    break;
//                case ThemeMode.EmeraldGreen:
//                    slider.TrackerGradientStart = Color.FromArgb(17, 153, 142);
//                    slider.TrackerGradientEnd = Color.FromArgb(56, 239, 125);
//                    slider.TrackEmptyColor = Color.FromArgb(220, 235, 225);
//                    slider.ThumbColor = Color.White;
//                    slider.ThumbBorderColor = Color.FromArgb(17, 153, 142);
//                    lblValue.ForeColor = Color.FromArgb(20, 100, 80);
//                    lblMin.ForeColor = lblMax.ForeColor = Color.Gray;
//                    break;
//            }
//            slider.Invalidate();
//        }

//        protected override void Dispose(bool disposing)
//        {
//            if (disposing)
//            {
//                lblValue?.Font?.Dispose();
//                lblMin?.Font?.Dispose();
//                lblMax?.Font?.Dispose();
//            }
//            base.Dispose(disposing);
//        }
//    }
//}

























using Podargus.UI.WinForms.TrackBar.Enums;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

//namespace Podargus.UI.WinForms.TrackBar.Enums
//{
//    // Your exact legacy theme enum!
//    public enum ThemeMode
//    {
//        Custom,
//        PodargusSpecial,
//        DarkMode,
//        LightMode,
//        NeonBlue,
//        EmeraldGreen
//    }

//    // The 10 New Physical Thumb Shapes
//    public enum TrackBarAppearanceStyle
//    {
//        Standard,
//        Pill,
//        Leaf,
//        CutCorners,
//        Hexagon,
//        TearDrop,
//        Trapezoid,
//        Underline,
//        Ghost,
//        Elevated3D
//    }
//}

namespace Podargus.UI.WinForms.TrackBar
{
    [DebuggerStepThrough]
    [DefaultEvent("ValueChanged")]
    [DefaultProperty("Value")]
    [ToolboxItem(true)]
    [Description("A polished, customizable, hardware-accelerated WinForms Slider / TrackBar control.")]
    public partial class ModernTrackBar : UserControl // Kept UserControl for backwards compatibility with your designer
    {
        private ThemeMode _themeMode = ThemeMode.PodargusSpecial;
        private TrackBarAppearanceStyle _shapeStyle = TrackBarAppearanceStyle.Standard;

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
        private double _conversionAbsVal = 2475.0;
        private double _conversionDivFact = 17.0;

        // Visual Layout Variables
        private int _borderRadius = 4;
        private float _borderWidth = 1.5f;
        private bool _isDragging = false;
        private bool _isHovered = false;

        // Internal Fonts (Replaces Label controls)
        private Font _valFont = new Font("Segoe UI", 11, FontStyle.Bold);
        private Font _minMaxFont = new Font("Segoe UI", 8.5f, FontStyle.Bold);

        // Extreme Configuration Variables (Unlocked when Theme == Custom)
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

        public event EventHandler ValueChanged;

        public ModernTrackBar()
        {
            // Fully hardware-accelerated drawing. No TableLayoutPanel or FlatSlider needed!
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
            Size = new Size(280, 85);
            Cursor = Cursors.Hand;
        }

        #region PROPERTIES: DATA BINDING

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

        #region PROPERTIES: UI & STYLING

        [Category("Modern Appearance")]
        [DefaultValue(ThemeMode.PodargusSpecial)]
        [Description("Set to 'Custom' to unlock manual Hex colors.")]
        public ThemeMode Theme { get => _themeMode; set { _themeMode = value; Invalidate(); } }

        [Category("Modern Appearance")]
        [DefaultValue(TrackBarAppearanceStyle.Standard)]
        [Description("The physical shape geometry of the drag Thumb.")]
        public TrackBarAppearanceStyle Style { get => _shapeStyle; set { _shapeStyle = value; Invalidate(); } }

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

        #region EXTREME CUSTOMIZATION (Maps to your old FlatSlider props)

        [Category("Modern Custom Track")]
        public Color TrackerGradientStart { get => _customTrackerGradientStart; set { _customTrackerGradientStart = value; _themeMode = ThemeMode.Custom; Invalidate(); } }
        [Category("Modern Custom Track")]
        public Color TrackerGradientEnd { get => _customTrackerGradientEnd; set { _customTrackerGradientEnd = value; _themeMode = ThemeMode.Custom; Invalidate(); } }
        [Category("Modern Custom Track")]
        public Color TrackEmptyColor { get => _customTrackEmptyColor; set { _customTrackEmptyColor = value; _themeMode = ThemeMode.Custom; Invalidate(); } }

        [Category("Modern Custom Thumb")]
        public Color ThumbColor { get => _customThumbColor; set { _customThumbColor = value; _themeMode = ThemeMode.Custom; Invalidate(); } }
        [Category("Modern Custom Thumb")]
        public Color ThumbBorderColor { get => _customThumbBorderColor; set { _customThumbBorderColor = value; _themeMode = ThemeMode.Custom; Invalidate(); } }

        [Category("Modern Custom Text")]
        public Color ValueTextColor { get => _customTextColor; set { _customTextColor = value; _themeMode = ThemeMode.Custom; Invalidate(); } }
        [Category("Modern Custom Text")]
        public Color MinMaxTextColor { get => _customMinMaxTextColor; set { _customMinMaxTextColor = value; _themeMode = ThemeMode.Custom; Invalidate(); } }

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
                UpdateValueFromMouse(e.X);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            bool wasHovered = _isHovered;
            _isHovered = GetThumbRect().Contains(e.Location);
            if (_isHovered != wasHovered) Invalidate();

            if (_isDragging) UpdateValueFromMouse(e.X);
        }

        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); _isDragging = false; Invalidate(); }
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }

        private void UpdateValueFromMouse(int mouseX)
        {
            int maxThumbSize = 24;
            int trackMargin = maxThumbSize / 2;
            int trackWidth = Width - maxThumbSize;

            if (trackWidth <= 0) return;

            float percent = (float)(mouseX - trackMargin) / trackWidth;
            percent = Math.Max(0f, Math.Min(1f, percent));

            if (Inverted)
                Value = _maximum - percent * (_maximum - _minimum);
            else
                Value = _minimum + percent * (_maximum - _minimum);
        }

        #endregion

        #region GDI+ RENDER ENGINE

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(Parent?.BackColor ?? Color.Transparent);

            // 1. Resolve State Colors mapped to your old ApplyTheme logic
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
                // Native Hover/Drag darkening logic
                if (_isDragging) thumbBg = ControlPaint.Dark(thumbBg, 0.1f);
                else if (_isHovered) thumbBg = ControlPaint.Light(thumbBg, 0.15f);

                if (isGhost && !_isDragging && !_isHovered) thumbBg = Color.Transparent;
            }

            // 2. Structural Dimensions
            int maxThumbSize = 24;
            int trackMargin = maxThumbSize / 2;
            int trackHeight = 6;
            int trackY = (Height / 2) + 5;
            int trackWidth = Width - maxThumbSize;

            if (trackWidth <= 0) return;

            Rectangle trackRect = new Rectangle(trackMargin, trackY, trackWidth, trackHeight);
            Rectangle thumbRect = GetThumbRect();
            int centerThumb = thumbRect.X + (thumbRect.Width / 2);

            // 3. Draw Track
            using (GraphicsPath trackPath = GetRoundedPath(trackRect, trackHeight / 2))
            {
                using (SolidBrush emptyBrush = new SolidBrush(emptyTrack)) g.FillPath(emptyBrush, trackPath);

                Rectangle filledRect = trackRect;
                if (Inverted)
                {
                    filledRect.X = centerThumb;
                    filledRect.Width = trackRect.Right - centerThumb;
                }
                else
                {
                    filledRect.Width = centerThumb - trackRect.X;
                }

                if (filledRect.Width > 0 && this.Enabled)
                {
                    using (Region clipRegion = new Region(trackPath))
                    {
                        g.SetClip(clipRegion, CombineMode.Replace);
                        using (LinearGradientBrush fillBrush = new LinearGradientBrush(trackRect, startCol, endCol, LinearGradientMode.Horizontal))
                        {
                            g.FillRectangle(fillBrush, filledRect);
                        }
                        g.ResetClip();
                    }
                }
                else if (filledRect.Width > 0 && !this.Enabled)
                {
                    using (SolidBrush disabledFill = new SolidBrush(startCol)) g.FillPath(disabledFill, trackPath);
                }
            }

            // 4. Draw Thumb Focus Glow (Legacy logic ported)
            if (this.Focused && this.Enabled)
            {
                int glowSize = thumbRect.Width + 6;
                Rectangle glowRect = new Rectangle(thumbRect.X - 3, thumbRect.Y - 3, glowSize, glowSize);
                using (SolidBrush focusBrush = new SolidBrush(Color.FromArgb(80, endCol)))
                {
                    g.FillEllipse(focusBrush, glowRect);
                }
            }

            // 5. Draw Thumb
            using (GraphicsPath thumbPath = GetThumbPath(thumbRect))
            {
                if (thumbBg != Color.Transparent)
                {
                    using (SolidBrush thumbBrush = new SolidBrush(thumbBg)) g.FillPath(thumbBrush, thumbPath);
                }

                float bWidth = _isDragging ? _borderWidth + 1f : _borderWidth;
                if (isGhost && !_isDragging && !_isHovered && this.Enabled && bWidth <= 0) bWidth = 1.5f;

                if (bWidth > 0)
                {
                    using (Pen borderPen = new Pen(thumbBorder, bWidth)) g.DrawPath(borderPen, thumbPath);
                }
            }

            // 6. Draw Labels (Replaces the nested TableLayoutPanel Labels)
            using (SolidBrush textBrush = new SolidBrush(textCol))
            using (StringFormat sfVal = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Far })
            {
                Rectangle textRect = new Rectangle(0, 0, Width, trackY - 10);
                g.DrawString(GetValueText(), _valFont, textBrush, textRect, sfVal);
            }

            using (SolidBrush minMaxBrush = new SolidBrush(minMaxCol))
            {
                using (StringFormat sfMin = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Near })
                {
                    Rectangle minRect = new Rectangle(trackMargin, trackY + trackHeight + 10, Width / 2, Height - trackY - trackHeight);
                    g.DrawString(Inverted ? Maximum.ToString("0.##") : Minimum.ToString("0.##"), _minMaxFont, minMaxBrush, minRect, sfMin);
                }
                using (StringFormat sfMax = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Near })
                {
                    Rectangle maxRect = new Rectangle(Width / 2, trackY + trackHeight + 10, Width / 2 - trackMargin, Height - trackY - trackHeight);
                    g.DrawString(Inverted ? Minimum.ToString("0.##") : Maximum.ToString("0.##"), _minMaxFont, minMaxBrush, maxRect, sfMax);
                }
            }
        }

        #endregion

        #region GEOMETRY ENGINE (10 UNIQUE SHAPES)

        private Rectangle GetThumbRect()
        {
            int maxThumbSize = 24;
            int trackMargin = maxThumbSize / 2;
            int trackY = (Height / 2) + 5;

            // Legacy size interpolation
            int thumbSize = (_isDragging || _isHovered) ? 22 : 18;

            double range = _maximum - _minimum;
            double percent = range > 0 ? (_value - _minimum) / range : 0;
            if (Inverted) percent = 1.0 - percent;

            int thumbX = trackMargin + (int)(percent * (Width - maxThumbSize)) - (thumbSize / 2);
            int thumbY = trackY + 3 - (thumbSize / 2);
            return new Rectangle(thumbX, thumbY, thumbSize, thumbSize);
        }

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

            // Your exact legacy logic perfectly mapped!
            switch (_themeMode)
            {
                case ThemeMode.PodargusSpecial:
                    return (Color.FromArgb(218, 37, 29), Color.FromArgb(255, 87, 34), Color.FromArgb(220, 220, 225), Color.White, Color.FromArgb(218, 37, 29), Color.FromArgb(40, 40, 40), Color.Gray);

                case ThemeMode.DarkMode:
                    return (Color.FromArgb(64, 153, 255), Color.FromArgb(0, 212, 255), Color.FromArgb(50, 50, 50), Color.FromArgb(30, 30, 30), Color.FromArgb(0, 212, 255), Color.White, Color.Silver);

                case ThemeMode.LightMode:
                    return (Color.FromArgb(100, 100, 100), Color.FromArgb(150, 150, 150), Color.FromArgb(230, 230, 230), Color.White, Color.FromArgb(100, 100, 100), Color.Black, Color.DimGray);

                case ThemeMode.NeonBlue:
                    return (Color.FromArgb(0, 242, 254), Color.FromArgb(79, 172, 254), Color.FromArgb(30, 40, 50), Color.White, Color.FromArgb(0, 242, 254), Color.FromArgb(0, 242, 254), Color.LightSteelBlue);

                case ThemeMode.EmeraldGreen:
                    return (Color.FromArgb(17, 153, 142), Color.FromArgb(56, 239, 125), Color.FromArgb(220, 235, 225), Color.White, Color.FromArgb(17, 153, 142), Color.FromArgb(20, 100, 80), Color.Gray);

                default:
                    return (Color.DodgerBlue, Color.RoyalBlue, Color.LightGray, Color.White, Color.DodgerBlue, Color.Black, Color.Gray);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { _valFont?.Dispose(); _minMaxFont?.Dispose(); }
            base.Dispose(disposing);
        }

        #endregion
    }
}
