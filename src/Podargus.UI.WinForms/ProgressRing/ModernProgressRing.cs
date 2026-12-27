using Podargus.UI.WinForms.Core.Animation;
using Podargus.UI.WinForms.Core.Design;
using Podargus.UI.WinForms.Core.Rendering;
using Podargus.UI.WinForms.ProgressRing.Enums;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

using CoreDesignStyle = Podargus.UI.WinForms.Core.Theming.DesignStyle;
using CoreThemeMode = Podargus.UI.WinForms.Core.Theming.ThemeMode;
using DesignTokens = Podargus.UI.WinForms.Core.Theming.DesignTokens;
using GlobalThemeManager = Podargus.UI.WinForms.Theming.ThemeManager;
using GlobalThemeMode = Podargus.UI.WinForms.Theming.ThemeMode;
using ThemeTokenResolver = Podargus.UI.WinForms.Core.Theming.ThemeTokenResolver;

namespace Podargus.UI.WinForms.ProgressRing
{
    [DebuggerStepThrough]
    [DefaultEvent("ValueChanged")]
    [DefaultProperty("Value")]
    [ToolboxItem(true)]
    [Description("An ultra-smooth, anti-aliased circular progress bar and loading spinner.")]
    public partial class ModernProgressRing : Control
    {
        private const float ValueAnimationDurationMs = 240f;

        private static readonly object ValueAnimationKey = new object();
        private static readonly object IndeterminateTickerKey = new object();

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
        private bool _themeModeExplicitlySet;
        private bool _themeEventsSubscribed;
        private ProgressStyle _controlStyle = ProgressStyle.DashboardPremium;

        // Indeterminate spinner state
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

                    if (_animated && !IsIndeterminate && !DesignTime.IsDesignMode(this) && IsHandleCreated && Visible)
                    {
                        StartValueAnimation();
                    }
                    else
                    {
                        AnimationScheduler.Cancel(this, ValueAnimationKey);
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
                if (_isIndeterminate == value) return;
                _isIndeterminate = value;
                if (_isIndeterminate)
                {
                    StartIndeterminateIfReady();
                }
                else
                {
                    StopIndeterminate();
                    if (!_animated)
                    {
                        AnimationScheduler.Cancel(this, ValueAnimationKey);
                        _value = _targetValue;
                    }
                    else
                    {
                        StartValueAnimationIfReady();
                    }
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
                    AnimationScheduler.Cancel(this, ValueAnimationKey);
                    _value = _targetValue;
                    Invalidate();
                }
                else if (_animated && !_isIndeterminate)
                {
                    StartValueAnimationIfReady();
                }
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            SubscribeThemeEvents();
            if (!DesignTime.IsDesignMode(this) && Visible &&
                (_isIndeterminate || (_animated && Math.Abs(_value - _targetValue) > 0.01)))
            {
                StartAnimationsIfReady();
            }
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            base.OnHandleDestroyed(e);
            UnsubscribeThemeEvents();
            StopIndeterminate();
            AnimationScheduler.Cancel(this, ValueAnimationKey);
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (!Visible || !IsHandleCreated)
            {
                StopIndeterminate();
                AnimationScheduler.Cancel(this, ValueAnimationKey);
                return;
            }
            if (!DesignTime.IsDesignMode(this) &&
                (_isIndeterminate || (_animated && Math.Abs(_value - _targetValue) > 0.01)))
            {
                StartAnimationsIfReady();
            }
        }

