//using System;
//using System.Collections.Generic;
//using System.Diagnostics;
//using System.Drawing;
//using System.Drawing.Drawing2D;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace GRIT.UI.Controls.WinForms.ModernTrackBar.Controls
//{
//    [DebuggerStepThrough]
//    internal class FlatSlider : Control
//    {
//        private double _min = 0.0, _max = 100.0, _value = 0.0;
//        private bool _isDragging = false;
//        private bool _isHovered = false;

//        public bool Inverted { get; set; } = false;
//        public bool IsRoundOfValue { get; set; } = false;

//        public Color TrackerGradientStart { get; set; } = Color.FromArgb(218, 37, 29);
//        public Color TrackerGradientEnd { get; set; } = Color.FromArgb(255, 87, 34);
//        public Color TrackEmptyColor { get; set; } = Color.FromArgb(220, 220, 225);
//        public Color ThumbColor { get; set; } = Color.White;
//        public Color ThumbBorderColor { get; set; } = Color.FromArgb(218, 37, 29);

//        public double SmallChange { get; set; } = 1.0;
//        public double LargeChange { get; set; } = 5.0;

//        public event EventHandler ValueChanged;

//        public double Minimum { get => _min; set { _min = value; Invalidate(); } }
//        public double Maximum { get => _max; set { _max = value; Invalidate(); } }

//        public double Value
//        {
//            get => _value;
//            set
//            {
//                // Clamp value to min/max bounds
//                double target = Math.Max(_min, Math.Min(_max, value));

//                //  If IsRoundOfValue is true, round to nearest whole number
//                if (IsRoundOfValue)
//                {
//                    target = Math.Round(target, MidpointRounding.AwayFromZero);
//                }

//                if (Math.Abs(_value - target) > double.Epsilon)
//                {
//                    _value = target;
//                    ValueChanged?.Invoke(this, EventArgs.Empty);
//                }
//                Invalidate();
//            }
//        }

//        public FlatSlider()
//        {
//            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor | ControlStyles.Selectable, true);
//            this.BackColor = Color.Transparent;
//            this.Cursor = Cursors.Hand;
//            this.TabStop = true;
//        }

//        #region MOUSE & FOCUS HANDLING

//        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
//        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
//        protected override void OnMouseEnter(EventArgs e) { _isHovered = true; Invalidate(); base.OnMouseEnter(e); }
//        protected override void OnMouseLeave(EventArgs e) { _isHovered = false; Invalidate(); base.OnMouseLeave(e); }

//        protected override void OnMouseDown(MouseEventArgs e)
//        {
//            this.Focus();
//            if (e.Button == MouseButtons.Left) { _isDragging = true; UpdateValueFromMouse(e.X); }
//            base.OnMouseDown(e);
//        }

//        protected override void OnMouseMove(MouseEventArgs e)
//        {
//            if (_isDragging) UpdateValueFromMouse(e.X);
//            base.OnMouseMove(e);
//        }

//        protected override void OnMouseUp(MouseEventArgs e) { _isDragging = false; Invalidate(); base.OnMouseUp(e); }

//        private void UpdateValueFromMouse(int mouseX)
//        {
//            int maxThumbSize = 24;
//            int trackX = maxThumbSize / 2;
//            int trackWidth = this.Width - maxThumbSize;

//            if (trackWidth <= 0) return;

//            float percent = (float)(mouseX - trackX) / trackWidth;
//            percent = Math.Max(0f, Math.Min(1f, percent));

//            if (Inverted)
//                Value = _max - percent * (_max - _min);
//            else
//                Value = _min + percent * (_max - _min);
//        }

//        #endregion

//        #region KEYBOARD HANDLING

//        protected override bool IsInputKey(Keys keyData)
//        {
//            switch (keyData)
//            {
//                case Keys.Right:
//                case Keys.Left:
//                case Keys.Up:
//                case Keys.Down:
//                    return true;
//            }
//            return base.IsInputKey(keyData);
//        }

//        protected override void OnKeyDown(KeyEventArgs e)
//        {
//            base.OnKeyDown(e);

