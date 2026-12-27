using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using Podargus.UI.WinForms.Core.Animation;
using Podargus.UI.WinForms.Core.Interaction;
using Podargus.UI.WinForms.Core.Rendering;

using ComboBoxStyleEnum = Podargus.UI.WinForms.ComboBox.Enums.ComboBoxStyle;
using ThemeModeEnum = Podargus.UI.WinForms.ComboBox.Enums.ThemeMode;
using Compat = Podargus.UI.WinForms.Theming.Compat;
using CoreDesignStyle = Podargus.UI.WinForms.Core.Theming.DesignStyle;
using CoreThemeMode = Podargus.UI.WinForms.Core.Theming.ThemeMode;
using DesignTokens = Podargus.UI.WinForms.Core.Theming.DesignTokens;
using GlobalThemeManager = Podargus.UI.WinForms.Theming.ThemeManager;
using GlobalThemeMode = Podargus.UI.WinForms.Theming.ThemeMode;
using ThemeTokenResolver = Podargus.UI.WinForms.Core.Theming.ThemeTokenResolver;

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

        private static readonly object DropdownAnimationKey = new object();

        private ThemeModeEnum _themeMode = ThemeModeEnum.Light;
        private bool _themeModeExplicitlySet;
        private bool _themeEventsSubscribed;
        private ComboBoxStyleEnum _controlStyle = ComboBoxStyleEnum.DashboardPremium;

        // Animation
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
        private readonly ControlStateTracker _state = new ControlStateTracker();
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
        private const int DropdownPadding = 2;
        private const int ArrowAreaSize = 22;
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
        private DropdownMessageFilter? _dropdownMessageFilter;
        private bool _messageFilterRegistered = false;
        private bool _isClosingDropdown = false;
        private Form? _observedForm;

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

            _state.StateChanged += (_, _) => InvalidateAppearance();

            // Initialize filtered indices to all items
            _filteredIndices = Enumerable.Range(0, _items.Count).ToList();

            // Create dropdown popup
            CreateDropdownPopup();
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
                DropShadowEnabled = false,
                TabStop = false
            };
            _dropdownPopup.Items.Add(new ToolStripControlHost(_dropdownControl));
            _dropdownPopup.Closed += (s, e) => CompleteDropdownClose();
        }

        private void PositionDropdownPopup()
        {
            if (_dropdownPopup == null || _dropdownControl == null) return;

            RefreshFilteredIndices();
            _hoveredItemIndex = -1;

            var palette = ResolvePalette();
            var screenRect = RectangleToScreen(ClientRectangle);
            int dropdownWidth = Math.Max(Width, 200);
            int visibleCount = GetVisibleItemCount();
            int dropdownHeight = Math.Max(ItemHeight + DropdownPadding, visibleCount * ItemHeight + DropdownPadding);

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
            UpdatePopupVisuals(dropdownWidth, dropdownHeight, palette);
        }

        private void UpdatePopupVisuals(int width, int height, ComboBoxPalette palette)
        {
            if (_dropdownPopup == null || _dropdownControl == null) return;

            _dropdownPopup.BackColor = palette.DropdownSurface;
            _dropdownControl.BackColor = palette.DropdownSurface;

            Region? oldRegion = _dropdownPopup.Region;
            if (palette.CornerRadius > 0)
            {
                using (var path = GraphicsPathFactory.CreateRoundedRectangle(new RectangleF(0, 0, width, height), palette.CornerRadius))
                {
                    _dropdownPopup.Region = new Region(path);
                }
            }
            else
            {
                _dropdownPopup.Region = null;
            }
            oldRegion?.Dispose();
        }

        private int GetVisibleItemCount()
        {
            int maxByHeight = Math.Max(1, _targetDropdownHeight / ItemHeight);
            int maxVisible = Math.Min(MaxVisibleItems, maxByHeight);
            return Math.Min(_filteredIndices.Count, maxVisible);
        }

        private void InvalidateAppearance()
        {
            Invalidate();
            if (_dropdownPopup != null && _dropdownControl != null && _dropdownPopup.Visible)
            {
                UpdatePopupVisuals(_dropdownPopup.Width, _dropdownPopup.Height, ResolvePalette());
                _dropdownControl.Invalidate();
            }
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            if (_dropdownControl != null)
            {
                _dropdownControl.Font = Font;
                _dropdownControl.Invalidate();
            }
            Invalidate();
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
                InvalidateAppearance();
            }
        }

        private DesignTokens ResolveTokens()
        {
            CoreDesignStyle style = _controlStyle switch
            {
                ComboBoxStyleEnum.FluentGlass => CoreDesignStyle.FluentGlass,
                ComboBoxStyleEnum.MaterialFlat => CoreDesignStyle.MaterialFlat,
                ComboBoxStyleEnum.SoftNeumorphic => CoreDesignStyle.SoftNeumorphic,
                ComboBoxStyleEnum.Cyberpunk => CoreDesignStyle.Cyberpunk,
                _ => CoreDesignStyle.DashboardPremium
            };

            CoreThemeMode theme;
            if (_themeModeExplicitlySet)
            {
                theme = _themeMode == ThemeModeEnum.Light ? CoreThemeMode.Light : CoreThemeMode.Dark;
            }
            else
            {
                var globalMode = GlobalThemeManager.Instance.CurrentMode;
                if (globalMode == GlobalThemeMode.Dark) theme = CoreThemeMode.Dark;
                else if (globalMode == GlobalThemeMode.Light) theme = CoreThemeMode.Light;
                else theme = _themeMode == ThemeModeEnum.Light ? CoreThemeMode.Light : CoreThemeMode.Dark;
            }

            return ThemeTokenResolver.Resolve(theme, style);
        }

        #endregion

        #region PROPERTIES

        [Category("Modern Appearance")]
        [DefaultValue(ThemeModeEnum.Light)]
        public ThemeModeEnum Theme
        {
            get => _themeMode;
            set
            {
                _themeMode = value;
                _themeModeExplicitlySet = true;
                InvalidateAppearance();
            }
        }

        [Category("Modern Appearance")]
        [DefaultValue(ComboBoxStyleEnum.DashboardPremium)]
        [Description("Set to 'Custom' to unlock full manual color overrides.")]
        public ComboBoxStyleEnum Style
        {
            get => _controlStyle;
            set
            {
                if (_controlStyle == value) return;
                _controlStyle = value;
                InvalidateAppearance();
            }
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

        /// <summary>Gets a read-only view of the items without exposing the mutable backing list.</summary>
        [Browsable(false)]
        public IReadOnlyList<object> ItemsView => _items.AsReadOnly();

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
                _dropdownControl?.Invalidate();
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
        public Color CustomBorderColor { get => _customBorderColor; set { if (_customBorderColor == value) return; _customBorderColor = value; InvalidateAppearance(); } }

        [Category("Modern Custom Colors")]
        [DefaultValue(typeof(Color), "White")]
        [Description("Background color when Style is Custom.")]
        public Color CustomBackColor { get => _customBackColor; set { if (_customBackColor == value) return; _customBackColor = value; InvalidateAppearance(); } }

        [Category("Modern Custom Colors")]
        [DefaultValue(typeof(Color), "240, 240, 250")]
        [Description("Hover background color when Style is Custom.")]
        public Color CustomHoverColor { get => _customHoverColor; set { if (_customHoverColor == value) return; _customHoverColor = value; InvalidateAppearance(); } }

        [Category("Modern Custom Colors")]
        [DefaultValue(typeof(Color), "DodgerBlue")]
        [Description("Selected item color when Style is Custom.")]
        public Color CustomSelectedColor { get => _customSelectedColor; set { if (_customSelectedColor == value) return; _customSelectedColor = value; InvalidateAppearance(); } }

        [Category("Modern Custom Colors")]
        [DefaultValue(typeof(Color), "30, 30, 40")]
        [Description("Text color when Style is Custom.")]
        public Color CustomTextColor { get => _customTextColor; set { if (_customTextColor == value) return; _customTextColor = value; InvalidateAppearance(); } }

        [Category("Modern Custom Colors")]
        [DefaultValue(typeof(Color), "180, 180, 190")]
        [Description("Disabled state color when Style is Custom.")]
        public Color CustomDisabledColor { get => _customDisabledColor; set { if (_customDisabledColor == value) return; _customDisabledColor = value; InvalidateAppearance(); } }

        [Category("Modern Custom Colors")]
        [DefaultValue(typeof(Color), "80, 80, 100")]
        [Description("Dropdown arrow color when Style is Custom.")]
        public Color CustomArrowColor { get => _customArrowColor; set { if (_customArrowColor == value) return; _customArrowColor = value; InvalidateAppearance(); } }

        #endregion

        #endregion

        #region PALETTE RESOLUTION

        private sealed class ComboBoxPalette
        {
            public Color Surface { get; set; }
            public Color SurfaceHover { get; set; }
            public Color SurfacePressed { get; set; }
            public Color SurfaceDisabled { get; set; }
            public Color Border { get; set; }
            public Color BorderHover { get; set; }
            public Color BorderFocus { get; set; }
            public Color BorderDisabled { get; set; }
            public Color Text { get; set; }
            public Color TextMuted { get; set; }
            public Color TextDisabled { get; set; }
            public Color Accent { get; set; }
            public Color Arrow { get; set; }
            public Color ArrowDisabled { get; set; }
            public Color Selection { get; set; }
            public Color SelectionText { get; set; }
            public Color DropdownSurface { get; set; }
            public Color DropdownBorder { get; set; }
            public Color ItemHover { get; set; }
            public Color ItemSelected { get; set; }
            public Color ItemText { get; set; }
            public Color ItemTextSelected { get; set; }
            public Color ScrollbarTrack { get; set; }
            public Color ScrollbarThumb { get; set; }
            public Color Shadow { get; set; }
            public int CornerRadius { get; set; }
            public int ItemCornerRadius { get; set; }
            public bool UseGlow { get; set; }
        }

        private ComboBoxPalette ResolvePalette()
        {
            if (_controlStyle == ComboBoxStyleEnum.Custom) return CreateCustomPalette();

            DesignTokens tokens = ResolveTokens();
            bool dark = tokens.Theme == CoreThemeMode.Dark;
            bool cyber = _controlStyle == ComboBoxStyleEnum.Cyberpunk;
            Color accent = tokens.Primary;
            Color surface = tokens.Surface;
            Color dropdownSurface = tokens.OverlaySurface;
            Color border = cyber ? ColorUtilities.WithAlpha(accent, 130) : tokens.Border;

            return new ComboBoxPalette
            {
                Surface = surface,
                SurfaceHover = tokens.SurfaceHover,
                SurfacePressed = tokens.SurfacePressed,
                SurfaceDisabled = tokens.SurfaceDisabled,
                Border = border,
                BorderHover = tokens.BorderHover,
                BorderFocus = tokens.BorderFocus,
                BorderDisabled = tokens.BorderDisabled,
                Text = tokens.TextPrimary,
                TextMuted = tokens.TextSecondary,
                TextDisabled = tokens.TextDisabled,
                Accent = accent,
                Arrow = tokens.TextSecondary,
                ArrowDisabled = tokens.TextDisabled,
                Selection = tokens.Selection,
                SelectionText = tokens.SelectionText,
                DropdownSurface = dropdownSurface,
                DropdownBorder = cyber ? ColorUtilities.WithAlpha(accent, 170) : tokens.Border,
                ItemHover = ColorUtilities.Blend(dropdownSurface, accent, dark ? 0.18f : 0.10f),
                ItemSelected = accent,
                ItemText = tokens.TextPrimary,
                ItemTextSelected = tokens.TextOnPrimary,
                ScrollbarTrack = tokens.ScrollbarTrack,
                ScrollbarThumb = tokens.ScrollbarThumb,
                Shadow = tokens.Shadow,
                CornerRadius = tokens.CornerRadius,
                ItemCornerRadius = tokens.SmallCornerRadius,
                UseGlow = tokens.UseGlow
            };
        }

        private ComboBoxPalette CreateCustomPalette()
        {
            Color surface = _customBackColor;
            Color selected = _customSelectedColor;
            Color text = _customTextColor;
            Color disabled = _customDisabledColor;
            Color hover = _customHoverColor;
            Color border = _customBorderColor;

            return new ComboBoxPalette
            {
                Surface = surface,
                SurfaceHover = hover,
                SurfacePressed = ColorUtilities.Blend(hover, selected, 0.25f),
                SurfaceDisabled = ColorUtilities.Blend(surface, disabled, 0.65f),
                Border = border,
                BorderHover = ColorUtilities.Blend(border, selected, 0.5f),
                BorderFocus = selected,
                BorderDisabled = ColorUtilities.Blend(border, disabled, 0.55f),
                Text = text,
                TextMuted = ColorUtilities.Blend(text, surface, 0.45f),
                TextDisabled = disabled,
                Accent = selected,
                Arrow = _customArrowColor,
                ArrowDisabled = disabled,
                Selection = selected,
                SelectionText = ColorUtilities.GetContrastText(selected),
                DropdownSurface = surface,
                DropdownBorder = border,
                ItemHover = hover,
                ItemSelected = selected,
                ItemText = text,
                ItemTextSelected = ColorUtilities.GetContrastText(selected),
                ScrollbarTrack = ColorUtilities.Blend(surface, text, 0.12f),
                ScrollbarThumb = ColorUtilities.Blend(surface, selected, 0.55f),
                Shadow = Color.FromArgb(35, 0, 0, 0),
                CornerRadius = 6,
                ItemCornerRadius = 4,
                UseGlow = false
            };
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

            _hoveredItemIndex = -1;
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
            if (_isDropdownOpen || !Enabled || _items.Count == 0) return;

            RefreshFilteredIndices();
            if (_filteredIndices.Count == 0) return;

            _selectionOnOpen = _selectedIndex;
            _isDropdownOpen = true;
            _state.SetPressed(false);
            _hoveredItemIndex = -1;

            int selectedFilteredPos = _filteredIndices.IndexOf(_selectedIndex);
            int visibleCount = Math.Max(1, GetVisibleItemCount());
            int maxFirst = Math.Max(0, _filteredIndices.Count - visibleCount);
            _firstVisibleIndex = selectedFilteredPos < 0
                ? 0
                : Compat.Clamp(selectedFilteredPos - 2, 0, maxFirst);

            _dropdownProgress = 0f;
            AnimateDropdownProgress(0f, 1f);

            _dropdownMessageFilter ??= new DropdownMessageFilter(this);
            RegisterDropdownMessageFilter();
            ObserveHostForm();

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
            if (!_isDropdownOpen || _isClosingDropdown) return;

            _isClosingDropdown = true;
            try
            {
                if (_dropdownPopup != null && _dropdownPopup.Visible)
                {
                    _dropdownPopup.Close();
                }
            }
            finally
            {
                _isClosingDropdown = false;
                CompleteDropdownClose();
            }
        }

        private void CompleteDropdownClose()
        {
            if (!_isDropdownOpen) return;

            _isDropdownOpen = false;
            _state.SetPressed(false);
            _hoveredItemIndex = -1;
            _selectionOnOpen = -1;
            _searchText = string.Empty;
            _lastKeyPress = DateTime.MinValue;
            RemoveDropdownMessageFilter();
            UnobserveHostForm();
            RefreshFilteredIndices();
            _firstVisibleIndex = 0;

            if (_dropdownProgress > 0.001f)
                AnimateDropdownProgress(_dropdownProgress, 0f);
            else
                _dropdownProgress = 0f;

            OnDropDownClosed(EventArgs.Empty);
            Invalidate();
            _dropdownControl?.Invalidate();
        }

        private void RegisterDropdownMessageFilter()
        {
            if (_messageFilterRegistered || _dropdownMessageFilter == null) return;
            Application.AddMessageFilter(_dropdownMessageFilter);
            _messageFilterRegistered = true;
        }

        private void RemoveDropdownMessageFilter()
        {
            if (!_messageFilterRegistered || _dropdownMessageFilter == null) return;
            Application.RemoveMessageFilter(_dropdownMessageFilter);
            _messageFilterRegistered = false;
        }

        private void ObserveHostForm()
        {
            Form? host = FindForm();
            if (ReferenceEquals(host, _observedForm)) return;

            UnobserveHostForm();
            _observedForm = host;
            if (_observedForm != null)
                _observedForm.Deactivate += HostForm_Deactivate;
        }

        private void UnobserveHostForm()
        {
            if (_observedForm == null) return;
            _observedForm.Deactivate -= HostForm_Deactivate;
            _observedForm = null;
        }

        private void HostForm_Deactivate(object? sender, EventArgs e)
        {
            if (_isDropdownOpen)
                CloseDropdown();
        }

        private bool IsScreenPointInDropdown(Point screenPoint)
        {
            if (_dropdownPopup != null && _dropdownPopup.Visible && _dropdownPopup.Bounds.Contains(screenPoint))
                return true;

            if (_dropdownControl != null && _dropdownControl.IsHandleCreated && _dropdownControl.Visible)
                return _dropdownControl.RectangleToScreen(_dropdownControl.ClientRectangle).Contains(screenPoint);

            return false;
        }

        private bool IsScreenPointInOwner(Point screenPoint)
        {
            if (!IsHandleCreated || !Visible) return false;
            return RectangleToScreen(ClientRectangle).Contains(screenPoint);
        }

        private bool ShouldCloseForOutsideMouseDown(Point screenPoint)
        {
            if (!_isDropdownOpen) return false;
            if (IsScreenPointInDropdown(screenPoint)) return false;
            if (IsScreenPointInOwner(screenPoint)) return false;
            return true;
        }

        private bool IsFocusInDropdown()
        {
            if (_dropdownPopup == null || !_dropdownPopup.Visible) return false;
            if (_dropdownPopup.ContainsFocus) return true;
            return _dropdownControl != null && _dropdownControl.ContainsFocus;
        }

        private void AnimateDropdownProgress(float from, float to)
        {
            TimeSpan duration = TimeSpan.FromMilliseconds(ResolveTokens().AnimationDurationMs);
            AnimationScheduler.Animate(
                this,
                DropdownAnimationKey,
                from,
                to,
                duration,
                progress =>
                {
                    _dropdownProgress = progress;
                    Invalidate();
                    _dropdownControl?.Invalidate();
                });
        }

        #endregion

        #region PAINT

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            GraphicsQuality.Prepare(g);

            var client = ClientRectangle;
            if (client.Width <= 0 || client.Height <= 0) return;

            var palette = ResolvePalette();
            bool enabled = Enabled;
            bool active = enabled && (_state.Focused || _isDropdownOpen);

            int arrowArea = ArrowAreaSize;
            _arrowBounds = new Rectangle(
                client.Right - arrowArea - 8,
                (client.Height - arrowArea) / 2,
                arrowArea,
                arrowArea);

            Color surface = !enabled
                ? palette.SurfaceDisabled
                : _state.Pressed
                    ? palette.SurfacePressed
                    : (_state.Hovered || _isDropdownOpen)
                        ? palette.SurfaceHover
                        : palette.Surface;
            Color border = !enabled
                ? palette.BorderDisabled
                : active
                    ? palette.BorderFocus
                    : _state.Hovered
                        ? palette.BorderHover
                        : palette.Border;
            Color textColor = !enabled ? palette.TextDisabled : palette.Text;
            Color arrowColor = !enabled
                ? palette.ArrowDisabled
                : active
                    ? palette.Accent
                    : _state.Hovered
                        ? ColorUtilities.Blend(palette.Arrow, palette.Accent, 0.5f)
                        : palette.Arrow;

            var controlRect = new RectangleF(1f, 1f, Math.Max(0f, client.Width - 2f), Math.Max(0f, client.Height - 2f));
            if (controlRect.Width > 0f && controlRect.Height > 0f)
            {
                if (palette.UseGlow && enabled && (active || _state.Pressed))
                {
                    var glowRect = RectangleF.Inflate(controlRect, -0.5f, -0.5f);
                    using (var glowPath = GraphicsPathFactory.CreateRoundedRectangle(glowRect, palette.CornerRadius))
                    using (var glowPen = new Pen(ColorUtilities.WithAlpha(palette.Accent, 75), 3f))
                    {
                        g.DrawPath(glowPen, glowPath);
                    }
                }

                using (var backgroundPath = GraphicsPathFactory.CreateRoundedRectangle(controlRect, palette.CornerRadius))
                using (var backgroundBrush = new SolidBrush(surface))
                {
                    g.FillPath(backgroundBrush, backgroundPath);
                }

                using (var borderPath = GraphicsPathFactory.CreateRoundedRectangle(controlRect, palette.CornerRadius))
                using (var borderPen = new Pen(border, active ? 2f : 1f))
                {
                    g.DrawPath(borderPen, borderPath);
                }
            }

            DrawArrow(g, _arrowBounds, arrowColor, palette.UseGlow && enabled && active);

            bool searching = _isDropdownOpen && !string.IsNullOrEmpty(_searchText);
            string displayText = searching
                ? _searchText + "|"
                : (_selectedIndex >= 0 && _selectedIndex < _items.Count ? GetItemText(_items[_selectedIndex]) : string.Empty);
            Color displayColor = searching ? arrowColor : textColor;
            float textX = 12f;
            float textWidth = _arrowBounds.Left - 6f - textX;
            if (!string.IsNullOrEmpty(displayText) && textWidth > 2f)
            {
                var textRect = new RectangleF(textX, 0f, textWidth, client.Height);
                using (var sf = new StringFormat(StringFormat.GenericTypographic)
                {
                    Alignment = StringAlignment.Near,
                    LineAlignment = StringAlignment.Center,
                    Trimming = StringTrimming.EllipsisCharacter,
                    FormatFlags = StringFormatFlags.NoWrap
                })
                using (var brush = new SolidBrush(displayColor))
                {
                    g.DrawString(displayText, Font, brush, textRect, sf);
                }
            }
        }

        private void DrawArrow(Graphics g, Rectangle bounds, Color color, bool glow)
        {
            float cx = bounds.Left + bounds.Width / 2f;
            float cy = bounds.Top + bounds.Height / 2f;
            float progress = Compat.Clamp(_dropdownProgress, 0f, 1f);
            float flip = (float)Math.Cos(Math.PI * progress);

            var points = new PointF[]
            {
                new PointF(cx - 5.5f, cy - 3.2f * flip),
                new PointF(cx, cy + 3.8f * flip),
                new PointF(cx + 5.5f, cy - 3.2f * flip)
            };

            if (glow)
            {
                using (var glowPen = new Pen(ColorUtilities.WithAlpha(color, 70), 4f)
                {
                    StartCap = LineCap.Round,
                    EndCap = LineCap.Round,
                    LineJoin = LineJoin.Round
                })
                {
                    g.DrawLines(glowPen, points);
                }
            }

            using (var pen = new Pen(color, 2f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            })
            {
                g.DrawLines(pen, points);
            }
        }

        #endregion

        #region INPUT HANDLING

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (!Enabled) return;

            if (e.Button == MouseButtons.Left)
            {
                // Decide before Focus(): moving focus can close the popup, and reading state afterwards
                // would immediately reopen it when the user clicked the owner to close it.
                bool shouldOpen = !_isDropdownOpen;
                _state.SetPressed(true);
                Focus();
                if (shouldOpen) OpenDropdown(); else CloseDropdown();
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _state.SetPressed(false);
            Invalidate();
        }

        protected override void OnMouseCaptureChanged(EventArgs e)
        {
            base.OnMouseCaptureChanged(e);
            if (!Capture && _state.Pressed)
            {
                _state.SetPressed(false);
                Invalidate();
            }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            if (!Enabled) return;
            _state.SetHovered(true);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            _state.SetHovered(Enabled && ClientRectangle.Contains(e.Location));
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _state.SetHovered(false);
            if (!Capture) _state.SetPressed(false);
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            _state.SetEnabled(Enabled);
            if (!Enabled)
            {
                _state.ResetTransient();
                _hoveredItemIndex = -1;
                if (_isDropdownOpen) CloseDropdown();
            }
            Invalidate();
            _dropdownControl?.Invalidate();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if (!Enabled || !_isDropdownOpen) return;

            int visibleCount = Math.Max(1, GetVisibleItemCount());
            if (_filteredIndices.Count <= visibleCount) return;

            int delta = e.Delta > 0 ? -1 : 1;
            _firstVisibleIndex = Compat.Clamp(_firstVisibleIndex + delta, 0, _filteredIndices.Count - visibleCount);
            _hoveredItemIndex = -1;
            _dropdownControl?.Invalidate();
            if (e is HandledMouseEventArgs handled) handled.Handled = true;
        }

        protected override bool IsInputKey(Keys keyData)
        {
            Keys keyCode = keyData & Keys.KeyCode;
            switch (keyCode)
            {
                case Keys.Up:
                case Keys.Down:
                case Keys.Enter:
                case Keys.Space:
                    return true;

                case Keys.Escape:
                case Keys.Home:
                case Keys.End:
                case Keys.PageUp:
                case Keys.PageDown:
                    return _isDropdownOpen || base.IsInputKey(keyData);
            }
            return base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (!Enabled) return;

            if (!_isDropdownOpen)
            {
                switch (e.KeyCode)
                {
                    case Keys.Up:
                        NavigateClosed(-1);
                        SuppressKey(e);
                        break;

                    case Keys.Down:
                        NavigateClosed(1);
                        SuppressKey(e);
                        break;

                    case Keys.Enter:
                    case Keys.Space:
                        OpenDropdown();
                        SuppressKey(e);
                        break;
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
                        SelectFilteredPosition(nextFilteredPos);
                    }
                    SuppressKey(e);
                    break;

                case Keys.Up:
                    if (_filteredIndices.Count > 0)
                    {
                        int currentFilteredPos = _filteredIndices.IndexOf(_selectedIndex);
                        int prevFilteredPos = currentFilteredPos < 0 ? 0 : Math.Max(currentFilteredPos - 1, 0);
                        SelectFilteredPosition(prevFilteredPos);
                    }
                    SuppressKey(e);
                    break;

                case Keys.Enter:
                case Keys.Space:
                    CloseDropdown();
                    SuppressKey(e);
                    break;

                case Keys.Escape:
                    if (_selectionOnOpen >= -1 && _selectionOnOpen < _items.Count && _selectionOnOpen != _selectedIndex)
                        SelectedIndex = _selectionOnOpen;
                    CloseDropdown();
                    SuppressKey(e);
                    break;

                case Keys.Home:
                    if (_filteredIndices.Count > 0)
                        SelectFilteredPosition(0);
                    SuppressKey(e);
                    break;

                case Keys.End:
                    if (_filteredIndices.Count > 0)
                        SelectFilteredPosition(_filteredIndices.Count - 1);
                    SuppressKey(e);
                    break;

                case Keys.PageDown:
                    if (_filteredIndices.Count > 0)
                    {
                        int visible = Math.Max(1, GetVisibleItemCount());
                        int currentFilteredPos = _filteredIndices.IndexOf(_selectedIndex);
                        int nextFilteredPos = currentFilteredPos < 0 ? 0 : Math.Min(currentFilteredPos + visible, _filteredIndices.Count - 1);
                        SelectFilteredPosition(nextFilteredPos);
                    }
                    SuppressKey(e);
                    break;

                case Keys.PageUp:
                    if (_filteredIndices.Count > 0)
                    {
                        int visible = Math.Max(1, GetVisibleItemCount());
                        int currentFilteredPos = _filteredIndices.IndexOf(_selectedIndex);
                        int prevFilteredPos = currentFilteredPos < 0 ? 0 : Math.Max(currentFilteredPos - visible, 0);
                        SelectFilteredPosition(prevFilteredPos);
                    }
                    SuppressKey(e);
                    break;
            }
        }

        private void NavigateClosed(int direction)
        {
            RefreshFilteredIndices();
            if (_filteredIndices.Count == 0) return;

            int currentFilteredPos = _filteredIndices.IndexOf(_selectedIndex);
            int nextFilteredPos = currentFilteredPos < 0
                ? 0
                : Compat.Clamp(currentFilteredPos + direction, 0, _filteredIndices.Count - 1);

            int nextIndex = _filteredIndices[nextFilteredPos];
            if (nextIndex != _selectedIndex)
                SelectedIndex = nextIndex;
        }

        private void SelectFilteredPosition(int filteredPosition)
        {
            if (filteredPosition < 0 || filteredPosition >= _filteredIndices.Count) return;

            _hoveredItemIndex = -1;
            SelectedIndex = _filteredIndices[filteredPosition];
            EnsureVisible(filteredPosition);
        }

        private static void SuppressKey(KeyEventArgs e)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
        }

        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            base.OnKeyPress(e);

            if (!Enabled || !EnableSearch || !_isDropdownOpen) return;

            if (e.KeyChar == ' ')
            {
                CloseDropdown();
                e.Handled = true;
                return;
            }

            if (e.KeyChar == (char)Keys.Back)
            {
                if (_searchText.Length > 0)
                {
                    _searchText = _searchText.Substring(0, _searchText.Length - 1);
                    ApplySearchChange();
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
                ApplySearchChange();
                e.Handled = true;
            }
        }

        private void ApplySearchChange()
        {
            RefreshFilteredIndices();
            _firstVisibleIndex = 0;
            _hoveredItemIndex = -1;
            Invalidate();
            _dropdownControl?.Invalidate();
        }

        private void EnsureVisible(int filteredIndex)
        {
            int visibleCount = Math.Max(1, GetVisibleItemCount());
            int maxFirst = Math.Max(0, _filteredIndices.Count - visibleCount);
            if (filteredIndex < _firstVisibleIndex)
                _firstVisibleIndex = filteredIndex;
            else if (filteredIndex >= _firstVisibleIndex + visibleCount)
                _firstVisibleIndex = filteredIndex - visibleCount + 1;
            _firstVisibleIndex = Compat.Clamp(_firstVisibleIndex, 0, maxFirst);
            _dropdownControl?.Invalidate();
        }

        #endregion

        #region FOCUS

        protected override void OnEnter(EventArgs e)
        {
            base.OnEnter(e);
            _state.SetFocused(true);
            Invalidate();
        }

        protected override void OnLeave(EventArgs e)
        {
            base.OnLeave(e);
            _state.SetFocused(false);
            _state.SetPressed(false);
            if (_isDropdownOpen && !IsFocusInDropdown())
                CloseDropdown();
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
                if (_isDropdownOpen) CloseDropdown();
                RemoveDropdownMessageFilter();
                UnobserveHostForm();
                UnsubscribeThemeEvents();
                AnimationScheduler.CancelAll(this);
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
                SetStyle(ControlStyles.Selectable, false);
                TabStop = false;
                DoubleBuffered = true;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                var g = e.Graphics;
                GraphicsQuality.Prepare(g);

                var palette = _parent.ResolvePalette();
                var surfaceRect = new RectangleF(0.5f, 0.5f, Math.Max(0f, Width - 1f), Math.Max(0f, Height - 1f));
                if (surfaceRect.Width > 0f && surfaceRect.Height > 0f)
                {
                    using (var backgroundPath = GraphicsPathFactory.CreateRoundedRectangle(surfaceRect, palette.CornerRadius))
                    using (var backgroundBrush = new SolidBrush(palette.DropdownSurface))
                    {
                        g.FillPath(backgroundBrush, backgroundPath);
                    }

                    using (var borderPath = GraphicsPathFactory.CreateRoundedRectangle(surfaceRect, palette.CornerRadius))
                    using (var borderPen = new Pen(palette.DropdownBorder, 1f))
                    {
                        g.DrawPath(borderPen, borderPath);
                    }
                }

                if (_parent._filteredIndices.Count == 0) return;

                int visibleCount = _parent.GetVisibleItemCount();
                bool hasScrollbar = _parent._filteredIndices.Count > visibleCount;
                int rightReserve = hasScrollbar ? 12 : 0;

                using (var sf = new StringFormat(StringFormat.GenericTypographic)
                {
                    Alignment = StringAlignment.Near,
                    LineAlignment = StringAlignment.Center,
                    Trimming = StringTrimming.EllipsisCharacter,
                    FormatFlags = StringFormatFlags.NoWrap
                })
                {
                    for (int i = 0; i < visibleCount; i++)
                    {
                        int itemIndex = _parent._firstVisibleIndex + i;
                        if (itemIndex >= _parent._filteredIndices.Count) break;

                        int dataIndex = _parent._filteredIndices[itemIndex];
                        if (dataIndex < 0 || dataIndex >= _parent._items.Count) continue;

                        var item = _parent._items[dataIndex];
                        string text = _parent.GetItemText(item);
                        var itemRect = new RectangleF(
                            4f,
                            DropdownPadding + i * ItemHeight,
                            Math.Max(0f, Width - 8f - rightReserve),
                            ItemHeight);

                        bool isHovered = itemIndex == _parent._hoveredItemIndex;
                        bool isSelected = dataIndex == _parent._selectedIndex;

                        if (isSelected || isHovered)
                        {
                            using (var itemPath = GraphicsPathFactory.CreateRoundedRectangle(itemRect, palette.ItemCornerRadius))
                            using (var brush = new SolidBrush(isSelected ? palette.ItemSelected : palette.ItemHover))
                            {
                                g.FillPath(brush, itemPath);
                            }
                        }

                        Color textColor = isSelected ? palette.ItemTextSelected : palette.ItemText;
                        var textRect = new RectangleF(itemRect.X + 10f, itemRect.Y, Math.Max(0f, itemRect.Width - 20f), itemRect.Height);
                        if (textRect.Width > 2f && !string.IsNullOrEmpty(text))
                        {
                            using (var brush = new SolidBrush(textColor))
                            {
                                g.DrawString(text, Font, brush, textRect, sf);
                            }
                        }
                    }
                }

                if (hasScrollbar)
                    DrawScrollbar(g, palette);
            }

            private void DrawScrollbar(Graphics g, ComboBoxPalette palette)
            {
                int visibleCount = Math.Max(1, _parent.GetVisibleItemCount());
                int totalCount = _parent._filteredIndices.Count;
                if (totalCount <= visibleCount) return;

                int trackWidth = 6;
                int trackX = Width - trackWidth - 4;
                int trackY = 6;
                int trackHeight = Math.Max(1, Height - 12);
                if (trackX < 0 || trackHeight <= 0) return;

                float visibleRatio = (float)visibleCount / totalCount;
                int thumbHeight = Math.Min(trackHeight, Math.Max(18, (int)Math.Round(trackHeight * visibleRatio)));
                int maxFirst = Math.Max(1, totalCount - visibleCount);
                int first = Compat.Clamp(_parent._firstVisibleIndex, 0, totalCount - visibleCount);
                int maxThumbY = Math.Max(0, trackHeight - thumbHeight);
                int thumbY = trackY + (int)Math.Round(maxThumbY * ((float)first / maxFirst));

                var trackRect = new RectangleF(trackX, trackY, trackWidth, trackHeight);
                var thumbRect = new RectangleF(trackX, thumbY, trackWidth, thumbHeight);

                using (var trackBrush = new SolidBrush(palette.ScrollbarTrack))
                using (var thumbBrush = new SolidBrush(palette.ScrollbarThumb))
                using (var trackPath = GraphicsPathFactory.CreateRoundedRectangle(trackRect, trackWidth / 2))
                using (var thumbPath = GraphicsPathFactory.CreateRoundedRectangle(thumbRect, trackWidth / 2))
                {
                    g.FillPath(trackBrush, trackPath);
                    g.FillPath(thumbBrush, thumbPath);
                }
            }

            private int GetItemIndexAt(Point location)
            {
                if (_parent._filteredIndices.Count == 0) return -1;

                int relativeY = location.Y - DropdownPadding;
                if (relativeY < 0) return -1;

                int row = relativeY / ItemHeight;
                int visibleCount = _parent.GetVisibleItemCount();
                if (row < 0 || row >= visibleCount) return -1;

                int itemIndex = _parent._firstVisibleIndex + row;
                if (itemIndex < 0 || itemIndex >= _parent._filteredIndices.Count) return -1;
                return itemIndex;
            }

            private void SetHoveredItem(int itemIndex)
            {
                if (_parent._hoveredItemIndex == itemIndex) return;
                _parent._hoveredItemIndex = itemIndex;
                Invalidate();
            }

            protected override void OnMouseMove(MouseEventArgs e)
            {
                base.OnMouseMove(e);
                if (!_parent.Enabled)
                {
                    SetHoveredItem(-1);
                    return;
                }

                SetHoveredItem(GetItemIndexAt(e.Location));
            }

            protected override void OnMouseLeave(EventArgs e)
            {
                base.OnMouseLeave(e);
                SetHoveredItem(-1);
            }

            protected override void OnMouseDown(MouseEventArgs e)
            {
                base.OnMouseDown(e);
                if (!_parent.Enabled) return;

                if (e.Button == MouseButtons.Left)
                {
                    int itemIndex = GetItemIndexAt(e.Location);
                    if (itemIndex >= 0)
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
                if (!_parent.Enabled) return;

                int visibleCount = Math.Max(1, _parent.GetVisibleItemCount());
                if (_parent._filteredIndices.Count <= visibleCount) return;

                int delta = e.Delta > 0 ? -1 : 1;
                _parent._firstVisibleIndex = Compat.Clamp(
                    _parent._firstVisibleIndex + delta,
                    0,
                    _parent._filteredIndices.Count - visibleCount);
                _parent._hoveredItemIndex = -1;
                Invalidate();
                if (e is HandledMouseEventArgs handled) handled.Handled = true;
            }
        }

        /// <summary>
        /// Closes the dropdown when a mouse button is pressed outside the owner and popup.
        /// Clicks inside the owner are left to OnMouseDown so they toggle exactly once.
        /// </summary>
        private sealed class DropdownMessageFilter : IMessageFilter
        {
            private const int WM_NCLBUTTONDOWN = 0x00A1;
            private const int WM_NCRBUTTONDOWN = 0x00A4;
            private const int WM_NCMBUTTONDOWN = 0x00A7;
            private const int WM_NCXBUTTONDOWN = 0x00AB;
            private const int WM_LBUTTONDOWN = 0x0201;
            private const int WM_RBUTTONDOWN = 0x0204;
            private const int WM_MBUTTONDOWN = 0x0207;
            private const int WM_XBUTTONDOWN = 0x020B;

            private readonly ModernComboBox _owner;

            public DropdownMessageFilter(ModernComboBox owner)
            {
                _owner = owner;
            }

            public bool PreFilterMessage(ref Message m)
            {
                if (!_owner._isDropdownOpen) return false;
                if (!IsPointerDownMessage(m.Msg)) return false;

                Point screenPoint = Control.MousePosition;
                if (_owner.ShouldCloseForOutsideMouseDown(screenPoint))
                    _owner.CloseDropdown();
                return false;
            }

            private static bool IsPointerDownMessage(int message)
            {
                switch (message)
                {
                    case WM_LBUTTONDOWN:
                    case WM_RBUTTONDOWN:
                    case WM_MBUTTONDOWN:
                    case WM_XBUTTONDOWN:
                    case WM_NCLBUTTONDOWN:
                    case WM_NCRBUTTONDOWN:
                    case WM_NCMBUTTONDOWN:
                    case WM_NCXBUTTONDOWN:
                        return true;
                    default:
                        return false;
                }
            }
        }

        #endregion
    }
}
