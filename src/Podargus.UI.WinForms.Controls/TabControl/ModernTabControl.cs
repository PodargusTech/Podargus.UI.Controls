using Podargus.UI.WinForms.Core.Animation;
using Podargus.UI.WinForms.Core.Design;
using Podargus.UI.WinForms.Core.Rendering;
using Podargus.UI.WinForms.TabControl.Enums;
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

namespace Podargus.UI.WinForms.TabControl
{
    [DebuggerStepThrough]
    [ToolboxItem(true)]
    [Description("An advanced, hardware-accelerated TabControl with animated indicators and Sidebar modes.")]
    public partial class ModernTabControl : System.Windows.Forms.TabControl
    {
        private static readonly object IndicatorAnimationKey = new object();

        private ThemeMode _themeMode = ThemeMode.Dark;
        private bool _themeModeExplicitlySet;
        private bool _themeEventsSubscribed;
        private TabDesignStyle _controlStyle = TabDesignStyle.DashboardPremium;
        private TabLayoutStyle _layoutStyle = TabLayoutStyle.TopUnderline;

        // Animation Engine
        private RectangleF _currentIndicatorRect;
        private RectangleF _targetIndicatorRect;

        private int _hoveredTabIndex = -1;

        public ModernTabControl()
        {
            // Take over the painting completely from Win32
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);

            DoubleBuffered = true;
            ItemSize = new Size(120, 45); // Default Top Layout
            SizeMode = TabSizeMode.Fixed;
            Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);

            Disposed += (_, _) =>
            {
                AnimationScheduler.CancelAll(this);
                UnsubscribeThemeEvents();
                Font?.Dispose();
            };

            ApplyLayoutConfiguration();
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
        [DefaultValue(TabDesignStyle.DashboardPremium)]
        public TabDesignStyle Style { get => _controlStyle; set { _controlStyle = value; Invalidate(); } }

        [Category("Modern Appearance")]
        [DefaultValue(TabLayoutStyle.TopUnderline)]
        public TabLayoutStyle LayoutStyle
        {
            get => _layoutStyle;
            set
            {
                _layoutStyle = value;
                ApplyLayoutConfiguration();
            }
        }

        #endregion

        #region THEME RESOLUTION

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