//            if (Inverted)
//            {
//                if (e.KeyCode == Keys.Left || e.KeyCode == Keys.Up) Value += SmallChange;
//                else if (e.KeyCode == Keys.Right || e.KeyCode == Keys.Down) Value -= SmallChange;
//                else if (e.KeyCode == Keys.PageUp) Value += LargeChange;
//                else if (e.KeyCode == Keys.PageDown) Value -= LargeChange;
//                else if (e.KeyCode == Keys.Home) Value = Maximum;
//                else if (e.KeyCode == Keys.End) Value = Minimum;
//            }
//            else
//            {
//                if (e.KeyCode == Keys.Left || e.KeyCode == Keys.Down) Value -= SmallChange;
//                else if (e.KeyCode == Keys.Right || e.KeyCode == Keys.Up) Value += SmallChange;
//                else if (e.KeyCode == Keys.PageDown) Value -= LargeChange;
//                else if (e.KeyCode == Keys.PageUp) Value += LargeChange;
//                else if (e.KeyCode == Keys.Home) Value = Minimum;
//                else if (e.KeyCode == Keys.End) Value = Maximum;
//            }
//        }

//        #endregion

//        #region CUSTOM PAINTING

//        protected override void OnPaint(PaintEventArgs e)
//        {
//            base.OnPaint(e);
//            Graphics g = e.Graphics;
//            g.SmoothingMode = SmoothingMode.AntiAlias;

//            int thumbSize = (_isDragging || _isHovered) ? 22 : 18;
//            int trackHeight = 6;

//            int maxThumbSize = 24;
//            int trackX = maxThumbSize / 2;
//            int trackY = (this.Height - trackHeight) / 2;
//            int trackWidth = this.Width - maxThumbSize;

//            if (trackWidth <= 0) return;

//            using (GraphicsPath bgPath = GetRoundedRect(new Rectangle(trackX, trackY, trackWidth, trackHeight), trackHeight / 2))
//            using (SolidBrush bgBrush = new SolidBrush(TrackEmptyColor))
//                g.FillPath(bgBrush, bgPath);

//            double range = _max - _min;
//            float percentVal = range > 0 ? (float)((_value - _min) / range) : 0f;

//            if (float.IsNaN(percentVal) || float.IsInfinity(percentVal)) percentVal = 0f;
//            percentVal = Math.Max(0f, Math.Min(1f, percentVal));

//            if (Inverted)
//                percentVal = 1f - percentVal;

//            int valX = trackX + (int)(percentVal * trackWidth);

//            Rectangle fillRect;

//            if (_min < 0 && _max > 0)
//            {
//                float percentZero = (float)((0 - _min) / range);
//                if (Inverted) percentZero = 1f - percentZero;
//                int zeroX = trackX + (int)(percentZero * trackWidth);

//                if (valX >= zeroX)
//                    fillRect = new Rectangle(zeroX, trackY, valX - zeroX, trackHeight);
//                else
//                    fillRect = new Rectangle(valX, trackY, zeroX - valX, trackHeight);
//            }
//            else
//            {
//                fillRect = new Rectangle(trackX, trackY, valX - trackX, trackHeight);
//            }

//            if (fillRect.Width > 0)
//            {
//                using (GraphicsPath fillPath = GetRoundedRect(fillRect, trackHeight / 2))
//                using (LinearGradientBrush fillBrush = new LinearGradientBrush(fillRect, TrackerGradientStart, TrackerGradientEnd, LinearGradientMode.Horizontal))
//                    g.FillPath(fillBrush, fillPath);
//            }

//            int thumbX = valX - (thumbSize / 2);
//            int thumbY = (this.Height - thumbSize) / 2;
//            Rectangle thumbRect = new Rectangle(thumbX, thumbY, thumbSize, thumbSize);

//            if (this.Focused)
//            {
//                int glowSize = thumbSize + 6;
//                Rectangle glowRect = new Rectangle(thumbX - 3, thumbY - 3, glowSize, glowSize);
//                using (SolidBrush focusBrush = new SolidBrush(Color.FromArgb(80, TrackerGradientEnd)))
//                    g.FillEllipse(focusBrush, glowRect);
//            }

//            using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(50, 0, 0, 0)))
//                g.FillEllipse(shadowBrush, thumbRect.X + 1, thumbRect.Y + 2, thumbSize, thumbSize);

//            using (SolidBrush thumbBrush = new SolidBrush(ThumbColor))
//            using (Pen thumbPen = new Pen(ThumbBorderColor, (_isDragging ? 3.5f : 2.5f)))
//            {
//                g.FillEllipse(thumbBrush, thumbRect);
//                g.DrawEllipse(thumbPen, thumbRect);
//            }
//        }

//        private GraphicsPath GetRoundedRect(Rectangle bounds, int radius)
//        {
//            int diameter = radius * 2;
//            Size size = new Size(diameter, diameter);
//            Rectangle arc = new Rectangle(bounds.Location, size);
//            GraphicsPath path = new GraphicsPath();

