using Podargus.UI.WinForms.Core.Design;
using Podargus.UI.WinForms.Core.Interaction;
using Podargus.UI.WinForms.Core.Rendering;
using Podargus.UI.WinForms.TextBox.Enums;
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

namespace Podargus.UI.WinForms.TextBox
{
    [DebuggerStepThrough]
    [DefaultEvent("TextChanged")]
    [DefaultProperty("Text")]
    [ToolboxItem(true)]
    [Description("An advanced, hardware-accelerated text input with glowing focus borders and inline icons.")]
    public partial class ModernTextBox : UserControl
    {
        private System.Windows.Forms.TextBox _textBox;
        private Label _lblPlaceholder; // Label overlay to fix Z-index hiding

        private ThemeMode _themeMode = ThemeMode.Dark;
        private bool _themeModeExplicitlySet;
        private bool _themeEventsSubscribed;
        private TextBoxStyle _controlStyle = TextBoxStyle.DashboardPremium;
        private TextBoxType _textBoxType = TextBoxType.Standard;

        private string _placeholderText = "Enter text...";
        private readonly ControlStateTracker _state = new ControlStateTracker();
        private int _borderRadius = 6;

        // Icon Bounds for click detection
        private Rectangle _iconRightBounds;
        private bool _iconRightHovered = false;
        private bool _passwordRevealed = false;

        public new event EventHandler? TextChanged;

        public ModernTextBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
            Padding = new Padding(15, 10, 40, 10);
            Size = new Size(250, 42);
            Font = new Font("Segoe UI", 10f);
            Disposed += (_, _) => Font?.Dispose();

            _state.StateChanged += (_, _) => Invalidate();

            _textBox = new System.Windows.Forms.TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = this.Font,
                TabStop = true
            };

            _lblPlaceholder = new Label
            {
                AutoSize = false,
                Cursor = Cursors.IBeam,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft,
                Text = _placeholderText,
                Font = this.Font
            };

            // Event routing
            _lblPlaceholder.Click += (s, e) => _textBox.Focus();

            _textBox.GotFocus += (s, e) => { _state.SetFocused(true); UpdatePlaceholderState(); };
            _textBox.LostFocus += (s, e) => { _state.SetFocused(false); UpdatePlaceholderState(); };
            _textBox.MouseEnter += (s, e) => _state.SetHovered(true);
            _textBox.MouseLeave += (s, e) => _state.SetHovered(false);
            _textBox.TextChanged += (s, e) => { TextChanged?.Invoke(this, e); UpdatePlaceholderState(); Invalidate(); };

            this.Controls.Add(_lblPlaceholder);
            this.Controls.Add(_textBox);

