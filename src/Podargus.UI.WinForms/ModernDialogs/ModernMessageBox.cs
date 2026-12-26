using Podargus.UI.WinForms.ModernDialogs.Enums;
using Podargus.UI.WinForms.ModernDialogs.Helpers;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace Podargus.UI.WinForms.ModernDialogs
{
    /// <summary>
    /// Public static entry point for Modern Dialogs.
    /// </summary>
    [DebuggerStepThrough]
    public static class ModernMessageBox
    {
        public static ModernDialogResult Show(string message, string title = "Message", MessageBoxButtons buttons = MessageBoxButtons.OK, ModernMessageIcon icon = ModernMessageIcon.None)
        {
            return Show(message, title, buttons, icon, null);
        }

        public static ModernDialogResult Show(string message, string title, MessageBoxButtons buttons, ModernMessageIcon icon, ModernMessageBoxOptions? options)
        {
            using (var box = new MessageBoxForm(message ?? string.Empty, title ?? "Message", buttons, icon, options))
            {
                box.CalculateSize();
                Form? owner = Form.ActiveForm;
                if (owner != null && owner != box && !owner.IsDisposed && owner.IsHandleCreated) box.ShowDialog(owner);
                else box.ShowDialog();
                return box.Result;
            }
        }
    }

    /// <summary>
    /// Internal dialog form implementation.
    /// </summary>
    [DebuggerStepThrough]
    internal class MessageBoxForm : LayeredForm
    {
        private Color _backColor;
        private Color _accentColor;
        private Color _textColor;
        private Color _subTextColor;
        private Color _borderColor = Color.Empty;
        private int _cornerRadius = 10;

        private readonly string _title;
        private readonly string _message;
        private readonly ModernMessageIcon _icon;
        private readonly MessageBoxButtons _buttons;
        private readonly List<ModernDialogResult> _buttonResults = new List<ModernDialogResult>();
        private readonly List<Rectangle> _buttonRects = new List<Rectangle>();
        private int _hoveredButton = -1;
        private int _pressedButton = -1;
        private readonly Font _titleFont;
        private readonly ModernMessageBoxOptions _options;
        private Rectangle _titleRect;
        private Rectangle _messageRect;
        private Rectangle _closeRect;
        private bool _hoverClose = false;

        public ModernDialogResult Result { get; private set; } = ModernDialogResult.None;

        public MessageBoxForm(string message, string title, MessageBoxButtons buttons, ModernMessageIcon icon, ModernMessageBoxOptions? options = null)
        {
            _title = title;
            _message = message;
            _buttons = buttons;
            _icon = icon;
            _options = options ?? new ModernMessageBoxOptions();

            ApplyTheme();
            MaximizeBox = false;
            MinimizeBox = false;
            switch (_options.Placement)
            {
                case ModernMessageBoxPlacement.CenterScreen:
                    StartPosition = FormStartPosition.CenterScreen;
                    break;
                case ModernMessageBoxPlacement.Manual:
                    StartPosition = FormStartPosition.Manual;
                    if (_options.Location.HasValue) Location = _options.Location.Value;
                    break;
                default:
                    StartPosition = FormStartPosition.CenterParent;
                    break;
            }

            Font = ModernDialogOptionHelper.CreateBodyFont(_options, "Segoe UI Variable Display", 9f);
            _titleFont = ModernDialogOptionHelper.CreateTitleFont(Font, _options, FontStyle.Bold);
            KeyPreview = true;
        }

        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            // Intentionally ignore double-clicks so the borderless dialog can never toggle maximize.
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Escape)
            {
                Result = ModernDialogResult.Cancel;
                DialogResult = DialogResult.Cancel;
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Enter && _buttonResults.Count > 0)
            {
                Result = _buttonResults[_buttonResults.Count - 1];
                DialogResult = DialogResult.OK;
                e.Handled = true;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _titleFont?.Dispose();
                Font?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void ApplyTheme()
        {
            bool isDark = ModernNotificationConfig.Theme == NotificationThemeMode.Dark;
            switch (ModernNotificationConfig.Style)
            {
                case NotificationDesignStyle.DashboardPremium:
                    _backColor = isDark ? Color.FromArgb(32, 32, 38) : Color.FromArgb(248, 250, 252);
                    _accentColor = isDark ? Color.FromArgb(0, 120, 212) : Color.FromArgb(0, 100, 180);
                    _textColor = isDark ? Color.FromArgb(240, 240, 240) : Color.FromArgb(30, 30, 30);
                    _subTextColor = isDark ? Color.FromArgb(160, 160, 160) : Color.FromArgb(100, 110, 120);
                    _cornerRadius = 10;
                    break;
                case NotificationDesignStyle.FluentGlass:
                    _backColor = isDark ? Color.FromArgb(40, 40, 48) : Color.FromArgb(243, 244, 246);
                    _accentColor = Color.FromArgb(0, 180, 255);
                    _textColor = isDark ? Color.White : Color.Black;
                    _subTextColor = isDark ? Color.LightGray : Color.DarkGray;
                    _cornerRadius = 12;
                    break;
                case NotificationDesignStyle.MaterialFlat:
                    _backColor = isDark ? Color.FromArgb(18, 18, 18) : Color.White;
                    _accentColor = Color.FromArgb(98, 0, 238);
                    _textColor = isDark ? Color.White : Color.Black;
                    _subTextColor = isDark ? Color.FromArgb(180, 180, 180) : Color.FromArgb(70, 70, 70);
                    _cornerRadius = 4;
                    break;
                case NotificationDesignStyle.SoftNeumorphic:
                    _backColor = isDark ? Color.FromArgb(32, 38, 48) : Color.FromArgb(224, 229, 236);
                    _accentColor = Color.FromArgb(255, 87, 51);
                    _textColor = isDark ? Color.FromArgb(220, 230, 240) : Color.FromArgb(50, 60, 70);
                    _subTextColor = isDark ? Color.FromArgb(160, 170, 180) : Color.FromArgb(100, 110, 120);
                    _cornerRadius = 14;
                    break;
                case NotificationDesignStyle.CyberpunkIndustrial:
                    _backColor = Color.FromArgb(12, 12, 14);
                    _accentColor = Color.FromArgb(0, 255, 204);
                    _textColor = Color.FromArgb(230, 240, 255);
                    _subTextColor = Color.FromArgb(100, 120, 140);
                    _cornerRadius = 0;
                    break;
            }

            if (_options.BackgroundColor is Color background) _backColor = background;
            if (_options.ForegroundColor is Color foreground)
            {
                _textColor = foreground;
                _subTextColor = foreground;
            }
            if (_options.SecondaryTextColor is Color secondary) _subTextColor = secondary;
            if (_options.AccentColor is Color accent) _accentColor = accent;
            _borderColor = _options.BorderColor ?? Color.Empty;
        }

        public void CalculateSize()
        {
            PopulateButtonResults();

            const int btnWidth = 100;
            const int btnHeight = 36;
            const int spacing = 12;
            int totalBtnWidth = (_buttonResults.Count * btnWidth) + (Math.Max(0, _buttonResults.Count - 1) * spacing);
            int minWidth = Math.Max(240, totalBtnWidth + 40);

            int width;
            int height;
            using (var g = Graphics.FromHwnd(IntPtr.Zero))
            using (var sf = CreateTextFormat())
            {
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                int titleMeasureWidth = _options.WrapText ? 500 : int.MaxValue;
                int msgMeasureWidth = _options.WrapText ? 400 : int.MaxValue;
                SizeF titleSize = g.MeasureString(_title, _titleFont, titleMeasureWidth, sf);
                SizeF msgSize = g.MeasureString(_message, Font, msgMeasureWidth, sf);

                int autoWidth = Math.Max(400, (int)Math.Max(titleSize.Width, msgSize.Width) + 80);
                if (_icon != ModernMessageIcon.None) autoWidth += 60;
                int autoHeight = (int)msgSize.Height + 120;

                if (_options.AutoSize)
                {
                    width = _options.Width ?? autoWidth;
                    height = _options.Height ?? autoHeight;
                }
                else
                {
                    width = _options.Width ?? 400;
                    height = _options.Height ?? 200;
                }

                width = Math.Max(minWidth, width);
                height = Math.Max(140, height);

                int iconX = 24;
                if (_icon != ModernMessageIcon.None) iconX += 50;
                int titleWidth = Math.Max(1, width - 80);
                SizeF actualTitle = g.MeasureString(_title, _titleFont,
                    _options.WrapText ? titleWidth : int.MaxValue, sf);
                int titleHeight = Math.Max(30, (int)Math.Ceiling(actualTitle.Height));
                int messageY = 16 + titleHeight + 4;
                int messageWidth = Math.Max(1, width - iconX - 30);
                SizeF actualMessage = g.MeasureString(_message, Font,
                    _options.WrapText ? messageWidth : int.MaxValue, sf);

                if (_options.AutoSize && !_options.Height.HasValue)
                {
                    height = _options.Width.HasValue
                        ? messageY + (int)actualMessage.Height + 70
                        : autoHeight;
                    height = Math.Max(140, height);
                }

                _titleRect = new Rectangle(24, 16, titleWidth, titleHeight);
                _messageRect = new Rectangle(iconX, messageY, messageWidth, Math.Max(0, height - messageY - 60));
                _closeRect = new Rectangle(width - 40, 12, 28, 28);
                Size = new Size(width, height);
            }

            _buttonRects.Clear();
            int startX = width - totalBtnWidth - 20;
            for (int i = 0; i < _buttonResults.Count; i++)
                _buttonRects.Add(new Rectangle(startX + (i * (btnWidth + spacing)), height - btnHeight - 20, btnWidth, btnHeight));
        }

        private void PopulateButtonResults()
        {
            _buttonResults.Clear();
            switch (_buttons)
            {
                case MessageBoxButtons.OK: _buttonResults.Add(ModernDialogResult.OK); break;
                case MessageBoxButtons.OKCancel: _buttonResults.Add(ModernDialogResult.Cancel); _buttonResults.Add(ModernDialogResult.OK); break;
                case MessageBoxButtons.YesNo: _buttonResults.Add(ModernDialogResult.No); _buttonResults.Add(ModernDialogResult.Yes); break;
                case MessageBoxButtons.YesNoCancel: _buttonResults.Add(ModernDialogResult.Cancel); _buttonResults.Add(ModernDialogResult.No); _buttonResults.Add(ModernDialogResult.Yes); break;
                case MessageBoxButtons.RetryCancel: _buttonResults.Add(ModernDialogResult.Cancel); _buttonResults.Add(ModernDialogResult.Retry); break;
                case MessageBoxButtons.AbortRetryIgnore: _buttonResults.Add(ModernDialogResult.Ignore); _buttonResults.Add(ModernDialogResult.Retry); _buttonResults.Add(ModernDialogResult.Abort); break;
            }
        }

        private StringFormat CreateTextFormat()
        {
            var format = new StringFormat { Trimming = StringTrimming.EllipsisCharacter };
            if (!_options.WrapText) format.FormatFlags |= StringFormatFlags.NoWrap;
            return format;
        }

        protected override void WndProc(ref Message m)
        {
            const int WmNcLButtonDblClk = 0x00A3;
            const int WmLButtonDblClk = 0x0203;
            const int WmSysCommand = 0x0112;
            const long ScMaximize = 0xF030;

            if (m.Msg == WmNcLButtonDblClk || m.Msg == WmLButtonDblClk)
            {
                m.Result = IntPtr.Zero;
                return;
            }
            if (m.Msg == WmSysCommand && (m.WParam.ToInt64() & 0xFFF0) == ScMaximize)
            {
                m.Result = IntPtr.Zero;
                return;
            }

            base.WndProc(ref m);
            if (m.Msg == 0x84) // WM_NCHITTEST
            {
                int x = (int)m.LParam & 0xFFFF;
                int y = (int)m.LParam >> 16;
                Point pos = PointToClient(new Point(x, y));

                foreach (var btn in _buttonRects) if (btn.Contains(pos)) return;
                if (_closeRect.Contains(pos)) return;

                m.Result = (IntPtr)0x2; // HTCAPTION (Allow dragging)
            }
        }

        protected override void OnDraw(Graphics g)
        {
            // FIX 3: Inset by 1px so anti-aliasing doesn't clip on the boundary
            Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var bgPath = GetRoundedPath(bounds, _cornerRadius))
            {
                using (var bgBrush = new SolidBrush(_backColor))
                    g.FillPath(bgBrush, bgPath);

                if (ModernNotificationConfig.Style == NotificationDesignStyle.CyberpunkIndustrial)
                {
                    using (var glowPen = new Pen(Color.FromArgb(100, _accentColor), 4))
                    using (var corePen = new Pen(_accentColor, 1))
                    {
                        g.DrawPath(glowPen, bgPath);
                        g.DrawPath(corePen, bgPath);
                    }
                }
            }

            int iconX = 24, iconY = _messageRect.Y + 10;
            if (_icon != ModernMessageIcon.None)
            {
                DrawModernIcon(g, iconX, iconY, _icon);
            }

            using (var titleBrush = new SolidBrush(_textColor))
            using (var msgBrush = new SolidBrush(_subTextColor))
            using (var sf = CreateTextFormat())
            {
                g.DrawString(_title, _titleFont, titleBrush, _titleRect, sf);
                g.DrawString(_message, Font, msgBrush, _messageRect, sf);
            }

            if (_hoverClose)
            {
                using (var closeBrush = new SolidBrush(Color.FromArgb(40, 255, 255, 255)))
                using (var closePath = GetRoundedPath(_closeRect, 4))
                    g.FillPath(closeBrush, closePath);
            }
            using (var crossPen = new Pen(_subTextColor, 2) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                g.DrawLine(crossPen, _closeRect.Left + 8, _closeRect.Top + 8, _closeRect.Right - 8, _closeRect.Bottom - 8);
                g.DrawLine(crossPen, _closeRect.Right - 8, _closeRect.Top + 8, _closeRect.Left + 8, _closeRect.Bottom - 8);
            }

            for (int i = 0; i < _buttonResults.Count; i++)
            {
                bool isHover = (_hoveredButton == i && _pressedButton == -1);
                bool isPressed = (_pressedButton == i);
                bool isPrimary = (i == _buttonResults.Count - 1);

                Rectangle btnRect = _buttonRects[i];
                Color btnBg;
                Color btnText;

                if (isPrimary)
                {
                    btnBg = _accentColor;
                    if (isHover) btnBg = ControlPaint.Light(_accentColor, 0.1f);
                    else if (isPressed) btnBg = ControlPaint.Dark(_accentColor, 0.1f);
                    btnText = Color.White;
                }
                else
                {
                    btnBg = ControlPaint.Light(_backColor, 0.05f);
                    if (isHover) btnBg = ControlPaint.Light(_backColor, 0.1f);
                    else if (isPressed) btnBg = ControlPaint.Dark(_backColor, 0.05f);
                    btnText = _textColor;
                }

                using (var btnPath = GetRoundedPath(btnRect, _cornerRadius == 0 ? 0 : 6))
                using (var btnBrush = new SolidBrush(btnBg))
                    g.FillPath(btnBrush, btnPath);

                using (var textBrush = new SolidBrush(btnText))
                using (var sf = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Center })
                    g.DrawString(_buttonResults[i].ToString(), Font, textBrush, btnRect, sf);
            }

            if (_borderColor != Color.Empty)
            {
                using (var borderPath = GetRoundedPath(bounds, _cornerRadius))
                using (var borderPen = new Pen(_borderColor, 1.5f))
                    g.DrawPath(borderPen, borderPath);
            }
        }

        private void DrawModernIcon(Graphics g, int x, int y, ModernMessageIcon icon)
        {
            using (var pen = new Pen(Color.White, 3) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            using (var brush = new SolidBrush(Color.White))
            {
                if (icon == ModernMessageIcon.Info)
                {
                    Color color = _options.AccentColor ?? Color.FromArgb(0, 180, 255);
                    pen.Color = color; brush.Color = color;
                    g.DrawEllipse(pen, new Rectangle(x, y, 36, 36));
                    g.FillEllipse(brush, new Rectangle(x + 15, y + 8, 6, 6));
                    g.DrawLine(pen, x + 18, y + 16, x + 18, y + 26);
                }
                else if (icon == ModernMessageIcon.Warning)
                {
                    Color color = _options.AccentColor ?? Color.FromArgb(255, 160, 0);
                    pen.Color = color; brush.Color = color;
                    g.DrawEllipse(pen, new Rectangle(x, y, 36, 36));
                    g.DrawLine(pen, x + 18, y + 8, x + 18, y + 22);
                    g.FillEllipse(brush, new Rectangle(x + 15, y + 26, 6, 6));
                }
                else if (icon == ModernMessageIcon.Error)
                {
                    Color color = _options.AccentColor ?? Color.FromArgb(255, 50, 50);
                    pen.Color = color; brush.Color = color;
                    g.DrawEllipse(pen, new Rectangle(x, y, 36, 36));
                    g.DrawLine(pen, x + 10, y + 10, x + 26, y + 26);
                    g.DrawLine(pen, x + 26, y + 10, x + 10, y + 26);
                }
                else if (icon == ModernMessageIcon.Success)
                {
                    Color color = _options.AccentColor ?? Color.FromArgb(0, 220, 100);
                    pen.Color = color; brush.Color = color;
                    g.DrawEllipse(pen, new Rectangle(x, y, 36, 36));
                    g.DrawLine(pen, x + 10, y + 18, x + 16, y + 24);
                    g.DrawLine(pen, x + 16, y + 24, x + 28, y + 12);
                }
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int newHover = -1;
            for (int i = 0; i < _buttonRects.Count; i++) if (_buttonRects[i].Contains(e.Location)) newHover = i;
            bool newHoverClose = _closeRect.Contains(e.Location);

            if (newHover != _hoveredButton || newHoverClose != _hoverClose)
            {
                _hoveredButton = newHover;
                _hoverClose = newHoverClose;
                Cursor = (newHover != -1 || _hoverClose) ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            _pressedButton = -1;
            for (int i = 0; i < _buttonRects.Count; i++) if (_buttonRects[i].Contains(e.Location)) _pressedButton = i;
            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (_pressedButton != -1 && _buttonRects[_pressedButton].Contains(e.Location))
            {
                Result = _buttonResults[_pressedButton];
                DialogResult = DialogResult.OK;
            }
            else if (_closeRect.Contains(e.Location))
            {
                Result = ModernDialogResult.Cancel;
                DialogResult = DialogResult.Cancel;
            }
            _pressedButton = -1;
            Invalidate();
        }

        private GraphicsPath GetRoundedPath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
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
    }
}
