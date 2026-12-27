using Podargus.UI.WinForms.Core.Animation;
using Podargus.UI.WinForms.Core.Design;
using Podargus.UI.WinForms.Core.Interaction;
using Podargus.UI.WinForms.Core.Rendering;
using Podargus.UI.WinForms.Toggle.Enums;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

using CoreDesignStyle = Podargus.UI.WinForms.Core.Theming.DesignStyle;
using CoreThemeMode = Podargus.UI.WinForms.Core.Theming.ThemeMode;
using DesignTokens = Podargus.UI.WinForms.Core.Theming.DesignTokens;
using ThemeTokenResolver = Podargus.UI.WinForms.Core.Theming.ThemeTokenResolver;
using GlobalThemeManager = Podargus.UI.WinForms.Theming.ThemeManager;
using GlobalThemeMode = Podargus.UI.WinForms.Theming.ThemeMode;

namespace Podargus.UI.WinForms.Toggle
{
    [DebuggerStepThrough]
    [ToolboxItem(true)]
    [DefaultEvent("CheckedChanged")]
    [DefaultProperty("Checked")]
    [Description("An animated, hardware-accelerated toggle switch replacement for CheckBox.")]
    public partial class ModernToggle : CheckBox
    {
        private static readonly object AnimationKey = new object();

        private ThemeMode _themeMode = ThemeMode.Dark;
        private bool _themeModeExplicitlySet;
        private ToggleStyle _controlStyle = ToggleStyle.DashboardPremium;
        private float _animValue = 0f;
        private readonly ControlStateTracker _state = new ControlStateTracker();
        private bool _themeEventsSubscribed;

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

            _state.StateChanged += (s, e) => Invalidate();
            _animValue = Checked ? 1f : 0f;
        }

        #region PROPERTIES

        [Category("Modern Appearance")]
        [DefaultValue(ThemeMode.Dark)]
        public ThemeMode Theme
        {
            get => _themeMode;
            set
            {
                _themeMode = value;
                _themeModeExplicitlySet = true;
                Invalidate();
            }
        }

        [Category("Modern Appearance")]
        [DefaultValue(ToggleStyle.DashboardPremium)]
        [Description("Set to 'Custom' to unlock full manual color overrides.")]
        public ToggleStyle Style
        {
            get => _controlStyle;
            set { _controlStyle = value; Invalidate(); }
        }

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
            float target = Checked ? 1f : 0f;
            if (DesignTime.IsDesignMode(this) || !IsHandleCreated)
            {
                AnimationScheduler.Cancel(this, AnimationKey);
                _animValue = target;
                Invalidate();
                return;
            }