        private DesignTokens GetTokens()
        {
            CoreDesignStyle style = _controlStyle switch
            {
                TabDesignStyle.FluentGlass => CoreDesignStyle.FluentGlass,
                TabDesignStyle.MaterialFlat => CoreDesignStyle.MaterialFlat,
                TabDesignStyle.SoftNeumorphic => CoreDesignStyle.SoftNeumorphic,
                TabDesignStyle.Cyberpunk => CoreDesignStyle.Cyberpunk,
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

        #region LAYOUT & ANIMATION ENGINE

        private void ApplyLayoutConfiguration()
        {
            if (_layoutStyle == TabLayoutStyle.Sidebar)
            {
                Alignment = TabAlignment.Left;
                Multiline = true;
                ItemSize = new Size(45, 160); // Width/Height are swapped in Left Alignment
            }
            else
            {
                Alignment = TabAlignment.Top;
                Multiline = false;
                ItemSize = new Size(120, 45);
            }
            UpdateIndicatorTarget(true); // Snap immediately without animation
        }

        protected override void OnSelectedIndexChanged(EventArgs e)
        {
            base.OnSelectedIndexChanged(e);
            UpdateIndicatorTarget(false);
        }

        private void UpdateIndicatorTarget(bool snap)
        {
            if (SelectedIndex < 0 || SelectedIndex >= TabCount) return;

            Rectangle tabRect = GetTabRect(SelectedIndex);
            _targetIndicatorRect = CalculateIndicatorRect(tabRect);

            AnimationScheduler.Cancel(this, IndicatorAnimationKey);

            if (snap || !IsHandleCreated || DesignTime.IsDesignMode(this) || _currentIndicatorRect == RectangleF.Empty)
            {
                _currentIndicatorRect = _targetIndicatorRect;
                Invalidate();
            }
            else
            {
                RectangleF from = _currentIndicatorRect;
                RectangleF to = _targetIndicatorRect;
                TimeSpan duration = TimeSpan.FromMilliseconds(GetTokens().AnimationDurationMs);
                AnimationScheduler.Animate(
                    this,
                    IndicatorAnimationKey,
                    0f,
                    1f,
                    duration,
                    progress =>
                    {
                        _currentIndicatorRect = new RectangleF(
                            from.X + (to.X - from.X) * progress,
                            from.Y + (to.Y - from.Y) * progress,
                            from.Width + (to.Width - from.Width) * progress,
                            from.Height + (to.Height - from.Height) * progress);
                        Invalidate();
                    },
                    () =>
                    {
                        _currentIndicatorRect = to;
                        Invalidate();
                    });
            }
        }

        private RectangleF CalculateIndicatorRect(Rectangle tabRect)
        {
            if (_layoutStyle == TabLayoutStyle.TopUnderline)
            {
                return new RectangleF(tabRect.X + 10, tabRect.Bottom - 4, tabRect.Width - 20, 4);
            }
            else if (_layoutStyle == TabLayoutStyle.Sidebar)
            {
                // Active indicator on the left edge of the sidebar
                return new RectangleF(tabRect.X, tabRect.Y + 10, 4, tabRect.Height - 20);
            }
            else // TopPill
            {
                return new RectangleF(tabRect.X + 5, tabRect.Y + 6, tabRect.Width - 10, tabRect.Height - 12);
            }
        }

        #endregion

        #region MOUSE EVENTS

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int previousHover = _hoveredTabIndex;
            _hoveredTabIndex = -1;

            for (int i = 0; i < TabCount; i++)
            {
                if (GetTabRect(i).Contains(e.Location))
                {
                    _hoveredTabIndex = i;
                    break;
                }
            }

            if (_hoveredTabIndex != previousHover)
            {
                Cursor = _hoveredTabIndex != -1 ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hoveredTabIndex = -1;
            Cursor = Cursors.Default;
            Invalidate();
        }

        #endregion

        #region PAINTING

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            GraphicsQuality.Prepare(g);

            var tokens = GetTokens();
            var navigation = tokens.Navigation;

            g.Clear(navigation.Background); // Fill entire control background

            Color accentColor = tokens.Primary;
            Color textColor = navigation.Text;
            Color hoverBgColor = navigation.Hover;

            // 1. Draw Tab Header Background (The Strip)
            if (TabCount > 0)
            {
                Rectangle headerArea;
                if (_layoutStyle == TabLayoutStyle.Sidebar)
                    headerArea = new Rectangle(0, 0, ItemSize.Height, Height);
                else
                    headerArea = new Rectangle(0, 0, Width, ItemSize.Height);

                using (SolidBrush headerBrush = new SolidBrush(navigation.HeaderBackground))
                {
                    g.FillRectangle(headerBrush, headerArea);
                }

                // Draw separator line
                using (Pen sepPen = new Pen(navigation.Separator, 1))
                {
                    if (_layoutStyle == TabLayoutStyle.Sidebar)
                        g.DrawLine(sepPen, headerArea.Right - 1, 0, headerArea.Right - 1, Height);
                    else
                        g.DrawLine(sepPen, 0, headerArea.Bottom - 1, Width, headerArea.Bottom - 1);
                }
            }

            // 2. Draw Tab Buttons (Text and Hover states)
            for (int i = 0; i < TabCount; i++)
            {
                Rectangle tabRect = GetTabRect(i);
                bool isSelected = (i == SelectedIndex);
                bool isHovered = (i == _hoveredTabIndex);

                // Hover State Background (For Pill and Sidebar)
                if (isHovered && !isSelected)
                {
                    if (_layoutStyle == TabLayoutStyle.Sidebar || _layoutStyle == TabLayoutStyle.TopPill)
                    {
                        Rectangle hoverRect = _layoutStyle == TabLayoutStyle.Sidebar
                            ? new Rectangle(tabRect.X + 8, tabRect.Y + 4, tabRect.Width - 16, tabRect.Height - 8)
                            : new Rectangle(tabRect.X + 5, tabRect.Y + 6, tabRect.Width - 10, tabRect.Height - 12);

                        using (GraphicsPath hoverPath = GraphicsPathFactory.CreateRoundedRectangle(hoverRect, 6))
                        using (SolidBrush hoverBrush = new SolidBrush(hoverBgColor))
                        {
                            g.FillPath(hoverBrush, hoverPath);
                        }
                    }
                }

                // Draw Text
                using (Font font = new Font(this.Font, isSelected ? FontStyle.Bold : FontStyle.Regular))
                using (SolidBrush textBrush = new SolidBrush(isSelected && _layoutStyle == TabLayoutStyle.TopPill ? Color.White : textColor))
                using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    // Adjust text rect slightly for visual balance
                    RectangleF textRect = tabRect;
                    if (_layoutStyle == TabLayoutStyle.Sidebar) textRect.X += 10;

                    g.DrawString(TabPages[i].Text, font, textBrush, textRect, sf);
                }
            }

            // 3. Draw Animated Indicator
            if (_currentIndicatorRect != RectangleF.Empty)
            {
                int radius = _controlStyle == TabDesignStyle.Cyberpunk ? 0 : 3;
                if (_layoutStyle == TabLayoutStyle.TopPill) radius = _controlStyle == TabDesignStyle.Cyberpunk ? 0 : 6;

                using (GraphicsPath indPath = GraphicsPathFactory.CreateRoundedRectangle(Rectangle.Round(_currentIndicatorRect), radius))
                using (SolidBrush indBrush = new SolidBrush(accentColor))
                {
                    if (_layoutStyle == TabLayoutStyle.TopPill && _controlStyle != TabDesignStyle.Cyberpunk)
                    {
                        // Add shadow to Pill
                        using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(40, 0, 0, 0)))
                        using (GraphicsPath shadowPath = GraphicsPathFactory.CreateRoundedRectangle(
                            new Rectangle((int)_currentIndicatorRect.X, (int)_currentIndicatorRect.Y + 2, (int)_currentIndicatorRect.Width, (int)_currentIndicatorRect.Height), radius))
                        {
                            g.FillPath(shadowBrush, shadowPath);
                        }
                    }

                    g.FillPath(indBrush, indPath);

                    if (_controlStyle == TabDesignStyle.Cyberpunk)
                    {
                        using (Pen glowPen = new Pen(ColorUtilities.WithAlpha(accentColor, 100), 3))
                            g.DrawPath(glowPen, indPath);
                    }
                }
            }

            // 4. Paint Selected Tab Page Background (Fixes WinForms gray background glitch)
            if (SelectedIndex >= 0 && SelectedIndex < TabCount)
            {
                TabPages[SelectedIndex].BackColor = navigation.Background;
            }
        }

        #endregion
    }
}
