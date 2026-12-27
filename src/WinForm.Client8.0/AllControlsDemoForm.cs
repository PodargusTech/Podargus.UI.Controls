using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;

using Podargus.UI.WinForms.DataGridView.Enums;
using Podargus.UI.WinForms.DataGridView.Events;
using Podargus.UI.WinForms.DataGridView.Models;
using Podargus.UI.WinForms.ModernDialogs;
using Podargus.UI.WinForms.ModernDialogs.Enums;

using AdvancedImageViewer = Podargus.UI.WinForms.ImageViewer.AdvancedImageViewer;
using ButtonShape = Podargus.UI.WinForms.Button.Enums.ButtonAppearanceStyle;
using ButtonStyle = Podargus.UI.WinForms.Button.Enums.ButtonDesignStyle;
using ButtonTheme = Podargus.UI.WinForms.Button.Enums.ThemeMode;
using ColumnKind = Podargus.UI.WinForms.DataGridView.Enums.ColumnType;
using ComboStyle = Podargus.UI.WinForms.ComboBox.Enums.ComboBoxStyle;
using ComboTheme = Podargus.UI.WinForms.ComboBox.Enums.ThemeMode;
using GridDataFormat = Podargus.UI.WinForms.DataGridView.Enums.DataFormat;
using GridStyle = Podargus.UI.WinForms.DataGridView.Enums.DataGridStyle;
using GridSummaryType = Podargus.UI.WinForms.DataGridView.Enums.SummaryType;
using GridTheme = Podargus.UI.WinForms.DataGridView.Enums.ThemeMode;
using ModernButton = Podargus.UI.WinForms.Button.ModernButton;
using ModernComboBox = Podargus.UI.WinForms.ComboBox.ModernComboBox;
using ModernDataGridView = Podargus.UI.WinForms.DataGridView.ModernDataGridView;
using ModernMessageBox = Podargus.UI.WinForms.ModernDialogs.ModernMessageBox;
using ModernNotificationConfig = Podargus.UI.WinForms.ModernDialogs.Helpers.ModernNotificationConfig;
using ModernProgressRing = Podargus.UI.WinForms.ProgressRing.ModernProgressRing;
using ModernTabControl = Podargus.UI.WinForms.TabControl.ModernTabControl;
using ModernTextBox = Podargus.UI.WinForms.TextBox.ModernTextBox;
using ModernToast = Podargus.UI.WinForms.ModernDialogs.ModernToast;
using ModernToggle = Podargus.UI.WinForms.Toggle.ModernToggle;
using ModernTrackBar = Podargus.UI.WinForms.TrackBar.ModernTrackBar;
using RingStyle = Podargus.UI.WinForms.ProgressRing.Enums.ProgressStyle;
using RingTheme = Podargus.UI.WinForms.ProgressRing.Enums.ThemeMode;
using SliderLayout = Podargus.UI.WinForms.TrackBar.Enums.TrackBarLayoutMode;
using SliderStyle = Podargus.UI.WinForms.TrackBar.Enums.TrackBarAppearanceStyle;
using SliderTheme = Podargus.UI.WinForms.TrackBar.Enums.ThemeMode;
using TabLayout = Podargus.UI.WinForms.TabControl.Enums.TabLayoutStyle;
using TabStyle = Podargus.UI.WinForms.TabControl.Enums.TabDesignStyle;
using TabTheme = Podargus.UI.WinForms.TabControl.Enums.ThemeMode;
using TextBoxKind = Podargus.UI.WinForms.TextBox.Enums.TextBoxType;
using TextBoxStyle = Podargus.UI.WinForms.TextBox.Enums.TextBoxStyle;
using TextBoxTheme = Podargus.UI.WinForms.TextBox.Enums.ThemeMode;
using ToggleStyle = Podargus.UI.WinForms.Toggle.Enums.ToggleStyle;
using ToggleTheme = Podargus.UI.WinForms.Toggle.Enums.ThemeMode;
using ViewerStyle = Podargus.UI.WinForms.ImageViewer.ViewerStyle;
using ViewerTheme = Podargus.UI.WinForms.ImageViewer.ThemeMode;
using BadgeKind = Podargus.UI.WinForms.Surfaces.BadgeVariant;
using SurfaceKind = Podargus.UI.WinForms.Surfaces.SurfaceElevation;
using ModernBadge = Podargus.UI.WinForms.Surfaces.ModernBadge;
using ModernCalendar = Podargus.UI.WinForms.Calendar.ModernCalendar;
using ModernCard = Podargus.UI.WinForms.Surfaces.ModernCard;
using ModernCheckBox = Podargus.UI.WinForms.Selection.ModernCheckBox;
using ModernDatePicker = Podargus.UI.WinForms.Calendar.ModernDatePicker;
using ModernListBox = Podargus.UI.WinForms.Lists.ModernListBox;
using ModernListView = Podargus.UI.WinForms.Lists.ModernListView;
using ModernListViewColumn = Podargus.UI.WinForms.Lists.ModernListViewColumn;
using ModernListViewItem = Podargus.UI.WinForms.Lists.ModernListViewItem;
using ModernNumericBox = Podargus.UI.WinForms.Numeric.ModernNumericBox;
using ModernPagination = Podargus.UI.WinForms.Navigation.ModernPagination;
using ModernRadioButton = Podargus.UI.WinForms.Selection.ModernRadioButton;
using ModernSurfacePanel = Podargus.UI.WinForms.Surfaces.ModernSurfacePanel;
using ModernTreeNode = Podargus.UI.WinForms.Lists.ModernTreeNode;
using ModernTreeView = Podargus.UI.WinForms.Lists.ModernTreeView;
using ModernDropDownButton = Podargus.UI.WinForms.Actions.ModernDropDownButton;
using ModernSidebar = Podargus.UI.WinForms.Navigation.ModernSidebar;
using ModernSidebarItem = Podargus.UI.WinForms.Navigation.ModernSidebarItem;
using ModernMenu = Podargus.UI.WinForms.Navigation.ModernMenu;
using ModernMenuItem = Podargus.UI.WinForms.Navigation.ModernMenuItem;
using ModernBreadcrumb = Podargus.UI.WinForms.Navigation.ModernBreadcrumb;
using ModernBanner = Podargus.UI.WinForms.Feedback.ModernBanner;
using BannerKind = Podargus.UI.WinForms.Feedback.BannerVariant;
using ModernSkeleton = Podargus.UI.WinForms.Feedback.ModernSkeleton;
using SkeletonKind = Podargus.UI.WinForms.Feedback.SkeletonShape;
using ModernBusyOverlay = Podargus.UI.WinForms.Feedback.ModernBusyOverlay;
using ModernToolTip = Podargus.UI.WinForms.Overlays.ModernToolTip;
using ModernPopover = Podargus.UI.WinForms.Overlays.ModernPopover;
using ModernContextMenu = Podargus.UI.WinForms.Overlays.ModernContextMenu;
using ModernColorPicker = Podargus.UI.WinForms.Pickers.ModernColorPicker;
using ModernTimePicker = Podargus.UI.WinForms.Calendar.ModernTimePicker;
using ModernRangeSlider = Podargus.UI.WinForms.TrackBar.ModernRangeSlider;
using ModernGauge = Podargus.UI.WinForms.Charts.ModernGauge;
using ModernSpeedometer = Podargus.UI.WinForms.Charts.ModernSpeedometer;
using ModernSparkline = Podargus.UI.WinForms.Charts.ModernSparkline;
using ModernChart = Podargus.UI.WinForms.Charts.ModernChart;
using ChartSeries = Podargus.UI.WinForms.Charts.ChartSeries;
using ModernImageCarousel = Podargus.UI.WinForms.ImageCarousel.ModernImageCarousel;

namespace WinForm.Client8._0
{
    /// <summary>
    /// Interactive gallery that demonstrates every Podargus control and its configurable options.
    /// </summary>
    public sealed class AllControlsDemoForm : Form
    {
        private readonly Font _baseFont;
        private readonly Font _titleFont;
        private readonly Font _subtitleFont;
        private readonly Font _sectionFont;
        private readonly Font _captionFont;

        private readonly Panel _header = new();
        private readonly FlowLayoutPanel _headerFlow = new();
        private readonly Label _lblTitle = new();
        private readonly Label _lblSubtitle = new();
        private readonly ModernComboBox _cmbTheme = new();
        private readonly ModernComboBox _cmbStyle = new();
        private readonly ModernTabControl _mainTabs = new();

        private readonly Label _buttonStatus = new();
        private readonly Label _toggleStatus = new();
        private readonly ModernButton _borderSampleButton = new();
        private readonly ModernToggle _toggleSample = new();

        private readonly Label _inputStatus = new();
        private readonly Label _comboStatus = new();
        private readonly ModernComboBox _cmbSearch = new();
        private readonly ModernComboBox _cmbNoSearch = new();
        private readonly ModernComboBox _cmbObject = new();

        private readonly ModernTrackBar _slider = new();
        private readonly ModernProgressRing _ring = new();
        private readonly Label _sliderStatus = new();
        private readonly Label _ringStatus = new();
        private readonly NumericUpDown _numSliderValue = new();
        private readonly NumericUpDown _numRingValue = new();
        private bool _syncingSlider;
        private bool _syncingRing;

        private readonly ModernDataGridView _grid = new();
        private readonly ModernTextBox _gridSearch = new();
        private readonly ModernComboBox _gridExportFormat = new();
        private readonly NumericUpDown _gridPageSize = new();
        private readonly Label _gridStatus = new();
        private readonly Label _gridPageLabel = new();
        private string _savedLayout = string.Empty;

        private readonly AdvancedImageViewer _viewer = new();
        private readonly ModernComboBox _cmbViewerStyle = new();
        private readonly ModernComboBox _cmbViewerTheme = new();
        private readonly Label _viewerStatus = new();

        private readonly Label _dialogStatus = new();

        private bool _initialized;

        public AllControlsDemoForm()
        {
            _baseFont = new Font("Segoe UI", 9.5f);
            _titleFont = new Font("Segoe UI", 16f, FontStyle.Bold);
            _subtitleFont = new Font("Segoe UI", 9.5f);
            _sectionFont = new Font("Segoe UI", 11f, FontStyle.Bold);
            _captionFont = new Font("Segoe UI", 8.5f);

            ConfigureWindow();
            BuildHeader();
            BuildMainTabs();

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Color.FromArgb(24, 24, 30),
                Tag = "surface"
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 84f));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            root.Controls.Add(_header, 0, 0);
            root.Controls.Add(_mainTabs, 0, 1);
            Controls.Add(root);

            _cmbTheme.SelectedIndexChanged += (_, _) => ApplyGlobalPalette();
            _cmbStyle.SelectedIndexChanged += (_, _) => ApplyGlobalPalette();
            _cmbTheme.SelectedIndex = 0;
            _cmbStyle.SelectedIndex = 0;
            ApplyGlobalPalette();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (_initialized) return;
            _initialized = true;

