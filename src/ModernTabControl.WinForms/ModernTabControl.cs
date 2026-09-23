using Podargus.UI.Controls.WinForms.ModernTabControl.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Podargus.UI.Controls.WinForms.ModernTabControl
{
    //public partial class ModernTabControl : UserControl
    //{
    //    public ModernTabControl()
    //    {
    //        InitializeComponent();
    //    }
    //}



    [DebuggerStepThrough]
    [ToolboxItem(true)]
    [Description("An advanced, hardware-accelerated TabControl with animated indicators and Sidebar modes.")]
    public partial class ModernTabControl : TabControl
    {
        private ThemeMode _themeMode = ThemeMode.Dark;
        private TabDesignStyle _controlStyle = TabDesignStyle.DashboardPremium;
        private TabLayoutStyle _layoutStyle = TabLayoutStyle.TopUnderline;

        // Animation Engine
        private Timer _animTimer;
        private RectangleF _currentIndicatorRect;
        private RectangleF _targetIndicatorRect;
        private bool _isAnimating = false;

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

            _animTimer = new Timer { Interval = 16 }; // ~60 FPS
            _animTimer.Tick += AnimTimer_Tick;

            ApplyLayoutConfiguration();
        }

        #region PROPERTIES

        [Category("Modern Appearance")]
        [DefaultValue(ThemeMode.Dark)]
        public ThemeMode Theme { get => _themeMode; set { _themeMode = value; Invalidate(); } }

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

            if (snap || _currentIndicatorRect == RectangleF.Empty)
            {
                _currentIndicatorRect = _targetIndicatorRect;
                Invalidate();
            }
            else
            {
                _isAnimating = true;
                _animTimer.Start();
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

        private void AnimTimer_Tick(object sender, EventArgs e)
        {
            float ease = 0.25f; // Speed of the slide

            _currentIndicatorRect.X += (_targetIndicatorRect.X - _currentIndicatorRect.X) * ease;
            _currentIndicatorRect.Y += (_targetIndicatorRect.Y - _currentIndicatorRect.Y) * ease;
            _currentIndicatorRect.Width += (_targetIndicatorRect.Width - _currentIndicatorRect.Width) * ease;
            _currentIndicatorRect.Height += (_targetIndicatorRect.Height - _currentIndicatorRect.Height) * ease;

            // Stop condition
            if (Math.Abs(_targetIndicatorRect.X - _currentIndicatorRect.X) < 1f &&
                Math.Abs(_targetIndicatorRect.Y - _currentIndicatorRect.Y) < 1f &&
                Math.Abs(_targetIndicatorRect.Width - _currentIndicatorRect.Width) < 1f)
            {
                _currentIndicatorRect = _targetIndicatorRect;
                _isAnimating = false;
                _animTimer.Stop();
            }
            Invalidate();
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
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(GetBackgroundColor()); // Fill entire control background

            Color accentColor = GetAccentColor();
            Color textColor = GetTextColor();
            Color hoverBgColor = GetHoverColor();

            // 1. Draw Tab Header Background (The Strip)
            if (TabCount > 0)
            {
                Rectangle headerArea;
                if (_layoutStyle == TabLayoutStyle.Sidebar)
                    headerArea = new Rectangle(0, 0, ItemSize.Height, Height);
                else
                    headerArea = new Rectangle(0, 0, Width, ItemSize.Height);

                using (SolidBrush headerBrush = new SolidBrush(GetHeaderBackgroundColor()))
                {
                    g.FillRectangle(headerBrush, headerArea);
                }

                // Draw separator line
                using (Pen sepPen = new Pen(GetSeparatorColor(), 1))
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

                        using (GraphicsPath hoverPath = GetRoundedPath(hoverRect, 6))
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

                using (GraphicsPath indPath = GetRoundedPath(Rectangle.Round(_currentIndicatorRect), radius))
                using (SolidBrush indBrush = new SolidBrush(accentColor))
                {
                    if (_layoutStyle == TabLayoutStyle.TopPill && _controlStyle != TabDesignStyle.Cyberpunk)
                    {
                        // Add shadow to Pill
                        using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(40, 0, 0, 0)))
                            g.FillPath(shadowBrush, GetRoundedPath(new Rectangle((int)_currentIndicatorRect.X, (int)_currentIndicatorRect.Y + 2, (int)_currentIndicatorRect.Width, (int)_currentIndicatorRect.Height), radius));
                    }

                    g.FillPath(indBrush, indPath);

                    if (_controlStyle == TabDesignStyle.Cyberpunk)
                    {
                        using (Pen glowPen = new Pen(Color.FromArgb(100, accentColor), 3))
                            g.DrawPath(glowPen, indPath);
                    }
                }
            }

            // 4. Paint Selected Tab Page Background (Fixes WinForms gray background glitch)
            if (SelectedIndex >= 0 && SelectedIndex < TabCount)
            {
                TabPages[SelectedIndex].BackColor = GetBackgroundColor();
            }
        }

        #endregion

        #region COLORS & GEOMETRY

        private Color GetBackgroundColor() { return _themeMode == ThemeMode.Light ? Color.FromArgb(248, 250, 252) : Color.FromArgb(24, 24, 30); }
        private Color GetHeaderBackgroundColor() { switch (_controlStyle) { case TabDesignStyle.DashboardPremium: return _themeMode == ThemeMode.Light ? Color.FromArgb(240, 243, 246) : Color.FromArgb(18, 18, 22); case TabDesignStyle.FluentGlass: return _themeMode == ThemeMode.Light ? Color.FromArgb(245, 245, 248) : Color.FromArgb(32, 32, 40); case TabDesignStyle.MaterialFlat: return _themeMode == ThemeMode.Light ? Color.White : Color.FromArgb(18, 18, 18); case TabDesignStyle.SoftNeumorphic: return _themeMode == ThemeMode.Light ? Color.FromArgb(224, 229, 236) : Color.FromArgb(32, 38, 48); case TabDesignStyle.Cyberpunk: return Color.FromArgb(12, 12, 14); default: return Color.White; } }
        private Color GetAccentColor() { switch (_controlStyle) { case TabDesignStyle.DashboardPremium: return Color.FromArgb(0, 120, 212); case TabDesignStyle.FluentGlass: return Color.FromArgb(0, 180, 255); case TabDesignStyle.MaterialFlat: return Color.FromArgb(98, 0, 238); case TabDesignStyle.SoftNeumorphic: return Color.FromArgb(255, 87, 51); case TabDesignStyle.Cyberpunk: return Color.FromArgb(0, 255, 204); default: return Color.Blue; } }
        private Color GetTextColor() { return _themeMode == ThemeMode.Light ? Color.FromArgb(40, 45, 55) : Color.FromArgb(220, 220, 220); }
        private Color GetHoverColor() { return _themeMode == ThemeMode.Light ? Color.FromArgb(20, 0, 0, 0) : Color.FromArgb(20, 255, 255, 255); }
        private Color GetSeparatorColor() { return _themeMode == ThemeMode.Light ? Color.FromArgb(220, 220, 225) : Color.FromArgb(40, 40, 45); }

        private GraphicsPath GetRoundedPath(Rectangle rect, int radius) { GraphicsPath path = new GraphicsPath(); if (rect.Width <= 0 || rect.Height <= 0) return path; int r = Math.Max(0, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2)); if (r <= 0) { path.AddRectangle(rect); return path; } path.AddArc(rect.X, rect.Y, r * 2, r * 2, 180, 90); path.AddArc(rect.Right - r * 2, rect.Y, r * 2, r * 2, 270, 90); path.AddArc(rect.Right - r * 2, rect.Bottom - r * 2, r * 2, r * 2, 0, 90); path.AddArc(rect.X, rect.Bottom - r * 2, r * 2, r * 2, 90, 90); path.CloseFigure(); return path; }
        #endregion
    }

}
