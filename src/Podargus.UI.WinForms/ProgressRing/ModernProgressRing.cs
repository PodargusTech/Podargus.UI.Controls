using Podargus.UI.WinForms.ProgressRing.Enums;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace Podargus.UI.WinForms.ProgressRing
{
    [DebuggerStepThrough]
    [DefaultEvent("ValueChanged")]
    [DefaultProperty("Value")]
    [ToolboxItem(true)]
    [Description("An ultra-smooth, anti-aliased circular progress bar and loading spinner.")]
    public partial class ModernProgressRing : Control
    {
        #region PRIVATE FIELDS

        private double _minimum = 0.0;
        private double _maximum = 100.0;
        private double _value = 0.0;
        private double _targetValue = 0.0;

        private float _ringThickness = 10f;
        private float _startAngle = -90f; // 12 o'clock default
        private bool _isIndeterminate = false;
        private bool _animated = true;
        private bool _showPercentage = true;
        private string _customText = string.Empty;

        private ThemeMode _themeMode = ThemeMode.Dark;
        private ProgressStyle _controlStyle = ProgressStyle.DashboardPremium;

        // Color Tokens
        private Color _trackColor;
        private Color _progressColor;
        private Color _progressEndColor;
        private Color _textColor;
        private LineCap _ringCap = LineCap.Round;

        // Animation Timers
        private readonly Timer _animationTimer;
        private float _indeterminateAngle = 0f;
        private float _indeterminateSweep = 45f;
        private bool _indeterminateGrowing = true;

        #endregion

        #region EVENTS

        public event EventHandler? ValueChanged;

        #endregion

        #region CONSTRUCTOR

        public ModernProgressRing()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.SupportsTransparentBackColor |
                     ControlStyles.ResizeRedraw, true);

            this.BackColor = Color.Transparent;
            this.Size = new Size(130, 130);
            this.Font = new Font("Segoe UI Variable Display", 14f, FontStyle.Bold);

            _animationTimer = new Timer { Interval = 16 }; // ~60 FPS
            _animationTimer.Tick += AnimationTimer_Tick;

            ApplyThemeAndStyle();
            this.Invalidate();
        }

        #endregion

        #region PUBLIC PROPERTIES: DATA

        [Category("Modern Progress - Data"), DefaultValue(0.0), Description("The minimum progress threshold.")]
        public double Minimum
        {
            get => _minimum;
            set
            {
                _minimum = value;
                if (_minimum > _maximum) _maximum = _minimum;
                Value = _value;
                Invalidate();
            }
        }

        [Category("Modern Progress - Data"), DefaultValue(100.0), Description("The maximum progress threshold.")]
        public double Maximum
        {
            get => _maximum;
            set
            {
                _maximum = value;
                if (_maximum < _minimum) _minimum = _maximum;
                Value = _value;
                Invalidate();
            }
        }

        [Category("Modern Progress - Data"), DefaultValue(0.0), Description("The current progress value.")]
        public double Value
        {
            get => _value;
            set
            {
                double clamped = Math.Max(_minimum, Math.Min(_maximum, value));

                if (Math.Abs(_value - clamped) > double.Epsilon)
                {
                    _targetValue = clamped;

                    if (_animated && !IsIndeterminate && !DesignMode && IsHandleCreated && Visible)
                    {
                        _animationTimer.Start();
                    }
                    else
                    {
                        _value = clamped;
                        Invalidate();
                    }

                    ValueChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        #endregion

        #region PUBLIC PROPERTIES: BEHAVIOR & APPEARANCE

        [Category("Modern Progress - Behavior"), DefaultValue(false), Description("If true, turns the ring into an infinite loading spinner.")]
        public bool IsIndeterminate
        {
            get => _isIndeterminate;
            set
            {
                _isIndeterminate = value;
                if (_isIndeterminate)
                {
                    if (!DesignMode && IsHandleCreated && Visible) _animationTimer.Start();
                }
                else if (!_animated || Math.Abs(_value - _targetValue) < 0.1 || !Visible)
                {
                    _animationTimer.Stop();
                }
                Invalidate();
            }
        }

        [Category("Modern Progress - Behavior"), DefaultValue(true), Description("Smoothly animates progress value transitions.")]
        public bool Animated
        {
            get => _animated;
            set
            {
                _animated = value;
                if (!_animated && !_isIndeterminate)
                {
                    _animationTimer.Stop();
                    _value = _targetValue;
                    Invalidate();
                }
                else if (_animated && !_isIndeterminate && IsHandleCreated && Visible && !DesignMode && Math.Abs(_value - _targetValue) > 0.01)
                {
                    _animationTimer.Start();
                }
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (!DesignMode && Visible && (_isIndeterminate || (_animated && Math.Abs(_value - _targetValue) > 0.01)))
                _animationTimer.Start();
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (!Visible || !IsHandleCreated)
            {
                _animationTimer.Stop();
                return;
            }
            if (!DesignMode && (_isIndeterminate || (_animated && Math.Abs(_value - _targetValue) > 0.01)))
                _animationTimer.Start();
        }

        [Category("Modern Progress - Styling"), DefaultValue(ThemeMode.Dark), Description("Select Dark or Light theme mode.")]
        public ThemeMode ThemeMode
        {
            get => _themeMode;
            set
            {
                _themeMode = value;
                ApplyThemeAndStyle();
                Invalidate();
            }
        }

        [Category("Modern Progress - Styling"), DefaultValue(ProgressStyle.DashboardPremium), Description("Select from the 5 official Podargus visual design styles.")]
        public ProgressStyle ControlStyle
        {
            get => _controlStyle;
            set
            {
                _controlStyle = value;
                ApplyThemeAndStyle();
                Invalidate();
            }
        }

        [Category("Modern Progress - Styling"), DefaultValue(10f), Description("The thickness of the circular progress track in pixels.")]
        public float RingThickness
        {
            get => _ringThickness;
            set
            {
                _ringThickness = Math.Max(2f, Math.Min(40f, value));
                Invalidate();
            }
        }

        [Category("Modern Progress - Styling"), DefaultValue(-90f), Description("Starting angle in degrees (-90 is 12 o'clock).")]
        public float StartAngle
        {
            get => _startAngle;
            set
            {
                _startAngle = value;
                Invalidate();
            }
        }

        [Category("Modern Progress - Text"), DefaultValue(true), Description("Shows the center progress percentage or custom text.")]
        public bool ShowPercentage
        {
            get => _showPercentage;
            set
            {
                _showPercentage = value;
                Invalidate();
            }
        }

        [Category("Modern Progress - Text"), DefaultValue(""), Description("Optional custom text to display in the center instead of percentage.")]
        public string CustomText
        {
            get => _customText;
            set
            {
                _customText = value ?? string.Empty;
                Invalidate();
            }
        }

        #endregion

        #region THEME & STYLE MATRIX APPLICATION

        private void ApplyThemeAndStyle()
        {
            bool isDark = _themeMode == ThemeMode.Dark;

            switch (_controlStyle)
            {
                case ProgressStyle.DashboardPremium:
                    _trackColor = isDark ? Color.FromArgb(32, 36, 48) : Color.FromArgb(226, 232, 240);
                    _progressColor = Color.FromArgb(0, 120, 212);
                    _progressEndColor = Color.FromArgb(0, 220, 255);
                    _textColor = isDark ? Color.FromArgb(240, 244, 250) : Color.FromArgb(30, 35, 45);
                    _ringCap = LineCap.Round;
                    break;

                case ProgressStyle.FluentGlass:
                    _trackColor = isDark ? Color.FromArgb(40, 45, 60) : Color.FromArgb(235, 240, 248);
                    _progressColor = Color.FromArgb(0, 240, 255);
                    _progressEndColor = Color.FromArgb(120, 100, 255);
                    _textColor = isDark ? Color.White : Color.FromArgb(20, 25, 35);
                    _ringCap = LineCap.Round;
                    break;

                case ProgressStyle.MaterialFlat:
                    _trackColor = isDark ? Color.FromArgb(25, 25, 25) : Color.FromArgb(230, 230, 230);
                    _progressColor = Color.FromArgb(98, 0, 238);
                    _progressEndColor = Color.FromArgb(98, 0, 238); // Monochromatic flat
                    _textColor = isDark ? Color.White : Color.FromArgb(30, 30, 30);
                    _ringCap = LineCap.Flat;
                    break;

                case ProgressStyle.SoftNeumorphic:
                    _trackColor = isDark ? Color.FromArgb(35, 40, 52) : Color.FromArgb(220, 226, 235);
                    _progressColor = Color.FromArgb(255, 87, 34);
                    _progressEndColor = Color.FromArgb(255, 171, 64);
                    _textColor = isDark ? Color.FromArgb(230, 235, 245) : Color.FromArgb(45, 55, 65);
                    _ringCap = LineCap.Round;
                    break;

                case ProgressStyle.Cyberpunk:
                    _trackColor = Color.FromArgb(16, 18, 22);
                    _progressColor = Color.FromArgb(0, 255, 204);
                    _progressEndColor = Color.FromArgb(0, 255, 204);
                    _textColor = Color.FromArgb(0, 255, 204);
                    _ringCap = LineCap.Flat; // Sharp industrial ends
                    break;
            }
        }

        #endregion

        #region ANIMATION TICK

        private void AnimationTimer_Tick(object? sender, EventArgs e)
        {
            bool needsRedraw = false;

            // 1. Handle Indeterminate Spinner Rotation
            if (_isIndeterminate)
            {
                _indeterminateAngle = (_indeterminateAngle + 8f) % 360f;

                if (_indeterminateGrowing)
                {
                    _indeterminateSweep += 4f;
                    if (_indeterminateSweep >= 260f) _indeterminateGrowing = false;
                }
                else
                {
                    _indeterminateSweep -= 4f;
                    if (_indeterminateSweep <= 40f) _indeterminateGrowing = true;
                }

                needsRedraw = true;
            }
            // 2. Handle Determinate Smooth Value Interpolation
            else if (Math.Abs(_value - _targetValue) > 0.01)
            {
                double step = (_targetValue - _value) * 0.15; // Smooth ease-out
                if (Math.Abs(step) < 0.05) step = Math.Sign(_targetValue - _value) * 0.05;

                _value += step;

                if (Math.Abs(_value - _targetValue) < 0.05)
                {
                    _value = _targetValue;
                    _animationTimer.Stop();
                }

                needsRedraw = true;
            }
            else
            {
                _animationTimer.Stop();
            }

            if (needsRedraw) Invalidate();
        }

        #endregion

        #region GDI+ CUSTOM PAINTING

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            // Compute bounds defensively
            float offset = _ringThickness / 2f + 1f;
            float diameter = Math.Min(Width, Height) - (offset * 2f);

            if (diameter <= 0) return;

            float x = (Width - diameter) / 2f;
            float y = (Height - diameter) / 2f;
            RectangleF arcRect = new RectangleF(x, y, diameter, diameter);

            // 1. Draw Inactive Background Track
            using (Pen trackPen = new Pen(_trackColor, _ringThickness))
            {
                g.DrawArc(trackPen, arcRect, 0, 360);
            }

            // 2. Draw Active Progress Arc
            if (_isIndeterminate)
            {
                // Rotating Loading Spinner
                using (Pen spinnerPen = new Pen(_progressColor, _ringThickness))
                {
                    spinnerPen.StartCap = _ringCap;
                    spinnerPen.EndCap = _ringCap;
                    g.DrawArc(spinnerPen, arcRect, _indeterminateAngle, _indeterminateSweep);
                }
            }
            else
            {
                // Determinate Percentage Arc
                double range = _maximum - _minimum;
                float sweepAngle = range > 0 ? (float)((_value - _minimum) / range * 360f) : 0f;
                sweepAngle = Math.Max(0f, Math.Min(360f, sweepAngle));

                if (sweepAngle > 0.5f)
                {
                    using (Pen progressPen = new Pen(_progressColor, _ringThickness))
                    {
                        progressPen.StartCap = _ringCap;
                        progressPen.EndCap = _ringCap;

                        // Create dual-tone gradient brush if styling requires it
                        if (_progressColor != _progressEndColor)
                        {
                            using (LinearGradientBrush gradientBrush = new LinearGradientBrush(
                                arcRect, _progressColor, _progressEndColor, LinearGradientMode.ForwardDiagonal))
                            {
                                progressPen.Brush = gradientBrush;
                                g.DrawArc(progressPen, arcRect, _startAngle, sweepAngle);
                            }
                        }
                        else
                        {
                            g.DrawArc(progressPen, arcRect, _startAngle, sweepAngle);
                        }
                    }
                }
            }

            // 3. Draw Center Information Text (if enabled and not indeterminate)
            if (_showPercentage && !_isIndeterminate)
            {
                string displayString = !string.IsNullOrEmpty(_customText)
                    ? _customText
                    : $"{Math.Round(_value)}%";

                using (SolidBrush textBrush = new SolidBrush(_textColor))
                using (StringFormat sf = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                })
                {
                    // Center within circle interior
                    RectangleF textRect = new RectangleF(x, y, diameter, diameter);
                    g.DrawString(displayString, this.Font, textBrush, textRect, sf);
                }
            }
        }

        #endregion

        #region DISPOSAL

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _animationTimer?.Stop();
                _animationTimer?.Dispose();
                Font?.Dispose();
            }
            base.Dispose(disposing);
        }

        #endregion
    }
}
