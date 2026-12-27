using Podargus.UI.WinForms.Core.Animation;
using Podargus.UI.WinForms.Core.Rendering;
using Podargus.UI.WinForms.ModernDialogs.Enums;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Podargus.UI.WinForms.ModernDialogs.Helpers
{
    /// <summary>
    /// Internal implementation of the floating notification.
    /// </summary>
    [DebuggerStepThrough]
    internal class ToasterForm : LayeredForm
    {
        private static readonly object AnimationKey = new object();

        private Color _backColor;
        private Color _borderColor;
        private Color _outerBorderColor = Color.Empty;
        private Color _textColor;
        private Color _subTextColor;
        private int _cornerRadius = 10;
        private bool _useGlow;
        private readonly ModernToastOptions _options;
        private readonly Font _titleFont;
        private Rectangle _titleRect;
        private Rectangle _messageRect;

        private readonly string _title;
        private readonly string _message;
        private readonly ToasterType _type;
        private int _duration;
        private readonly int _initialDuration;
        private float _progress = 1f;
        private Rectangle _closeRect;
        private bool _hoverClose = false;

        private int _state = 0; // 0 = Fade In, 1 = Counting, 2 = Fade Out

        public Screen? ScreenTarget { get; set; }
        public ModernToastPlacement Placement { get; }
        public Point? ManualLocation { get; }

        public ToasterForm(string title, string message, ToasterType type, int duration, ModernToastOptions? options = null)
        {
            _title = title;
            _message = message;
            _type = type;
            _duration = duration;
            _initialDuration = duration;
            _opacity = 0;
            _options = options ?? new ModernToastOptions();
            Placement = _options.Placement;
            ManualLocation = _options.Location;
            if (Placement == ModernToastPlacement.Manual && !ManualLocation.HasValue)
                Placement = ModernToastPlacement.BottomRight;

            ApplyTheme();
            Font = ModernDialogOptionHelper.CreateBodyFont(_options, "Segoe UI Variable Display", 9f);
            _titleFont = ModernDialogOptionHelper.CreateTitleFont(Font, _options, FontStyle.Bold);
            CalculateLayout();
            if (Placement == ModernToastPlacement.Manual && ManualLocation.HasValue)
                Location = ManualLocation.Value;

            AnimationScheduler.StartTicker(this, AnimationKey, OnAnimationTick);
        }

        private void CalculateLayout()
        {
            int width = _options.Width ?? 350;
            using (var g = Graphics.FromHwnd(IntPtr.Zero))
            using (var sf = CreateTextFormat())
            {
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                if (_options.AutoSize && !_options.Width.HasValue && !_options.WrapText)
                {
                    SizeF titleS = g.MeasureString(_title, _titleFont, int.MaxValue, sf);
                    SizeF msgS = g.MeasureString(_message, Font, int.MaxValue, sf);
                    int textWidthNeeded = (int)Math.Ceiling(Math.Max(titleS.Width, msgS.Width));
                    width = Math.Max(width, textWidthNeeded + 100 + 24);
                }

                width = Math.Max(180, width);
                int textWidth = Math.Max(1, width - 100);
                SizeF titleMeasure = g.MeasureString(_title, _titleFont,
                    _options.WrapText ? textWidth : int.MaxValue, sf);
                int titleHeight = Math.Max(25, (int)Math.Ceiling(titleMeasure.Height));
                int messageY = 18 + titleHeight + 2;
                int height;
                if (_options.AutoSize && !_options.Height.HasValue)
                {
                    SizeF msgMeasure = g.MeasureString(_message, Font,
                        _options.WrapText ? textWidth : int.MaxValue, sf);
                    height = Math.Max(90, messageY + (int)Math.Ceiling(msgMeasure.Height) + 5);
                }
                else
                {
                    height = _options.Height ?? 90;
                }

                height = Math.Max(50, height);
                _titleRect = new Rectangle(64, 18, textWidth, titleHeight);
                _messageRect = new Rectangle(64, messageY, textWidth, Math.Max(0, height - messageY - 5));
                _closeRect = new Rectangle(width - 32, 12, 20, 20);
                Size = new Size(width, height);
            }
        }

        private StringFormat CreateTextFormat()
        {
            var format = new StringFormat { Trimming = StringTrimming.EllipsisCharacter };
            if (!_options.WrapText) format.FormatFlags |= StringFormatFlags.NoWrap;
            return format;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                AnimationScheduler.CancelAll(this);
                _titleFont?.Dispose();
                Font?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void ApplyTheme()
        {
            var tokens = ModernDialogThemeResolver.ResolveTokens();
            _backColor = tokens.Surface;
            _textColor = tokens.TextPrimary;
            _subTextColor = tokens.TextSecondary;
            _cornerRadius = tokens.CornerRadius;
            _useGlow = tokens.UseGlow;

            switch (_type)
            {
                case ToasterType.Info: _borderColor = tokens.Info; break;
                case ToasterType.Success: _borderColor = tokens.Success; break;
                case ToasterType.Warning: _borderColor = tokens.Warning; break;
                case ToasterType.Error: _borderColor = tokens.Error; break;
            }

            if (_options.BackgroundColor is Color background) _backColor = background;
            if (_options.ForegroundColor is Color foreground)
            {
                _textColor = foreground;
                _subTextColor = foreground;
            }
            if (_options.SecondaryTextColor is Color secondary) _subTextColor = secondary;
            if (_options.AccentColor is Color accent) _borderColor = accent;
            _outerBorderColor = _options.BorderColor ?? Color.Empty;
        }

        private void OnAnimationTick(TimeSpan elapsed)
        {
            if (IsDisposed) return;
            float deltaMs = (float)elapsed.TotalMilliseconds;
            if (deltaMs <= 0f) return;
            bool needsRedraw = false;

            if (_state == 0)
            {
                _opacity += deltaMs / 160f;
                if (_opacity >= 1f) { _opacity = 1f; _state = 1; }
                needsRedraw = true;
            }
            else if (_state == 1)
            {
                if (_initialDuration > 0)
                {
                    _duration -= (int)Math.Round(deltaMs);
                    _progress = (float)_duration / _initialDuration;
                    if (_progress < 0) _progress = 0;

                    if (_duration <= 0) _state = 2;
                    needsRedraw = true;
                }
                else
                {
                    AnimationScheduler.StopTicker(this, AnimationKey);
                }
            }
            else if (_state == 2)
            {
                _opacity -= deltaMs / 160f;
                if (_opacity <= 0f)
                {
                    AnimationScheduler.StopTicker(this, AnimationKey);
                    Close();
                    return;
                }
                needsRedraw = true;
            }

            if (needsRedraw) Invalidate();
        }

        protected override void OnDraw(Graphics g)
        {
            Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var bgPath = GraphicsPathFactory.CreateRoundedRectangle(bounds, _cornerRadius))
            {
                // 1. Draw rounded background
                using (var bgBrush = new SolidBrush(_backColor))
                    g.FillPath(bgBrush, bgPath);

                // FIX 4: Clip strictly inside the rounded shape
                g.SetClip(bgPath);

                if (_useGlow)
                {
                    using (var glowPen = new Pen(ColorUtilities.WithAlpha(_borderColor, 100), 4))
                    using (var corePen = new Pen(_borderColor, 1))
                    {
                        g.DrawPath(glowPen, bgPath);
                        g.DrawPath(corePen, bgPath);
                    }
                }
                else
                {
                    // Accent bar is now cleanly clipped inside the curve
                    using (var sideBrush = new SolidBrush(_borderColor))
                        g.FillRectangle(sideBrush, new Rectangle(0, 0, 6, Height));
                }

                // Progress countdown bar at the bottom
                if (_initialDuration > 0 && _state == 1)
                {
                    Rectangle progRect = new Rectangle(0, Height - 4, Width, 4);
                    int progWidth = Math.Max(0, (int)(progRect.Width * _progress));
                    using (var progBrush = new SolidBrush(_borderColor))
                        g.FillRectangle(progBrush, new Rectangle(progRect.X, progRect.Y, progWidth, progRect.Height));
                }

                // Release clip for text and icon rendering
                g.ResetClip();
            }

            // Draw Icon
            int iconX = 20, iconY = 20;
            using (var pen = new Pen(_borderColor, 3) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            using (var brush = new SolidBrush(_borderColor))
            {
                if (_type == ToasterType.Info)
                {
                    g.DrawEllipse(pen, new Rectangle(iconX, iconY, 32, 32));
                    g.FillEllipse(brush, new Rectangle(iconX + 13, iconY + 6, 6, 6));
                    g.DrawLine(pen, iconX + 16, iconY + 14, iconX + 16, iconY + 24);
                }
                else if (_type == ToasterType.Success)
                {
                    g.DrawEllipse(pen, new Rectangle(iconX, iconY, 32, 32));
                    g.DrawLine(pen, iconX + 8, iconY + 16, iconX + 14, iconY + 22);
                    g.DrawLine(pen, iconX + 14, iconY + 22, iconX + 26, iconY + 10);
                }
                else if (_type == ToasterType.Warning)
                {
                    g.DrawEllipse(pen, new Rectangle(iconX, iconY, 32, 32));
                    g.DrawLine(pen, iconX + 16, iconY + 6, iconX + 16, iconY + 20);
                    g.FillEllipse(brush, new Rectangle(iconX + 13, iconY + 24, 6, 6));
                }
                else if (_type == ToasterType.Error)
                {
                    g.DrawEllipse(pen, new Rectangle(iconX, iconY, 32, 32));
                    g.DrawLine(pen, iconX + 9, iconY + 9, iconX + 23, iconY + 23);
                    g.DrawLine(pen, iconX + 23, iconY + 9, iconX + 9, iconY + 23);
                }
            }

            // Draw Text
            using (var titleBrush = new SolidBrush(_textColor))
            using (var msgBrush = new SolidBrush(_subTextColor))
            using (var sf = CreateTextFormat())
            {
                g.DrawString(_title, _titleFont, titleBrush, _titleRect, sf);
                g.DrawString(_message, Font, msgBrush, _messageRect, sf);
            }

            // Close button (bounds are calculated by CalculateLayout)
            if (_hoverClose)
            {
                using (var b = new SolidBrush(Color.FromArgb(40, 255, 255, 255)))
                using (var p = GraphicsPathFactory.CreateRoundedRectangle(_closeRect, 4))
                    g.FillPath(b, p);
            }
            using (var crossPen = new Pen(_subTextColor, 2) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                g.DrawLine(crossPen, _closeRect.Left + 5, _closeRect.Top + 5, _closeRect.Right - 5, _closeRect.Bottom - 5);
                g.DrawLine(crossPen, _closeRect.Right - 5, _closeRect.Top + 5, _closeRect.Left + 5, _closeRect.Bottom - 5);
            }

            if (_outerBorderColor != Color.Empty)
            {
                using (var borderPath = GraphicsPathFactory.CreateRoundedRectangle(bounds, _cornerRadius))
                using (var borderPen = new Pen(_outerBorderColor, 1.5f))
                    g.DrawPath(borderPen, borderPath);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            bool newHover = _closeRect.Contains(e.Location);
            if (newHover != _hoverClose)
            {
                _hoverClose = newHover;
                Cursor = _hoverClose ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (_closeRect.Contains(e.Location))
            {
                _state = 2;
                AnimationScheduler.StartTicker(this, AnimationKey, OnAnimationTick);
            }
        }
    }
}