//            if (radius == 0) { path.AddRectangle(bounds); return path; }

//            path.AddArc(arc, 180, 90); arc.X = bounds.Right - diameter;
//            path.AddArc(arc, 270, 90); arc.Y = bounds.Bottom - diameter;
//            path.AddArc(arc, 0, 90); arc.X = bounds.Left;
//            path.AddArc(arc, 90, 90);

//            path.CloseFigure();
//            return path;
//        }

//        #endregion
//    }
//}












using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GRIT.UI.Controls.WinForms.ModernTrackBar.Controls
{
    [DebuggerStepThrough]
    [ToolboxItem(false)]
    internal class FlatSlider : Control
    {
        private double _min = 0.0;
        private double _max = 100.0;
        private double _value = 0.0;
        private bool _isDragging = false;
        private bool _isHovered = false;

        public bool Inverted { get; set; } = false;
        public bool IsRoundOfValue { get; set; } = false;

        public Color TrackerGradientStart { get; set; } = Color.FromArgb(218, 37, 29);
        public Color TrackerGradientEnd { get; set; } = Color.FromArgb(255, 87, 34);
        public Color TrackEmptyColor { get; set; } = Color.FromArgb(220, 220, 225);
        public Color ThumbColor { get; set; } = Color.White;
        public Color ThumbBorderColor { get; set; } = Color.FromArgb(218, 37, 29);

        public double SmallChange { get; set; } = 1.0;
        public double LargeChange { get; set; } = 5.0;

        public event EventHandler ValueChanged;

        public double Minimum
        {
            get => _min;
            set
            {
                _min = value;
                if (_min > _max) _max = _min;
                Value = _value; // Re-clamp value within valid range
                Invalidate();
            }
        }

        public double Maximum
        {
            get => _max;
            set
            {
                _max = value;
                if (_max < _min) _min = _max;
                Value = _value; // Re-clamp value within valid range
                Invalidate();
            }
        }

        public double Value
        {
            get => _value;
            set
            {
                double target = Math.Max(_min, Math.Min(_max, value));

                if (IsRoundOfValue)
                {
                    target = Math.Round(target, MidpointRounding.AwayFromZero);
                }

                if (Math.Abs(_value - target) > double.Epsilon)
                {
                    _value = target;
                    ValueChanged?.Invoke(this, EventArgs.Empty);
                }
                Invalidate();
            }
        }

        public FlatSlider()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.SupportsTransparentBackColor |
                     ControlStyles.Selectable |
                     ControlStyles.ResizeRedraw, true);

            this.BackColor = Color.Transparent;
            this.Cursor = Cursors.Hand;
            this.TabStop = true;
        }

        #region MOUSE & FOCUS HANDLING

        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
        protected override void OnMouseEnter(EventArgs e) { _isHovered = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _isHovered = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            this.Focus();
            if (e.Button == MouseButtons.Left)
            {
                _isDragging = true;
                this.Capture = true;
                UpdateValueFromMouse(e.X);
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (_isDragging) UpdateValueFromMouse(e.X);
            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            _isDragging = false;
            this.Capture = false;
            Invalidate();
            base.OnMouseUp(e);
        }

        private void UpdateValueFromMouse(int mouseX)
        {
            int maxThumbSize = 24;
            int trackX = maxThumbSize / 2;
            int trackWidth = this.Width - maxThumbSize;

            if (trackWidth <= 0) return;

            float percent = (float)(mouseX - trackX) / trackWidth;
            percent = Math.Max(0f, Math.Min(1f, percent));

            if (Inverted)
                Value = _max - percent * (_max - _min);
            else
                Value = _min + percent * (_max - _min);
        }

        #endregion

        #region KEYBOARD HANDLING

        protected override bool IsInputKey(Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Right:
                case Keys.Left:
                case Keys.Up:
                case Keys.Down:
                    return true;
            }
            return base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (Inverted)
            {
                if (e.KeyCode == Keys.Left || e.KeyCode == Keys.Up) Value += SmallChange;
                else if (e.KeyCode == Keys.Right || e.KeyCode == Keys.Down) Value -= SmallChange;
                else if (e.KeyCode == Keys.PageUp) Value += LargeChange;
                else if (e.KeyCode == Keys.PageDown) Value -= LargeChange;
                else if (e.KeyCode == Keys.Home) Value = Maximum;
                else if (e.KeyCode == Keys.End) Value = Minimum;
            }
            else
            {
                if (e.KeyCode == Keys.Left || e.KeyCode == Keys.Down) Value -= SmallChange;
                else if (e.KeyCode == Keys.Right || e.KeyCode == Keys.Up) Value += SmallChange;
                else if (e.KeyCode == Keys.PageDown) Value -= LargeChange;
                else if (e.KeyCode == Keys.PageUp) Value += LargeChange;
                else if (e.KeyCode == Keys.Home) Value = Minimum;
                else if (e.KeyCode == Keys.End) Value = Maximum;
            }
        }

        #endregion

        #region CUSTOM PAINTING

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int thumbSize = (_isDragging || _isHovered) ? 22 : 18;
            int trackHeight = 6;

            int maxThumbSize = 24;
            int trackX = maxThumbSize / 2;
            int trackY = (this.Height - trackHeight) / 2;
            int trackWidth = this.Width - maxThumbSize;

            if (trackWidth <= 0 || this.Height <= 0) return;

            // Draw Background Track
            using (GraphicsPath bgPath = GetRoundedRect(new Rectangle(trackX, trackY, trackWidth, trackHeight), trackHeight / 2))
            using (SolidBrush bgBrush = new SolidBrush(TrackEmptyColor))
            {
                g.FillPath(bgBrush, bgPath);
            }

            double range = _max - _min;
            float percentVal = range > 0 ? (float)((_value - _min) / range) : 0f;

            if (float.IsNaN(percentVal) || float.IsInfinity(percentVal)) percentVal = 0f;
            percentVal = Math.Max(0f, Math.Min(1f, percentVal));

            if (Inverted)
                percentVal = 1f - percentVal;

            int valX = trackX + (int)(percentVal * trackWidth);

            Rectangle fillRect;
            if (_min < 0 && _max > 0)
            {
                float percentZero = (float)((0 - _min) / range);
                if (Inverted) percentZero = 1f - percentZero;
                int zeroX = trackX + (int)(percentZero * trackWidth);

                if (valX >= zeroX)
                    fillRect = new Rectangle(zeroX, trackY, valX - zeroX, trackHeight);
                else
                    fillRect = new Rectangle(valX, trackY, zeroX - valX, trackHeight);
            }
            else
            {
                fillRect = new Rectangle(trackX, trackY, valX - trackX, trackHeight);
            }

            // Draw Active Gradient Track (safe check: width must be > 0)
            if (fillRect.Width > 0 && fillRect.Height > 0)
            {
                using (GraphicsPath fillPath = GetRoundedRect(fillRect, trackHeight / 2))
                using (LinearGradientBrush fillBrush = new LinearGradientBrush(fillRect, TrackerGradientStart, TrackerGradientEnd, LinearGradientMode.Horizontal))
                {
                    g.FillPath(fillBrush, fillPath);
                }
            }

            // Draw Thumb
            int thumbX = valX - (thumbSize / 2);
            int thumbY = (this.Height - thumbSize) / 2;
            Rectangle thumbRect = new Rectangle(thumbX, thumbY, thumbSize, thumbSize);

            if (this.Focused)
            {
                int glowSize = thumbSize + 6;
                Rectangle glowRect = new Rectangle(thumbX - 3, thumbY - 3, glowSize, glowSize);
                using (SolidBrush focusBrush = new SolidBrush(Color.FromArgb(80, TrackerGradientEnd)))
                {
                    g.FillEllipse(focusBrush, glowRect);
                }
            }

            using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(50, 0, 0, 0)))
            {
                g.FillEllipse(shadowBrush, thumbRect.X + 1, thumbRect.Y + 2, thumbSize, thumbSize);
            }

            using (SolidBrush thumbBrush = new SolidBrush(ThumbColor))
            using (Pen thumbPen = new Pen(ThumbBorderColor, (_isDragging ? 3.5f : 2.5f)))
            {
                g.FillEllipse(thumbBrush, thumbRect);
                g.DrawEllipse(thumbPen, thumbRect);
            }
        }

        private GraphicsPath GetRoundedRect(Rectangle bounds, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            if (bounds.Width <= 0 || bounds.Height <= 0) return path;

            int maxRadius = Math.Min(bounds.Width, bounds.Height) / 2;
            if (radius > maxRadius) radius = maxRadius;
            if (radius <= 0) { path.AddRectangle(bounds); return path; }

            int diameter = radius * 2;
            Size size = new Size(diameter, diameter);
            Rectangle arc = new Rectangle(bounds.Location, size);

            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);

            path.CloseFigure();
            return path;
        }

        #endregion
    }
}
