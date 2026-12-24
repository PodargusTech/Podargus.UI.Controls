using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

using ComboBoxStyleEnum = Podargus.UI.WinForms.ComboBox.Enums.ComboBoxStyle;
using ThemeModeEnum = Podargus.UI.WinForms.ComboBox.Enums.ThemeMode;
using Compat = Podargus.UI.WinForms.Theming.Compat;

namespace Podargus.UI.WinForms.ComboBox
{
    /// <summary>
    /// A modern, owner-drawn ComboBox replacement with theme support, smooth animations,
    /// virtualized dropdown rendering, and integrated search filtering.
    /// </summary>
    [DebuggerStepThrough]
    [ToolboxItem(true)]
    [DefaultEvent("SelectedIndexChanged")]
    [DefaultProperty("Items")]
    [Description("A modern, themed ComboBox with animated dropdown, virtualized rendering, and search filtering.")]
    public class ModernComboBox : Control
    {
        #region FIELDS

        private ThemeModeEnum _themeMode = ThemeModeEnum.Light;
        private ComboBoxStyleEnum _controlStyle = ComboBoxStyleEnum.DashboardPremium;

        // Animation
        private readonly Timer _dropdownAnimTimer;
        private float _dropdownProgress = 0f; // 0.0 (closed) to 1.0 (open)
        private bool _isDropdownOpen = false;
        private int _targetDropdownHeight = 200;

        // Custom Color Overrides
        private Color _customBorderColor = Color.FromArgb(100, 100, 120);
        private Color _customBackColor = Color.White;
        private Color _customHoverColor = Color.FromArgb(240, 240, 250);
        private Color _customSelectedColor = Color.DodgerBlue;
        private Color _customTextColor = Color.FromArgb(30, 30, 40);
        private Color _customDisabledColor = Color.FromArgb(180, 180, 190);
        private Color _customArrowColor = Color.FromArgb(80, 80, 100);

        // State
        private bool _isHovered = false;
        private bool _isFocused = false;
        private int _hoveredItemIndex = -1;

        // Data
        private readonly List<object> _items = new List<object>();
        private string _displayMember = string.Empty;
        private string _valueMember = string.Empty;
        private int _selectedIndex = -1;
        private int _selectionOnOpen = -1;
        private object? _selectedItem = null;
        private object? _selectedValue = null;

        // Dropdown rendering
        private const int ItemHeight = 32;
        private const int MaxVisibleItems = 10;
        private int _firstVisibleIndex = 0;
        private Rectangle _dropdownBounds = Rectangle.Empty;
        private Rectangle _arrowBounds = Rectangle.Empty;
        private string _searchText = string.Empty;
        private DateTime _lastKeyPress = DateTime.MinValue;

        // Filtered items for search
        private List<int> _filteredIndices = new List<int>();

        // Dropdown popup
        private ToolStripDropDown? _dropdownPopup;
        private DropdownControl? _dropdownControl;

        // Events
        public event EventHandler? SelectedIndexChanged;
        public event EventHandler? SelectedValueChanged;
        public event EventHandler? DropDownOpened;
        public event EventHandler? DropDownClosed;

        #endregion

        #region CONSTRUCTOR

        public ModernComboBox()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor |
                     ControlStyles.Selectable, true);

            BackColor = Color.Transparent;
            Size = new Size(200, 36);
            Font = new Font("Segoe UI", 10f);
            TabStop = true;
            Cursor = Cursors.Hand;

            _dropdownAnimTimer = new Timer { Interval = 16 }; // ~60 FPS
            _dropdownAnimTimer.Tick += DropdownAnimTimer_Tick;

            // Initialize filtered indices to all items
            _filteredIndices = Enumerable.Range(0, _items.Count).ToList();

            // Create dropdown popup
            CreateDropdownPopup();

