using Podargus.UI.WinForms.TrackBar.Controls;
using Podargus.UI.WinForms.TrackBar.Enums;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace Podargus.UI.WinForms.TrackBar
{
    [DebuggerStepThrough]
    [DefaultEvent("ValueChanged")]
    [DefaultProperty("Value")]
    [ToolboxItem(true)]
    [Description("A polished, customizable WinForms Slider / TrackBar control.")]
    public partial class ModernTrackBar : UserControl
    {
        private TableLayoutPanel layout;
        private Label lblValue;
        private Label lblMin;
        private Label lblMax;
        private FlatSlider slider;

        private string _unit = string.Empty;
        private ThemeMode _theme = ThemeMode.PodargusSpecial;

        public event EventHandler ValueChanged;

        public ModernTrackBar()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.OptimizedDoubleBuffer, true);
            BackColor = Color.Transparent;

            InitializeCom();
            ApplyTheme(_theme);
            UpdateLabels(); // CRUCIAL FIX: Renders the text immediately at design time!
        }

        private void InitializeCom()
        {
            this.Size = new Size(280, 85);

            layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                ColumnCount = 2,
                Margin = new Padding(0),
                BackColor = Color.Transparent
            };
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            lblValue = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                AutoSize = true,
                Padding = new Padding(0, 0, 0, 5),
                BackColor = Color.Transparent
            };

            lblMin = new Label
            {
                Dock = DockStyle.Left,
                TextAlign = ContentAlignment.BottomLeft,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            lblMax = new Label
            {
                Dock = DockStyle.Right,
                TextAlign = ContentAlignment.BottomRight,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            slider = new FlatSlider
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(8, 5, 8, 5)
            };

            slider.ValueChanged += (s, e) =>
            {
                UpdateLabels();
                ValueChanged?.Invoke(this, e);
            };

            layout.Controls.Add(lblValue, 0, 0);
            layout.SetColumnSpan(lblValue, 2);

            layout.Controls.Add(slider, 0, 1);
            layout.SetColumnSpan(slider, 2);

            layout.Controls.Add(lblMin, 0, 2);
            layout.Controls.Add(lblMax, 1, 2);

            this.Controls.Add(layout);
        }

        #region PROPERTIES: DATA BINDING & KEYBOARD

        [Category("Modern Data"), DefaultValue(0.0), Description("The minimum value of the trackbar.")]
        public double Minimum { get => slider.Minimum; set { slider.Minimum = value; UpdateLabels(); } }

        [Category("Modern Data"), DefaultValue(100.0), Description("The maximum value of the trackbar.")]
        public double Maximum { get => slider.Maximum; set { slider.Maximum = value; UpdateLabels(); } }

        [Category("Modern Data"), DefaultValue(0.0), Description("The current value of the trackbar.")]
        public double Value { get => slider.Value; set { slider.Value = value; UpdateLabels(); } }

        [Category("Modern Data"), DefaultValue(false), Description("If true, rounds the value to a whole number when dragging or using keys.")]
        public bool IsRoundOfValue
        {
            get => slider.IsRoundOfValue;
            set
            {
                slider.IsRoundOfValue = value;
                slider.Value = slider.Value;
                UpdateLabels();
            }
        }

        [Category("Modern Data"), DefaultValue(""), Description("The unit string to display next to the value (e.g., kPa, ms).")]
        public string Unit
        {
            get => _unit;
            set
            {
                _unit = value ?? string.Empty;
                UpdateLabels();
            }
        }

        [Category("Modern Data"), DefaultValue(true), Description("Shows the conversion formula if unit is kPa")]
        public bool ShowConverSion { get; set; } = true;

        [Browsable(false)]
        public double ConverSionVal { get; private set; } = 0;

        [Category("Modern Data"), DefaultValue(2475.0), Description("Absolute value for kPa calculation.")]
        public double ConversionAbsVal { get; set; } = 2475.0;

        [Category("Modern Data"), DefaultValue(17.0), Description("Division factor for kPa calculation.")]
        public double ConversionDivFact { get; set; } = 17.0;

        [Category("Modern Keyboard"), DefaultValue(1.0), Description("Amount to change when using Arrow Keys.")]
        public double SmallChange { get => slider.SmallChange; set => slider.SmallChange = value; }

        [Category("Modern Keyboard"), DefaultValue(5.0), Description("Amount to change when using Page Up/Page Down.")]
        public double LargeChange { get => slider.LargeChange; set => slider.LargeChange = value; }

        #endregion

        #region PROPERTIES: UI & STYLING

        [Category("Modern Styling"), DefaultValue(ThemeMode.PodargusSpecial), Description("Choose a preset color theme, or select Custom to build your own.")]
        public ThemeMode Theme
        {
            get => _theme;
            set { ApplyTheme(value); }
        }

        [Category("Modern Styling"), DefaultValue(false), Description("Inverts the slider so Maximum is on the Left and Minimum is on the Right.")]
        public bool Inverted
        {
            get => slider.Inverted;
            set
            {
                slider.Inverted = value;
                UpdateLabels();
                slider.Invalidate();
            }
        }

        [Category("Modern Styling - Colors")]
        public Color TrackerGradientStart { get => slider.TrackerGradientStart; set { slider.TrackerGradientStart = value; _theme = ThemeMode.Custom; } }

        [Category("Modern Styling - Colors")]
        public Color TrackerGradientEnd { get => slider.TrackerGradientEnd; set { slider.TrackerGradientEnd = value; _theme = ThemeMode.Custom; } }

        [Category("Modern Styling - Colors")]
        public Color TrackEmptyColor { get => slider.TrackEmptyColor; set { slider.TrackEmptyColor = value; _theme = ThemeMode.Custom; } }

        [Category("Modern Styling - Colors")]
        public Color ThumbColor { get => slider.ThumbColor; set { slider.ThumbColor = value; _theme = ThemeMode.Custom; } }

        [Category("Modern Styling - Colors")]
        public Color ThumbBorderColor { get => slider.ThumbBorderColor; set { slider.ThumbBorderColor = value; _theme = ThemeMode.Custom; } }

        [Category("Modern Styling - Colors")]
        public Color ValueTextColor { get => lblValue.ForeColor; set { lblValue.ForeColor = value; _theme = ThemeMode.Custom; } }

        [Category("Modern Styling - Colors")]
        public Color MinMaxTextColor { get => lblMin.ForeColor; set { lblMin.ForeColor = value; lblMax.ForeColor = value; _theme = ThemeMode.Custom; } }

        #endregion

        public double ConvertkPaToInt(double intParamRegVal, double intPramAbsVal, double intDivisionfac)
        {
            if (Math.Abs(intDivisionfac) < double.Epsilon) return 0; // Prevent divide-by-zero crash
            double CalVal = intParamRegVal - intPramAbsVal;
            double DivVal = CalVal / intDivisionfac;
            return Math.Round(DivVal, 2);
        }

        private void UpdateLabels()
        {
            if (lblMin == null || lblMax == null || lblValue == null || slider == null) return;

            if (slider.Inverted)
            {
                lblMin.Text = Maximum.ToString("0.##");
                lblMax.Text = Minimum.ToString("0.##");
            }
            else
            {
                lblMin.Text = Minimum.ToString("0.##");
                lblMax.Text = Maximum.ToString("0.##");
            }

            ConverSionVal = ConvertkPaToInt(Value, ConversionAbsVal, ConversionDivFact);

            if (string.Equals(_unit, "kPa", StringComparison.OrdinalIgnoreCase) && ShowConverSion)
            {
                lblValue.Text = $"{Value.ToString("0.##")} ({ConverSionVal} {_unit})";
            }
            else if (!string.IsNullOrEmpty(_unit))
            {
                lblValue.Text = $"{Value.ToString("0.##")} {_unit}".Trim();
            }
            else
            {
                lblValue.Text = Value.ToString("0.##");
            }
        }

        private void ApplyTheme(ThemeMode theme)
        {
            _theme = theme;
            if (theme == ThemeMode.Custom) return;

            // Apply directly to underlying elements so _theme does not reset to ThemeMode.Custom
            switch (theme)
            {
                case ThemeMode.PodargusSpecial:
                    slider.TrackerGradientStart = Color.FromArgb(218, 37, 29);
                    slider.TrackerGradientEnd = Color.FromArgb(255, 87, 34);
                    slider.TrackEmptyColor = Color.FromArgb(220, 220, 225);
                    slider.ThumbColor = Color.White;
                    slider.ThumbBorderColor = Color.FromArgb(218, 37, 29);
                    lblValue.ForeColor = Color.FromArgb(40, 40, 40);
                    lblMin.ForeColor = lblMax.ForeColor = Color.Gray;
                    break;
                case ThemeMode.DarkMode:
                    slider.TrackerGradientStart = Color.FromArgb(64, 153, 255);
                    slider.TrackerGradientEnd = Color.FromArgb(0, 212, 255);
                    slider.TrackEmptyColor = Color.FromArgb(50, 50, 50);
                    slider.ThumbColor = Color.FromArgb(30, 30, 30);
                    slider.ThumbBorderColor = Color.FromArgb(0, 212, 255);
                    lblValue.ForeColor = Color.White;
                    lblMin.ForeColor = lblMax.ForeColor = Color.Silver;
                    break;
                case ThemeMode.LightMode:
                    slider.TrackerGradientStart = Color.FromArgb(100, 100, 100);
                    slider.TrackerGradientEnd = Color.FromArgb(150, 150, 150);
                    slider.TrackEmptyColor = Color.FromArgb(230, 230, 230);
                    slider.ThumbColor = Color.White;
                    slider.ThumbBorderColor = Color.FromArgb(100, 100, 100);
                    lblValue.ForeColor = Color.Black;
                    lblMin.ForeColor = lblMax.ForeColor = Color.DimGray;
                    break;
                case ThemeMode.NeonBlue:
                    slider.TrackerGradientStart = Color.FromArgb(0, 242, 254);
                    slider.TrackerGradientEnd = Color.FromArgb(79, 172, 254);
                    slider.TrackEmptyColor = Color.FromArgb(30, 40, 50);
                    slider.ThumbColor = Color.White;
                    slider.ThumbBorderColor = Color.FromArgb(0, 242, 254);
                    lblValue.ForeColor = Color.FromArgb(0, 242, 254);
                    lblMin.ForeColor = lblMax.ForeColor = Color.LightSteelBlue;
                    break;
                case ThemeMode.EmeraldGreen:
                    slider.TrackerGradientStart = Color.FromArgb(17, 153, 142);
                    slider.TrackerGradientEnd = Color.FromArgb(56, 239, 125);
                    slider.TrackEmptyColor = Color.FromArgb(220, 235, 225);
                    slider.ThumbColor = Color.White;
                    slider.ThumbBorderColor = Color.FromArgb(17, 153, 142);
                    lblValue.ForeColor = Color.FromArgb(20, 100, 80);
                    lblMin.ForeColor = lblMax.ForeColor = Color.Gray;
                    break;
            }
            slider.Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                lblValue?.Font?.Dispose();
                lblMin?.Font?.Dispose();
                lblMax?.Font?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