            var tokens = GetTokens();
            AnimationScheduler.Cancel(this, AnimationKey);
            AnimationScheduler.Animate(
                this,
                AnimationKey,
                _animValue,
                target,
                TimeSpan.FromMilliseconds(tokens.AnimationDurationMs),
                value =>
                {
                    _animValue = value;
                    Invalidate();
                });
        }

        protected override void OnMouseEnter(EventArgs eventargs)
        {
            base.OnMouseEnter(eventargs);
            if (Enabled) _state.SetHovered(true);
        }

        protected override void OnMouseLeave(EventArgs eventargs)
        {
            base.OnMouseLeave(eventargs);
            _state.ResetTransient();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (Enabled) _state.SetPressed(e.Button == MouseButtons.Left);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _state.SetPressed(false);
        }

        protected override void OnMouseCaptureChanged(EventArgs e)
        {
            base.OnMouseCaptureChanged(e);
            if (!Capture) _state.SetPressed(false);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            _state.SetEnabled(Enabled);
            if (!Enabled) _state.ResetTransient();
            Invalidate();
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            _state.SetFocused(true);
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            _state.SetFocused(false);
            _state.SetPressed(false);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            SubscribeThemeEvents();
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            base.OnHandleDestroyed(e);
            UnsubscribeThemeEvents();
        }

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

        private CoreThemeMode GetEffectiveTheme()
        {
            if (_themeModeExplicitlySet)
                return _themeMode == ThemeMode.Dark ? CoreThemeMode.Dark : CoreThemeMode.Light;

            var globalMode = GlobalThemeManager.Instance.CurrentMode;
            if (globalMode == GlobalThemeMode.Dark) return CoreThemeMode.Dark;
            if (globalMode == GlobalThemeMode.Light) return CoreThemeMode.Light;
            return _themeMode == ThemeMode.Dark ? CoreThemeMode.Dark : CoreThemeMode.Light;
        }

        private DesignTokens GetTokens()
        {
            CoreDesignStyle style = _controlStyle switch
            {
                ToggleStyle.FluentGlass => CoreDesignStyle.FluentGlass,
                ToggleStyle.MaterialFlat => CoreDesignStyle.MaterialFlat,
                ToggleStyle.SoftNeumorphic => CoreDesignStyle.SoftNeumorphic,
                ToggleStyle.Cyberpunk => CoreDesignStyle.Cyberpunk,
                ToggleStyle.Custom => CoreDesignStyle.Custom,
                _ => CoreDesignStyle.DashboardPremium
            };
            return ThemeTokenResolver.Resolve(GetEffectiveTheme(), style);
        }

        #endregion

        #region PAINTING

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            GraphicsQuality.Prepare(g);
            g.Clear(Parent?.BackColor ?? Color.Transparent);

            int trackHeight = Height - 3;
            int trackWidth = Width - 3;
            if (trackHeight <= 0 || trackWidth <= 0) return;

            var tokens = GetTokens();
            bool custom = _controlStyle == ToggleStyle.Custom;
            bool cyberpunk = _controlStyle == ToggleStyle.Cyberpunk;

            Color accent = custom ? _customOnColor : tokens.Primary;
            Color trackOff = custom ? _customOffColor : tokens.TrackOff;
            Color thumbColor = custom
                ? _customThumbColor
                : cyberpunk && !Checked ? Color.FromArgb(80, 80, 90) : tokens.Thumb;

            if (!Enabled)
            {
                accent = ColorUtilities.Blend(accent, tokens.SurfaceDisabled, 0.55f);
                trackOff = ColorUtilities.Blend(trackOff, tokens.SurfaceDisabled, 0.55f);
                thumbColor = ColorUtilities.Blend(thumbColor, tokens.SurfaceDisabled, 0.55f);
            }
            else if (_state.Hovered)
            {
                trackOff = custom
                    ? ColorUtilities.Blend(trackOff, accent, 0.18f)
                    : tokens.TrackOffHover;
            }

            int thumbSize = trackHeight - 4;
            int radius = cyberpunk ? 0 : trackHeight / 2;
            Rectangle trackRect = new Rectangle(1, 1, trackWidth, trackHeight);
            Color currentColor = ColorUtilities.Blend(trackOff, accent, _animValue);

            using (var trackPath = GraphicsPathFactory.CreateRoundedRectangle(trackRect, radius))
            {
                using (var trackBrush = new SolidBrush(currentColor))
                    g.FillPath(trackBrush, trackPath);

                if (cyberpunk)
                {
                    using (var glowPen = new Pen(ColorUtilities.WithAlpha(tokens.Primary, (int)(120 * _animValue)), 2))
                        g.DrawPath(glowPen, trackPath);
                }
                else if (Enabled && _state.Hovered)
                {
                    using (var hoverPen = new Pen(ColorUtilities.WithAlpha(tokens.Primary, 70), 2))
                        g.DrawPath(hoverPen, trackPath);
                }

                if (Enabled && _state.Focused)
                {
                    using (var focusPath = GraphicsPathFactory.CreateRoundedRectangle(
                        new Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1)),
                        radius + 1))
                    using (var focusPen = new Pen(ColorUtilities.WithAlpha(tokens.FocusRing, 190), 2f))
                    {
                        g.DrawPath(focusPen, focusPath);
                    }
                }
            }

            float thumbOffX = 3;
            float thumbOnX = trackWidth - thumbSize - 1;
            float currentThumbX = thumbOffX + ((thumbOnX - thumbOffX) * _animValue);
            RectangleF thumbRect = new RectangleF(currentThumbX, 3, thumbSize, thumbSize);

            using (var thumbPath = GraphicsPathFactory.CreateRoundedRectangle(
                Rectangle.Round(thumbRect),
                radius == 0 ? 0 : thumbSize / 2))
            using (var thumbBrush = new SolidBrush(thumbColor))
            {
                if (!cyberpunk)
                {
                    using (var shadowBrush = new SolidBrush(Color.FromArgb(35, 0, 0, 0)))
                        g.FillEllipse(shadowBrush, thumbRect.X + 1, thumbRect.Y + 2, thumbSize, thumbSize);
                }
                g.FillPath(thumbBrush, thumbPath);
            }
        }

        #endregion

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                AnimationScheduler.CancelAll(this);
                UnsubscribeThemeEvents();
            }
            base.Dispose(disposing);
        }
    }
}