            // Handle global mouse clicks to close dropdown
            this.MouseDown += (s, e) => { if (!_arrowBounds.Contains(e.Location)) { /* handled in OnMouseDown */ } };
        }

        private void CreateDropdownPopup()
        {
            _dropdownControl = new DropdownControl(this);
            _dropdownPopup = new ToolStripDropDown
            {
                AutoClose = false,
                AutoSize = false,
                Padding = Padding.Empty,
                Margin = Padding.Empty,
                DropShadowEnabled = false
            };
            _dropdownPopup.Items.Add(new ToolStripControlHost(_dropdownControl));
            _dropdownPopup.Closed += (s, e) => CompleteDropdownClose();
        }

        private void PositionDropdownPopup()
        {
            if (_dropdownPopup == null || _dropdownControl == null) return;

            RefreshFilteredIndices();
            _hoveredItemIndex = -1;

            var screenRect = RectangleToScreen(ClientRectangle);
            int dropdownWidth = Math.Max(Width, 200);
            int visibleCount = GetVisibleItemCount();
            int dropdownHeight = Math.Max(ItemHeight, visibleCount * ItemHeight + 2);

            int dropdownX = screenRect.X;
            int dropdownY = screenRect.Bottom + 2;

            var workingArea = Screen.FromControl(this).WorkingArea;
            if (dropdownY + dropdownHeight > workingArea.Bottom)
                dropdownY = screenRect.Top - dropdownHeight - 2;
            if (dropdownY < workingArea.Top)
                dropdownY = workingArea.Top;
            if (dropdownX + dropdownWidth > workingArea.Right)
                dropdownX = Math.Max(workingArea.Left, workingArea.Right - dropdownWidth);

            _dropdownControl.Font = Font;
            _dropdownControl.Size = new Size(dropdownWidth, dropdownHeight);
            _dropdownPopup.MinimumSize = new Size(dropdownWidth, dropdownHeight);
            _dropdownPopup.SetBounds(dropdownX, dropdownY, dropdownWidth, dropdownHeight);
        }

        private int GetVisibleItemCount()
        {
            int maxByHeight = Math.Max(1, _targetDropdownHeight / ItemHeight);
            int maxVisible = Math.Min(MaxVisibleItems, maxByHeight);
            return Math.Min(_filteredIndices.Count, maxVisible);
        }

        #endregion

        #region PROPERTIES

        [Category("Modern Appearance")]
        [DefaultValue(ThemeModeEnum.Light)]
        public ThemeModeEnum Theme
        {
            get => _themeMode;
            set { _themeMode = value; Invalidate(); }
        }

        [Category("Modern Appearance")]
        [DefaultValue(ComboBoxStyleEnum.DashboardPremium)]
        [Description("Set to 'Custom' to unlock full manual color overrides.")]
        public ComboBoxStyleEnum Style
        {
            get => _controlStyle;
            set { _controlStyle = value; Invalidate(); }
        }

        [Category("Modern Behavior")]
        [DefaultValue(200)]
        [Description("Maximum height of the dropdown in pixels.")]
        public int MaxDropDownHeight
        {
            get => _targetDropdownHeight;
            set { _targetDropdownHeight = Math.Max(100, value); }
        }

        [Category("Modern Behavior")]
        [DefaultValue(false)]
        [Description("Enable search-as-you-type filtering.")]
        public bool EnableSearch { get; set; } = true;

        [Category("Modern Data")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Localizable(true)]
        [Editor("System.Windows.Forms.Design.ListControlStringCollectionEditor, System.Design", typeof(System.Drawing.Design.UITypeEditor))]
        public List<object> Items => _items;

        [Category("Modern Data")]
        [DefaultValue("")]
        public string DisplayMember
        {
            get => _displayMember;
            set { _displayMember = value; RefreshFilteredIndices(); Invalidate(); }
        }

        [Category("Modern Data")]
        [DefaultValue("")]
        public string ValueMember
        {
            get => _valueMember;
            set { _valueMember = value; RefreshFilteredIndices(); }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedIndex
        {
            get => _selectedIndex;
            set
            {
                if (value < -1 || value >= _items.Count) return;
                if (_selectedIndex == value) return;

                _selectedIndex = value;
                UpdateSelectedItem();
                Invalidate();
                OnSelectedIndexChanged(EventArgs.Empty);
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public object? SelectedItem
        {
            get => _selectedItem;
            set
            {
                if (value == null)
                {
                    SelectedIndex = -1;
                    return;
                }

                int index = _items.IndexOf(value);
                if (index >= 0) SelectedIndex = index;
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public object? SelectedValue
        {
            get => _selectedValue;
            set
            {
                if (value == null)
                {
                    SelectedIndex = -1;
                    return;
                }

                if (string.IsNullOrEmpty(_valueMember))
                {
                    int directIndex = _items.IndexOf(value);
                    if (directIndex >= 0) SelectedIndex = directIndex;
                    return;
                }

                for (int i = 0; i < _items.Count; i++)
                {
                    var item = _items[i];
                    var prop = item.GetType().GetProperty(_valueMember);
                    if (prop != null && Equals(prop.GetValue(item), value))
                    {
                        SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool DroppedDown
        {
            get => _isDropdownOpen;
            set
            {
                if (_isDropdownOpen != value)
                {
                    if (value) OpenDropdown(); else CloseDropdown();
                }
            }
        }

        #region Custom Colors

        [Category("Modern Custom Colors")]
        [DefaultValue(typeof(Color), "100, 100, 120")]
        [Description("Border color when Style is Custom.")]
        public Color CustomBorderColor { get => _customBorderColor; set { _customBorderColor = value; Invalidate(); } }

        [Category("Modern Custom Colors")]
        [DefaultValue(typeof(Color), "White")]
        [Description("Background color when Style is Custom.")]
        public Color CustomBackColor { get => _customBackColor; set { _customBackColor = value; Invalidate(); } }

        [Category("Modern Custom Colors")]
        [DefaultValue(typeof(Color), "240, 240, 250")]
        [Description("Hover background color when Style is Custom.")]
        public Color CustomHoverColor { get => _customHoverColor; set { _customHoverColor = value; Invalidate(); } }

        [Category("Modern Custom Colors")]
        [DefaultValue(typeof(Color), "DodgerBlue")]
        [Description("Selected item color when Style is Custom.")]
        public Color CustomSelectedColor { get => _customSelectedColor; set { _customSelectedColor = value; Invalidate(); } }

        [Category("Modern Custom Colors")]
        [DefaultValue(typeof(Color), "30, 30, 40")]
        [Description("Text color when Style is Custom.")]
        public Color CustomTextColor { get => _customTextColor; set { _customTextColor = value; Invalidate(); } }

        [Category("Modern Custom Colors")]
        [DefaultValue(typeof(Color), "180, 180, 190")]
        [Description("Disabled state color when Style is Custom.")]
        public Color CustomDisabledColor { get => _customDisabledColor; set { _customDisabledColor = value; Invalidate(); } }

        [Category("Modern Custom Colors")]
        [DefaultValue(typeof(Color), "80, 80, 100")]
        [Description("Dropdown arrow color when Style is Custom.")]
        public Color CustomArrowColor { get => _customArrowColor; set { _customArrowColor = value; Invalidate(); } }

        #endregion

        #endregion

        #region PALETTE RESOLUTION

        private Color GetBorderColor()
        {
            if (_controlStyle == ComboBoxStyleEnum.Custom) return _customBorderColor;
            return _themeMode == ThemeModeEnum.Dark ? Color.FromArgb(70, 75, 90) : Color.FromArgb(180, 185, 200);
        }

        private Color GetBackColor()
        {
            if (_controlStyle == ComboBoxStyleEnum.Custom) return _customBackColor;
            return _themeMode == ThemeModeEnum.Dark ? Color.FromArgb(30, 35, 45) : Color.White;
        }

        private Color GetHoverColor()
        {
            if (_controlStyle == ComboBoxStyleEnum.Custom) return _customHoverColor;
            return _themeMode == ThemeModeEnum.Dark ? Color.FromArgb(45, 50, 60) : Color.FromArgb(245, 248, 255);
        }

        private Color GetSelectedColor()
        {
            if (_controlStyle == ComboBoxStyleEnum.Custom) return _customSelectedColor;
            return Color.FromArgb(59, 130, 246); // Blue-500
        }

        private Color GetTextColor()
        {
            if (_controlStyle == ComboBoxStyleEnum.Custom) return _customTextColor;
            return _themeMode == ThemeModeEnum.Dark ? Color.FromArgb(230, 235, 245) : Color.FromArgb(30, 35, 45);
        }

        private Color GetDisabledColor()
        {
            if (_controlStyle == ComboBoxStyleEnum.Custom) return _customDisabledColor;
            return _themeMode == ThemeModeEnum.Dark ? Color.FromArgb(60, 65, 80) : Color.FromArgb(200, 205, 215);
        }

        private Color GetArrowColor()
        {
            if (_controlStyle == ComboBoxStyleEnum.Custom) return _customArrowColor;
            return _themeMode == ThemeModeEnum.Dark ? Color.FromArgb(160, 165, 180) : Color.FromArgb(100, 105, 120);
        }

        private Color GetDropdownBackColor()
        {
            if (_controlStyle == ComboBoxStyleEnum.Custom) return _customBackColor;
            return _themeMode == ThemeModeEnum.Dark ? Color.FromArgb(25, 30, 40) : Color.White;
        }

        private Color GetDropdownBorderColor()
        {
            if (_controlStyle == ComboBoxStyleEnum.Custom) return _customBorderColor;
            return _themeMode == ThemeModeEnum.Dark ? Color.FromArgb(70, 75, 90) : Color.FromArgb(180, 185, 200);
        }

        private Color GetItemHoverColor()
        {
            if (_controlStyle == ComboBoxStyleEnum.Custom) return _customHoverColor;
            return _themeMode == ThemeModeEnum.Dark ? Color.FromArgb(45, 50, 60) : Color.FromArgb(240, 245, 255);
        }

        private Color GetItemSelectedColor()
        {
            if (_controlStyle == ComboBoxStyleEnum.Custom) return _customSelectedColor;
            return Color.FromArgb(59, 130, 246);
        }

        private Color GetItemTextColor()
        {
            if (_controlStyle == ComboBoxStyleEnum.Custom) return _customTextColor;
            return _themeMode == ThemeModeEnum.Dark ? Color.FromArgb(220, 225, 235) : Color.FromArgb(30, 35, 45);
        }

        #endregion

        #region ITEM HELPERS

        private string GetItemText(object item)
        {
            if (item == null) return string.Empty;
            if (string.IsNullOrEmpty(_displayMember)) return item.ToString() ?? string.Empty;

            var prop = item.GetType().GetProperty(_displayMember);
            return prop?.GetValue(item)?.ToString() ?? string.Empty;
        }

        private object? GetItemValue(object item)
        {
            if (item == null || string.IsNullOrEmpty(_valueMember)) return item;
            var prop = item.GetType().GetProperty(_valueMember);
            return prop?.GetValue(item);
        }

        private void RefreshFilteredIndices()
        {
            _filteredIndices.Clear();
            if (string.IsNullOrEmpty(_searchText))
            {
                _filteredIndices = Enumerable.Range(0, _items.Count).ToList();
            }
            else
            {
                var search = _searchText.ToLowerInvariant();
                for (int i = 0; i < _items.Count; i++)
                {
                    var text = GetItemText(_items[i]).ToLowerInvariant();
                    if (text.Contains(search))
                        _filteredIndices.Add(i);
                }
            }

            // Preserve the user's selection while filtering; only invalidate it if items were removed.
            if (_selectedIndex >= _items.Count)
            {
                _selectedIndex = -1;
                UpdateSelectedItem();
            }
        }

        private void UpdateSelectedItem()
        {
            _selectedItem = _selectedIndex >= 0 && _selectedIndex < _items.Count ? _items[_selectedIndex] : null;
            _selectedValue = _selectedItem != null ? GetItemValue(_selectedItem) : null;
        }

        #endregion

        #region DROPDOWN ANIMATION

        private void OpenDropdown()
        {
            if (_isDropdownOpen || _items.Count == 0) return;

            RefreshFilteredIndices();
            _selectionOnOpen = _selectedIndex;
            _isDropdownOpen = true;
            _firstVisibleIndex = Math.Max(0, _filteredIndices.IndexOf(_selectedIndex) - 2);
            _dropdownProgress = 0f;
            _dropdownAnimTimer.Start();

            // Show the popup at the computed screen coordinates.
            if (_dropdownPopup != null && !_dropdownPopup.Visible && _dropdownControl != null)
            {
                PositionDropdownPopup();
                _dropdownControl.Invalidate();
                _dropdownPopup.Show(new Point(_dropdownPopup.Left, _dropdownPopup.Top));
            }

            OnDropDownOpened(EventArgs.Empty);
        }

        private void CloseDropdown()
        {
            if (!_isDropdownOpen) return;

            if (_dropdownPopup != null && _dropdownPopup.Visible)
            {
                _dropdownPopup.Close();
            }

            CompleteDropdownClose();
        }

        private void CompleteDropdownClose()
        {
            if (!_isDropdownOpen) return;

            _isDropdownOpen = false;
            _dropdownProgress = 0f;
            _searchText = string.Empty;
            _lastKeyPress = DateTime.MinValue;
            RefreshFilteredIndices();
            OnDropDownClosed(EventArgs.Empty);
            Invalidate();
        }

        private void DropdownAnimTimer_Tick(object? sender, EventArgs e)
        {
            float target = _isDropdownOpen ? 1f : 0f;
            float speed = 0.3f;
            _dropdownProgress += (target - _dropdownProgress) * speed;

            if (Math.Abs(_dropdownProgress - target) < 0.01f)
            {
                _dropdownProgress = target;
                _dropdownAnimTimer.Stop();
            }
            Invalidate();
        }

        #endregion

        #region PAINT

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var rect = ClientRectangle;
            int arrowSize = 20;
            _arrowBounds = new Rectangle(rect.Right - arrowSize - 8, (rect.Height - 16) / 2, arrowSize, 16);

            // Determine colors
            Color backColor = Enabled ? GetBackColor() : GetDisabledColor();
            Color borderColor = Enabled ? (_isFocused ? GetSelectedColor() : (_isHovered ? GetHoverColor() : GetBorderColor())) : GetDisabledColor();
            Color textColor = Enabled ? GetTextColor() : GetDisabledColor();
            Color arrowColor = Enabled ? GetArrowColor() : GetDisabledColor();

            // Draw background
            using (var bgBrush = new SolidBrush(backColor))
            using (var path = GetRoundedPath(rect, 6))
            {
                g.FillPath(bgBrush, path);
            }

            // Draw border
            using (var pen = new Pen(borderColor, _isFocused ? 2f : 1f))
            using (var path = GetRoundedPath(rect, 6))
            {
                g.DrawPath(pen, path);
            }

            // Draw dropdown arrow
            DrawArrow(g, _arrowBounds, arrowColor);

            // Draw selected item text
            string displayText = _selectedIndex >= 0 ? GetItemText(_items[_selectedIndex]) : string.Empty;
            if (!string.IsNullOrEmpty(displayText))
            {
                var textRect = new RectangleF(
                    rect.X + 12,
                    rect.Y,
                    rect.Width - _arrowBounds.Width - 24,
                    rect.Height
                );
                var sf = new StringFormat { LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
                using (var brush = new SolidBrush(textColor))
                {
                    g.DrawString(displayText, Font, brush, textRect, sf);
                }
            }

            // Draw search text overlay when dropdown open and searching
            if (_isDropdownOpen && !string.IsNullOrEmpty(_searchText))
            {
                var searchRect = new RectangleF(
                    rect.X + 12,
                    rect.Y,
                    rect.Width - _arrowBounds.Width - 24,
                    rect.Height
                );
                var sf = new StringFormat { LineAlignment = StringAlignment.Center };
                using (var brush = new SolidBrush(Color.FromArgb(120, textColor)))
                {
                    g.DrawString(_searchText + "|", Font, brush, searchRect, sf);
                }
            }
        }

        private void DrawArrow(Graphics g, Rectangle bounds, Color color)
        {
            int cx = bounds.X + bounds.Width / 2;
            int cy = bounds.Y + bounds.Height / 2;
            int size = 5;

            using (var brush = new SolidBrush(color))
            {
                Point[] points = new Point[]
                {
                    new Point(cx - size, cy - 2),
                    new Point(cx + size, cy - 2),
                    new Point(cx, cy + 3)
                };
                g.FillPolygon(brush, points);
            }
        }

        private GraphicsPath GetRoundedPath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        #endregion

        #region INPUT HANDLING

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (!Enabled) return;

            Focus();

            if (e.Button == MouseButtons.Left)
            {
                if (_arrowBounds.Contains(e.Location) || !_isDropdownOpen)
                {
                    DroppedDown = !_isDropdownOpen;
                    Invalidate();
                }
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            Invalidate();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (!Enabled) return;

            bool wasHovered = _isHovered;
            _isHovered = ClientRectangle.Contains(e.Location);

            if (wasHovered != _isHovered) Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _isHovered = false;
            Invalidate();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if (!_isDropdownOpen || _filteredIndices.Count <= GetVisibleItemCount()) return;

            int delta = e.Delta > 0 ? -1 : 1;
            _firstVisibleIndex = Compat.Clamp(_firstVisibleIndex + delta, 0, _filteredIndices.Count - GetVisibleItemCount());
            _dropdownControl?.Invalidate();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (!_isDropdownOpen)
            {
                if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up || e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
                {
                    DroppedDown = true;
                    e.Handled = true;
                }
                return;
            }

            switch (e.KeyCode)
            {
                case Keys.Down:
                    if (_filteredIndices.Count > 0)
                    {
                        int currentFilteredPos = _filteredIndices.IndexOf(_selectedIndex);
                        int nextFilteredPos = currentFilteredPos < 0 ? 0 : Math.Min(currentFilteredPos + 1, _filteredIndices.Count - 1);
                        SelectedIndex = _filteredIndices[nextFilteredPos];
                        EnsureVisible(nextFilteredPos);
                    }
                    e.Handled = true;
                    break;

                case Keys.Up:
                    if (_filteredIndices.Count > 0)
                    {
                        int currentFilteredPos = _filteredIndices.IndexOf(_selectedIndex);
                        int prevFilteredPos = currentFilteredPos < 0 ? 0 : Math.Max(currentFilteredPos - 1, 0);
                        SelectedIndex = _filteredIndices[prevFilteredPos];
                        EnsureVisible(prevFilteredPos);
                    }
                    e.Handled = true;
                    break;

                case Keys.Enter:
                    CloseDropdown();
                    e.Handled = true;
                    break;

                case Keys.Escape:
                    if (_selectionOnOpen >= 0 && _selectionOnOpen < _items.Count && _selectionOnOpen != _selectedIndex)
                        SelectedIndex = _selectionOnOpen;
                    CloseDropdown();
                    e.Handled = true;
                    break;

                case Keys.Home:
                    if (_filteredIndices.Count > 0)
                    {
                        SelectedIndex = _filteredIndices[0];
                        _firstVisibleIndex = 0;
                        _dropdownControl?.Invalidate();
                    }
                    e.Handled = true;
                    break;

                case Keys.End:
                    if (_filteredIndices.Count > 0)
                    {
                        SelectedIndex = _filteredIndices[_filteredIndices.Count - 1];
                        _firstVisibleIndex = Math.Max(0, _filteredIndices.Count - Math.Max(1, GetVisibleItemCount()));
                        _dropdownControl?.Invalidate();
                    }
                    e.Handled = true;
                    break;

                case Keys.PageDown:
                    if (_filteredIndices.Count > 0)
                    {
                        int visible = Math.Max(1, GetVisibleItemCount());
                        int currentFilteredPos = _filteredIndices.IndexOf(_selectedIndex);
                        int nextFilteredPos = currentFilteredPos < 0 ? 0 : Math.Min(currentFilteredPos + visible, _filteredIndices.Count - 1);
                        SelectedIndex = _filteredIndices[nextFilteredPos];
                        EnsureVisible(nextFilteredPos);
                    }
                    e.Handled = true;
                    break;

                case Keys.PageUp:
                    if (_filteredIndices.Count > 0)
                    {
                        int visible = Math.Max(1, GetVisibleItemCount());
                        int currentFilteredPos = _filteredIndices.IndexOf(_selectedIndex);
                        int prevFilteredPos = currentFilteredPos < 0 ? 0 : Math.Max(currentFilteredPos - visible, 0);
                        SelectedIndex = _filteredIndices[prevFilteredPos];
                        EnsureVisible(prevFilteredPos);
                    }
                    e.Handled = true;
                    break;
            }
        }

        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            base.OnKeyPress(e);

            if (!EnableSearch || !_isDropdownOpen) return;

            if (e.KeyChar == (char)Keys.Back)
            {
                if (_searchText.Length > 0)
                {
                    _searchText = _searchText.Substring(0, _searchText.Length - 1);
                    RefreshFilteredIndices();
                    _firstVisibleIndex = 0;
                    _dropdownControl?.Invalidate();
                }
                e.Handled = true;
            }
            else if (!char.IsControl(e.KeyChar))
            {
                // Reset search if last key was more than 1 second ago
                if ((DateTime.Now - _lastKeyPress).TotalSeconds > 1)
                    _searchText = string.Empty;

                _searchText += e.KeyChar;
                _lastKeyPress = DateTime.Now;
                RefreshFilteredIndices();
                _firstVisibleIndex = 0;
                _dropdownControl?.Invalidate();
                e.Handled = true;
            }
        }

        private void EnsureVisible(int filteredIndex)
        {
            int visibleCount = Math.Max(1, GetVisibleItemCount());
            if (filteredIndex < _firstVisibleIndex)
                _firstVisibleIndex = filteredIndex;
            else if (filteredIndex >= _firstVisibleIndex + visibleCount)
                _firstVisibleIndex = filteredIndex - visibleCount + 1;
            if (_firstVisibleIndex < 0) _firstVisibleIndex = 0;
            _dropdownControl?.Invalidate();
        }

        #endregion

        #region FOCUS

        protected override void OnEnter(EventArgs e)
        {
            base.OnEnter(e);
            _isFocused = true;
            Invalidate();
        }

        protected override void OnLeave(EventArgs e)
        {
            base.OnLeave(e);
            _isFocused = false;
            if (_isDropdownOpen) CloseDropdown();
            Invalidate();
        }

        #endregion

        #region EVENTS

        protected virtual void OnSelectedIndexChanged(EventArgs e)
        {
            SelectedIndexChanged?.Invoke(this, e);
            OnSelectedValueChanged(EventArgs.Empty);
        }

        protected virtual void OnSelectedValueChanged(EventArgs e)
        {
            SelectedValueChanged?.Invoke(this, e);
        }

        protected virtual void OnDropDownOpened(EventArgs e)
        {
            DropDownOpened?.Invoke(this, e);
        }

        protected virtual void OnDropDownClosed(EventArgs e)
        {
            DropDownClosed?.Invoke(this, e);
        }

        #endregion

        #region DISPOSE

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _dropdownAnimTimer?.Dispose();
                _dropdownPopup?.Dispose();
                _dropdownControl?.Dispose();
                Font?.Dispose();
            }
            base.Dispose(disposing);
        }

        #endregion

        #region DROPDOWN CONTROL

        /// <summary>
        /// Internal control that renders the dropdown items inside the ToolStripDropDown
        /// </summary>
        private class DropdownControl : Control
        {
            private readonly ModernComboBox _parent;

            public DropdownControl(ModernComboBox parent)
            {
                _parent = parent;
                SetStyle(ControlStyles.UserPaint |
                         ControlStyles.AllPaintingInWmPaint |
                         ControlStyles.OptimizedDoubleBuffer |
                         ControlStyles.ResizeRedraw, true);
                DoubleBuffered = true;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                if (_parent._filteredIndices.Count == 0) return;

                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                var clientRect = ClientRectangle;
                int visibleCount = _parent.GetVisibleItemCount();

                // Draw dropdown background
                using (var path = _parent.GetRoundedPath(ClientRectangle, 6))
                using (var bgBrush = new SolidBrush(_parent.GetDropdownBackColor()))
                {
                    g.FillPath(bgBrush, path);
                }

                // Draw dropdown border
                using (var path = _parent.GetRoundedPath(ClientRectangle, 6))
                using (var pen = new Pen(_parent.GetDropdownBorderColor(), 1))
                {
                    g.DrawPath(pen, path);
                }

                // Draw items
                var sf = new StringFormat { LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
                var itemRect = new RectangleF(8, 2, Width - 16, ItemHeight);

                for (int i = 0; i < visibleCount; i++)
                {
                    int itemIndex = _parent._firstVisibleIndex + i;
                    if (itemIndex >= _parent._filteredIndices.Count) break;

                    int dataIndex = _parent._filteredIndices[itemIndex];
                    var item = _parent._items[dataIndex];
                    string text = _parent.GetItemText(item);

                    // Update item rect position
                    itemRect.Y = 2 + i * ItemHeight;
                    itemRect.Height = ItemHeight;

                    // Draw hover/selected background
                    bool isHovered = (itemIndex == _parent._hoveredItemIndex);
                    bool isSelected = (dataIndex == _parent._selectedIndex);

                    if (isSelected || isHovered)
                    {
                        using (var itemPath = _parent.GetRoundedPath(Rectangle.Round(itemRect), 4))
                        using (var brush = new SolidBrush(isSelected ? _parent.GetItemSelectedColor() : _parent.GetItemHoverColor()))
                        {
                            g.FillPath(brush, itemPath);
                        }
                    }

                    // Draw item text
                    var textColor = isSelected ? Color.White : _parent.GetItemTextColor();
                    using (var brush = new SolidBrush(textColor))
                    {
                        g.DrawString(text, Font, brush, itemRect, sf);
                    }
                }

                // Draw scrollbar if needed
                if (_parent._filteredIndices.Count > _parent.GetVisibleItemCount())
                {
                    DrawScrollbar(g);
                }
            }

            private void DrawScrollbar(Graphics g)
            {
                int trackWidth = 8;
                int trackX = Width - trackWidth - 2;
                int trackY = 2;
                int trackHeight = Height - 4;

                int visibleCount = Math.Max(1, _parent.GetVisibleItemCount());
                float visibleRatio = (float)visibleCount / _parent._filteredIndices.Count;
                int thumbHeight = Math.Max(20, (int)(trackHeight * visibleRatio));
                int thumbY = trackY + (int)((trackHeight - thumbHeight) * ((float)_parent._firstVisibleIndex / Math.Max(1, _parent._filteredIndices.Count - visibleCount)));

                var trackRect = new Rectangle(trackX, trackY, trackWidth, trackHeight);
                var thumbRect = new Rectangle(trackX, thumbY, trackWidth, thumbHeight);

                using (var trackBrush = new SolidBrush(Color.FromArgb(30, _parent.GetTextColor())))
                using (var thumbBrush = new SolidBrush(Color.FromArgb(120, _parent.GetTextColor())))
                using (var trackPath = _parent.GetRoundedPath(trackRect, 4))
                using (var thumbPath = _parent.GetRoundedPath(thumbRect, 4))
                {
                    g.FillPath(trackBrush, trackPath);
                    g.FillPath(thumbBrush, thumbPath);
                }
            }

            protected override void OnMouseMove(MouseEventArgs e)
            {
                base.OnMouseMove(e);
                if (!_parent.Enabled) return;

                int relativeY = e.Y - 2;
                int itemIndex = _parent._firstVisibleIndex + Math.Max(0, relativeY) / ItemHeight;
                _parent._hoveredItemIndex = (relativeY >= 0 && itemIndex >= 0 && itemIndex < _parent._filteredIndices.Count) ? itemIndex : -1;
                Invalidate();
            }

            protected override void OnMouseLeave(EventArgs e)
            {
                base.OnMouseLeave(e);
                _parent._hoveredItemIndex = -1;
                Invalidate();
            }

            protected override void OnMouseDown(MouseEventArgs e)
            {
                base.OnMouseDown(e);
                if (!_parent.Enabled) return;

                if (e.Button == MouseButtons.Left)
                {
                    int relativeY = e.Y - 2;
                    int itemIndex = _parent._firstVisibleIndex + Math.Max(0, relativeY) / ItemHeight;
                    if (relativeY >= 0 && itemIndex >= 0 && itemIndex < _parent._filteredIndices.Count)
                    {
                        int dataIndex = _parent._filteredIndices[itemIndex];
                        _parent.SelectedIndex = dataIndex;
                        _parent.CloseDropdown();
                    }
                }
            }

            protected override void OnMouseWheel(MouseEventArgs e)
            {
                base.OnMouseWheel(e);
                int visibleCount = Math.Max(1, _parent.GetVisibleItemCount());
                if (_parent._filteredIndices.Count <= visibleCount) return;

                int delta = e.Delta > 0 ? -1 : 1;
                _parent._firstVisibleIndex = Compat.Clamp(_parent._firstVisibleIndex + delta, 0, _parent._filteredIndices.Count - visibleCount);
                Invalidate();
            }
        }

        #endregion
    }
}