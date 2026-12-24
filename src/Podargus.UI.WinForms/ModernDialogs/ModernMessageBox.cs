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
            using (var box = new MessageBoxForm(message ?? string.Empty, title ?? "Message", buttons, icon))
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
        private int _cornerRadius = 10;

        private readonly string _title;
        private readonly string _message;
        private readonly ModernMessageIcon _icon;
        private readonly MessageBoxButtons _buttons;
        private readonly List<ModernDialogResult> _buttonResults = new List<ModernDialogResult>();
        private readonly List<Rectangle> _buttonRects = new List<Rectangle>();
        private int _hoveredButton = -1;
        private int _pressedButton = -1;
        private Rectangle _closeRect;
        private bool _hoverClose = false;

        public ModernDialogResult Result { get; private set; } = ModernDialogResult.None;

        public MessageBoxForm(string message, string title, MessageBoxButtons buttons, ModernMessageIcon icon)
        {
            _title = title;
            _message = message;
            _buttons = buttons;
            _icon = icon;

            ApplyTheme();
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI Variable Display", 9f);
            KeyPreview = true;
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
            if (disposing) Font?.Dispose();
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
        }

        public void CalculateSize()
        {
            using (var g = Graphics.FromHwnd(IntPtr.Zero))
            {
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                int width;
                int height;
                using (var titleFont = new Font(Font, FontStyle.Bold))
                {
                    SizeF titleSize = g.MeasureString(_title, titleFont, 500);
                    SizeF msgSize = g.MeasureString(_message, Font, 400);

                    width = Math.Max(400, (int)Math.Max(titleSize.Width, msgSize.Width) + 80);
                    height = (int)msgSize.Height + 120;

                    if (_icon != ModernMessageIcon.None) width += 60;
                    this.Size = new Size(width, height);
                }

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

                _buttonRects.Clear();
                int btnWidth = 100, btnHeight = 36, spacing = 12;
                int totalBtnWidth = (_buttonResults.Count * btnWidth) + ((_buttonResults.Count - 1) * spacing);
                int startX = width - totalBtnWidth - 20;

                for (int i = 0; i < _buttonResults.Count; i++)
                    _buttonRects.Add(new Rectangle(startX + (i * (btnWidth + spacing)), height - btnHeight - 20, btnWidth, btnHeight));

                _closeRect = new Rectangle(width - 40, 12, 28, 28);
            }
        }

        protected override void WndProc(ref Message m)
        {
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

            int iconX = 24, iconY = 60;
            if (_icon != ModernMessageIcon.None)
            {
                DrawModernIcon(g, iconX, iconY, _icon);
                iconX += 50;
            }

            using (var titleFont = new Font(Font, FontStyle.Bold))
            using (var titleBrush = new SolidBrush(_textColor))
            using (var msgBrush = new SolidBrush(_subTextColor))
            using (var sf = new StringFormat { Trimming = StringTrimming.EllipsisCharacter })
            {
                g.DrawString(_title, titleFont, titleBrush, new Rectangle(24, 16, Width - 80, 30), sf);
                g.DrawString(_message, Font, msgBrush, new Rectangle(iconX, 50, Width - iconX - 30, Height - 110), sf);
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
        }

        private void DrawModernIcon(Graphics g, int x, int y, ModernMessageIcon icon)
        {
            using (var pen = new Pen(Color.White, 3) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            using (var brush = new SolidBrush(Color.White))
            {
                if (icon == ModernMessageIcon.Info)
                {
                    pen.Color = Color.FromArgb(0, 180, 255); brush.Color = pen.Color;
                    g.DrawEllipse(pen, new Rectangle(x, y, 36, 36));
                    g.FillEllipse(brush, new Rectangle(x + 15, y + 8, 6, 6));
                    g.DrawLine(pen, x + 18, y + 16, x + 18, y + 26);
                }
                else if (icon == ModernMessageIcon.Warning)
                {
                    pen.Color = Color.FromArgb(255, 160, 0); brush.Color = pen.Color;
                    g.DrawEllipse(pen, new Rectangle(x, y, 36, 36));
                    g.DrawLine(pen, x + 18, y + 8, x + 18, y + 22);
                    g.FillEllipse(brush, new Rectangle(x + 15, y + 26, 6, 6));
                }
                else if (icon == ModernMessageIcon.Error)
                {
                    pen.Color = Color.FromArgb(255, 50, 50); brush.Color = pen.Color;
                    g.DrawEllipse(pen, new Rectangle(x, y, 36, 36));
                    g.DrawLine(pen, x + 10, y + 10, x + 26, y + 26);
                    g.DrawLine(pen, x + 26, y + 10, x + 10, y + 26);
                }
                else if (icon == ModernMessageIcon.Success)
                {
                    pen.Color = Color.FromArgb(0, 220, 100); brush.Color = pen.Color;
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