            _grid.PageSize = (int)_gridPageSize.Value;
            _grid.Rows = CreateSampleGridRows();
            LoadDemoImage();
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (!disposing) return;
            _baseFont.Dispose();
            _titleFont.Dispose();
            _subtitleFont.Dispose();
            _sectionFont.Dispose();
            _captionFont.Dispose();
        }

        #region WINDOW & HEADER

        private void ConfigureWindow()
        {
            Text = "Podargus UI Suite — All Controls & Options Showcase";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1320, 880);
            MinimumSize = new Size(1000, 680);
            BackColor = Color.FromArgb(24, 24, 30);
            Font = _baseFont;
        }

        private void BuildHeader()
        {
            _header.Dock = DockStyle.Fill;
            _header.BackColor = Color.FromArgb(18, 18, 22);
            _header.Tag = "header";

            _lblTitle.Text = "⚡ Podargus UI Suite — All Controls & Options";
            _lblTitle.AutoSize = true;
            _lblTitle.Font = _titleFont;
            _lblTitle.ForeColor = Color.FromArgb(0, 240, 255);
            _lblTitle.Tag = "title";
            _lblTitle.Location = new Point(20, 12);

            _lblSubtitle.Text = "Live gallery of every control, theme, style, layout and interaction option in the suite.";
            _lblSubtitle.AutoSize = true;
            _lblSubtitle.Font = _subtitleFont;
            _lblSubtitle.ForeColor = Color.FromArgb(160, 165, 180);
            _lblSubtitle.Tag = "subtitle";
            _lblSubtitle.Location = new Point(22, 47);

            _headerFlow.Dock = DockStyle.Right;
            _headerFlow.FlowDirection = FlowDirection.LeftToRight;
            _headerFlow.WrapContents = false;
            _headerFlow.AutoSize = false;
            _headerFlow.Width = 480;
            _headerFlow.Padding = new Padding(0, 10, 14, 0);
            _headerFlow.BackColor = Color.FromArgb(18, 18, 22);
            _headerFlow.Tag = "headerSurface";

            ConfigureThemeCombo(_cmbTheme);
            ConfigureThemeCombo(_cmbStyle);
            _cmbTheme.Size = new Size(130, 40);
            _cmbStyle.Size = new Size(200, 40);
            FillCombo(_cmbTheme, new[] { "Dark", "Light" }, 0);
            FillCombo(_cmbStyle, Enum.GetNames(typeof(ButtonStyle)).Where(n => n != nameof(ButtonStyle.Custom)), 0);

            _headerFlow.Controls.Add(Field("THEME MODE (global)", _cmbTheme));
            _headerFlow.Controls.Add(Field("DESIGN STYLE (global)", _cmbStyle));

            _header.Controls.Add(_lblTitle);
            _header.Controls.Add(_lblSubtitle);
            _header.Controls.Add(_headerFlow);
        }

        private static void ConfigureThemeCombo(ModernComboBox combo)
        {
            combo.EnableSearch = false;
            combo.MaxDropDownHeight = 160;
            combo.Font = new Font("Segoe UI", 10f);
        }

        #endregion

        #region TAB SCAFFOLDING

        private void BuildMainTabs()
        {
            _mainTabs.Dock = DockStyle.Fill;
            _mainTabs.Font = _subtitleFont;
            AddTab("Buttons & Toggles", BuildButtonsTab());
            AddTab("Text & Combo", BuildInputsTab());
            AddTab("Sliders & Rings", BuildSlidersTab());
            AddTab("Data Grid", BuildDataGridTab());
            AddTab("Tabs & Image", BuildTabsAndViewerTab());
            AddTab("Dialogs & Toasts", BuildDialogsTab());
            AddTab("Foundation Controls", BuildExpansionTab());
            AddTab("Calendar, Lists & Navigation", BuildCollectionsTab());
            AddTab("Pickers, Charts & Overlays", BuildPickersChartsTab());
        }

        private FlowLayoutPanel CreatePageRoot()
        {
            var root = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(16),
                BackColor = Color.FromArgb(24, 24, 30),
                Tag = "surface"
            };
            root.Resize += (_, _) => ResizeDirectContent(root);
            return root;
        }

        private static void ResizeDirectContent(Control root)
        {
            int targetWidth = Math.Max(640, root.ClientSize.Width - 48);
            foreach (Control child in root.Controls)
            {
                if ((child is FlowLayoutPanel || child is TableLayoutPanel) && !child.AutoSize && child.Width > 1000)
                    child.Width = targetWidth;
            }
        }

        private void AddTab(string title, FlowLayoutPanel content)
        {
            var page = new TabPage(title)
            {
                Padding = new Padding(0),
                BackColor = Color.FromArgb(24, 24, 30),
                Tag = "page"
            };
            page.Controls.Add(content);
            _mainTabs.TabPages.Add(page);
        }

        private Label Section(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Font = _sectionFont,
                ForeColor = Color.FromArgb(0, 240, 255),
                Tag = "section",
                Margin = new Padding(0, 12, 0, 6)
            };
        }

        private Label Caption(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Font = _captionFont,
                ForeColor = Color.FromArgb(160, 165, 180),
                Tag = "caption",
                Margin = new Padding(0, 0, 0, 4)
            };
        }

        private Label StatusLabel(Label label, string text)
        {
            label.Text = text;
            label.AutoSize = true;
            label.Font = _captionFont;
            label.ForeColor = Color.FromArgb(220, 225, 235);
            label.Tag = "status";
            label.Margin = new Padding(0, 6, 0, 8);
            return label;
        }

        private FlowLayoutPanel Field(string label, Control input)
        {
            var panel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true,
                Margin = new Padding(0, 0, 16, 8)
            };
            panel.Controls.Add(Caption(label));
            panel.Controls.Add(input);
            return panel;
        }

        private static FlowLayoutPanel Row(params Control[] controls)
        {
            var row = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoSize = false,
                Width = 1140,
                Height = 10,
                Margin = new Padding(0, 0, 0, 4)
            };
            row.Controls.AddRange(controls);
            int preferred = row.GetPreferredSize(new Size(1140, 0)).Height;
            row.Height = Math.Max(preferred + 4, 28);
            return row;
        }

        private static Button ActionButton(string text, EventHandler onClick)
        {
            var button = new Button
            {
                Text = text,
                AutoSize = true,
                Height = 32,
                Margin = new Padding(0, 4, 8, 4),
                FlatStyle = FlatStyle.Flat
            };
            button.Click += onClick;
            return button;
        }

        private static CheckBox Option(string text, bool initial, Action<bool>? onChanged = null)
        {
            var checkBox = new CheckBox
            {
                Text = text,
                AutoSize = true,
                Checked = initial,
                Tag = "option",
                Margin = new Padding(0, 4, 16, 4)
            };
            if (onChanged != null)
            {
                checkBox.CheckedChanged += (_, _) => onChanged(checkBox.Checked);
            }
            return checkBox;
        }

        private static NumericUpDown Number(decimal minimum, decimal maximum, decimal value, decimal increment, int width = 86)
        {
            int decimals = increment < 0.1m ? 2 : increment < 1m ? 1 : 0;
            return new NumericUpDown
            {
                Minimum = minimum,
                Maximum = maximum,
                Value = Math.Clamp(value, minimum, maximum),
                Increment = increment,
                DecimalPlaces = decimals,
                Width = width,
                Tag = "number"
            };
        }

        private static void FillCombo(ModernComboBox combo, IEnumerable<string> items, int selectedIndex)
        {
            foreach (string item in items) combo.Items.Add(item);
            if (selectedIndex >= 0 && selectedIndex < combo.Items.Count)
            {
                combo.SelectedIndex = selectedIndex;
            }
        }

        private static ModernComboBox OptionCombo(IEnumerable<string> items, int selectedIndex, int width, string? name = null)
        {
            var combo = new ModernComboBox
            {
                Size = new Size(width, 40),
                MaxDropDownHeight = 280,
                EnableSearch = false
            };
            if (!string.IsNullOrEmpty(name)) combo.Name = name;
            FillCombo(combo, items, selectedIndex);
            return combo;
        }

        private static void SelectComboItem(ModernComboBox combo, string item)
        {
            int index = combo.Items.IndexOf(item);
            if (index >= 0 && combo.SelectedIndex != index) combo.SelectedIndex = index;
        }

        private static T ParseEnum<T>(ModernComboBox combo, T fallback) where T : struct, Enum
        {
            string? text = combo.SelectedItem?.ToString();
            return text != null && Enum.TryParse(text, out T value) ? value : fallback;
        }

        #endregion

        #region TAB 1: BUTTONS & TOGGLES

        private FlowLayoutPanel BuildButtonsTab()
        {
            var root = CreatePageRoot();
            StatusLabel(_buttonStatus, "Click a button to see its properties and event.");
            StatusLabel(_toggleStatus, "Toggle any switch to see CheckedChanged.");

            root.Controls.Add(Section("ModernButton — 10 ButtonAppearanceStyle shapes (IsPrimary = true)"));
            var primaryRow = new List<Control>();
            foreach (ButtonShape shape in Enum.GetValues(typeof(ButtonShape)).Cast<ButtonShape>())
            {
                primaryRow.Add(MakeGalleryButton(shape.ToString(), shape, true));
            }
            root.Controls.Add(Row(primaryRow.ToArray()));

            root.Controls.Add(Section("ModernButton — IsPrimary = false (secondary appearance)"));
            var secondaryRow = new List<Control>();
            foreach (ButtonShape shape in Enum.GetValues(typeof(ButtonShape)).Cast<ButtonShape>())
            {
                secondaryRow.Add(MakeGalleryButton(shape.ToString(), shape, false));
            }
            root.Controls.Add(Row(secondaryRow.ToArray()));

            root.Controls.Add(Section("ModernButton — BorderRadius, BorderWidth, disabled state and Custom color palette"));
            _borderSampleButton.Text = "Live Border Sample";
            _borderSampleButton.Size = new Size(190, 44);
            _borderSampleButton.IsPrimary = true;
            _borderSampleButton.BorderRadius = 14;
            _borderSampleButton.BorderWidth = 3f;
            _borderSampleButton.Margin = new Padding(0, 2, 12, 4);
            _borderSampleButton.Click += (_, _) => _buttonStatus.Text = "Clicked the live-border button.";

            var numRadius = Number(0, 30, 14, 1);
            numRadius.ValueChanged += (_, _) => _borderSampleButton.BorderRadius = (int)numRadius.Value;
            var numBorderWidth = Number(0, 8, 3, 0.5m, 74);
            numBorderWidth.ValueChanged += (_, _) => _borderSampleButton.BorderWidth = (float)numBorderWidth.Value;

            var customButton = new ModernButton
            {
                Text = "Custom Colors",
                Size = new Size(170, 44),
                Style = ButtonShape.Pill,
                ColorStyle = ButtonStyle.Custom,
                IsPrimary = true,
                BorderRadius = 12,
                BorderWidth = 2f,
                Tag = "preset-style",
                Margin = new Padding(0, 2, 12, 4),
                CustomPrimaryColor = Color.FromArgb(255, 87, 34),
                CustomHoverColor = Color.FromArgb(255, 130, 60),
                CustomPressedColor = Color.FromArgb(190, 55, 15),
                CustomDisabledColor = Color.FromArgb(120, 120, 130),
                CustomTextColor = Color.White,
                CustomHoverTextColor = Color.White,
                CustomPressedTextColor = Color.White,
                CustomDisabledTextColor = Color.Silver,
                CustomBorderColor = Color.FromArgb(255, 175, 115),
                CustomHoverBorderColor = Color.White,
                CustomPressedBorderColor = Color.DarkOrange
            };
            customButton.Click += (_, _) => _buttonStatus.Text = "Clicked the Custom-colors button (ColorStyle = Custom).";

            var disabledButton = new ModernButton
            {
                Text = "Disabled",
                Size = new Size(140, 44),
                Enabled = false,
                Margin = new Padding(0, 2, 12, 4)
            };

            root.Controls.Add(Row(
                Field("BorderRadius", numRadius),
                Field("BorderWidth", numBorderWidth),
                _borderSampleButton,
                customButton,
                disabledButton));

            root.Controls.Add(Section("ModernToggle — 5 built-in ToggleStyle presets (Checked = true)"));
            var toggleRow = new List<Control>();
            foreach (ToggleStyle style in Enum.GetValues(typeof(ToggleStyle)).Cast<ToggleStyle>())
            {
                if (style == ToggleStyle.Custom) continue;
                ToggleStyle captured = style;
                var toggle = new ModernToggle
                {
                    Style = captured,
                    Checked = true,
                    Size = new Size(58, 32),
                    Tag = "showcaseToggle",
                    Margin = new Padding(0, 2, 0, 2)
                };
                toggle.CheckedChanged += (_, _) => _toggleStatus.Text = $"{captured} toggle: Checked={toggle.Checked}";
                toggleRow.Add(Field(captured.ToString(), toggle));
            }
            root.Controls.Add(Row(toggleRow.ToArray()));

            root.Controls.Add(Section("ModernToggle — Custom colors, Checked = false, disabled"));
            _toggleSample.Style = ToggleStyle.Custom;
            _toggleSample.Checked = true;
            _toggleSample.Size = new Size(64, 34);
            _toggleSample.Tag = "preset-style";
            _toggleSample.CustomOnColor = Color.FromArgb(46, 204, 113);
            _toggleSample.CustomOffColor = Color.FromArgb(100, 110, 130);
            _toggleSample.CustomThumbColor = Color.White;
            _toggleSample.CheckedChanged += (_, _) => _toggleStatus.Text = $"Custom toggle: Checked={_toggleSample.Checked}";

            var uncheckedToggle = new ModernToggle { Checked = false, Size = new Size(58, 32), Tag = "showcaseToggle" };
            uncheckedToggle.CheckedChanged += (_, _) => _toggleStatus.Text = $"Default unchecked toggle: Checked={uncheckedToggle.Checked}";
            var disabledToggle = new ModernToggle { Checked = true, Enabled = false, Size = new Size(58, 32), Tag = "showcaseToggle" };

            root.Controls.Add(Row(
                Field("Custom ON / OFF / Thumb", _toggleSample),
                Field("Unchecked", uncheckedToggle),
                Field("Disabled", disabledToggle),
                _buttonStatus,
                _toggleStatus));

            return root;
        }

        private ModernButton MakeGalleryButton(string text, ButtonShape shape, bool primary)
        {
            var button = new ModernButton
            {
                Text = text,
                Style = shape,
                IsPrimary = primary,
                Size = new Size(140, 42),
                Margin = new Padding(0, 0, 8, 8),
                Tag = "showcaseButton"
            };
            button.Click += (_, _) => _buttonStatus.Text = $"Clicked '{button.Text}' (IsPrimary={button.IsPrimary}, Style={button.Style}).";
            return button;
        }

        #endregion

        #region TAB 2: TEXT & COMBO

        private FlowLayoutPanel BuildInputsTab()
        {
            var root = CreatePageRoot();
            StatusLabel(_inputStatus, "TextChanged events appear here.");
            StatusLabel(_comboStatus, "SelectedIndexChanged / DropDownOpened / DropDownClosed appear here.");

            root.Controls.Add(Section("ModernTextBox — all TextBoxType values (Standard, Password, Search)"));
            var tbStandard = new ModernTextBox
            {
                PlaceholderText = "Standard input — type here...",
                Size = new Size(290, 44),
                Margin = new Padding(0, 0, 14, 4)
            };
            var tbPassword = new ModernTextBox
            {
                PlaceholderText = "Password input (click the eye icon)",
                Type = TextBoxKind.Password,
                Size = new Size(290, 44),
                Margin = new Padding(0, 0, 14, 4)
            };
            var tbSearch = new ModernTextBox
            {
                PlaceholderText = "Search input with icon",
                Type = TextBoxKind.Search,
                Size = new Size(290, 44),
                Margin = new Padding(0, 0, 14, 4)
            };
            var tbDisabled = new ModernTextBox
            {
                PlaceholderText = "Disabled",
                Enabled = false,
                Size = new Size(220, 44),
                Margin = new Padding(0, 0, 14, 4)
            };
            tbStandard.TextChanged += (_, _) => _inputStatus.Text = $"Standard TextChanged: \"{tbStandard.Text}\"";
            tbPassword.TextChanged += (_, _) => _inputStatus.Text = $"Password TextChanged (length {tbPassword.Text.Length})";
            tbSearch.TextChanged += (_, _) => _inputStatus.Text = $"Search TextChanged: \"{tbSearch.Text}\"";

            root.Controls.Add(Row(
                Field("Standard", tbStandard),
                Field("Password", tbPassword),
                Field("Search", tbSearch),
                Field("Disabled", tbDisabled)));
            root.Controls.Add(Row(_inputStatus));

            root.Controls.Add(Section("ModernComboBox — searchable, non-searchable, object binding, custom colors"));
            ConfigureThemeCombo(_cmbSearch);
            _cmbSearch.EnableSearch = true;
            _cmbSearch.MaxDropDownHeight = 220;
            _cmbSearch.Size = new Size(290, 42);
            _cmbSearch.DisplayMember = string.Empty;
            _cmbSearch.ValueMember = string.Empty;
            FillCombo(_cmbSearch, new[]
            {
                "Australia", "Brazil", "Canada", "Denmark", "Egypt", "Finland", "Germany",
                "India", "Japan", "Kenya", "Mexico", "Norway", "Sweden", "United Kingdom", "United States"
            }, 0);
            _cmbSearch.SelectedIndexChanged += (_, _) => UpdateComboStatus("Searchable combo");
            _cmbSearch.DropDownOpened += (_, _) => _comboStatus.Text = "DropDownOpened fired.";
            _cmbSearch.DropDownClosed += (_, _) => _comboStatus.Text = "DropDownClosed fired.";

            _cmbNoSearch.EnableSearch = false;
            _cmbNoSearch.MaxDropDownHeight = 160;
            _cmbNoSearch.Size = new Size(290, 42);
            FillCombo(_cmbNoSearch, new[] { "Low", "Normal", "High", "Critical" }, 1);
            _cmbNoSearch.SelectedIndexChanged += (_, _) => UpdateComboStatus("Non-searchable combo");

            _cmbObject.Size = new Size(320, 42);
            _cmbObject.DisplayMember = nameof(ComboCustomer.Name);
            _cmbObject.ValueMember = nameof(ComboCustomer.Id);
            _cmbObject.Items.Add(new ComboCustomer(101, "Ava Patel"));
            _cmbObject.Items.Add(new ComboCustomer(102, "Liam Chen"));
            _cmbObject.Items.Add(new ComboCustomer(103, "Noah Garcia"));
            _cmbObject.Items.Add(new ComboCustomer(104, "Emma Wilson"));
            _cmbObject.SelectedIndex = 0;
            _cmbObject.SelectedIndexChanged += (_, _) => UpdateComboStatus("Object-bound combo");
            _cmbObject.SelectedValueChanged += (_, _) => UpdateComboStatus("Object-bound combo (SelectedValueChanged)");

            var cmbCustom = new ModernComboBox
            {
                Size = new Size(280, 42),
                Style = ComboStyle.Custom,
                EnableSearch = true,
                MaxDropDownHeight = 260,
                Tag = "preset-style",
                CustomBorderColor = Color.FromArgb(255, 160, 90),
                CustomBackColor = Color.FromArgb(48, 34, 26),
                CustomHoverColor = Color.FromArgb(90, 55, 35),
                CustomSelectedColor = Color.FromArgb(255, 87, 34),
                CustomTextColor = Color.FromArgb(255, 236, 224),
                CustomDisabledColor = Color.FromArgb(110, 100, 95),
                CustomArrowColor = Color.FromArgb(255, 170, 100)
            };
            FillCombo(cmbCustom, new[] { "Custom Item 1", "Custom Item 2", "Custom Item 3", "Custom Item 4" }, 0);
            cmbCustom.SelectedIndexChanged += (_, _) => UpdateComboStatus("Custom-color combo");

            var numMaxHeight = Number(100, 400, 220, 20);
            numMaxHeight.ValueChanged += (_, _) => _cmbSearch.MaxDropDownHeight = (int)numMaxHeight.Value;

            var btnToggleDropDown = ActionButton("Toggle DroppedDown", (_, _) =>
            {
                _cmbSearch.DroppedDown = !_cmbSearch.DroppedDown;
                _comboStatus.Text = $"DroppedDown set to {_cmbSearch.DroppedDown}.";
            });

            root.Controls.Add(Row(
                Field("Searchable (EnableSearch = true)", _cmbSearch),
                Field("Non-searchable (EnableSearch = false)", _cmbNoSearch),
                Field("MaxDropDownHeight", numMaxHeight),
                btnToggleDropDown));

            root.Controls.Add(Row(
                Field("DisplayMember = Name / ValueMember = Id", _cmbObject),
                Field("Style = Custom (all 7 custom colors)", cmbCustom)));

            root.Controls.Add(Row(_comboStatus));
            return root;
        }

        private void UpdateComboStatus(string source)
        {
            bool dropdown = !ReferenceEquals(source, "Object-bound combo") && _cmbSearch.DroppedDown;
            string selectedValue = _cmbObject.SelectedValue?.ToString() ?? "null";
            _comboStatus.Text =
                $"{source}: SelectedIndex={_cmbObject.SelectedIndex}, SelectedItem={_cmbObject.SelectedItem}, " +
                $"SelectedValue={selectedValue}; searchable index={_cmbSearch.SelectedIndex}, dropped={dropdown}";
        }

        #endregion

        #region TAB 3: SLIDERS & RINGS

        private FlowLayoutPanel BuildSlidersTab()
        {
            var root = CreatePageRoot();
            StatusLabel(_sliderStatus, string.Empty);
            StatusLabel(_ringStatus, string.Empty);

            root.Controls.Add(Section("ModernTrackBar — every TrackBarLayoutMode, appearance style, theme and numeric option"));
            _slider.Size = new Size(360, 96);
            _slider.Tag = "preset-style";
            _slider.Theme = SliderTheme.DarkMode;
            _slider.Style = SliderStyle.Standard;
            _slider.Minimum = 0;
            _slider.Maximum = 100;
            _slider.Value = 65;
            _slider.Unit = "%";
            _slider.Text = "CPU Load";
            _slider.ShowConversion = true;
            _slider.ConversionAbsValue = 2475;
            _slider.ConversionDivFactor = 17;
            _slider.SmallChange = 1;
            _slider.LargeChange = 5;
            _slider.LayoutMode = SliderLayout.Expanded;
            _slider.TrackThickness = 8;
            _slider.ThumbSize = 22;
            _slider.BorderRadius = 6;
            _slider.BorderWidth = 1.5f;
            _slider.ShowValueLabel = true;
            _slider.ShowMinMaxLabels = true;
            _slider.Inverted = false;

            var cmbSliderStyle = new ModernComboBox { Size = new Size(140, 40) };
            FillCombo(cmbSliderStyle, Enum.GetNames(typeof(SliderStyle)), 0);
            cmbSliderStyle.SelectedIndexChanged += (_, _) => _slider.Style = ParseEnum(cmbSliderStyle, SliderStyle.Standard);

            var cmbSliderLayout = new ModernComboBox { Size = new Size(140, 40) };
            FillCombo(cmbSliderLayout, Enum.GetNames(typeof(SliderLayout)), 0);
            cmbSliderLayout.SelectedIndexChanged += (_, _) =>
            {
                SliderLayout layout = ParseEnum(cmbSliderLayout, SliderLayout.Expanded);
                _slider.LayoutMode = layout;
                _slider.Height = layout == SliderLayout.Compact ? 44 : 96;
            };

            var cmbSliderTheme = new ModernComboBox { Size = new Size(150, 40) };
            FillCombo(cmbSliderTheme, Enum.GetNames(typeof(SliderTheme)), Array.IndexOf(Enum.GetNames(typeof(SliderTheme)), nameof(SliderTheme.DarkMode)));
            cmbSliderTheme.SelectedIndexChanged += (_, _) => _slider.Theme = ParseEnum(cmbSliderTheme, SliderTheme.DarkMode);

            var numSliderMinimum = Number(0, 1000, 0, 5);
            var numSliderMaximum = Number(1, 1000, 100, 5);
            ConfigureNumber(_numSliderValue, 0, 1000, 65, 1);
            numSliderMinimum.ValueChanged += (_, _) =>
            {
                if (_syncingSlider) return;
                _slider.Minimum = (double)numSliderMinimum.Value;
                Slider_ValueChanged(this, EventArgs.Empty);
            };
            numSliderMaximum.ValueChanged += (_, _) =>
            {
                if (_syncingSlider) return;
                _slider.Maximum = (double)numSliderMaximum.Value;
                Slider_ValueChanged(this, EventArgs.Empty);
            };
            _numSliderValue.ValueChanged += (_, _) =>
            {
                if (_syncingSlider) return;
                _slider.Value = (double)_numSliderValue.Value;
            };

            var numThickness = Number(2, 30, 8, 1);
            numThickness.ValueChanged += (_, _) => _slider.TrackThickness = (int)numThickness.Value;
            var numThumb = Number(8, 48, 22, 1);
            numThumb.ValueChanged += (_, _) => _slider.ThumbSize = (int)numThumb.Value;
            var numRadius = Number(0, 30, 6, 1);
            numRadius.ValueChanged += (_, _) => _slider.BorderRadius = (int)numRadius.Value;
            var numBorderWidth = Number(0, 8, 1.5m, 0.5m, 74);
            numBorderWidth.ValueChanged += (_, _) => _slider.BorderWidth = (float)numBorderWidth.Value;
            var numConversionAbs = Number(0, 10000, 2475, 25, 96);
            numConversionAbs.ValueChanged += (_, _) => _slider.ConversionAbsValue = (double)numConversionAbs.Value;
            var numConversionDiv = Number(1, 100, 17, 1);
            numConversionDiv.ValueChanged += (_, _) => _slider.ConversionDivFactor = (double)numConversionDiv.Value;
            var numSmallChange = Number(0.1m, 20, 1, 0.1m);
            numSmallChange.ValueChanged += (_, _) => _slider.SmallChange = (double)numSmallChange.Value;
            var numLargeChange = Number(1, 50, 5, 1);
            numLargeChange.ValueChanged += (_, _) => _slider.LargeChange = (double)numLargeChange.Value;
            var txtUnit = new ModernTextBox { Size = new Size(130, 42), Text = "%", PlaceholderText = "Unit" };
            txtUnit.TextChanged += (_, _) => _slider.Unit = txtUnit.Text;
            var txtTitle = new ModernTextBox { Size = new Size(180, 42), Text = "CPU Load", PlaceholderText = "Compact title" };
            txtTitle.TextChanged += (_, _) => _slider.Text = txtTitle.Text;

            _slider.ValueChanged += Slider_ValueChanged;
            Slider_ValueChanged(this, EventArgs.Empty);

            root.Controls.Add(Row(
                Field("LayoutMode (Expanded / Compact)", cmbSliderLayout),
                Field("Style (10 shapes)", cmbSliderStyle),
                Field("Theme (6 palette modes)", cmbSliderTheme),
                _slider));

            root.Controls.Add(Row(
                Field("Minimum", numSliderMinimum),
                Field("Maximum", numSliderMaximum),
                Field("Value", _numSliderValue),
                Field("TrackThickness", numThickness),
                Field("ThumbSize", numThumb),
                Field("BorderRadius", numRadius),
                Field("BorderWidth", numBorderWidth),
                Field("Unit", txtUnit),
                Field("Title (Compact layout only)", txtTitle)));

            root.Controls.Add(Row(
                Option("ShowValueLabel", true, v => _slider.ShowValueLabel = v),
                Option("ShowMinMaxLabels", true, v => _slider.ShowMinMaxLabels = v),
                Option("Inverted", false, v => _slider.Inverted = v),
                Option("ShowConversion", true, v => _slider.ShowConversion = v),
                Option("RoundValue", false, v => _slider.RoundValue = v)));

            root.Controls.Add(Row(
                Field("ConversionAbsValue", numConversionAbs),
                Field("ConversionDivFactor", numConversionDiv),
                Field("SmallChange", numSmallChange),
                Field("LargeChange", numLargeChange)));

            root.Controls.Add(Row(_sliderStatus));

            root.Controls.Add(Section("ModernTrackBar — Custom colors (Theme = Custom)"));
            var customSlider = new ModernTrackBar
            {
                Size = new Size(380, 96),
                Tag = "preset-style",
                Theme = SliderTheme.Custom,
                Style = SliderStyle.Leaf,
                Minimum = 0,
                Maximum = 200,
                Value = 120,
                Unit = "kPa",
                Text = "Pressure",
                ShowConversion = true,
                ConversionAbsValue = 2475,
                ConversionDivFactor = 17,
                TrackThickness = 10,
                ThumbSize = 24,
                BorderRadius = 8,
                BorderWidth = 2f,
                TrackerGradientStart = Color.FromArgb(0, 200, 255),
                TrackerGradientEnd = Color.FromArgb(0, 255, 180),
                TrackEmptyColor = Color.FromArgb(50, 60, 80),
                ThumbColor = Color.White,
                ThumbBorderColor = Color.FromArgb(0, 200, 255),
                ValueTextColor = Color.FromArgb(0, 255, 230),
                MinMaxTextColor = Color.FromArgb(150, 170, 190)
            };
            customSlider.ValueChanged += (_, _) => _sliderStatus.Text = $"Custom slider: Value={customSlider.Value} {customSlider.Unit}";
            root.Controls.Add(Row(customSlider, Caption("Custom palette, Leaf thumb shape, 0–200 range, unit kPa, conversion enabled.")));

            root.Controls.Add(Section("ModernProgressRing — determinate, indeterminate, all options and all 5 ProgressStyle presets"));
            _ring.Size = new Size(180, 180);
            _ring.Minimum = 0;
            _ring.Maximum = 100;
            _ring.Value = 65;
            _ring.ShowPercentage = true;
            _ring.Animated = true;
            _ring.IsIndeterminate = false;
            _ring.RingThickness = 10f;
            _ring.StartAngle = -90f;
            _ring.CustomText = string.Empty;
            _ring.ValueChanged += (_, _) => _ringStatus.Text =
                $"Ring ValueChanged: Value={_ring.Value:0.##}, IsIndeterminate={_ring.IsIndeterminate}, Animated={_ring.Animated}";

            ConfigureNumber(_numRingValue, 0, 100, 65, 1);
            var numRingValue = _numRingValue;
            numRingValue.ValueChanged += (_, _) =>
            {
                if (_syncingRing) return;
                _ring.Value = (double)numRingValue.Value;
            };

            var numRingThickness = Number(2, 30, 10, 1);
            numRingThickness.ValueChanged += (_, _) => _ring.RingThickness = (float)numRingThickness.Value;
            var numStartAngle = Number(-360, 360, -90, 15, 86);
            numStartAngle.ValueChanged += (_, _) => _ring.StartAngle = (float)numStartAngle.Value;
            var txtCustomText = new ModernTextBox { Size = new Size(210, 42), PlaceholderText = "Custom center text..." };
            txtCustomText.TextChanged += (_, _) => _ring.CustomText = txtCustomText.Text;

            root.Controls.Add(Row(
                _ring,
                Field("Ring Value", numRingValue),
                Field("RingThickness", numRingThickness),
                Field("StartAngle", numStartAngle),
                Field("CustomText", txtCustomText),
                Option("IsIndeterminate", false, v => _ring.IsIndeterminate = v),
                Option("Animated", true, v => _ring.Animated = v),
                Option("ShowPercentage", true, v => _ring.ShowPercentage = v)));

            root.Controls.Add(Row(_ringStatus));

            var presetRingRow = new List<Control>();
            int index = 0;
            foreach (RingStyle style in Enum.GetValues(typeof(RingStyle)).Cast<RingStyle>())
            {
                RingStyle captured = style;
                var ring = new ModernProgressRing
                {
                    Size = new Size(122, 122),
                    ControlStyle = captured,
                    Minimum = 0,
                    Maximum = 100,
                    Value = 38 + (index * 13),
                    Animated = false,
                    ShowPercentage = true,
                    RingThickness = 9f,
                    StartAngle = -90f,
                    Tag = "preset-style",
                    Margin = new Padding(0, 2, 0, 2)
                };
                presetRingRow.Add(Field(captured.ToString(), ring));
                index++;
            }
            root.Controls.Add(Row(presetRingRow.ToArray()));
            return root;
        }

        private static void ConfigureNumber(NumericUpDown number, decimal minimum, decimal maximum, decimal value, decimal increment)
        {
            number.Minimum = minimum;
            number.Maximum = maximum;
            number.Value = Math.Clamp(value, minimum, maximum);
            number.Increment = increment;
            number.DecimalPlaces = increment < 0.1m ? 2 : increment < 1m ? 1 : 0;
            number.Width = 86;
            number.Tag = "number";
        }

        private void Slider_ValueChanged(object? sender, EventArgs e)
        {
            if (_syncingSlider) return;
            _syncingSlider = true;
            _numSliderValue.Value = Math.Clamp((decimal)_slider.Value, _numSliderValue.Minimum, _numSliderValue.Maximum);
            _sliderStatus.Text =
                $"TrackBar ValueChanged: Value={_slider.Value:0.##} {_slider.Unit} | " +
                $"ConversionValue={_slider.ConversionValue:0.##} | Layout={_slider.LayoutMode}";
            _syncingSlider = false;
            SyncRingFromSlider();
        }

        private void SyncRingFromSlider()
        {
            double range = _slider.Maximum - _slider.Minimum;
            double percent = range > 0 ? ((_slider.Value - _slider.Minimum) / range) * 100.0 : 0;
            _syncingRing = true;
            _numRingValue.Value = Math.Clamp((decimal)percent, _numRingValue.Minimum, _numRingValue.Maximum);
            _ring.Value = percent;
            _syncingRing = false;
        }

        #endregion

        #region TAB 4: DATA GRID

        private FlowLayoutPanel BuildDataGridTab()
        {
            var root = CreatePageRoot();
            StatusLabel(_gridStatus, "Grid options and actions report here.");
            StatusLabel(_gridPageLabel, "Page 1 / 1 • Rows: 0");
            _gridStatus.Text = "The grid demonstrates columns, bands, summaries, rules, details, virtual mode, pagination and export.";

            _grid.Tag = "showcaseGrid";
            _grid.Theme = GridTheme.Dark;
            _grid.Style = GridStyle.DashboardPremium;
            _grid.FrozenColumnCount = 1;
            _grid.FrozenRowCount = 0;
            _grid.EnableGhostRow = true;
            _grid.EnableDataContextMenu = true;
            _grid.AutoRowHeight = false;
            _grid.IsLoading = false;

            _grid.Columns.AddRange(new[]
            {
                new ColumnInfo { Name = "ServerID", Width = 120, DisplayIndex = 0 },
                new ColumnInfo { Name = "Region", Width = 110, DisplayIndex = 1 },
                new ColumnInfo { Name = "Status", Width = 100, DisplayIndex = 2 },
                new ColumnInfo { Name = "CPU Load", Width = 170, DisplayIndex = 3, ColType = ColumnKind.DataBar, MinValue = 0, MaxValue = 100, Format = "{0}%" },
                new ColumnInfo { Name = "Memory (GB)", Width = 130, DisplayIndex = 4, Format = "{0:N1}" },
                new ColumnInfo { Name = "Ping History", Width = 240, DisplayIndex = 5, ColType = ColumnKind.Sparkline }
            });

            _grid.Bands.AddRange(new[]
            {
                new Band { Name = "Identity", Columns = new List<string> { "ServerID", "Region" } },
                new Band { Name = "Telemetry", Columns = new List<string> { "Status", "CPU Load", "Memory (GB)", "Ping History" } }
            });

            _grid.FormatRules.AddRange(new[]
            {
                new FormatRule { ColumnName = "Status", Operator = "==", Value = "Offline", BackColor = Color.FromArgb(190, 45, 55), ForeColor = Color.White },
                new FormatRule { ColumnName = "Status", Operator = "==", Value = "Degraded", BackColor = Color.FromArgb(230, 140, 30), ForeColor = Color.Black }
            });

            _grid.Summaries.AddRange(new[]
            {
                new ColumnSummary { ColumnName = "ServerID", SummaryType = GridSummaryType.Count },
                new ColumnSummary { ColumnName = "CPU Load", SummaryType = GridSummaryType.Avg }
            });

            _grid.DataBindingComplete += Grid_DataBindingComplete;
            _grid.RetrieveVirtualItemRequested += (_, args) => args.RowData = Grid_RetrieveVirtualItem(args.RowIndex);
            _grid.RowDetailsHeightRequested += (_, args) => args.Height = 76;
            _grid.RowDetailsDrawing += Grid_DrawRowDetails;

            _gridSearch.PlaceholderText = "Search rows (any column)...";
            _gridSearch.Type = TextBoxKind.Search;
            _gridSearch.Size = new Size(250, 42);
            _gridSearch.TextChanged += (_, _) => _grid.SearchQuery = _gridSearch.Text;

            ConfigureThemeCombo(_gridExportFormat);
            _gridExportFormat.Size = new Size(120, 40);
            FillCombo(_gridExportFormat, Enum.GetNames(typeof(GridDataFormat)), 0);

            ConfigureNumber(_gridPageSize, 5, 100, 10, 5);
            _gridPageSize.ValueChanged += (_, _) => _grid.PageSize = (int)_gridPageSize.Value;

            var chkPagination = Option("AllowPagination", false, v =>
            {
                _grid.AllowPagination = v;
                UpdateGridPageLabel();
            });
            var chkVirtualMode = Option("VirtualMode (200 rows via RetrieveVirtualItem)", false, v =>
            {
                if (v)
                {
                    _grid.VirtualRowCount = 200;
                    _grid.VirtualMode = true;
                }
                else
                {
                    _grid.VirtualMode = false;
                }
                UpdateGridPageLabel();
            });
            var chkLoading = Option("IsLoading (skeleton)", false, v => _grid.IsLoading = v);
            var chkGhostRow = Option("EnableGhostRow", true, v => _grid.EnableGhostRow = v);
            var chkAutoRowHeight = Option("AutoRowHeight", false, v => _grid.AutoRowHeight = v);
            var chkContextMenu = Option("EnableDataContextMenu", true, v => _grid.EnableDataContextMenu = v);

            var numFrozenColumns = Number(0, 4, 1, 1);
            numFrozenColumns.ValueChanged += (_, _) => _grid.FrozenColumnCount = (int)numFrozenColumns.Value;
            var numFrozenRows = Number(0, 10, 0, 1);
            numFrozenRows.ValueChanged += (_, _) => _grid.FrozenRowCount = (int)numFrozenRows.Value;

            var btnPreviousPage = ActionButton("◀ Prev Page", (_, _) =>
            {
                _grid.CurrentPage = Math.Max(1, _grid.CurrentPage - 1);
                UpdateGridPageLabel();
            });
            var btnNextPage = ActionButton("Next Page ▶", (_, _) =>
            {
                _grid.CurrentPage = Math.Min(_grid.TotalPages, _grid.CurrentPage + 1);
                UpdateGridPageLabel();
            });
            var btnExport = ActionButton("Export...", (_, _) =>
            {
                GridDataFormat format = ParseEnum(_gridExportFormat, GridDataFormat.CSV);
                _gridStatus.Text = $"Opening export dialog with {format} preset...";
                _grid.ShowExportDialog(format);
            });
            var btnSaveLayout = ActionButton("Save Layout", (_, _) =>
            {
                _savedLayout = _grid.SaveLayout();
                _gridStatus.Text = "Layout saved as JSON (columns, widths, visibility, frozen counts, row height).";
            });
            var btnLoadLayout = ActionButton("Load Layout", (_, _) =>
            {
                if (string.IsNullOrEmpty(_savedLayout))
                {
                    _gridStatus.Text = "No saved layout yet — click Save Layout first.";
                    return;
                }
                _grid.LoadLayout(_savedLayout);
                _gridStatus.Text = "Saved layout loaded.";
            });
            var btnUndo = ActionButton("Undo", (_, _) =>
            {
                _grid.Undo();
                _gridStatus.Text = "Undo applied (Ctrl+Z also works).";
            });
            var btnRedo = ActionButton("Redo", (_, _) =>
            {
                _grid.Redo();
                _gridStatus.Text = "Redo applied (Ctrl+Y also works).";
            });
            var btnDetails = ActionButton("Toggle Row 0 Details", (_, _) =>
            {
                _grid.ToggleRowDetails(0);
                _gridStatus.Text = "ToggleRowDetails(0) called (Enter toggles selected row).";
            });

            root.Controls.Add(Section("ModernDataGridView — toolbars and every property"));
            root.Controls.Add(Row(
                Field("SearchQuery", _gridSearch),
                Field("PageSize", _gridPageSize),
                Field("Export preset", _gridExportFormat),
                Field("FrozenColumnCount", numFrozenColumns),
                Field("FrozenRowCount", numFrozenRows)));

            root.Controls.Add(Row(
                chkPagination, chkVirtualMode, chkLoading, chkGhostRow, chkAutoRowHeight, chkContextMenu));
            root.Controls.Add(Row(
                btnPreviousPage, btnNextPage, btnExport, btnSaveLayout, btnLoadLayout, btnUndo, btnRedo, btnDetails));
            root.Controls.Add(Row(_gridStatus, _gridPageLabel));
            root.Controls.Add(Caption("Scroll rows with the mouse wheel: headers paint opaque and scrolled rows/skeleton stay clipped beneath them."));

            var gridPanel = new Panel
            {
                Width = 1140,
                Height = 470,
                Margin = new Padding(0, 4, 0, 8),
                Tag = "gridSurface"
            };
            _grid.Dock = DockStyle.Fill;
            gridPanel.Controls.Add(_grid);
            root.Controls.Add(gridPanel);
            return root;
        }

        private void Grid_DataBindingComplete(object? sender, EventArgs e)
        {
            UpdateGridPageLabel();
        }

        private void UpdateGridPageLabel()
        {
            _gridPageLabel.Text = $"Page {_grid.CurrentPage} / {_grid.TotalPages} • Rows: {_grid.GetTotalRowCount()} • " +
                $"VirtualMode={_grid.VirtualMode} • AllowPagination={_grid.AllowPagination}";
        }

        private string[] Grid_RetrieveVirtualItem(int rowIndex)
        {
            return GenerateGridRow(rowIndex);
        }

        private static List<string[]> CreateSampleGridRows()
        {
            var rows = new List<string[]>();
            for (int i = 0; i < 24; i++) rows.Add(GenerateGridRow(i));
            return rows;
        }

        private static string[] GenerateGridRow(int index)
        {
            string[] regions = { "us-east-1", "eu-west-1", "ap-south-1", "us-west-2" };
            bool offline = index % 17 == 0;
            int cpu = offline ? 0 : (index * 37 + 22) % 100;
            string status = offline ? "Offline" : cpu >= 80 ? "Degraded" : "Running";
            int[] pings = Enumerable.Range(0, 12).Select(i => offline ? 0 : 15 + ((index * 13 + i * 7) % 90)).ToArray();
            double memory = offline ? 0 : 8 + ((index * 11) % 56);
            return new[]
            {
                $"SRV-{index + 1:0000}",
                regions[index % regions.Length],
                status,
                cpu.ToString(),
                memory.ToString("0.0"),
                string.Join(",", pings)
            };
        }

        private void Grid_DrawRowDetails(object? sender, RowDetailsDrawingEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle rect = e.Bounds;
            int rowIndex = e.RowIndex;
            string[]? row = _grid.GetRowData(rowIndex);
            if (row == null || row.Length < 6) return;

            bool dark = _grid.Theme == GridTheme.Dark;
            Color back = dark ? Color.FromArgb(28, 42, 64) : Color.FromArgb(232, 242, 252);
            Color border = dark ? Color.FromArgb(60, 110, 170) : Color.FromArgb(150, 185, 220);
            Color text = dark ? Color.White : Color.Black;
            Color muted = dark ? Color.FromArgb(170, 185, 205) : Color.FromArgb(90, 105, 120);

            using (var bg = new SolidBrush(back))
            using (var pen = new Pen(border, 1f))
            using (var textBrush = new SolidBrush(text))
            using (var mutedBrush = new SolidBrush(muted))
            {
                g.FillRectangle(bg, rect);
                g.DrawRectangle(pen, rect);
                g.DrawString($"Server detail preview — {row[0]}", _sectionFont, textBrush, new PointF(rect.X + 18, rect.Y + 12));
                g.DrawString(
                    $"Region: {row[1]}   Status: {row[2]}   CPU: {row[3]}%   Memory: {row[4]} GB   Pings: {row[5]}",
                    _captionFont, mutedBrush, new PointF(rect.X + 18, rect.Y + 44));
            }
        }

        #endregion

        #region TAB 5: TABS & IMAGE VIEWER

        private ModernComboBox ConfigureViewerStyleCombo()
        {
            _cmbViewerStyle.Name = "cmbViewerStyle";
            _cmbViewerStyle.Size = new Size(230, 40);
            _cmbViewerStyle.EnableSearch = false;
            _cmbViewerStyle.MaxDropDownHeight = 260;
            FillCombo(_cmbViewerStyle, Enum.GetNames(typeof(ViewerStyle)), 0);
            _cmbViewerStyle.SelectedIndexChanged += (_, _) =>
            {
                if (_cmbViewerStyle.SelectedIndex >= 0)
                    _viewer.ControlStyle = ParseEnum(_cmbViewerStyle, ViewerStyle.DashboardPremium);
            };
            return _cmbViewerStyle;
        }

        private ModernComboBox ConfigureViewerThemeCombo()
        {
            _cmbViewerTheme.Name = "cmbViewerTheme";
            _cmbViewerTheme.Size = new Size(140, 40);
            _cmbViewerTheme.EnableSearch = false;
            _cmbViewerTheme.MaxDropDownHeight = 160;
            FillCombo(_cmbViewerTheme, Enum.GetNames(typeof(ViewerTheme)), 0);
            _cmbViewerTheme.SelectedIndexChanged += (_, _) =>
            {
                if (_cmbViewerTheme.SelectedIndex >= 0)
                    _viewer.ThemeMode = ParseEnum(_cmbViewerTheme, ViewerTheme.Dark);
            };
            return _cmbViewerTheme;
        }

        private FlowLayoutPanel BuildTabsAndViewerTab()
        {
            var root = CreatePageRoot();
            StatusLabel(_viewerStatus, "Image viewer interaction events and file operations report here.");

            root.Controls.Add(Section("ModernTabControl — all 3 TabLayoutStyle values (style/theme use global selectors)"));
            var demoTabs = new ModernTabControl
            {
                Size = new Size(560, 280),
                LayoutStyle = TabLayout.TopUnderline,
                Font = _subtitleFont,
                Tag = "showcaseTabs"
            };
            var page1 = new TabPage("Overview") { BackColor = Color.FromArgb(24, 24, 30) };
            var page2 = new TabPage("Settings") { BackColor = Color.FromArgb(24, 24, 30) };
            var page3 = new TabPage("Details") { BackColor = Color.FromArgb(24, 24, 30) };
            page1.Controls.Add(new Label { Text = "TabPage content — Overview", AutoSize = true, Location = new Point(18, 18), ForeColor = Color.FromArgb(225, 230, 240), Tag = "status", Font = _subtitleFont });
            page2.Controls.Add(new Label { Text = "TabPage content — Settings", AutoSize = true, Location = new Point(18, 18), ForeColor = Color.FromArgb(225, 230, 240), Tag = "status", Font = _subtitleFont });
            page3.Controls.Add(new Label { Text = "TabPage content — Details", AutoSize = true, Location = new Point(18, 18), ForeColor = Color.FromArgb(225, 230, 240), Tag = "status", Font = _subtitleFont });
            demoTabs.TabPages.AddRange(new[] { page1, page2, page3 });

            var cmbTabLayout = new ModernComboBox { Size = new Size(190, 40) };
            FillCombo(cmbTabLayout, Enum.GetNames(typeof(TabLayout)), 0);
            cmbTabLayout.SelectedIndexChanged += (_, _) =>
            {
                TabLayout layout = ParseEnum(cmbTabLayout, TabLayout.TopUnderline);
                demoTabs.LayoutStyle = layout;
                demoTabs.Size = new Size(560, layout == TabLayout.Sidebar ? 520 : 300);
            };

            root.Controls.Add(Row(
                Field("LayoutStyle (TopUnderline / TopPill / Sidebar)", cmbTabLayout),
                Caption("TabDesignStyle and Theme follow the global selectors in the header.")));
            root.Controls.Add(Row(demoTabs));

            root.Controls.Add(Section("AdvancedImageViewer — every option and method (mouse wheel zoom, drag pan also work)"));
            _viewer.Dock = DockStyle.Fill;
            _viewer.Margin = new Padding(0);
            _viewer.ShowHud = true;
            _viewer.ShowScanlines = true;
            _viewer.ShowCrosshair = true;
            _viewer.EnhanceImage = false;
            _viewer.Interpolation = InterpolationMode.HighQualityBicubic;
            _viewer.MinZoom = 0.05f;
            _viewer.MaxZoom = 100f;
            _viewer.OverlayPaint += (_, e) =>
            {
                if (e.ImageBounds.Width <= 2 || e.ImageBounds.Height <= 2) return;
                using var pen = new Pen(Color.FromArgb(190, 0, 255, 180), 2f);
                e.Graphics.DrawRectangle(pen, e.ImageBounds.X + 1, e.ImageBounds.Y + 1, e.ImageBounds.Width - 2, e.ImageBounds.Height - 2);
                e.Graphics.DrawString($"OverlayPaint • Zoom {e.Zoom:0.00}x", _captionFont, Brushes.HotPink,
                    e.ImageBounds.X + 8, e.ImageBounds.Y + 8);
            };
            _viewer.OnCustomPaint += (_, g) => g.DrawString("OnCustomPaint", _captionFont, Brushes.Orange, 10, 10);
            _viewer.ImageLost += (_, _) => _viewerStatus.Text = "ImageLost event fired.";

            var viewerOptions = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(12, 4, 6, 4),
                Tag = "surface"
            };

            viewerOptions.Controls.Add(Field("ControlStyle (Plain = flat chrome-free canvas)", ConfigureViewerStyleCombo()));
            viewerOptions.Controls.Add(Field("ThemeMode (viewer-only override)", ConfigureViewerThemeCombo()));
            viewerOptions.Controls.Add(Option("ShowHud", true, v => _viewer.ShowHud = v));
            viewerOptions.Controls.Add(Option("ShowScanlines", true, v => _viewer.ShowScanlines = v));
            viewerOptions.Controls.Add(Option("ShowCrosshair", true, v => _viewer.ShowCrosshair = v));
            viewerOptions.Controls.Add(Option("EnhanceImage", false, v => _viewer.EnhanceImage = v));

            var cmbInterpolation = new ModernComboBox { Size = new Size(220, 40) };
            FillCombo(cmbInterpolation, new[]
            {
                nameof(InterpolationMode.NearestNeighbor),
                nameof(InterpolationMode.Bilinear),
                nameof(InterpolationMode.Bicubic),
                nameof(InterpolationMode.HighQualityBilinear),
                nameof(InterpolationMode.HighQualityBicubic)
            }, 4);
            cmbInterpolation.SelectedIndexChanged += (_, _) => _viewer.Interpolation = ParseEnum(cmbInterpolation, InterpolationMode.HighQualityBicubic);
            viewerOptions.Controls.Add(Field("Interpolation", cmbInterpolation));

            var numMinZoom = Number(0.05m, 10m, 0.05m, 0.05m);
            numMinZoom.ValueChanged += (_, _) => _viewer.MinZoom = (float)numMinZoom.Value;
            var numMaxZoom = Number(1m, 100m, 100m, 1m);
            numMaxZoom.ValueChanged += (_, _) => _viewer.MaxZoom = (float)numMaxZoom.Value;
            viewerOptions.Controls.Add(Row(
                Field("MinZoom", numMinZoom),
                Field("MaxZoom", numMaxZoom)));

            var buttons = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Width = 330,
                Height = 230,
                Margin = new Padding(0, 4, 0, 4)
            };
            buttons.Controls.Add(ActionButton("Zoom In", (_, _) => _viewer.SetZoom(_viewer.Zoom * 1.25f, ViewerCenter())));
            buttons.Controls.Add(ActionButton("Zoom Out", (_, _) => _viewer.SetZoom(_viewer.Zoom / 1.25f, ViewerCenter())));
            buttons.Controls.Add(ActionButton("AutoFit", (_, _) => _viewer.AutoFit()));
            buttons.Controls.Add(ActionButton("Pan Left", (_, _) => _viewer.PanBy(-40, 0)));
            buttons.Controls.Add(ActionButton("Pan Right", (_, _) => _viewer.PanBy(40, 0)));
            buttons.Controls.Add(ActionButton("Pan Up", (_, _) => _viewer.PanBy(0, -40)));
            buttons.Controls.Add(ActionButton("Pan Down", (_, _) => _viewer.PanBy(0, 40)));
            buttons.Controls.Add(ActionButton("Load File...", (_, _) => LoadViewerFile()));
            buttons.Controls.Add(ActionButton("Reload Demo", (_, _) => LoadDemoImage()));
            buttons.Controls.Add(ActionButton("Clear", (_, _) =>
            {
                _viewer.Clear();
                _viewerStatus.Text = "Viewer.Clear() called.";
            }));
            buttons.Controls.Add(ActionButton("Detach Image", (_, _) =>
            {
                using Bitmap? detached = _viewer.DetachImage();
                _viewerStatus.Text = detached != null
                    ? $"DetachImage() returned a {detached.Width}x{detached.Height} bitmap; viewer is now empty."
                    : "DetachImage() returned null.";
            }));
            viewerOptions.Controls.Add(buttons);
            viewerOptions.Controls.Add(Caption("Rendering options above map 1:1 to AdvancedImageViewer properties."));
            viewerOptions.Controls.Add(_viewerStatus);

            var viewerLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0),
                Tag = "surface"
            };
            viewerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 760f));
            viewerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            viewerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            viewerLayout.Controls.Add(_viewer, 0, 0);
            viewerLayout.Controls.Add(viewerOptions, 1, 0);

            var viewerPanel = new Panel
            {
                Width = 1140,
                Height = 470,
                Margin = new Padding(0, 4, 0, 8),
                Tag = "surface"
            };
            viewerPanel.Controls.Add(viewerLayout);
            root.Controls.Add(viewerPanel);

            return root;
        }

        private PointF ViewerCenter()
        {
            return new PointF(_viewer.Width / 2f, _viewer.Height / 2f);
        }

        private void LoadViewerFile()
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Open image for AdvancedImageViewer",
                Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.tif;*.tiff|All files|*.*"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                _viewer.LoadFromFile(dialog.FileName);
                _viewer.AutoFit();
                _viewerStatus.Text = $"LoadFromFile(\"{Path.GetFileName(dialog.FileName)}\") succeeded.";
            }
            catch (IOException ex)
            {
                _viewerStatus.Text = $"LoadFromFile IOException: {ex.Message}";
            }
            catch (ArgumentException ex)
            {
                _viewerStatus.Text = $"LoadFromFile ArgumentException: {ex.Message}";
            }
            catch (InvalidOperationException ex)
            {
                _viewerStatus.Text = $"LoadFromFile InvalidOperationException: {ex.Message}";
            }
        }

        private void LoadDemoImage()
        {
            using (Bitmap demo = CreateDemoImage())
            {
                _viewer.LoadFromImage(demo);
            }
            _viewer.AutoFit();
            _viewerStatus.Text = "Demo image loaded via LoadFromImage().";
        }

        private static Bitmap CreateDemoImage()
        {
            var bitmap = new Bitmap(960, 620);
            using (Graphics g = Graphics.FromImage(bitmap))
            using (var background = new LinearGradientBrush(
                       new Rectangle(0, 0, bitmap.Width, bitmap.Height),
                       Color.FromArgb(12, 24, 48), Color.FromArgb(28, 50, 78), 35f))
            using (var gridPen = new Pen(Color.FromArgb(42, 120, 190, 230), 1f))
            using (var accentPen = new Pen(Color.FromArgb(255, 0, 230, 200), 4f))
            using (var circleBrush = new SolidBrush(Color.FromArgb(180, 255, 110, 60)))
            using (var titleFont = new Font("Segoe UI", 42f, FontStyle.Bold))
            using (var subFont = new Font("Segoe UI", 16f))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.FillRectangle(background, 0, 0, bitmap.Width, bitmap.Height);

                for (int x = 0; x <= bitmap.Width; x += 40) g.DrawLine(gridPen, x, 0, x, bitmap.Height);
                for (int y = 0; y <= bitmap.Height; y += 40) g.DrawLine(gridPen, 0, y, bitmap.Width, y);

                g.DrawRectangle(accentPen, 40, 40, 880, 540);
                g.FillEllipse(circleBrush, 620, 170, 220, 220);
                g.DrawEllipse(accentPen, 590, 140, 280, 280);
                g.DrawLine(accentPen, 100, 500, 860, 120);

                g.DrawString("PODARGUS", titleFont, Brushes.White, 80, 110);
                g.DrawString("AdvancedImageViewer • 960 × 620 • Pan & Zoom Sample", subFont, Brushes.LightCyan, 84, 210);
                g.DrawString("Mouse wheel to zoom  •  drag to pan  •  HUD / scanlines / crosshair options", subFont, Brushes.Silver, 84, 410);
            }
            return bitmap;
        }

        #endregion

        #region TAB 7: FOUNDATION CONTROLS

        private FlowLayoutPanel BuildExpansionTab()
        {
            var root = CreatePageRoot();

            root.Controls.Add(Section("ModernCheckBox, ModernRadioButton and ModernNumericBox"));
            var checkEnabled = new ModernCheckBox { Text = "Enable telemetry", Checked = true, Size = new Size(190, 28) };
            var checkIndeterminate = new ModernCheckBox { Text = "Indeterminate", ThreeState = true, CheckState = CheckState.Indeterminate, Size = new Size(190, 28) };
            var radioStandard = new ModernRadioButton { Text = "Standard", Checked = true, Size = new Size(130, 28) };
            var radioExpress = new ModernRadioButton { Text = "Express", Size = new Size(130, 28) };
            var numeric = new ModernNumericBox { Minimum = 0, Maximum = 100, Value = 25, Increment = 5, Size = new Size(150, 34) };
            root.Controls.Add(Row(checkEnabled, checkIndeterminate));
            root.Controls.Add(Row(radioStandard, radioExpress, numeric));

            root.Controls.Add(Section("ModernCard, ModernSurfacePanel and ModernBadge"));
            var card = new ModernCard
            {
                Title = "Monthly Revenue",
                Subtitle = "Raised card with header and status badge",
                Size = new Size(330, 132)
            };
            card.Controls.Add(new ModernBadge
            {
                Text = "Live",
                Variant = BadgeKind.Success,
                Location = new Point(18, 82),
                Size = new Size(70, 24)
            });
            var surface = new ModernSurfacePanel
            {
                Elevation = SurfaceKind.Sunken,
                Size = new Size(220, 118)
            };
            surface.Controls.Add(new ModernBadge
            {
                Text = "Primary",
                Variant = BadgeKind.Primary,
                Location = new Point(16, 18),
                Size = new Size(86, 24)
            });
            surface.Controls.Add(new ModernBadge
            {
                Text = "Warning",
                Variant = BadgeKind.Warning,
                Location = new Point(16, 50),
                Size = new Size(86, 24)
            });
            surface.Controls.Add(new ModernBadge
            {
                Text = "Error",
                Variant = BadgeKind.Error,
                Location = new Point(16, 82),
                Size = new Size(86, 24)
            });
            root.Controls.Add(Row(card, surface));
            return root;
        }

        private FlowLayoutPanel BuildCollectionsTab()
        {
            var root = CreatePageRoot();

            root.Controls.Add(Section("ModernCalendar and ModernDatePicker"));
            var calendar = new ModernCalendar
            {
                Size = new Size(308, 280),
                DisplayMonth = new DateTime(2026, 12, 1),
                SelectedDate = new DateTime(2026, 12, 15)
            };
            var datePicker = new ModernDatePicker
            {
                Size = new Size(210, 34),
                Value = new DateTime(2026, 12, 15)
            };
            var selectedDateLabel = new Label
            {
                AutoSize = true,
                Text = "Selected: 2026-12-15",
                ForeColor = Color.FromArgb(220, 225, 235),
                Tag = "status"
            };
            datePicker.ValueChanged += (_, _) =>
            {
                selectedDateLabel.Text = datePicker.Value.HasValue
                    ? "Selected: " + datePicker.Value.Value.ToString("yyyy-MM-dd")
                    : "Selected: none";
            };
            calendar.SelectedDateChanged += (_, _) =>
            {
                if (calendar.SelectedDate.HasValue)
                {
                    datePicker.Value = calendar.SelectedDate.Value;
                }
            };
            root.Controls.Add(Row(calendar, Field("ModernDatePicker", datePicker), selectedDateLabel));

            root.Controls.Add(Section("ModernListBox and ModernListView"));
            var listBox = new ModernListBox { Size = new Size(210, 180) };
            foreach (string item in new[] { "Dashboard", "Reports", "Invoices", "Customers", "Settings" })
            {
                listBox.Items.Add(item);
            }
            listBox.SelectedIndex = 1;

            var listView = new ModernListView { Size = new Size(420, 180), ShowCheckBoxes = true };
            listView.Columns.Add(new ModernListViewColumn("Customer", 180));
            listView.Columns.Add(new ModernListViewColumn("Status", 110, HorizontalAlignment.Center));
            listView.Columns.Add(new ModernListViewColumn("Amount", 90, HorizontalAlignment.Right));
            listView.Items.Add(new ModernListViewItem("Acme Corp", "Active", "$12,400"));
            listView.Items.Add(new ModernListViewItem("Northwind", "Pending", "$8,150"));
            listView.Items.Add(new ModernListViewItem("Contoso", "Active", "$21,900"));
            listView.Items.Add(new ModernListViewItem("Fabrikam", "Paused", "$4,300"));
            listView.SelectedIndex = 0;
            root.Controls.Add(Row(listBox, listView));

            root.Controls.Add(Section("ModernTreeView and ModernPagination"));
            var tree = new ModernTreeView { Size = new Size(260, 200) };
            var workspace = new ModernTreeNode("Workspace") { IsExpanded = true };
            var documents = new ModernTreeNode("Documents") { IsExpanded = true };
            documents.Nodes.Add(new ModernTreeNode("Invoices"));
            documents.Nodes.Add(new ModernTreeNode("Contracts"));
            workspace.Nodes.Add(documents);
            workspace.Nodes.Add(new ModernTreeNode("Reports"));
            workspace.Nodes.Add(new ModernTreeNode("Archive"));
            tree.Nodes.Add(workspace);
            tree.SelectedNode = documents.Nodes[0];

            var pagination = new ModernPagination
            {
                Size = new Size(520, 38),
                TotalItems = 95,
                PageSize = 10,
                CurrentPage = 3
            };
            var pageStatus = new Label
            {
                AutoSize = true,
                Text = "Page 3 of 10",
                ForeColor = Color.FromArgb(220, 225, 235),
                Tag = "status"
            };
            pagination.PageChanged += (_, e) =>
            {
                pageStatus.Text = "Page " + e.CurrentPage + " of " + pagination.PageCount;
            };
            root.Controls.Add(Row(tree, Field("ModernPagination", pagination)));
            root.Controls.Add(pageStatus);
            return root;
        }

        private FlowLayoutPanel BuildPickersChartsTab()
        {
            var root = CreatePageRoot();

            root.Controls.Add(Section("Navigation — ModernSidebar, ModernMenu, ModernBreadcrumb, ModernDropDownButton"));
            var sidebar = new ModernSidebar { Size = new Size(200, 200), HeaderText = "Workspace" };
            sidebar.Items.Add(new ModernSidebarItem("Dashboard"));
            sidebar.Items.Add(new ModernSidebarItem("Inbox", "5"));
            sidebar.Items.Add(new ModernSidebarItem("Reports"));
            sidebar.Items.Add(new ModernSidebarItem("Settings"));
            sidebar.SelectedIndex = 0;

            var menu = new ModernMenu { Size = new Size(360, 38) };
            menu.Items.Add(new ModernMenuItem("File"));
            menu.Items.Add(new ModernMenuItem("Edit"));
            menu.Items.Add(new ModernMenuItem { IsSeparator = true });
            menu.Items.Add(new ModernMenuItem("View"));
            menu.Items.Add(new ModernMenuItem("Help"));

            var breadcrumb = new ModernBreadcrumb { Size = new Size(360, 32), Separator = "›" };
            breadcrumb.Items.Add("Home");
            breadcrumb.Items.Add("Products");
            breadcrumb.Items.Add("Electronics");

            var dropDown = new ModernDropDownButton { Size = new Size(180, 36), Text = "Choose size" };
            dropDown.Items.Add("Small");
            dropDown.Items.Add("Medium");
            dropDown.Items.Add("Large");
            dropDown.SelectedIndex = 1;

            root.Controls.Add(Row(sidebar));
            root.Controls.Add(Row(menu));
            root.Controls.Add(Row(breadcrumb, Field("ModernDropDownButton", dropDown)));

            root.Controls.Add(Section("Feedback — ModernBanner, ModernSkeleton, ModernBusyOverlay"));
            var banner = new ModernBanner
            {
                Size = new Size(440, 64),
                Title = "Deployment finished",
                Message = "All 12 services reported healthy. Press Escape or click × to dismiss.",
                Variant = BannerKind.Success
            };
            banner.Dismissed += (_, _) => banner.Visible = false;
            var showBannerButton = new ModernButton { Size = new Size(150, 36), Text = "Show banner" };
            showBannerButton.Click += (_, _) => banner.Visible = true;
            var skeleton = new ModernSkeleton { Size = new Size(220, 18), Shape = SkeletonKind.Rounded };
            var busyHost = new Panel { Size = new Size(240, 120), BackColor = Color.FromArgb(24, 24, 30) };
            var busy = new ModernBusyOverlay { Dock = DockStyle.Fill, IsBusy = true, Message = "Loading dashboard…" };
            busyHost.Controls.Add(busy);
            root.Controls.Add(Row(banner, showBannerButton));
            root.Controls.Add(Row(Field("ModernSkeleton", skeleton), busyHost));

            root.Controls.Add(Section("Overlays — ModernToolTip, ModernPopover, ModernContextMenu"));
            var toolTip = new ModernToolTip();
            var tipButton = new ModernButton { Size = new Size(150, 36), Text = "Show tooltip" };
            tipButton.Click += (_, _) => toolTip.Show(tipButton, "Hardware-accelerated GDI+ rendering");

            var popover = new ModernPopover { Title = "Profile", Body = "John Doe\nSoftware Engineer", Size = new Size(260, 140) };
            var popoverButton = new ModernButton { Size = new Size(150, 36), Text = "Show popover" };
            popoverButton.Click += (_, _) => popover.ShowAt(popoverButton, new Point(0, popoverButton.Height));

            var contextMenu = new ModernContextMenu();
            contextMenu.Items.Add(new ModernMenuItem("Cut", "Ctrl+X"));
            contextMenu.Items.Add(new ModernMenuItem("Copy", "Ctrl+C"));
            contextMenu.Items.Add(new ModernMenuItem { IsSeparator = true });
            contextMenu.Items.Add(new ModernMenuItem("Paste", "Ctrl+V"));
            var contextButton = new ModernButton { Size = new Size(150, 36), Text = "Show context menu" };
            contextButton.Click += (_, _) => contextMenu.Show(contextButton, new Point(0, contextButton.Height));

            root.Controls.Add(Row(tipButton, popoverButton, contextButton));

            root.Controls.Add(Section("Pickers & Sliders — ModernColorPicker, ModernTimePicker, ModernRangeSlider"));
            var colorPicker = new ModernColorPicker { Size = new Size(170, 36), SelectedColor = Color.FromArgb(16, 185, 129) };
            var timePicker = new ModernTimePicker
            {
                Size = new Size(160, 36),
                Minimum = new TimeSpan(8, 0, 0),
                Maximum = new TimeSpan(18, 0, 0),
                Interval = TimeSpan.FromHours(1),
                Value = new TimeSpan(14, 30, 0)
            };
            var rangeSlider = new ModernRangeSlider { Size = new Size(320, 44), Minimum = 0, Maximum = 100, LowerValue = 25, UpperValue = 75 };
            root.Controls.Add(Row(Field("ModernColorPicker", colorPicker), Field("ModernTimePicker", timePicker)));
            root.Controls.Add(Row(Field("ModernRangeSlider (25–75)", rangeSlider)));

            root.Controls.Add(Section("Charts — ModernGauge, ModernSpeedometer, ModernSparkline, ModernChart"));
            var gauge = new ModernGauge { Size = new Size(150, 150), Minimum = 0, Maximum = 100, Value = 72, Unit = "%" };
            var speedometer = new ModernSpeedometer { Size = new Size(200, 140), Minimum = 0, Maximum = 180, Value = 96, Unit = "km/h", TickCount = 9 };
            var sparkline = new ModernSparkline { Size = new Size(160, 44), Style = Podargus.UI.WinForms.Charts.SparklineStyle.Line };
            foreach (double point in new[] { 4, 9, 6, 12, 8, 15, 11, 18, 14, 21 })
            {
                sparkline.AddPoint(point);
            }
            var chart = new ModernChart { Size = new Size(420, 220), Title = "Weekly revenue", ChartType = Podargus.UI.WinForms.Charts.ChartType.Line };
            var revenue = chart.AddSeries("Revenue");
            foreach (double point in new[] { 12, 19, 15, 27, 22, 30, 26 })
            {
                revenue.AddPoint(point);
            }
            var costs = chart.AddSeries("Costs");
            foreach (double point in new[] { 8, 11, 9, 14, 12, 16, 13 })
            {
                costs.AddPoint(point);
            }
            root.Controls.Add(Row(gauge, Field("ModernSpeedometer", speedometer)));
            root.Controls.Add(Row(Field("ModernSparkline", sparkline)));
            root.Controls.Add(chart);

            root.Controls.Add(Section("Media — ModernImageCarousel"));
            var carousel = new ModernImageCarousel { Size = new Size(420, 240) };
            carousel.AddImage(CreateCarouselImage(Color.FromArgb(0, 120, 212), "Slide 1"));
            carousel.AddImage(CreateCarouselImage(Color.FromArgb(16, 185, 129), "Slide 2"));
            carousel.AddImage(CreateCarouselImage(Color.FromArgb(245, 158, 11), "Slide 3"));
            root.Controls.Add(carousel);

            return root;
        }

        private static Bitmap CreateCarouselImage(Color background, string label)
        {
            var bitmap = new Bitmap(320, 180);
            using (var graphics = Graphics.FromImage(bitmap))
            {
                graphics.Clear(background);
                using var brush = new SolidBrush(Color.White);
                using var font = new Font("Segoe UI", 18, FontStyle.Bold);
                graphics.DrawString(label, font, brush, new PointF(20, 70));
            }
            return bitmap;
        }

        #endregion

        #region TAB 6: DIALOGS & TOASTS

        private FlowLayoutPanel BuildDialogsTab()
        {
            var root = CreatePageRoot();
            StatusLabel(_dialogStatus, "Dialog results and notification settings appear here.");

            var cmbNotifyTheme = new ModernComboBox { Size = new Size(180, 40) };
            FillCombo(cmbNotifyTheme, Enum.GetNames(typeof(NotificationThemeMode)), 1);
            cmbNotifyTheme.SelectedIndexChanged += (_, _) => ApplyNotificationConfig(cmbNotifyTheme, null);

            var cmbNotifyStyle = new ModernComboBox { Size = new Size(220, 40) };
            FillCombo(cmbNotifyStyle, Enum.GetNames(typeof(NotificationDesignStyle)), 0);
            cmbNotifyStyle.SelectedIndexChanged += (_, _) => ApplyNotificationConfig(null, cmbNotifyStyle);

            root.Controls.Add(Section("ModernNotificationConfig — shared theme and style for ModernMessageBox and ModernToast"));
            root.Controls.Add(Row(
                Field("NotificationThemeMode", cmbNotifyTheme),
                Field("NotificationDesignStyle (5 styles)", cmbNotifyStyle)));

            var messageEditor = new DialogOptionsEditor("msgOptions", defaultAutoSize: true);
            var cmbMessagePlacement = OptionCombo(Enum.GetNames(typeof(ModernMessageBoxPlacement)), 0, 190, "msgOptionsPlacement");
            var numMessageX = Number(-10000, 10000, 300, 10, 110);
            numMessageX.Name = "msgOptionsLocationX";
            var numMessageY = Number(-10000, 10000, 200, 10, 110);
            numMessageY.Name = "msgOptionsLocationY";

            root.Controls.Add(Section("ModernMessageBoxOptions — colors, dimensions, fonts, wrapping and placement"));
            root.Controls.Add(Caption("Leave colors on '(theme default)' and sizes on 0 to keep the shared notification theme/style. AutoSize is on by default; WrapText off draws single-line with ellipsis."));
            messageEditor.AddTo(this, root);
            root.Controls.Add(Row(
                Field("Placement", cmbMessagePlacement),
                Field("Manual Location.X (screen px)", numMessageX),
                Field("Manual Location.Y (screen px)", numMessageY)));
            root.Controls.Add(Row(
                ActionButton("Show MessageBox With Options", (_, _) =>
                {
                    var options = new ModernMessageBoxOptions();
                    messageEditor.ApplyTo(options);
                    options.Placement = ParseEnum(cmbMessagePlacement, ModernMessageBoxPlacement.CenterParent);
                    if (options.Placement == ModernMessageBoxPlacement.Manual)
                        options.Location = new Point((int)numMessageX.Value, (int)numMessageY.Value);
                    ModernDialogResult result = ModernMessageBox.Show(
                        "Custom ModernMessageBoxOptions applied: colors, fonts, dimensions, wrapping and placement. Double-click the dialog to verify it never maximizes or fills the screen.",
                        "ModernMessageBoxOptions Preview",
                        MessageBoxButtons.YesNoCancel,
                        ModernMessageIcon.Info,
                        options);
                    _dialogStatus.Text = $"Options MessageBox returned {result} (Placement={options.Placement}, AutoSize={options.AutoSize}, WrapText={options.WrapText}).";
                }),
                ActionButton("Reset MessageBox Options", (_, _) =>
                {
                    messageEditor.Reset();
                    SelectComboItem(cmbMessagePlacement, nameof(ModernMessageBoxPlacement.CenterParent));
                    numMessageX.Value = 300;
                    numMessageY.Value = 200;
                    _dialogStatus.Text = "ModernMessageBoxOptions editor reset to defaults.";
                })));

            root.Controls.Add(Section("ModernMessageBox.Show — every ModernMessageIcon value"));
            var iconRow = new List<Control>();
            foreach (ModernMessageIcon icon in Enum.GetValues(typeof(ModernMessageIcon)).Cast<ModernMessageIcon>())
            {
                ModernMessageIcon captured = icon;
                iconRow.Add(ActionButton(captured.ToString(), (_, _) =>
                {
                    ModernDialogResult result = ModernMessageBox.Show(
                        $"This is a {captured} dialog.",
                        $"ModernMessageBox — {captured}",
                        MessageBoxButtons.OK,
                        captured);
                    _dialogStatus.Text = $"ModernMessageBox ({captured}, OK) returned {result}.";
                }));
            }
            root.Controls.Add(Row(iconRow.ToArray()));

            root.Controls.Add(Section("ModernMessageBox.Show — every MessageBoxButtons combination"));
            var buttonSets = new[]
            {
                MessageBoxButtons.OK,
                MessageBoxButtons.OKCancel,
                MessageBoxButtons.YesNo,
                MessageBoxButtons.YesNoCancel,
                MessageBoxButtons.RetryCancel,
                MessageBoxButtons.AbortRetryIgnore
            };
            var buttonsRow = new List<Control>();
            foreach (MessageBoxButtons buttons in buttonSets)
            {
                MessageBoxButtons captured = buttons;
                buttonsRow.Add(ActionButton(captured.ToString(), (_, _) =>
                {
                    ModernDialogResult result = ModernMessageBox.Show(
                        $"Choose an option in this {captured} dialog.",
                        $"ModernMessageBox — {captured}",
                        captured,
                        ModernMessageIcon.Question);
                    _dialogStatus.Text = $"ModernMessageBox ({captured}) returned {result}.";
                }));
            }
            root.Controls.Add(Row(buttonsRow.ToArray()));

            var numToastDuration = Number(500, 10000, 3000, 500, 100);
            var toastEditor = new DialogOptionsEditor("toastOptions", defaultAutoSize: false);
            var cmbToastPlacement = OptionCombo(Enum.GetNames(typeof(ModernToastPlacement)), 0, 190, "toastOptionsPlacement");
            var numToastX = Number(-10000, 10000, 300, 10, 110);
            numToastX.Name = "toastOptionsLocationX";
            var numToastY = Number(-10000, 10000, 200, 10, 110);
            numToastY.Name = "toastOptionsLocationY";

            Action<ToasterType> showToastWithOptions = type =>
            {
                var options = new ModernToastOptions();
                toastEditor.ApplyTo(options);
                options.Placement = ParseEnum(cmbToastPlacement, ModernToastPlacement.BottomRight);
                if (options.Placement == ModernToastPlacement.Manual)
                    options.Location = new Point((int)numToastX.Value, (int)numToastY.Value);
                ModernToast.Show(
                    $"Options {type} Toast",
                    "Custom ModernToastOptions: colors, fonts, dimensions, wrapping and placement.",
                    type,
                    (int)numToastDuration.Value,
                    options);
                _dialogStatus.Text = $"Options toast shown (Type={type}, Placement={options.Placement}, AutoSize={options.AutoSize}, WrapText={options.WrapText}).";
            };

            root.Controls.Add(Section("ModernToastOptions — colors, dimensions, fonts, wrapping, placement and manual location"));
            root.Controls.Add(Caption("Toast AutoSize defaults to false (fixed 350×90 canvas like the original). Enable AutoSize to grow to content; '(theme default)' and 0 keep shared theme/style values."));
            toastEditor.AddTo(this, root);
            root.Controls.Add(Row(
                Field("Placement", cmbToastPlacement),
                Field("Manual Location.X (screen px)", numToastX),
                Field("Manual Location.Y (screen px)", numToastY),
                Field("Toast duration (ms)", numToastDuration)));
            root.Controls.Add(Row(
                ActionButton("Show Toast With Options", (_, _) => showToastWithOptions(ToasterType.Success)),
                ActionButton("Stack 4 Custom Toasts", (_, _) =>
                {
                    foreach (ToasterType type in Enum.GetValues(typeof(ToasterType)).Cast<ToasterType>())
                        showToastWithOptions(type);
                    _dialogStatus.Text = "4 custom option toasts shown (stacked by placement).";
                }),
                ActionButton("Reset Toast Options", (_, _) =>
                {
                    toastEditor.Reset();
                    SelectComboItem(cmbToastPlacement, nameof(ModernToastPlacement.BottomRight));
                    numToastX.Value = 300;
                    numToastY.Value = 200;
                    numToastDuration.Value = 3000;
                    _dialogStatus.Text = "ModernToastOptions editor reset to defaults.";
                })));

            root.Controls.Add(Section("ModernToast.Show — every ToasterType value"));
            var toastRow = new List<Control>();
            foreach (ToasterType type in Enum.GetValues(typeof(ToasterType)).Cast<ToasterType>())
            {
                ToasterType captured = type;
                toastRow.Add(ActionButton($"Toast: {captured}", (_, _) =>
                {
                    ModernToast.Show($"Podargus {captured}", $"This is a {captured} toast notification.", captured, (int)numToastDuration.Value);
                    _dialogStatus.Text = $"ModernToast.Show({captured}, duration={(int)numToastDuration.Value} ms) called.";
                }));
            }
            toastRow.Add(ActionButton("Stack All 4 Toasts", (_, _) =>
            {
                foreach (ToasterType type in Enum.GetValues(typeof(ToasterType)).Cast<ToasterType>())
                {
                    ModernToast.Show($"Podargus {type}", $"Stacked {type} notification.", type, (int)numToastDuration.Value);
                }
                _dialogStatus.Text = "All 4 toast types shown together.";
            }));
            toastRow.Add(Field("Toast duration (ms)", numToastDuration));
            root.Controls.Add(Row(toastRow.ToArray()));
            root.Controls.Add(Row(_dialogStatus));

            return root;
        }

        private static readonly string[] DialogColorNames =
        {
            "(theme default)", "Deep Navy", "Graphite", "Ocean Blue", "Cyan", "Emerald",
            "Amber", "Coral", "Crimson", "Violet", "White", "Near Black"
        };

        private static readonly string[] DialogFontFamilies =
        {
            "(default)", "Segoe UI", "Segoe UI Variable Display", "Consolas", "Georgia", "Tahoma", "Trebuchet MS", "Verdana"
        };

        private static readonly string[] DialogFontStyles =
        {
            "(default)", "Regular", "Bold", "Italic", "Underline", "Bold Italic", "Bold Underline"
        };

        private static Color? ParseDialogColor(ModernComboBox combo)
        {
            switch (combo.SelectedItem?.ToString())
            {
                case "Deep Navy": return Color.FromArgb(18, 26, 46);
                case "Graphite": return Color.FromArgb(52, 60, 76);
                case "Ocean Blue": return Color.FromArgb(0, 120, 212);
                case "Cyan": return Color.FromArgb(0, 240, 255);
                case "Emerald": return Color.FromArgb(0, 200, 120);
                case "Amber": return Color.FromArgb(255, 176, 32);
                case "Coral": return Color.FromArgb(255, 96, 64);
                case "Crimson": return Color.FromArgb(220, 55, 75);
                case "Violet": return Color.FromArgb(150, 90, 255);
                case "White": return Color.White;
                case "Near Black": return Color.FromArgb(16, 16, 18);
                default: return null;
            }
        }

        private static string? ParseDialogFontFamily(ModernComboBox combo)
        {
            string? name = combo.SelectedItem?.ToString();
            return string.IsNullOrEmpty(name) || name == "(default)" ? null : name;
        }

        private static FontStyle? ParseOptionalFontStyle(ModernComboBox combo)
        {
            switch (combo.SelectedItem?.ToString())
            {
                case "Regular": return FontStyle.Regular;
                case "Bold": return FontStyle.Bold;
                case "Italic": return FontStyle.Italic;
                case "Underline": return FontStyle.Underline;
                case "Bold Italic": return FontStyle.Bold | FontStyle.Italic;
                case "Bold Underline": return FontStyle.Bold | FontStyle.Underline;
                default: return null;
            }
        }

        private sealed class DialogOptionsEditor
        {
            private readonly bool _defaultAutoSize;
            private readonly ModernComboBox _background;
            private readonly ModernComboBox _foreground;
            private readonly ModernComboBox _secondary;
            private readonly ModernComboBox _border;
            private readonly ModernComboBox _accent;
            private readonly ModernComboBox _fontFamily;
            private readonly ModernComboBox _fontStyle;
            private readonly ModernComboBox _titleFontStyle;
            private readonly NumericUpDown _width;
            private readonly NumericUpDown _height;
            private readonly NumericUpDown _fontSize;
            private readonly CheckBox _autoSize;
            private readonly CheckBox _wrapText;

            public DialogOptionsEditor(string namePrefix, bool defaultAutoSize)
            {
                _defaultAutoSize = defaultAutoSize;
                _background = OptionCombo(DialogColorNames, 0, 160, namePrefix + "Background");
                _foreground = OptionCombo(DialogColorNames, 0, 160, namePrefix + "Foreground");
                _secondary = OptionCombo(DialogColorNames, 0, 160, namePrefix + "Secondary");
                _border = OptionCombo(DialogColorNames, 0, 160, namePrefix + "Border");
                _accent = OptionCombo(DialogColorNames, 0, 160, namePrefix + "Accent");
                _fontFamily = OptionCombo(DialogFontFamilies, 0, 220, namePrefix + "FontFamily");
                _fontStyle = OptionCombo(DialogFontStyles, 0, 160, namePrefix + "FontStyle");
                _titleFontStyle = OptionCombo(DialogFontStyles, 0, 160, namePrefix + "TitleFontStyle");
                _width = Number(0, 2000, 0, 10, 110);
                _width.Name = namePrefix + "Width";
                _height = Number(0, 2000, 0, 10, 110);
                _height.Name = namePrefix + "Height";
                _fontSize = Number(0, 72, 0, 1, 110);
                _fontSize.Name = namePrefix + "FontSize";
                _autoSize = Option("AutoSize", defaultAutoSize);
                _autoSize.Name = namePrefix + "AutoSize";
                _wrapText = Option("WrapText", true);
                _wrapText.Name = namePrefix + "WrapText";
            }

            public void AddTo(AllControlsDemoForm owner, FlowLayoutPanel root)
            {
                root.Controls.Add(Row(
                    owner.Field("BackgroundColor", _background),
                    owner.Field("ForegroundColor", _foreground),
                    owner.Field("SecondaryTextColor", _secondary),
                    owner.Field("BorderColor", _border),
                    owner.Field("AccentColor", _accent)));
                root.Controls.Add(Row(
                    owner.Field("FontFamily", _fontFamily),
                    owner.Field("FontSize (0=default)", _fontSize),
                    owner.Field("FontStyle (default=Regular)", _fontStyle),
                    owner.Field("TitleFontStyle (default=Bold)", _titleFontStyle)));
                root.Controls.Add(Row(
                    owner.Field("Width (0=auto/default)", _width),
                    owner.Field("Height (0=auto/default)", _height),
                    _autoSize,
                    _wrapText));
            }

            public void ApplyTo(ModernDialogOptions options)
            {
                options.BackgroundColor = ParseDialogColor(_background);
                options.ForegroundColor = ParseDialogColor(_foreground);
                options.SecondaryTextColor = ParseDialogColor(_secondary);
                options.BorderColor = ParseDialogColor(_border);
                options.AccentColor = ParseDialogColor(_accent);
                options.FontFamily = ParseDialogFontFamily(_fontFamily);
                options.FontSize = _fontSize.Value > 0 ? (float)_fontSize.Value : null;
                options.FontStyle = ParseOptionalFontStyle(_fontStyle);
                options.TitleFontStyle = ParseOptionalFontStyle(_titleFontStyle);
                options.Width = _width.Value > 0 ? (int)_width.Value : null;
                options.Height = _height.Value > 0 ? (int)_height.Value : null;
                options.AutoSize = _autoSize.Checked;
                options.WrapText = _wrapText.Checked;
            }

            public void Reset()
            {
                _background.SelectedIndex = 0;
                _foreground.SelectedIndex = 0;
                _secondary.SelectedIndex = 0;
                _border.SelectedIndex = 0;
                _accent.SelectedIndex = 0;
                _fontFamily.SelectedIndex = 0;
                _fontStyle.SelectedIndex = 0;
                _titleFontStyle.SelectedIndex = 0;
                _width.Value = 0;
                _height.Value = 0;
                _fontSize.Value = 0;
                _autoSize.Checked = _defaultAutoSize;
                _wrapText.Checked = true;
            }
        }

        private void ApplyNotificationConfig(ModernComboBox? themeCombo, ModernComboBox? styleCombo)
        {
            if (themeCombo != null)
            {
                ModernNotificationConfig.Theme = ParseEnum(themeCombo, NotificationThemeMode.Dark);
            }
            if (styleCombo != null)
            {
                ModernNotificationConfig.Style = ParseEnum(styleCombo, NotificationDesignStyle.DashboardPremium);
            }
            _dialogStatus.Text = $"Notifications: Theme={ModernNotificationConfig.Theme}, Style={ModernNotificationConfig.Style}.";
        }

        #endregion

        #region GLOBAL THEME / STYLE

        private void ApplyGlobalPalette()
        {
            if (_cmbTheme.SelectedIndex < 0 || _cmbStyle.SelectedIndex < 0) return;
            ApplyPalette(_cmbTheme.SelectedIndex == 0, _cmbStyle.SelectedIndex);
        }

        private void ApplyPalette(bool isDark, int styleIndex)
        {
            Color background = isDark ? Color.FromArgb(24, 24, 30) : Color.FromArgb(240, 243, 246);
            Color headerBackground = isDark ? Color.FromArgb(18, 18, 22) : Color.FromArgb(248, 250, 252);
            Color surface = isDark ? Color.FromArgb(32, 32, 40) : Color.White;
            Color gridSurface = isDark ? Color.FromArgb(24, 24, 30) : Color.FromArgb(245, 247, 250);
            Color text = isDark ? Color.FromArgb(240, 244, 250) : Color.FromArgb(30, 35, 45);
            Color muted = isDark ? Color.FromArgb(160, 165, 180) : Color.FromArgb(95, 105, 120);
            Color accent = isDark ? Color.FromArgb(0, 240, 255) : Color.FromArgb(0, 120, 212);

            BackColor = background;
            _mainTabs.BackColor = background;

            foreach (Control? child in Controls.Cast<Control>())
            {
                if (child != null) ApplyPaletteTo(child, isDark, styleIndex, background, headerBackground, surface, gridSurface, text, muted, accent);
            }
        }

        private void ApplyPaletteTo(
            Control control,
            bool isDark,
            int styleIndex,
            Color background,
            Color headerBackground,
            Color surface,
            Color gridSurface,
            Color text,
            Color muted,
            Color accent)
        {
            switch (control)
            {
                case Label label:
                    switch (label.Tag as string)
                    {
                        case "title":
                        case "section":
                            label.ForeColor = accent;
                            break;
                        case "subtitle":
                        case "caption":
                            label.ForeColor = muted;
                            break;
                        case "status":
                            label.ForeColor = text;
                            break;
                    }
                    break;

                case ModernToggle toggle:
                    if (!IsPresetStyle(toggle))
                    {
                        toggle.Theme = isDark ? ToggleTheme.Dark : ToggleTheme.Light;
                        toggle.Style = (ToggleStyle)styleIndex;
                    }
                    break;

                case CheckBox checkBox:
                    checkBox.BackColor = surface;
                    checkBox.ForeColor = text;
                    checkBox.FlatStyle = FlatStyle.Flat;
                    break;

                case NumericUpDown number:
                    number.BackColor = isDark ? Color.FromArgb(42, 46, 58) : Color.White;
                    number.ForeColor = text;
                    number.BorderStyle = BorderStyle.FixedSingle;
                    break;

                case ModernButton button:
                    if (!IsPresetStyle(button))
                    {
                        button.Theme = isDark ? ButtonTheme.Dark : ButtonTheme.Light;
                        button.ColorStyle = (ButtonStyle)styleIndex;
                    }
                    break;

                case Button button:
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderColor = muted;
                    button.BackColor = surface;
                    button.ForeColor = text;
                    break;

                case ModernTextBox textBox:
                    textBox.Theme = isDark ? TextBoxTheme.Dark : TextBoxTheme.Light;
                    textBox.Style = (TextBoxStyle)styleIndex;
                    break;

                case ModernComboBox comboBox:
                    if (!IsPresetStyle(comboBox))
                    {
                        comboBox.Theme = isDark ? ComboTheme.Dark : ComboTheme.Light;
                        comboBox.Style = (ComboStyle)styleIndex;
                    }
                    break;

                case ModernTrackBar trackBar:
                    if (!IsPresetStyle(trackBar))
                    {
                        trackBar.Theme = isDark ? SliderTheme.DarkMode : SliderTheme.LightMode;
                    }
                    break;

                case ModernProgressRing ring:
                    ring.ThemeMode = isDark ? RingTheme.Dark : RingTheme.Light;
                    if (!IsPresetStyle(ring))
                    {
                        ring.ControlStyle = (RingStyle)styleIndex;
                    }
                    break;

                case ModernTabControl tabs:
                    tabs.Theme = isDark ? TabTheme.Dark : TabTheme.Light;
                    tabs.Style = (TabStyle)styleIndex;
                    break;

                case ModernDataGridView grid:
                    grid.Theme = isDark ? GridTheme.Dark : GridTheme.Light;
                    grid.Style = (GridStyle)styleIndex;
                    break;

                case AdvancedImageViewer viewer:
                    SelectComboItem(_cmbViewerTheme, isDark ? nameof(ViewerTheme.Dark) : nameof(ViewerTheme.Light));
                    SelectComboItem(_cmbViewerStyle, ((ViewerStyle)(styleIndex + 1)).ToString());
                    break;

                case TabPage page:
                    page.BackColor = background;
                    break;

                case TableLayoutPanel tableLayout when tableLayout.Tag as string == "surface":
                    tableLayout.BackColor = background;
                    break;

                case FlowLayoutPanel flowPanel:
                    if (flowPanel.Tag as string == "surface") flowPanel.BackColor = background;
                    else if (flowPanel.Tag as string == "headerSurface") flowPanel.BackColor = headerBackground;
                    break;

                case Panel panel:
                    if (panel.Tag as string == "header") panel.BackColor = headerBackground;
                    else if (panel.Tag as string == "gridSurface") panel.BackColor = gridSurface;
                    else if (panel.Tag as string == "surface") panel.BackColor = surface;
                    break;
            }

            foreach (Control child in control.Controls)
            {
                ApplyPaletteTo(child, isDark, styleIndex, background, headerBackground, surface, gridSurface, text, muted, accent);
            }
        }

        private static bool IsPresetStyle(Control control)
        {
            return control.Tag as string == "preset-style";
        }

        #endregion

        private sealed class ComboCustomer
        {
            public ComboCustomer(int id, string name)
            {
                Id = id;
                Name = name;
            }

            public int Id { get; }

            public string Name { get; }

            public override string ToString()
            {
                return Name;
            }
        }
    }
}