        [Category("Modern Progress - Styling"), DefaultValue(ThemeMode.Dark), Description("Select Dark or Light theme mode.")]
        public ThemeMode ThemeMode
        {
            get => _themeMode;
            set
            {
                _themeMode = value;
                _themeModeExplicitlySet = true;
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

        #region THEME & STYLE RESOLUTION

        private void SubscribeThemeEvents()
        {
            if (_themeEventsSubscribed) return;
            GlobalThemeManager.Instance.PropertyChanged += ThemeManager_PropertyChanged;
            _themeEventsSubscribed = true;
        }

        private void UnsubscribeThemeEvents()
        {
            if (!_themeEventsSubscribed) return;
            GlobalThemeManager.Instance.PropertyChanged -= ThemeManager_PropertyChanged;
            _themeEventsSubscribed = false;
        }

        private void ThemeManager_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (_themeModeExplicitlySet) return;
            if (e.PropertyName == nameof(GlobalThemeManager.CurrentMode) ||
                e.PropertyName == nameof(GlobalThemeManager.CurrentPalette))
            {
                Invalidate();
            }
        }

        private DesignTokens GetTokens()
        {
            CoreDesignStyle style = _controlStyle switch
            {
                ProgressStyle.FluentGlass => CoreDesignStyle.FluentGlass,
                ProgressStyle.MaterialFlat => CoreDesignStyle.MaterialFlat,
                ProgressStyle.SoftNeumorphic => CoreDesignStyle.SoftNeumorphic,
                ProgressStyle.Cyberpunk => CoreDesignStyle.Cyberpunk,
                _ => CoreDesignStyle.DashboardPremium
            };

            CoreThemeMode theme;
            if (_themeModeExplicitlySet)
            {
                theme = _themeMode == ThemeMode.Light ? CoreThemeMode.Light : CoreThemeMode.Dark;
            }
            else
            {
                var globalMode = GlobalThemeManager.Instance.CurrentMode;
                if (globalMode == GlobalThemeMode.Dark) theme = CoreThemeMode.Dark;
                else if (globalMode == GlobalThemeMode.Light) theme = CoreThemeMode.Light;
                else theme = _themeMode == ThemeMode.Light ? CoreThemeMode.Light : CoreThemeMode.Dark;
            }

            return ThemeTokenResolver.Resolve(theme, style);
        }

        #endregion

        #region ANIMATION

        private void StartAnimationsIfReady()
        {
            if (!IsHandleCreated || !Visible || DesignTime.IsDesignMode(this)) return;
            if (_isIndeterminate)
            {
                StartIndeterminateIfReady();
            }
            else if (_animated && Math.Abs(_value - _targetValue) > 0.01)
            {
                StartValueAnimationIfReady();
            }
        }

        private void StartValueAnimationIfReady()
        {
            if (!_animated || _isIndeterminate || !IsHandleCreated || !Visible || DesignTime.IsDesignMode(this)) return;
            if (Math.Abs(_value - _targetValue) <= 0.01) return;
            if (AnimationScheduler.IsAnimating(this, ValueAnimationKey)) return;
            StartValueAnimation();
        }

        private void StartValueAnimation()
        {
            AnimationScheduler.Cancel(this, ValueAnimationKey);
            double from = _value;
            double to = _targetValue;
            double delta = to - from;
            AnimationScheduler.Animate(
                this,
                ValueAnimationKey,
                0f,
                1f,
                TimeSpan.FromMilliseconds(ValueAnimationDurationMs),
                progress =>
                {
                    _value = from + delta * progress;
                    Invalidate();
                },
                () =>
                {
                    _value = to;
                    Invalidate();
                });
        }

        private void StartIndeterminateIfReady()
        {
            if (!IsHandleCreated || !Visible || DesignTime.IsDesignMode(this)) return;
            if (AnimationScheduler.IsAnimating(this, IndeterminateTickerKey)) return;
            AnimationScheduler.StartTicker(this, IndeterminateTickerKey, OnIndeterminateTick);
        }

        private void StopIndeterminate()
        {
            AnimationScheduler.StopTicker(this, IndeterminateTickerKey);
        }

        private void OnIndeterminateTick(TimeSpan elapsed)
        {
            double frames = Math.Min(elapsed.TotalMilliseconds, 100.0) / 16.0;
            if (frames <= 0) return;

            _indeterminateAngle = (float)((_indeterminateAngle + 8.0 * frames) % 360.0);

            float sweepDelta = (float)(4.0 * frames);
            if (_indeterminateGrowing)
            {
                _indeterminateSweep += sweepDelta;
                if (_indeterminateSweep >= 260f)
                {
                    _indeterminateSweep = 260f;
                    _indeterminateGrowing = false;
                }
            }
            else
            {
                _indeterminateSweep -= sweepDelta;
                if (_indeterminateSweep <= 40f)
                {
                    _indeterminateSweep = 40f;
                    _indeterminateGrowing = true;
                }
            }

            Invalidate();
        }

        #endregion

        #region GDI+ CUSTOM PAINTING

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            GraphicsQuality.Prepare(g);

            // Compute bounds defensively
            float offset = _ringThickness / 2f + 1f;
            float diameter = Math.Min(Width, Height) - (offset * 2f);

            if (diameter <= 0) return;

            var progress = GetTokens().Progress;

            float x = (Width - diameter) / 2f;
            float y = (Height - diameter) / 2f;
            RectangleF arcRect = new RectangleF(x, y, diameter, diameter);

            // 1. Draw Inactive Background Track
            using (Pen trackPen = new Pen(progress.TrackColor, _ringThickness))
            {
                g.DrawArc(trackPen, arcRect, 0, 360);
            }

            // 2. Draw Active Progress Arc
            if (_isIndeterminate)
            {
                // Rotating Loading Spinner
                using (Pen spinnerPen = new Pen(progress.StartColor, _ringThickness))
                {
                    spinnerPen.StartCap = progress.Cap;
                    spinnerPen.EndCap = progress.Cap;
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
                    using (Pen progressPen = new Pen(progress.StartColor, _ringThickness))
                    {
                        progressPen.StartCap = progress.Cap;
                        progressPen.EndCap = progress.Cap;

                        // Create dual-tone gradient brush if styling requires it
                        if (progress.StartColor != progress.EndColor)
                        {
                            using (LinearGradientBrush gradientBrush = new LinearGradientBrush(
                                arcRect, progress.StartColor, progress.EndColor, LinearGradientMode.ForwardDiagonal))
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

                using (SolidBrush textBrush = new SolidBrush(progress.TextColor))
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
                AnimationScheduler.CancelAll(this);
                UnsubscribeThemeEvents();
                Font?.Dispose();
            }
            base.Dispose(disposing);
        }

        #endregion
    }
}
