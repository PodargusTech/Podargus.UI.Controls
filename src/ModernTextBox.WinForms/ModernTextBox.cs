//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace Podargus.UI.Controls.WinForms.ModernTextBox
//{
//    public partial class ModernTextBox : UserControl
//    {
//        public ModernTextBox()
//        {
//            InitializeComponent();
//        }
//    }
//}



using Podargus.UI.Controls.WinForms.ModernTextBox.Enums;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Podargus.UI.Controls.WinForms.ModernTextBox
{
    //[DebuggerStepThrough]
    //[DefaultEvent("TextChanged")]
    //[ToolboxItem(true)]
    //[Description("An advanced, hardware-accelerated text input with glowing focus borders and inline icons.")]
    //public partial class ModernTextBox : Control
    //{
    //    private TextBox _textBox;
    //    private ThemeMode _themeMode = ThemeMode.Dark;
    //    private TextBoxStyle _controlStyle = TextBoxStyle.DashboardPremium;
    //    private TextBoxType _textBoxType = TextBoxType.Standard;

    //    private string _placeholderText = "Enter text...";
    //    private bool _isFocused = false;
    //    private bool _isHovered = false;
    //    private int _borderRadius = 6;

    //    private Rectangle _iconRightBounds;
    //    private bool _iconRightHovered = false;
    //    private bool _passwordRevealed = false;

    //    public event EventHandler TextChanged;

    //    public ModernTextBox()
    //    {
    //        SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw, true);
    //        BackColor = Color.Transparent;
    //        Padding = new Padding(12, 10, 35, 10);
    //        Size = new Size(250, 40);
    //        Font = new Font("Segoe UI", 10f);

    //        _textBox = new TextBox
    //        {
    //            BorderStyle = BorderStyle.None,
    //            Dock = DockStyle.Fill,
    //            Font = this.Font
    //        };

    //        _textBox.GotFocus += (s, e) => { _isFocused = true; Invalidate(); };
    //        _textBox.LostFocus += (s, e) => { _isFocused = false; Invalidate(); };
    //        _textBox.MouseEnter += (s, e) => { _isHovered = true; Invalidate(); };
    //        _textBox.MouseLeave += (s, e) => { _isHovered = false; Invalidate(); };
    //        _textBox.TextChanged += (s, e) => { TextChanged?.Invoke(this, e); Invalidate(); };

    //        this.Controls.Add(_textBox);
    //        ApplyTheme();
    //    }

    //    #region PROPERTIES

    //    [Category("Modern Behavior")]
    //    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    //    public override string Text { get => _textBox.Text; set { _textBox.Text = value; Invalidate(); } }

    //    [Category("Modern Appearance")]
    //    public string PlaceholderText { get => _placeholderText; set { _placeholderText = value; Invalidate(); } }

    //    [Category("Modern Appearance")]
    //    [DefaultValue(TextBoxType.Standard)]
    //    public TextBoxType Type
    //    {
    //        get => _textBoxType;
    //        set
    //        {
    //            _textBoxType = value;
    //            _textBox.UseSystemPasswordChar = (_textBoxType == TextBoxType.Password && !_passwordRevealed);
    //            Padding = new Padding(_textBoxType == TextBoxType.Search ? 35 : 12, Padding.Top, 35, Padding.Bottom);
    //            Invalidate();
    //        }
    //    }

    //    [Category("Modern Appearance")]
    //    [DefaultValue(ThemeMode.Dark)]
    //    public ThemeMode Theme { get => _themeMode; set { _themeMode = value; ApplyTheme(); } }

    //    [Category("Modern Appearance")]
    //    [DefaultValue(TextBoxStyle.DashboardPremium)]
    //    public TextBoxStyle Style { get => _controlStyle; set { _controlStyle = value; ApplyTheme(); } }

    //    #endregion

    //    private void ApplyTheme()
    //    {
    //        bool isDark = _themeMode == ThemeMode.Dark;
    //        _textBox.BackColor = GetBackgroundColor();
    //        _textBox.ForeColor = isDark ? Color.White : Color.Black;
    //        _borderRadius = _controlStyle == TextBoxStyle.Cyberpunk ? 0 : 6;
    //        if (_controlStyle == TextBoxStyle.SoftNeumorphic) _borderRadius = 10;
    //        Invalidate();
    //    }

    //    protected override void OnResize(EventArgs e)
    //    {
    //        base.OnResize(e);
    //        _textBox.Location = new Point(Padding.Left, (Height - _textBox.Height) / 2);
    //    }

    //    protected override void OnPaint(PaintEventArgs e)
    //    {
    //        base.OnPaint(e);
    //        Graphics g = e.Graphics;
    //        g.SmoothingMode = SmoothingMode.AntiAlias;

    //        Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
    //        Color bgColor = GetBackgroundColor();
    //        Color borderColor = GetBorderColor();

    //        using (GraphicsPath path = GetRoundedPath(rect, _borderRadius))
    //        {
    //            using (SolidBrush brush = new SolidBrush(bgColor)) g.FillPath(brush, path);

    //            if (_controlStyle == TextBoxStyle.MaterialFlat)
    //            {
    //                using (Pen pen = new Pen(borderColor, _isFocused ? 2 : 1))
    //                    g.DrawLine(pen, rect.Left, rect.Bottom, rect.Right, rect.Bottom);
    //            }
    //            else
    //            {
    //                using (Pen pen = new Pen(borderColor, _isFocused ? 2 : 1)) g.DrawPath(pen, path);
    //                if (_isFocused && _controlStyle == TextBoxStyle.Cyberpunk)
    //                {
    //                    using (Pen glowPen = new Pen(Color.FromArgb(80, borderColor), 4)) g.DrawPath(glowPen, path);
    //                }
    //            }
    //        }

    //        if (string.IsNullOrEmpty(_textBox.Text) && !_textBox.Focused)
    //        {
    //            Color phColor = _themeMode == ThemeMode.Dark ? Color.FromArgb(120, 130, 140) : Color.FromArgb(150, 150, 150);
    //            using (SolidBrush phBrush = new SolidBrush(phColor))
    //            using (StringFormat sf = new StringFormat { LineAlignment = StringAlignment.Center })
    //            {
    //                g.DrawString(_placeholderText, Font, phBrush, new RectangleF(Padding.Left - 2, 0, Width - Padding.Horizontal, Height), sf);
    //            }
    //        }

    //        if (_textBoxType == TextBoxType.Search)
    //        {
    //            using (Pen iconPen = new Pen(borderColor, 2))
    //            {
    //                g.DrawEllipse(iconPen, 12, (Height / 2) - 6, 10, 10);
    //                g.DrawLine(iconPen, 20, (Height / 2) + 2, 24, (Height / 2) + 6);
    //            }
    //        }

    //        _iconRightBounds = new Rectangle(Width - 30, (Height / 2) - 10, 20, 20);
    //        Color rightIconColor = _iconRightHovered ? GetAccentColor() : borderColor;

    //        if (_textBoxType == TextBoxType.Search && !string.IsNullOrEmpty(_textBox.Text))
    //        {
    //            using (Pen iconPen = new Pen(rightIconColor, 2))
    //            {
    //                g.DrawLine(iconPen, Width - 24, (Height / 2) - 4, Width - 16, (Height / 2) + 4);
    //                g.DrawLine(iconPen, Width - 16, (Height / 2) - 4, Width - 24, (Height / 2) + 4);
    //            }
    //        }
    //        else if (_textBoxType == TextBoxType.Password)
    //        {
    //            using (Pen iconPen = new Pen(rightIconColor, 1.5f))
    //            {
    //                g.DrawArc(iconPen, Width - 28, (Height / 2) - 5, 16, 10, 180, 180);
    //                g.DrawArc(iconPen, Width - 28, (Height / 2) - 5, 16, 10, 0, 180);
    //                if (_passwordRevealed) g.FillEllipse(new SolidBrush(rightIconColor), Width - 22, (Height / 2) - 2, 4, 4);
    //                else g.DrawLine(iconPen, Width - 27, (Height / 2) - 4, Width - 13, (Height / 2) + 4);
    //            }
    //        }
    //    }

    //    #region MOUSE INTERACTION FOR ICONS
    //    protected override void OnMouseMove(MouseEventArgs e)
    //    {
    //        base.OnMouseMove(e);
    //        bool hover = _iconRightBounds.Contains(e.Location);
    //        if (hover != _iconRightHovered)
    //        {
    //            _iconRightHovered = hover;
    //            Cursor = hover ? Cursors.Hand : Cursors.IBeam;
    //            Invalidate();
    //        }
    //    }

    //    protected override void OnMouseDown(MouseEventArgs e)
    //    {
    //        base.OnMouseDown(e);
    //        if (_iconRightBounds.Contains(e.Location))
    //        {
    //            if (_textBoxType == TextBoxType.Search) { _textBox.Text = ""; }
    //            else if (_textBoxType == TextBoxType.Password)
    //            {
    //                _passwordRevealed = !_passwordRevealed;
    //                _textBox.UseSystemPasswordChar = !_passwordRevealed;
    //            }
    //            Invalidate();
    //        }
    //        else { _textBox.Focus(); }
    //    }
    //    #endregion

    //    #region COLORS & GEOMETRY
    //    private Color GetBackgroundColor() { switch (_controlStyle) { case TextBoxStyle.DashboardPremium: return _themeMode == ThemeMode.Light ? Color.FromArgb(248, 250, 252) : Color.FromArgb(32, 32, 38); case TextBoxStyle.FluentGlass: return _themeMode == ThemeMode.Light ? Color.FromArgb(243, 244, 246) : Color.FromArgb(40, 40, 48); case TextBoxStyle.MaterialFlat: return _themeMode == ThemeMode.Light ? Color.FromArgb(245, 245, 245) : Color.FromArgb(24, 24, 24); case TextBoxStyle.SoftNeumorphic: return _themeMode == ThemeMode.Light ? Color.FromArgb(224, 229, 236) : Color.FromArgb(32, 38, 48); case TextBoxStyle.Cyberpunk: return Color.FromArgb(12, 12, 14); default: return Color.White; } }
    //    private Color GetAccentColor() { switch (_controlStyle) { case TextBoxStyle.DashboardPremium: return Color.FromArgb(0, 120, 212); case TextBoxStyle.FluentGlass: return Color.FromArgb(0, 180, 255); case TextBoxStyle.MaterialFlat: return Color.FromArgb(98, 0, 238); case TextBoxStyle.SoftNeumorphic: return Color.FromArgb(255, 87, 51); case TextBoxStyle.Cyberpunk: return Color.FromArgb(0, 255, 204); default: return Color.Blue; } }
    //    private Color GetBorderColor() { if (_isFocused) return GetAccentColor(); if (_isHovered) return _themeMode == ThemeMode.Light ? Color.FromArgb(180, 180, 180) : Color.FromArgb(100, 100, 100); return _themeMode == ThemeMode.Light ? Color.FromArgb(220, 220, 220) : Color.FromArgb(50, 50, 50); }
    //    private GraphicsPath GetRoundedPath(Rectangle rect, int radius) { GraphicsPath path = new GraphicsPath(); if (rect.Width <= 0 || rect.Height <= 0) return path; int r = Math.Max(0, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2)); if (r <= 0) { path.AddRectangle(rect); return path; } path.AddArc(rect.X, rect.Y, r * 2, r * 2, 180, 90); path.AddArc(rect.Right - r * 2, rect.Y, r * 2, r * 2, 270, 90); path.AddArc(rect.Right - r * 2, rect.Bottom - r * 2, r * 2, r * 2, 0, 90); path.AddArc(rect.X, rect.Bottom - r * 2, r * 2, r * 2, 90, 90); path.CloseFigure(); return path; }
    //    #endregion
    //}





    //[DebuggerStepThrough]
    //[DefaultEvent("TextChanged")]
    //[DefaultProperty("Text")]
    //[ToolboxItem(true)]
    //[Description("An advanced, hardware-accelerated text input with glowing focus borders and inline icons.")]
    //public partial class ModernTextBox : Control
    //{
    //    private TextBox _textBox;
    //    private ThemeMode _themeMode = ThemeMode.Dark;
    //    private TextBoxStyle _controlStyle = TextBoxStyle.DashboardPremium;
    //    private TextBoxType _textBoxType = TextBoxType.Standard;

    //    private string _placeholderText = "Enter text...";
    //    private bool _isFocused = false;
    //    private bool _isHovered = false;
    //    private int _borderRadius = 6;

    //    // Icon Bounds for click detection
    //    private Rectangle _iconRightBounds;
    //    private bool _iconRightHovered = false;
    //    private bool _passwordRevealed = false;

    //    public new event EventHandler TextChanged;

    //    public ModernTextBox()
    //    {
    //        SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw, true);
    //        BackColor = Color.Transparent;
    //        Padding = new Padding(12, 10, 35, 10);
    //        Size = new Size(250, 40);
    //        Font = new Font("Segoe UI", 10f);

    //        _textBox = new TextBox
    //        {
    //            BorderStyle = BorderStyle.None,
    //            Font = this.Font,
    //            TabStop = true
    //        };

    //        _textBox.GotFocus += (s, e) => { _isFocused = true; Invalidate(); };
    //        _textBox.LostFocus += (s, e) => { _isFocused = false; Invalidate(); };
    //        _textBox.MouseEnter += (s, e) => { _isHovered = true; Invalidate(); };
    //        _textBox.MouseLeave += (s, e) => { _isHovered = false; Invalidate(); };
    //        _textBox.TextChanged += (s, e) => { TextChanged?.Invoke(this, e); Invalidate(); };

    //        this.Controls.Add(_textBox);
    //        ApplyTheme();
    //        AdjustTextBoxLayout();
    //    }

    //    #region PROPERTIES

    //    [Category("Modern Behavior")]
    //    [Browsable(true)]
    //    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    //    [EditorBrowsable(EditorBrowsableState.Always)]
    //    public override string Text
    //    {
    //        get => _textBox != null ? _textBox.Text : base.Text;
    //        set
    //        {
    //            if (_textBox != null) _textBox.Text = value;
    //            base.Text = value;
    //            Invalidate();
    //        }
    //    }

    //    [Category("Modern Appearance")]
    //    public string PlaceholderText { get => _placeholderText; set { _placeholderText = value; Invalidate(); } }

    //    [Category("Modern Appearance")]
    //    [DefaultValue(TextBoxType.Standard)]
    //    public TextBoxType Type
    //    {
    //        get => _textBoxType;
    //        set
    //        {
    //            _textBoxType = value;
    //            if (_textBox != null) _textBox.UseSystemPasswordChar = (_textBoxType == TextBoxType.Password && !_passwordRevealed);
    //            Padding = new Padding(_textBoxType == TextBoxType.Search ? 35 : 12, Padding.Top, 35, Padding.Bottom);
    //            AdjustTextBoxLayout();
    //            Invalidate();
    //        }
    //    }

    //    [Category("Modern Appearance")]
    //    [DefaultValue(ThemeMode.Dark)]
    //    public ThemeMode Theme { get => _themeMode; set { _themeMode = value; ApplyTheme(); } }

    //    [Category("Modern Appearance")]
    //    [DefaultValue(TextBoxStyle.DashboardPremium)]
    //    public TextBoxStyle Style { get => _controlStyle; set { _controlStyle = value; ApplyTheme(); } }

    //    #endregion

    //    private void ApplyTheme()
    //    {
    //        if (_textBox == null) return; // Designer safeguard

    //        bool isDark = _themeMode == ThemeMode.Dark;
    //        _textBox.BackColor = GetBackgroundColor();
    //        _textBox.ForeColor = isDark ? Color.White : Color.Black;
    //        _borderRadius = _controlStyle == TextBoxStyle.Cyberpunk ? 0 : 6;
    //        if (_controlStyle == TextBoxStyle.SoftNeumorphic) _borderRadius = 10;
    //        Invalidate();
    //    }

    //    private void AdjustTextBoxLayout()
    //    {
    //        if (_textBox == null) return; // Designer safeguard
    //        _textBox.Width = this.Width - this.Padding.Left - this.Padding.Right;
    //        _textBox.Location = new Point(this.Padding.Left, (this.Height - _textBox.Height) / 2);
    //    }

    //    protected override void OnResize(EventArgs e)
    //    {
    //        base.OnResize(e);
    //        AdjustTextBoxLayout();
    //    }

    //    protected override void OnPaint(PaintEventArgs e)
    //    {
    //        base.OnPaint(e);
    //        Graphics g = e.Graphics;
    //        g.SmoothingMode = SmoothingMode.AntiAlias;

    //        Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
    //        Color bgColor = GetBackgroundColor();
    //        Color borderColor = GetBorderColor();

    //        using (GraphicsPath path = GetRoundedPath(rect, _borderRadius))
    //        {
    //            using (SolidBrush brush = new SolidBrush(bgColor)) g.FillPath(brush, path);

    //            if (_controlStyle == TextBoxStyle.MaterialFlat)
    //            {
    //                using (Pen pen = new Pen(borderColor, _isFocused ? 2 : 1))
    //                    g.DrawLine(pen, rect.Left, rect.Bottom, rect.Right, rect.Bottom);
    //            }
    //            else
    //            {
    //                using (Pen pen = new Pen(borderColor, _isFocused ? 2 : 1)) g.DrawPath(pen, path);
    //                if (_isFocused && _controlStyle == TextBoxStyle.Cyberpunk)
    //                {
    //                    using (Pen glowPen = new Pen(Color.FromArgb(80, borderColor), 4)) g.DrawPath(glowPen, path);
    //                }
    //            }
    //        }

    //        // Placeholder Text
    //        if (_textBox != null && string.IsNullOrEmpty(_textBox.Text) && !_textBox.Focused)
    //        {
    //            Color phColor = _themeMode == ThemeMode.Dark ? Color.FromArgb(120, 130, 140) : Color.FromArgb(150, 150, 150);
    //            using (SolidBrush phBrush = new SolidBrush(phColor))
    //            using (StringFormat sf = new StringFormat { LineAlignment = StringAlignment.Center })
    //            {
    //                g.DrawString(_placeholderText, Font, phBrush, new RectangleF(Padding.Left - 2, 0, Width - Padding.Horizontal, Height), sf);
    //            }
    //        }

    //        // Draw Left Icon (Search)
    //        if (_textBoxType == TextBoxType.Search)
    //        {
    //            using (Pen iconPen = new Pen(borderColor, 2))
    //            {
    //                g.DrawEllipse(iconPen, 12, (Height / 2) - 6, 10, 10);
    //                g.DrawLine(iconPen, 20, (Height / 2) + 2, 24, (Height / 2) + 6);
    //            }
    //        }

    //        // Draw Right Icon (Clear or Password Eye)
    //        _iconRightBounds = new Rectangle(Width - 30, (Height / 2) - 10, 20, 20);
    //        Color rightIconColor = _iconRightHovered ? GetAccentColor() : borderColor;

    //        if (_textBoxType == TextBoxType.Search && _textBox != null && !string.IsNullOrEmpty(_textBox.Text))
    //        {
    //            // Clear X Icon
    //            using (Pen iconPen = new Pen(rightIconColor, 2))
    //            {
    //                g.DrawLine(iconPen, Width - 24, (Height / 2) - 4, Width - 16, (Height / 2) + 4);
    //                g.DrawLine(iconPen, Width - 16, (Height / 2) - 4, Width - 24, (Height / 2) + 4);
    //            }
    //        }
    //        else if (_textBoxType == TextBoxType.Password)
    //        {
    //            // Eye Icon
    //            using (Pen iconPen = new Pen(rightIconColor, 1.5f))
    //            {
    //                g.DrawArc(iconPen, Width - 28, (Height / 2) - 5, 16, 10, 180, 180);
    //                g.DrawArc(iconPen, Width - 28, (Height / 2) - 5, 16, 10, 0, 180);
    //                if (_passwordRevealed) g.FillEllipse(new SolidBrush(rightIconColor), Width - 22, (Height / 2) - 2, 4, 4);
    //                else g.DrawLine(iconPen, Width - 27, (Height / 2) - 4, Width - 13, (Height / 2) + 4);
    //            }
    //        }
    //    }

    //    #region MOUSE INTERACTION FOR ICONS
    //    protected override void OnMouseMove(MouseEventArgs e)
    //    {
    //        base.OnMouseMove(e);
    //        bool hover = _iconRightBounds.Contains(e.Location);
    //        if (hover != _iconRightHovered)
    //        {
    //            _iconRightHovered = hover;
    //            Cursor = hover ? Cursors.Hand : Cursors.IBeam;
    //            Invalidate();
    //        }
    //    }

    //    protected override void OnMouseDown(MouseEventArgs e)
    //    {
    //        base.OnMouseDown(e);
    //        if (_iconRightBounds.Contains(e.Location))
    //        {
    //            if (_textBoxType == TextBoxType.Search) { _textBox.Text = ""; }
    //            else if (_textBoxType == TextBoxType.Password)
    //            {
    //                _passwordRevealed = !_passwordRevealed;
    //                _textBox.UseSystemPasswordChar = !_passwordRevealed;
    //            }
    //            Invalidate();
    //        }
    //        else { _textBox?.Focus(); }
    //    }
    //    #endregion

    //    #region COLORS & GEOMETRY
    //    private Color GetBackgroundColor() { switch (_controlStyle) { case TextBoxStyle.DashboardPremium: return _themeMode == ThemeMode.Light ? Color.FromArgb(248, 250, 252) : Color.FromArgb(32, 32, 38); case TextBoxStyle.FluentGlass: return _themeMode == ThemeMode.Light ? Color.FromArgb(243, 244, 246) : Color.FromArgb(40, 40, 48); case TextBoxStyle.MaterialFlat: return _themeMode == ThemeMode.Light ? Color.FromArgb(245, 245, 245) : Color.FromArgb(24, 24, 24); case TextBoxStyle.SoftNeumorphic: return _themeMode == ThemeMode.Light ? Color.FromArgb(224, 229, 236) : Color.FromArgb(32, 38, 48); case TextBoxStyle.Cyberpunk: return Color.FromArgb(12, 12, 14); default: return Color.White; } }
    //    private Color GetAccentColor() { switch (_controlStyle) { case TextBoxStyle.DashboardPremium: return Color.FromArgb(0, 120, 212); case TextBoxStyle.FluentGlass: return Color.FromArgb(0, 180, 255); case TextBoxStyle.MaterialFlat: return Color.FromArgb(98, 0, 238); case TextBoxStyle.SoftNeumorphic: return Color.FromArgb(255, 87, 51); case TextBoxStyle.Cyberpunk: return Color.FromArgb(0, 255, 204); default: return Color.Blue; } }
    //    private Color GetBorderColor() { if (_isFocused) return GetAccentColor(); if (_isHovered) return _themeMode == ThemeMode.Light ? Color.FromArgb(180, 180, 180) : Color.FromArgb(100, 100, 100); return _themeMode == ThemeMode.Light ? Color.FromArgb(220, 220, 220) : Color.FromArgb(50, 50, 50); }
    //    private GraphicsPath GetRoundedPath(Rectangle rect, int radius) { GraphicsPath path = new GraphicsPath(); if (rect.Width <= 0 || rect.Height <= 0) return path; int r = Math.Max(0, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2)); if (r <= 0) { path.AddRectangle(rect); return path; } path.AddArc(rect.X, rect.Y, r * 2, r * 2, 180, 90); path.AddArc(rect.Right - r * 2, rect.Y, r * 2, r * 2, 270, 90); path.AddArc(rect.Right - r * 2, rect.Bottom - r * 2, r * 2, r * 2, 0, 90); path.AddArc(rect.X, rect.Bottom - r * 2, r * 2, r * 2, 90, 90); path.CloseFigure(); return path; }
    //    #endregion
    //}







    [DebuggerStepThrough]
    [DefaultEvent("TextChanged")]
    [DefaultProperty("Text")]
    [ToolboxItem(true)]
    [Description("An advanced, hardware-accelerated text input with glowing focus borders and inline icons.")]
    public partial class ModernTextBox : UserControl
    {
        private TextBox _textBox;
        private Label _lblPlaceholder; // Label overlay to fix Z-index hiding

        private ThemeMode _themeMode = ThemeMode.Dark;
        private TextBoxStyle _controlStyle = TextBoxStyle.DashboardPremium;
        private TextBoxType _textBoxType = TextBoxType.Standard;

        private string _placeholderText = "Enter text...";
        private bool _isFocused = false;
        private bool _isHovered = false;
        private int _borderRadius = 6;

        // Icon Bounds for click detection
        private Rectangle _iconRightBounds;
        private bool _iconRightHovered = false;
        private bool _passwordRevealed = false;

        public new event EventHandler TextChanged;

        public ModernTextBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
            Padding = new Padding(15, 10, 40, 10);
            Size = new Size(250, 42);
            Font = new Font("Segoe UI", 10f);

            _textBox = new TextBox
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

            _textBox.GotFocus += (s, e) => { _isFocused = true; UpdatePlaceholderState(); Invalidate(); };
            _textBox.LostFocus += (s, e) => { _isFocused = false; UpdatePlaceholderState(); Invalidate(); };
            _textBox.MouseEnter += (s, e) => { _isHovered = true; Invalidate(); };
            _textBox.MouseLeave += (s, e) => { _isHovered = false; Invalidate(); };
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
            set
            {
                if (_textBox != null) _textBox.Text = value;
                base.Text = value;
                UpdatePlaceholderState();
                Invalidate();
            }
        }

        [Category("Modern Appearance")]
        public string PlaceholderText
        {
            get => _placeholderText;
            set
            {
                _placeholderText = value;
                if (_lblPlaceholder != null) _lblPlaceholder.Text = value;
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
        public ThemeMode Theme { get => _themeMode; set { _themeMode = value; ApplyTheme(); } }

        [Category("Modern Appearance")]
        [DefaultValue(TextBoxStyle.DashboardPremium)]
        public TextBoxStyle Style { get => _controlStyle; set { _controlStyle = value; ApplyTheme(); } }

        #endregion

        private void ApplyTheme()
        {
            if (_textBox == null || _lblPlaceholder == null) return;

            bool isDark = _themeMode == ThemeMode.Dark;

            _textBox.BackColor = GetBackgroundColor();
            _textBox.ForeColor = isDark ? Color.White : Color.FromArgb(20, 20, 20);

            // High contrast placeholder color depending on theme
            _lblPlaceholder.ForeColor = isDark ? Color.FromArgb(120, 130, 140) : Color.FromArgb(130, 140, 150);

            _borderRadius = _controlStyle == TextBoxStyle.Cyberpunk ? 0 : 6;
            if (_controlStyle == TextBoxStyle.SoftNeumorphic) _borderRadius = 10;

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

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            Color bgColor = GetBackgroundColor();
            Color borderColor = GetBorderColor();

            // Background & Border
            using (GraphicsPath path = GetRoundedPath(rect, _borderRadius))
            {
                using (SolidBrush brush = new SolidBrush(bgColor)) g.FillPath(brush, path);

                if (_controlStyle == TextBoxStyle.MaterialFlat)
                {
                    using (Pen pen = new Pen(borderColor, _isFocused ? 2 : 1))
                        g.DrawLine(pen, rect.Left, rect.Bottom, rect.Right, rect.Bottom);
                }
                else
                {
                    using (Pen pen = new Pen(borderColor, _isFocused ? 2 : 1)) g.DrawPath(pen, path);
                    if (_isFocused && _controlStyle == TextBoxStyle.Cyberpunk)
                    {
                        using (Pen glowPen = new Pen(Color.FromArgb(80, borderColor), 4)) g.DrawPath(glowPen, path);
                    }
                }
            }

            // Draw Left Icon (Search Magnifying Glass)
            if (_textBoxType == TextBoxType.Search)
            {
                using (Pen iconPen = new Pen(GetSearchIconColor(), 2.5f)) // Thicker, higher contrast pen
                {
                    g.DrawEllipse(iconPen, 15, (Height / 2) - 8, 12, 12);
                    g.DrawLine(iconPen, 25, (Height / 2) + 2, 31, (Height / 2) + 8);
                }
            }

            // Draw Right Icon (Clear 'X' or Password 'Eye')
            _iconRightBounds = new Rectangle(Width - 36, (Height / 2) - 12, 24, 24);
            Color rightIconColor = GetRightIconColor();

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
                        g.FillEllipse(new SolidBrush(rightIconColor), Width - 25, (Height / 2) - 3, 6, 6);
                    else
                        g.DrawLine(iconPen, Width - 33, (Height / 2) - 5, Width - 11, (Height / 2) + 5); // Slash through eye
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
        private Color GetBackgroundColor() { switch (_controlStyle) { case TextBoxStyle.DashboardPremium: return _themeMode == ThemeMode.Light ? Color.FromArgb(248, 250, 252) : Color.FromArgb(32, 32, 38); case TextBoxStyle.FluentGlass: return _themeMode == ThemeMode.Light ? Color.FromArgb(243, 244, 246) : Color.FromArgb(40, 40, 48); case TextBoxStyle.MaterialFlat: return _themeMode == ThemeMode.Light ? Color.FromArgb(245, 245, 245) : Color.FromArgb(24, 24, 24); case TextBoxStyle.SoftNeumorphic: return _themeMode == ThemeMode.Light ? Color.FromArgb(224, 229, 236) : Color.FromArgb(32, 38, 48); case TextBoxStyle.Cyberpunk: return Color.FromArgb(12, 12, 14); default: return Color.White; } }
        private Color GetAccentColor() { switch (_controlStyle) { case TextBoxStyle.DashboardPremium: return Color.FromArgb(0, 120, 212); case TextBoxStyle.FluentGlass: return Color.FromArgb(0, 180, 255); case TextBoxStyle.MaterialFlat: return Color.FromArgb(98, 0, 238); case TextBoxStyle.SoftNeumorphic: return Color.FromArgb(255, 87, 51); case TextBoxStyle.Cyberpunk: return Color.FromArgb(0, 255, 204); default: return Color.Blue; } }
        private Color GetBorderColor() { if (_isFocused) return GetAccentColor(); if (_isHovered) return _themeMode == ThemeMode.Light ? Color.FromArgb(180, 180, 180) : Color.FromArgb(100, 100, 100); return _themeMode == ThemeMode.Light ? Color.FromArgb(220, 220, 220) : Color.FromArgb(50, 50, 50); }

        // Fix for high-contrast icons
        private Color GetSearchIconColor() { if (_isFocused) return GetAccentColor(); return _themeMode == ThemeMode.Light ? Color.FromArgb(140, 150, 160) : Color.FromArgb(120, 130, 140); }
        private Color GetRightIconColor() { if (_iconRightHovered) return GetAccentColor(); return _themeMode == ThemeMode.Light ? Color.FromArgb(140, 150, 160) : Color.FromArgb(120, 130, 140); }

        private GraphicsPath GetRoundedPath(Rectangle rect, int radius) { GraphicsPath path = new GraphicsPath(); if (rect.Width <= 0 || rect.Height <= 0) return path; int r = Math.Max(0, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2)); if (r <= 0) { path.AddRectangle(rect); return path; } path.AddArc(rect.X, rect.Y, r * 2, r * 2, 180, 90); path.AddArc(rect.Right - r * 2, rect.Y, r * 2, r * 2, 270, 90); path.AddArc(rect.Right - r * 2, rect.Bottom - r * 2, r * 2, r * 2, 0, 90); path.AddArc(rect.X, rect.Bottom - r * 2, r * 2, r * 2, 90, 90); path.CloseFigure(); return path; }
        #endregion
    }
}
