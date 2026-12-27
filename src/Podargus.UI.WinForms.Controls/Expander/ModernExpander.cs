using Podargus.UI.WinForms.Core.Animation;
using Podargus.UI.WinForms.Core.Design;
using Podargus.UI.WinForms.Core.Interaction;
using Podargus.UI.WinForms.Core.Rendering;
using Podargus.UI.WinForms.Expander.Enums;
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
        private static readonly object AnimationKey = new object();

        // ---------- State ----------
        private ThemeMode _themeMode = ThemeMode.Dark;
        private bool _themeModeExplicitlySet;
        private ExpanderStyle _controlStyle = ExpanderStyle.DashboardPremium;

        private string _primaryText = "Heading";
        private string _secondaryText = "Subtitle";
        private int _headerHeight = 45;
        private int _expandedHeight = 200;
        private int _borderRadius = 6;
        private int _animationDuration = 250;

        private bool _isExpanded = true;

        private readonly ControlStateTracker _state = new ControlStateTracker();
        private bool _themeEventsSubscribed;

        // ---------- Brand & Custom palette ----------
        private Color _accentColor = Color.FromArgb(0, 240, 255); // #00F0FF

        private Color _customBackColor = Color.FromArgb(24, 24, 30);
        private Color _customHeaderHoverColor = Color.FromArgb(32, 32, 40);
        private Color _customBorderColor = Color.FromArgb(50, 55, 65);
        private Color _customPrimaryTextColor = Color.FromArgb(240, 240, 240);
        private Color _customSecondaryTextColor = Color.FromArgb(140, 145, 160);

        // ---------- Animation ----------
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

            _state.StateChanged += (_, _) => Invalidate();
            ApplyStyleOverrides();
        }

        #region WIN32: Flicker Eradication
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000; // WS_EX_COMPOSITED - double-buffers the entire child tree
                cp.Style |= 0x02000000;   // WS_CLIPCHILDREN  - parent never paints over children
                return cp;
            }
        }
        #endregion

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
                if (_isExpanded && !DesignTime.IsDesignMode(this)) Height = _expandedHeight;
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

                if (DesignTime.IsDesignMode(this) || !IsHandleCreated)
                {
                    // Designer surface or InitializeComponent: snap instantly, never animate.
                    AnimationScheduler.Cancel(this, AnimationKey);
                    _animProgress = _isExpanded ? 1f : 0f;
                    Height = _isExpanded ? _expandedHeight : _headerHeight;
                    Invalidate();
                }
                else
                {
                    float target = _isExpanded ? 1f : 0f;
                    AnimationScheduler.Cancel(this, AnimationKey);
                    AnimationScheduler.Animate(
                        this,
                        AnimationKey,
                        _animProgress,
                        target,
                        TimeSpan.FromMilliseconds(_animationDuration),
                        value =>
                        {
                            _animProgress = value;
                            Height = _headerHeight + (int)Math.Round((_expandedHeight - _headerHeight) * _animProgress);
                            Invalidate();
                        },
                        () =>
                        {
                            _animProgress = target;
                            Height = _isExpanded ? _expandedHeight : _headerHeight;
                            Invalidate();
                        });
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
            Cursor = hoverHeader ? Cursors.Hand : Cursors.Default;
            _state.SetHovered(hoverHeader);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            Cursor = Cursors.Default;
            _state.ResetTransient();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left && e.Y <= _headerHeight)
            {
                if (DesignTime.IsDesignMode(this) && _isExpanded) _expandedHeight = Height;
                IsExpanded = !IsExpanded;
            }
        }

        /// <inheritdoc />
        protected override bool IsInputKey(Keys keyData)
        {
            // Claim Enter/Space so they toggle the expander instead of being filtered out.
            return KeyboardInput.IsActivationKey(keyData) || base.IsInputKey(keyData);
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
            if (_isExpanded && !AnimationScheduler.IsAnimating(this, AnimationKey) && Height > _headerHeight)
            {
                _expandedHeight = Height;
            }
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
            GraphicsQuality.Prepare(g);

            var tokens = GetTokens();
            bool custom = _controlStyle == ExpanderStyle.Custom;

            Color bgColor = custom ? _customBackColor : tokens.PanelBackground;
            Color headerColor = _state.Hovered
                ? (custom ? _customHeaderHoverColor : tokens.PanelHeaderHover)
                : bgColor;
            Color borderColor = custom ? _customBorderColor : tokens.PanelBorder;
            Color primaryTextColor = custom ? _customPrimaryTextColor : tokens.PanelPrimaryText;
            Color secondaryTextColor = custom ? _customSecondaryTextColor : tokens.PanelSecondaryText;

            // Paint the surround color so rounded corners never show artifacts.
            Color parentBg = Parent != null && Parent.BackColor != Color.Transparent ? Parent.BackColor : bgColor;
            g.Clear(parentBg);

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            Rectangle headerRect = new Rectangle(0, 0, Width - 1, _headerHeight);

            using (GraphicsPath path = GraphicsPathFactory.CreateRoundedRectangle(rect, _borderRadius))
            {
                using (SolidBrush bgBrush = new SolidBrush(bgColor)) g.FillPath(bgBrush, path);

                using (GraphicsPath headerPath = GraphicsPathFactory.CreateTopRoundedRectangle(headerRect, _borderRadius))
                using (SolidBrush headerBrush = new SolidBrush(headerColor))
                {
                    g.FillPath(headerBrush, headerPath);
                }

                if (_animProgress > 0)
                {
                    using (Pen sepPen = new Pen(_state.Hovered ? _accentColor : borderColor, 1))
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
                using (SolidBrush textBrush = new SolidBrush(primaryTextColor))
                {
                    g.DrawString(_primaryText, BoldFont, textBrush,
                        new RectangleF(textX, 0, Math.Max(10, textRight - textX), _headerHeight), sf);

                    SizeF primarySize = g.MeasureString(_primaryText, BoldFont);
                    textX += (int)Math.Ceiling(primarySize.Width) + 10;
                }

                if (!string.IsNullOrEmpty(_secondaryText) && Width - textX - 45 > 10)
                {
                    using (SolidBrush subBrush = new SolidBrush(secondaryTextColor))
                    {
                        g.DrawString(_secondaryText, RegFont, subBrush,
                            new RectangleF(textX, 0, Width - textX - 45, _headerHeight), sf);
                    }
                }
            }

            // ----- Chevron: electric cyan glow on hover (always on for Cyberpunk) -----
            Color chevronColor = (_state.Hovered || _controlStyle == ExpanderStyle.Cyberpunk)
                ? _accentColor
                : primaryTextColor;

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

        private DesignTokens GetTokens()
        {
            CoreDesignStyle style = _controlStyle switch
            {
                ExpanderStyle.FluentGlass => CoreDesignStyle.FluentGlass,
                ExpanderStyle.MaterialFlat => CoreDesignStyle.MaterialFlat,
                ExpanderStyle.SoftNeumorphic => CoreDesignStyle.SoftNeumorphic,
                ExpanderStyle.Cyberpunk => CoreDesignStyle.Cyberpunk,
                ExpanderStyle.Custom => CoreDesignStyle.DashboardPremium,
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
                AnimationScheduler.CancelAll(this);
                UnsubscribeThemeEvents();
                DisposeCachedFonts();
                Font?.Dispose();
            }
            base.Dispose(disposing);
        }

        #endregion
    }
}