            ApplyTheme();
            AdjustTextBoxLayout();
        }

        #region PROPERTIES

        [Category("Modern Behavior")]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [EditorBrowsable(EditorBrowsableState.Always)]
        public override string Text
        {
            get => _textBox != null ? _textBox.Text : base.Text;
#nullable disable
            set
            {
                string safeValue = value ?? string.Empty;
                if (_textBox != null) _textBox.Text = safeValue;
                base.Text = safeValue;
                UpdatePlaceholderState();
                Invalidate();
            }
#nullable restore
        }

        [Category("Modern Appearance")]
        public string PlaceholderText
        {
            get => _placeholderText;
            set
            {
                _placeholderText = value ?? string.Empty;
                if (_lblPlaceholder != null) _lblPlaceholder.Text = _placeholderText;
                Invalidate();
            }
        }

        [Category("Modern Appearance")]
        [DefaultValue(TextBoxType.Standard)]
        public TextBoxType Type
        {
            get => _textBoxType;
            set
            {
                _textBoxType = value;
                if (_textBox != null) _textBox.UseSystemPasswordChar = (_textBoxType == TextBoxType.Password && !_passwordRevealed);

                // Extra left padding to make room for Search Glass
                Padding = new Padding(_textBoxType == TextBoxType.Search ? 40 : 15, Padding.Top, 40, Padding.Bottom);
                AdjustTextBoxLayout();
                Invalidate();
            }
        }

        [Category("Modern Appearance")]
        [DefaultValue(ThemeMode.Dark)]
        public ThemeMode Theme
        {
            get => _themeMode;
            set
            {
                _themeMode = value;
                _themeModeExplicitlySet = true;
                ApplyTheme();
            }
        }

        [Category("Modern Appearance")]
        [DefaultValue(TextBoxStyle.DashboardPremium)]
        public TextBoxStyle Style { get => _controlStyle; set { _controlStyle = value; ApplyTheme(); } }

        #endregion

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
                ApplyTheme();
            }
        }

        private DesignTokens GetTokens()
        {
            CoreDesignStyle style = _controlStyle switch
            {
                TextBoxStyle.FluentGlass => CoreDesignStyle.FluentGlass,
                TextBoxStyle.MaterialFlat => CoreDesignStyle.MaterialFlat,
                TextBoxStyle.SoftNeumorphic => CoreDesignStyle.SoftNeumorphic,
                TextBoxStyle.Cyberpunk => CoreDesignStyle.Cyberpunk,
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

        private void ApplyTheme()
        {
            if (_textBox == null || _lblPlaceholder == null) return;

            var tokens = GetTokens();

            _textBox.BackColor = tokens.Surface;
            _textBox.ForeColor = tokens.TextPrimary;
            _lblPlaceholder.ForeColor = tokens.TextSecondary;

            _borderRadius = tokens.CornerRadius;

            Invalidate();
        }

        private void AdjustTextBoxLayout()
        {
            if (_textBox == null || _lblPlaceholder == null) return;

            int textWidth = this.Width - this.Padding.Left - this.Padding.Right;
            int textY = (this.Height - _textBox.Height) / 2;

            _textBox.Width = textWidth;
            _textBox.Location = new Point(this.Padding.Left, textY);

            _lblPlaceholder.Size = new Size(textWidth, _textBox.Height);
            _lblPlaceholder.Location = new Point(this.Padding.Left, textY);

            _lblPlaceholder.BringToFront(); // Guarantee it stays above the text box
        }

        private void UpdatePlaceholderState()
        {
            if (_lblPlaceholder != null && _textBox != null)
            {
                // Only show placeholder if textbox is empty AND not focused
                _lblPlaceholder.Visible = string.IsNullOrEmpty(_textBox.Text) && !_textBox.Focused;
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            AdjustTextBoxLayout();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            _state.SetEnabled(Enabled);
            if (_textBox != null) _textBox.Enabled = Enabled;
            if (_lblPlaceholder != null) _lblPlaceholder.Enabled = Enabled;
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            if (Enabled) _state.SetHovered(true);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _state.SetHovered(false);
            if (_iconRightHovered)
            {
                _iconRightHovered = false;
                Cursor = Cursors.IBeam;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            GraphicsQuality.Prepare(g);

            var tokens = GetTokens();
            bool focused = _state.Focused;
            bool hovered = _state.Hovered;
            bool enabled = Enabled;

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            Color bgColor = tokens.Surface;
            Color borderColor = !enabled
                ? tokens.BorderDisabled
                : focused ? tokens.Primary : hovered ? tokens.BorderHover : tokens.Border;

            // Background & Border
            using (GraphicsPath path = GraphicsPathFactory.CreateRoundedRectangle(rect, _borderRadius))
            {
                using (SolidBrush brush = new SolidBrush(bgColor)) g.FillPath(brush, path);

                if (_controlStyle == TextBoxStyle.MaterialFlat)
                {
                    using (Pen pen = new Pen(borderColor, focused ? 2 : 1))
                        g.DrawLine(pen, rect.Left, rect.Bottom, rect.Right, rect.Bottom);
                }
                else
                {
                    using (Pen pen = new Pen(borderColor, focused ? 2 : 1)) g.DrawPath(pen, path);
                    if (focused && _controlStyle == TextBoxStyle.Cyberpunk)
                    {
                        using (Pen glowPen = new Pen(ColorUtilities.WithAlpha(tokens.Primary, 80), 4)) g.DrawPath(glowPen, path);
                    }
                }
            }

            // Draw Left Icon (Search Magnifying Glass)
            if (_textBoxType == TextBoxType.Search)
            {
                using (Pen iconPen = new Pen(GetSearchIconColor(tokens), 2.5f)) // Thicker, higher contrast pen
                {
                    g.DrawEllipse(iconPen, 15, (Height / 2) - 8, 12, 12);
                    g.DrawLine(iconPen, 25, (Height / 2) + 2, 31, (Height / 2) + 8);
                }
            }

            // Draw Right Icon (Clear 'X' or Password 'Eye')
            _iconRightBounds = new Rectangle(Width - 36, (Height / 2) - 12, 24, 24);
            Color rightIconColor = GetRightIconColor(tokens);

            if (_textBoxType == TextBoxType.Search && _textBox != null && !string.IsNullOrEmpty(_textBox.Text))
            {
                // Clear X Icon (Scaled up)
                using (Pen iconPen = new Pen(rightIconColor, 2.5f))
                {
                    g.DrawLine(iconPen, Width - 28, (Height / 2) - 5, Width - 18, (Height / 2) + 5);
                    g.DrawLine(iconPen, Width - 18, (Height / 2) - 5, Width - 28, (Height / 2) + 5);
                }
            }
            else if (_textBoxType == TextBoxType.Password)
            {
                // Eye Icon (Scaled up)
                using (Pen iconPen = new Pen(rightIconColor, 2f))
                {
                    g.DrawArc(iconPen, Width - 32, (Height / 2) - 6, 20, 12, 180, 180);
                    g.DrawArc(iconPen, Width - 32, (Height / 2) - 6, 20, 12, 0, 180);

                    if (_passwordRevealed)
                    {
                        using (SolidBrush dotBrush = new SolidBrush(rightIconColor))
                            g.FillEllipse(dotBrush, Width - 25, (Height / 2) - 3, 6, 6);
                    }
                    else
                    {
                        g.DrawLine(iconPen, Width - 33, (Height / 2) - 5, Width - 11, (Height / 2) + 5); // Slash through eye
                    }
                }
            }
        }

        #region MOUSE INTERACTION FOR ICONS
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            bool hover = _iconRightBounds.Contains(e.Location);
            if (hover != _iconRightHovered)
            {
                _iconRightHovered = hover;
                Cursor = hover ? Cursors.Hand : Cursors.IBeam;
                Invalidate();
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (!Enabled) return;
            if (_iconRightBounds.Contains(e.Location))
            {
                if (_textBoxType == TextBoxType.Search) { _textBox.Text = ""; }
                else if (_textBoxType == TextBoxType.Password)
                {
                    _passwordRevealed = !_passwordRevealed;
                    _textBox.UseSystemPasswordChar = !_passwordRevealed;
                }
                Invalidate();
            }
            else { _textBox?.Focus(); }
        }
        #endregion

        #region COLORS & GEOMETRY
        private Color GetSearchIconColor(DesignTokens tokens)
        {
            if (!Enabled) return tokens.TextDisabled;
            return _state.Focused ? tokens.Primary : tokens.TextSecondary;
        }

        private Color GetRightIconColor(DesignTokens tokens)
        {
            if (!Enabled) return tokens.TextDisabled;
            return _iconRightHovered ? tokens.Primary : tokens.TextSecondary;
        }
        #endregion
    }
}
