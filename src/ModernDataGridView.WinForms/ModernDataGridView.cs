//using GRIT.UI.Controls.WinForms.DataGrid.Enums;
//using GRIT.UI.Controls.WinForms.DataGrid.Models;
//using System;
//using System.Collections;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.ComponentModel.DataAnnotations;
//using System.Data;
//using System.Diagnostics;
//using System.Diagnostics.CodeAnalysis;
//using System.Drawing;
//using System.Drawing.Drawing2D;
//using System.Drawing.Text;
//using System.IO;
//using System.Linq;
//using System.Reflection;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;
//using System.Xml.Linq;

//using MethodInvoker = System.Windows.Forms.MethodInvoker;

//namespace GRIT.UI.Controls.WinForms.DataGrid
//{
//    [DebuggerStepThrough]
//    [ToolboxItem(true)]
//    [DefaultProperty("DataSource")]
//    [Description("A highly customized, hardware-accelerated DataGridView replacement with Pagination.")]
//    public partial class ModernDataGridView : Control
//    {
//        #region INTERNAL STRUCTS
//        private struct UndoState { public int Row; public int Col; public string OldValue; public string NewValue; }
//        #endregion

//        #region FIELDS
//        private ThemeMode _themeMode = ThemeMode.Light;
//        private DataGridStyle _controlStyle = DataGridStyle.DashboardPremium;
//        private ControlState _currentState = ControlState.Normal;

//        private List<ColumnInfo> _columns = new List<ColumnInfo>();
//        private List<string[]> _rows = new List<string[]>();
//        private List<string[]> _filteredRows = new List<string[]>();
//        private List<string[]> _pagedRows = new List<string[]>();

//        private HashSet<int> _dirtyRows = new HashSet<int>();
//        private HashSet<int> _expandedRows = new HashSet<int>();
//        private Stack<UndoState> _undoStack = new Stack<UndoState>();
//        private Stack<UndoState> _redoStack = new Stack<UndoState>();

//        private int _hoveredRowIndex = -1;
//        private int _hoveredColIndex = -1;
//        private int _selectedRowIndex = -1;

//        // Context Menu Locks
//        private int _menuRow = -1;
//        private int _menuCol = -1;

//        private int _scrollOffset = 0;
//        private int _hScrollOffset = 0;
//        private int _rowHeight = 42;
//        private int _headerHeight = 48;
//        private int _bandHeight = 0;
//        private int _groupPanelHeight = 0;
//        private int _footerHeight = 0;
//        private int _paginationHeight = 0;

//        private int _frozenColumnCount = 0;
//        private int _frozenRowCount = 0;

//        private Rectangle _contentBounds;
//        private Rectangle _scrollTrackBounds;
//        private Rectangle _scrollThumbBounds;
//        private Rectangle _hScrollTrackBounds;
//        private Rectangle _hScrollThumbBounds;
//        private Rectangle _btnPrevPage;
//        private Rectangle _btnNextPage;

//        private bool _isScrolling = false;
//        private bool _isHScrolling = false;
//        private int _resizingColIndex = -1;
//        private float _initialColWidth = 0;

//        private Font _headerFont;
//        private Font _cellFont;
//        private ContextMenuStrip _headerMenu;
//        private ContextMenuStrip _cellMenu;
//        private Timer _kineticTimer;
//        private float _kineticVelocity = 0;

//        private bool _virtualMode = false;
//        private int _virtualRowCount = 0;
//        private Dictionary<int, string[]> _virtualCache = new Dictionary<int, string[]>();
//        private HashSet<int> _pendingRequests = new HashSet<int>();
//        private Dictionary<Type, PropertyInfo[]> _reflectionCache = new Dictionary<Type, PropertyInfo[]>();

//        private string _searchQuery = "";
//        private List<string> _groupedColumns = new List<string>();
//        private List<Band> _bands = new List<Band>();
//        private List<FormatRule> _formatRules = new List<FormatRule>();
//        private List<ColumnSummary> _summaries = new List<ColumnSummary>();
//        private Dictionary<string, List<string>> _activeFilters = new Dictionary<string, List<string>>();

//        private object _dataSource;
//        private bool _isLoading = false;
//        private bool _debugMode = false;
//        private bool _enableGhostRow = true;

//        private bool _allowPagination = false;
//        private int _pageSize = 50;
//        private int _currentPage = 1;

//        // Prevents multi-threading collision during heavy data processing
//        private readonly object _dataLock = new object();
//        #endregion

//        #region PROPERTIES
//        [Browsable(false)]
//        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
//        public List<ColumnInfo> Columns { get => _columns; set { _columns = value ?? new List<ColumnInfo>(); Invalidate(); } }

//        [Category("Modern Data")]
//        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
//        public List<FormatRule> FormatRules { get => _formatRules; set { _formatRules = value ?? new List<FormatRule>(); Invalidate(); } }

//        [Category("Modern Data")]
//        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
//        public List<ColumnSummary> Summaries { get => _summaries; set { _summaries = value ?? new List<ColumnSummary>(); Invalidate(); } }

//        [Category("Modern Data")]
//        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
//        public List<Band> Bands { get => _bands; set { _bands = value ?? new List<Band>(); Invalidate(); } }

//        [Category("Modern Data")]
//        [AttributeProvider(typeof(IListSource))]
//        public object DataSource
//        {
//#if NET6_0_OR_GREATER
//            [RequiresUnreferencedCode("Data binding requires runtime reflection which may not be compatible with trimming.")]
//#endif
//            get => _dataSource;

//#if NET6_0_OR_GREATER
//            [RequiresUnreferencedCode("Data binding requires runtime reflection which may not be compatible with trimming.")]
//#endif
//            set { _dataSource = value; ProcessDataSource(); }
//        }

//        [Category("Modern Appearance")]
//        [DefaultValue(ThemeMode.Light)]
//        public ThemeMode Theme { get => _themeMode; set { _themeMode = value; Invalidate(); } }

//        [Category("Modern Appearance")]
//        [DefaultValue(DataGridStyle.DashboardPremium)]
//        public DataGridStyle Style { get => _controlStyle; set { _controlStyle = value; Invalidate(); } }

//        [Browsable(false)]
//        public List<string[]> Rows { get => _rows; set { _rows = value ?? new List<string[]>(); _filteredRows = _rows; _selectedRowIndex = -1; ApplyFiltersAndSearch(); } }

//        [Category("Modern Behavior")]
//        [DefaultValue(false)]
//        public bool AllowPagination { get => _allowPagination; set { _allowPagination = value; ApplyFiltersAndSearch(); } }

//        [Category("Modern Behavior")]
//        [DefaultValue(50)]
//        public int PageSize { get => _pageSize; set { _pageSize = Math.Max(1, value); ApplyFiltersAndSearch(); } }

//        [Browsable(false)]
//        public int CurrentPage { get => _currentPage; set { _currentPage = Math.Max(1, Math.Min(value, TotalPages)); ApplyFiltersAndSearch(); } }

//        [Browsable(false)]
//        public int TotalPages => Math.Max(1, (int)Math.Ceiling((double)_filteredRows.Count / Math.Max(1, _pageSize)));

//        [Category("Modern Behavior")]
//        [DefaultValue(false)]
//        public bool AutoRowHeight { get; set; } = false;

//        [Category("Modern Behavior")]
//        [DefaultValue(true)]
//        public bool EnableDataContextMenu { get; set; } = true;

//        [Category("Modern Behavior")]
//        [DefaultValue(true)]
//        public bool EnableGhostRow { get => _enableGhostRow; set { _enableGhostRow = value; Invalidate(); } }

//        [Category("Modern Behavior")]
//        [DefaultValue(false)]
//        public bool IsLoading { get => _isLoading; set { _isLoading = value; Invalidate(); } }

//        [Category("Modern Behavior")]
//        [DefaultValue(0)]
//        public int FrozenColumnCount { get => _frozenColumnCount; set { _frozenColumnCount = Math.Max(0, value); Invalidate(); } }

//        [Category("Modern Behavior")]
//        [DefaultValue(0)]
//        public int FrozenRowCount { get => _frozenRowCount; set { _frozenRowCount = Math.Max(0, value); Invalidate(); } }

//        [Category("Modern Data")]
//        public string SearchQuery { get => _searchQuery; set { _searchQuery = value; ApplyFiltersAndSearch(); } }

//        public event Func<int, string[]> RetrieveVirtualItem;
//        public event Func<int, int> GetRowDetailsHeight;
//        public event Action<Graphics, Rectangle, int> DrawRowDetails;
//        #endregion

//        #region CONSTRUCTOR
//        public ModernDataGridView()
//        {
//            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.SupportsTransparentBackColor, true);
//            UpdateFonts();
//            InitializeContextMenus();
//            InitializeKineticScrolling();
//            BackColor = Color.Transparent;
//            Size = new Size(800, 500);
//            AllowDrop = true;
//        }

//        private void UpdateFonts()
//        {
//            _headerFont?.Dispose(); _cellFont?.Dispose();
//            string fontName = "Segoe UI Variable Display";
//            try { using (var testFont = new Font(fontName, 9f)) { if (testFont.Name != fontName) fontName = "Segoe UI"; } _headerFont = new Font(fontName, 10f, FontStyle.Bold); _cellFont = new Font(fontName, 9.5f, FontStyle.Regular); }
//            catch { _headerFont = new Font("Segoe UI", 10f, FontStyle.Bold); _cellFont = new Font("Segoe UI", 9.5f, FontStyle.Regular); }
//        }

//        private void InitializeContextMenus()
//        {
//            _headerMenu = new ContextMenuStrip();
//            _headerMenu.Items.Add("Sort Ascending", null, (s, e) => SortColumn(true));
//            _headerMenu.Items.Add("Sort Descending", null, (s, e) => SortColumn(false));
//            _headerMenu.Items.Add("Clear Sorting", null, (s, e) => { lock (_dataLock) { _filteredRows = _rows.ToList(); } ApplyFiltersAndSearch(); });
//            _headerMenu.Items.Add(new ToolStripSeparator());
//            _headerMenu.Items.Add("Hide Column", null, (s, e) => { if (_menuCol >= 0 && _menuCol < _columns.Count) _columns[_menuCol].Visible = false; Invalidate(); });

//            _cellMenu = new ContextMenuStrip();
//            _cellMenu.Items.Add("Copy", null, (s, e) => CopyToClipboard());
//            _cellMenu.Items.Add("Paste", null, (s, e) => PasteFromClipboard());
//            _cellMenu.Items.Add(new ToolStripSeparator());
//            _cellMenu.Items.Add("Expand/Collapse Details", null, (s, e) => ToggleRowDetails(_menuRow));
//            _cellMenu.Items.Add(new ToolStripSeparator());
//            _cellMenu.Items.Add("Filter By This Value", null, (s, e) => FilterBySelection());
//            _cellMenu.Items.Add("Clear All Filters", null, (s, e) => { _activeFilters.Clear(); ApplyFiltersAndSearch(); });
//            _cellMenu.Items.Add(new ToolStripSeparator());

//            var exportMenu = new ToolStripMenuItem("Export Data");
//            exportMenu.DropDownItems.Add("To CSV...", null, (s, e) => ShowExportDialog(DataFormat.CSV));
//            exportMenu.DropDownItems.Add("To JSON...", null, (s, e) => ShowExportDialog(DataFormat.JSON));
//            exportMenu.DropDownItems.Add("To PDF...", null, (s, e) => ShowExportDialog(DataFormat.PDF));
//            _cellMenu.Items.Add(exportMenu);
//        }

//        private void InitializeKineticScrolling()
//        {
//            _kineticTimer = new Timer { Interval = 16 };
//            _kineticTimer.Tick += (s, e) => { if (Math.Abs(_kineticVelocity) < 0.1f) { _kineticTimer.Stop(); return; } _scrollOffset -= (int)_kineticVelocity; _kineticVelocity *= 0.92f; ClampScroll(); Invalidate(); };
//        }

//        private bool IsDesignerHosted { get { Control ctrl = this; while (ctrl != null) { if (ctrl.Site != null && ctrl.Site.DesignMode) return true; ctrl = ctrl.Parent; } return false; } }
//        #endregion

//        #region ASYNC DATA BINDING & FILTERING
//#if NET6_0_OR_GREATER
//        [RequiresUnreferencedCode("Uses reflection to bind data.")]
//#endif
//        private void ProcessDataSource()
//        {
//            if (IsDisposed || IsDesignerHosted) return;
//            if (_dataSource == null) { _columns.Clear(); Rows = new List<string[]>(); return; }

//            // Show skeleton loading while processing huge data
//            IsLoading = true;

//            Task.Run(() =>
//            {
//                try
//                {
//                    List<ColumnInfo> newCols = new List<ColumnInfo>();
//                    List<string[]> newRows = new List<string[]>();

//                    if (_dataSource is DataTable table)
//                    {
//                        foreach (DataColumn col in table.Columns) newCols.Add(new ColumnInfo { Name = col.ColumnName, Width = 150 });
//                        foreach (DataRow row in table.Rows)
//                        {
//                            var rowData = new string[table.Columns.Count];
//                            for (int i = 0; i < table.Columns.Count; i++) rowData[i] = row[i]?.ToString() ?? "";
//                            newRows.Add(rowData);
//                        }
//                    }
//                    else if (_dataSource is IEnumerable list)
//                    {
//                        object firstItem = null; foreach (var item in list) { firstItem = item; break; }
//                        if (firstItem != null)
//                        {
//                            var type = firstItem.GetType();
//                            if (!_reflectionCache.TryGetValue(type, out var props)) { props = type.GetProperties(); _reflectionCache[type] = props; }

//                            foreach (var prop in props)
//                            {
//                                var displayAttr = prop.GetCustomAttribute<DisplayAttribute>();
//                                string name = (displayAttr != null && !string.IsNullOrEmpty(displayAttr.Name)) ? displayAttr.Name : prop.Name;
//                                string format = "{0}";
//                                if (prop.PropertyType == typeof(DateTime)) format = "{0:yyyy-MM-dd}";
//                                else if (prop.PropertyType == typeof(decimal) || prop.PropertyType == typeof(double)) format = "{0:N2}";
//                                newCols.Add(new ColumnInfo { Name = name, Width = 150, Format = format, DisplayIndex = newCols.Count });
//                            }

//                            foreach (var item in list)
//                            {
//                                var rowData = new string[newCols.Count];
//                                int colIdx = 0;
//                                foreach (var prop in props)
//                                {
//                                    var val = prop.GetValue(item);
//                                    if (val is double[] arr) rowData[colIdx] = string.Join(",", arr);
//                                    else rowData[colIdx] = val == null ? "" : string.Format(newCols[colIdx].Format, val);
//                                    colIdx++;
//                                }
//                                newRows.Add(rowData);
//                            }
//                        }
//                    }

//                    lock (_dataLock)
//                    {
//                        _columns = newCols;
//                        _rows = newRows;
//                        _filteredRows = _rows.ToList();
//                    }

//                    this.BeginInvoke((MethodInvoker)delegate
//                    {
//                        _selectedRowIndex = -1;
//                        ApplyFiltersAndSearch();
//                        IsLoading = false;
//                    });
//                }
//                catch { this.BeginInvoke((MethodInvoker)delegate { IsLoading = false; }); }
//            });
//        }

//        private void ApplyFiltersAndSearch()
//        {
//            if (_virtualMode) { Invalidate(); return; }

//            IsLoading = true;

//            Task.Run(() =>
//            {
//                lock (_dataLock)
//                {
//                    var result = _rows.AsEnumerable();

//                    if (!string.IsNullOrEmpty(_searchQuery))
//                        result = result.Where(r => r != null && r.Any(c => c != null && c.IndexOf(_searchQuery, StringComparison.OrdinalIgnoreCase) >= 0));

//                    if (_activeFilters != null && _activeFilters.Count > 0)
//                    {
//                        foreach (var filter in _activeFilters)
//                        {
//                            int colIndex = _columns.FindIndex(c => c.Name == filter.Key);
//                            if (colIndex >= 0) result = result.Where(r => r != null && r.Length > colIndex && filter.Value.Contains(r[colIndex]));
//                        }
//                    }

//                    var resultList = result.ToList();
//                    _filteredRows = resultList;

//                    if (_allowPagination)
//                    {
//                        int maxPages = Math.Max(1, (int)Math.Ceiling((double)resultList.Count / Math.Max(1, _pageSize)));
//                        _currentPage = Math.Max(1, Math.Min(_currentPage, maxPages));
//                        _pagedRows = resultList.Skip((_currentPage - 1) * _pageSize).Take(_pageSize).ToList();
//                    }
//                    else
//                    {
//                        _pagedRows = resultList;
//                    }
//                }

//                this.BeginInvoke((MethodInvoker)delegate
//                {
//                    _scrollOffset = 0;
//                    IsLoading = false;
//                    Invalidate();
//                });
//            });
//        }

//        private void SortColumn(bool ascending)
//        {
//            if (_menuCol < 0 || _menuCol >= _columns.Count) return;
//            int colIdx = _menuCol;

//            IsLoading = true;

//            Task.Run(() =>
//            {
//                lock (_dataLock)
//                {
//                    // Smart Sort: Determine if column is numeric to avoid alphabetical sorting bugs (e.g. 100 before 20)
//                    bool isNumeric = _filteredRows.Take(20).Any(r => r.Length > colIdx && double.TryParse(r[colIdx], out _));

//                    if (isNumeric)
//                    {
//                        if (ascending) _filteredRows = _filteredRows.OrderBy(r => r.Length > colIdx && double.TryParse(r[colIdx], out double d) ? d : double.MinValue).ToList();
//                        else _filteredRows = _filteredRows.OrderByDescending(r => r.Length > colIdx && double.TryParse(r[colIdx], out double d) ? d : double.MinValue).ToList();
//                    }
//                    else
//                    {
//                        if (ascending) _filteredRows = _filteredRows.OrderBy(r => r.Length > colIdx ? r[colIdx] : "").ToList();
//                        else _filteredRows = _filteredRows.OrderByDescending(r => r.Length > colIdx ? r[colIdx] : "").ToList();
//                    }

//                    if (_allowPagination)
//                    {
//                        _currentPage = 1;
//                        _pagedRows = _filteredRows.Skip((_currentPage - 1) * _pageSize).Take(_pageSize).ToList();
//                    }
//                    else
//                    {
//                        _pagedRows = _filteredRows;
//                    }
//                }

//                this.BeginInvoke((MethodInvoker)delegate
//                {
//                    _scrollOffset = 0;
//                    IsLoading = false;
//                    Invalidate();
//                });
//            });
//        }
//        #endregion

//        #region HELPERS
//        private void FilterBySelection()
//        {
//            if (_menuRow < 0 || _menuRow >= _pagedRows.Count) return;
//            if (_menuCol < 0 || _menuCol >= _columns.Count) return;

//            string cellVal = _pagedRows[_menuRow][_menuCol];
//            string colName = _columns[_menuCol].Name;
//            _activeFilters[colName] = new List<string> { cellVal };
//            _currentPage = 1;
//            ApplyFiltersAndSearch();
//        }

//        private void EnsureVirtualRow(int rowIndex)
//        {
//            if (_virtualCache.ContainsKey(rowIndex) || _pendingRequests.Contains(rowIndex) || RetrieveVirtualItem == null) return;
//            _pendingRequests.Add(rowIndex);
//            Task.Run(() =>
//            {
//                var data = RetrieveVirtualItem(rowIndex);
//                if (data != null) lock (_virtualCache) { _virtualCache[rowIndex] = data; if (_virtualCache.Count > 1000) _virtualCache.Clear(); }
//                _pendingRequests.Remove(rowIndex);
//                this.BeginInvoke((MethodInvoker)delegate { Invalidate(); });
//            });
//        }

//        public string[] GetRowData(int rowIndex)
//        {
//            if (_virtualMode) { if (_virtualCache.TryGetValue(rowIndex, out var data)) return data; EnsureVirtualRow(rowIndex); return new string[_columns.Count]; }
//            return rowIndex >= 0 && rowIndex < _pagedRows.Count ? _pagedRows[rowIndex] : null;
//        }

//        public int GetTotalRowCount() { return _virtualMode ? _virtualRowCount : _pagedRows.Count + (_enableGhostRow && !_allowPagination ? 1 : 0); }

//        public void ToggleRowDetails(int rowIndex)
//        {
//            if (rowIndex < 0 || rowIndex >= _pagedRows.Count) return;
//            if (_expandedRows.Contains(rowIndex)) _expandedRows.Remove(rowIndex);
//            else _expandedRows.Add(rowIndex);
//            Invalidate();
//        }
//        #endregion

//        #region PAINTING & LAYOUT
//        private void CalculateLayout()
//        {
//            _bandHeight = _bands.Count > 0 ? 30 : 0;
//            _groupPanelHeight = _groupedColumns.Count > 0 ? 40 : 0;
//            _footerHeight = _summaries.Count > 0 ? 36 : 0;
//            _paginationHeight = _allowPagination ? 45 : 0;
//            _headerHeight = 48;

//            int safeWidth = Math.Max(0, Width - 24);
//            int safeHeight = Math.Max(0, Height - 24 - _groupPanelHeight - _footerHeight - _paginationHeight);
//            _contentBounds = new Rectangle(12, 12 + _groupPanelHeight, safeWidth, safeHeight);

//            float totalColWidth = _columns.Where(c => c.Visible).Sum(c => c.Width);
//            int visibleHeight = _contentBounds.Height - _headerHeight - _bandHeight;
//            int totalContentHeight = GetTotalRowCount() * _rowHeight;

//            if (totalContentHeight > visibleHeight && visibleHeight > 0)
//            {
//                int scrollWidth = 6;
//                _scrollTrackBounds = new Rectangle(_contentBounds.Right - scrollWidth - 2, _contentBounds.Y + _headerHeight + _bandHeight + 4, scrollWidth, Math.Max(0, visibleHeight - 8));
//                float scrollRatio = (float)visibleHeight / Math.Max(1, totalContentHeight);
//                int thumbHeight = Math.Max(20, (int)(visibleHeight * scrollRatio));
//                int maxScroll = totalContentHeight - visibleHeight;
//                int thumbY = _scrollTrackBounds.Y + (int)(((float)_scrollOffset / Math.Max(1, maxScroll)) * (_scrollTrackBounds.Height - thumbHeight));
//                _scrollThumbBounds = new Rectangle(_scrollTrackBounds.X, thumbY, scrollWidth, thumbHeight);
//            }
//            else { _scrollTrackBounds = Rectangle.Empty; _scrollThumbBounds = Rectangle.Empty; _scrollOffset = 0; }

//            if (totalColWidth > _contentBounds.Width && _contentBounds.Width > 0)
//            {
//                int hScrollHeight = 6;
//                _hScrollTrackBounds = new Rectangle(_contentBounds.X, _contentBounds.Bottom - hScrollHeight - 2, _contentBounds.Width - (_scrollThumbBounds != Rectangle.Empty ? _scrollThumbBounds.Width + 4 : 0), hScrollHeight);
//                float hScrollRatio = (float)_contentBounds.Width / Math.Max(1, totalColWidth);
//                int hThumbWidth = Math.Max(20, (int)(_contentBounds.Width * hScrollRatio));
//                int hMaxScroll = (int)(totalColWidth - _contentBounds.Width);
//                int hThumbX = _hScrollTrackBounds.X + (int)(((float)_hScrollOffset / Math.Max(1, hMaxScroll)) * (_hScrollTrackBounds.Width - hThumbWidth));
//                _hScrollThumbBounds = new Rectangle(hThumbX, _hScrollTrackBounds.Y, hThumbWidth, hScrollHeight);
//            }
//            else { _hScrollTrackBounds = Rectangle.Empty; _hScrollThumbBounds = Rectangle.Empty; _hScrollOffset = 0; }
//        }

//        protected override void OnPaint(PaintEventArgs e)
//        {
//            if (Width <= 0 || Height <= 0) return;
//            if (IsDesignerHosted && _columns.Count == 0 && _rows.Count == 0)
//            {
//                _columns = new List<ColumnInfo> { new ColumnInfo { Name = "ID", Width = 100 }, new ColumnInfo { Name = "Status", Width = 150 }, new ColumnInfo { Name = "Metric", Width = 200 } };
//                _rows = new List<string[]> { new string[] { "001", "Active", "CPU Load" }, new string[] { "002", "Idle", "Memory" } };
//                _filteredRows = _rows; _pagedRows = _rows;
//            }

//            Graphics g = e.Graphics;
//            g.SmoothingMode = SmoothingMode.AntiAlias;
//            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

//            CalculateLayout();

//            using (SolidBrush bgBrush = GetBackgroundBrush())
//            using (GraphicsPath bgPath = GetRoundedPath(ClientRectangle, 8)) g.FillPath(bgBrush, bgPath);

//            if (_contentBounds.Width > 0 && _contentBounds.Height > 0)
//            {
//                using (GraphicsPath contentClipPath = GetRoundedPath(_contentBounds, 6))
//                {
//                    g.SetClip(contentClipPath);
//                    if (_groupedColumns.Count > 0) DrawGroupingPanel(g);
//                    if (_bands.Count > 0) DrawBands(g);
//                    DrawHeader(g);
//                    if (_isLoading) DrawSkeletonRows(g); else DrawRows(g);
//                    g.ResetClip();
//                }
//            }

//            if (_summaries.Count > 0) DrawFooterSummaries(g);
//            if (_allowPagination) DrawPaginationFooter(g);

//            DrawOuterBorder(g);
//            DrawScrollbar(g);
//            DrawHScrollbar(g);
//        }

//        private void DrawGroupingPanel(Graphics g)
//        {
//            Rectangle panelRect = new Rectangle(_contentBounds.X, _contentBounds.Y - _groupPanelHeight + 2, _contentBounds.Width, _groupPanelHeight - 4);
//            using (var pen = new Pen(GetHeaderSeparatorColor(), 1))
//            using (var brush = new SolidBrush(Color.FromArgb(10, GetAccentColor())))
//            using (var sf = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Near })
//            {
//                g.FillRectangle(brush, panelRect);
//                int x = panelRect.X + 10;
//                foreach (var col in _groupedColumns)
//                {
//                    var size = g.MeasureString(col, _cellFont);
//                    Rectangle tagRect = new Rectangle(x, panelRect.Y + 8, (int)size.Width + 20, 24);
//                    using (var tagPath = GetRoundedPath(tagRect, 4))
//                    using (var tagBrush = new SolidBrush(GetAccentColor()))
//                    using (var textBrush = new SolidBrush(Color.White))
//                    {
//                        g.FillPath(tagBrush, tagPath);
//                        g.DrawString(col, _cellFont, textBrush, new RectangleF(x + 10, panelRect.Y + 8, size.Width, 24), sf);
//                    }
//                    x += tagRect.Width + 8;
//                }
//                g.DrawLine(pen, panelRect.Left, panelRect.Bottom, panelRect.Right, panelRect.Bottom);
//            }
//        }

//        private void DrawBands(Graphics g)
//        {
//            int y = _contentBounds.Y;
//            int colX = _contentBounds.X - _hScrollOffset;
//            using (var brush = new SolidBrush(GetHeaderTextColor()))
//            using (var pen = new Pen(GetHeaderSeparatorColor(), 1))
//            using (var sf = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Center })
//            {
//                foreach (var band in _bands)
//                {
//                    int spanCount = band.Columns.Count;
//                    if (spanCount == 0) continue;
//                    float width = 0;
//                    for (int i = 0; i < _columns.Count; i++)
//                    {
//                        if (band.Columns.Contains(_columns[i].Name)) width += _columns[i].Width;
//                    }
//                    Rectangle bandRect = new Rectangle(colX, y, (int)width, _bandHeight);
//                    if (bandRect.Right > _contentBounds.X && bandRect.Left < _contentBounds.Right)
//                    {
//                        g.DrawString(band.Name, _headerFont, brush, bandRect, sf);
//                        g.DrawRectangle(pen, bandRect);
//                    }
//                    colX += (int)width;
//                }
//            }
//        }

//        private void DrawSkeletonRows(Graphics g)
//        {
//            int y = _contentBounds.Y + _headerHeight + _bandHeight;
//            int visibleCount = (_contentBounds.Height - _headerHeight - _bandHeight) / _rowHeight;
//            int pulse = (int)(Math.Sin(Environment.TickCount / 200.0) * 20 + 30);

//            for (int i = 0; i < visibleCount; i++)
//            {
//                Rectangle rowRect = new Rectangle(_contentBounds.X, y, _contentBounds.Width, _rowHeight);
//                using (var sepPen = new Pen(Color.FromArgb(15, GetForegroundColor()), 1)) g.DrawLine(sepPen, rowRect.Left, rowRect.Bottom - 1, rowRect.Right, rowRect.Bottom - 1);

//                int colX = rowRect.X - _hScrollOffset;
//                foreach (var col in _columns)
//                {
//                    if (!col.Visible) continue;
//                    Rectangle skelRect = new Rectangle(colX + 12, y + (_rowHeight / 2) - 8, (int)col.Width - 24, 16);
//                    if (skelRect.Right > _contentBounds.X && skelRect.Left < _contentBounds.Right)
//                    {
//                        using (var skelBrush = new SolidBrush(Color.FromArgb(pulse, GetForegroundColor()))) g.FillPath(skelBrush, GetRoundedPath(skelRect, 4));
//                    }
//                    colX += (int)col.Width;
//                }
//                y += _rowHeight;
//            }
//        }

//        private void DrawHeader(Graphics g)
//        {
//            Rectangle headerRect = new Rectangle(_contentBounds.X, _contentBounds.Y + _bandHeight, _contentBounds.Width, _headerHeight);
//            int colX = headerRect.X - _hScrollOffset;
//            using (StringFormat sf = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Near, Trimming = StringTrimming.EllipsisCharacter })
//            using (SolidBrush textBrush = new SolidBrush(GetHeaderTextColor()))
//            using (Pen bottomLinePen = new Pen(GetHeaderSeparatorColor(), 1))
//            {
//                for (int i = 0; i < _columns.Count; i++)
//                {
//                    if (!_columns[i].Visible) continue;
//                    RectangleF cellRect = new RectangleF(colX + 12, headerRect.Y, Math.Max(1, _columns[i].Width - 24), headerRect.Height);
//                    if (cellRect.Right > headerRect.Left && cellRect.Left < headerRect.Right)
//                    {
//                        g.DrawString(_columns[i].Name, _headerFont, textBrush, cellRect, sf);
//                        if (_resizingColIndex == i) g.FillRectangle(new SolidBrush(GetAccentColor()), colX + _columns[i].Width - 4, headerRect.Y, 8, headerRect.Height);
//                    }
//                    colX += (int)_columns[i].Width;
//                }
//                g.DrawLine(bottomLinePen, headerRect.Left, headerRect.Bottom - 1, headerRect.Right, headerRect.Bottom - 1);
//            }
//        }

//        private void DrawRows(Graphics g)
//        {
//            if (_rowHeight <= 0) return;
//            Rectangle rowArea = new Rectangle(_contentBounds.X, _contentBounds.Y + _headerHeight + _bandHeight, _contentBounds.Width, _contentBounds.Height - _headerHeight - _bandHeight);
//            if (rowArea.Height <= 0) return;

//            int firstVisibleRow = (int)Math.Floor((double)_scrollOffset / _rowHeight);
//            int visibleRowCount = (int)Math.Ceiling((double)rowArea.Height / _rowHeight) + 2;
//            int totalRows = GetTotalRowCount();

//            using (StringFormat sf = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Near, Trimming = StringTrimming.EllipsisCharacter })
//            {
//                for (int i = firstVisibleRow; i < Math.Min(totalRows, firstVisibleRow + visibleRowCount); i++)
//                {
//                    if (i < 0) continue;
//                    int y = rowArea.Y + (i * _rowHeight) - _scrollOffset;

//                    int extraHeight = 0;
//                    if (_expandedRows.Contains(i) && GetRowDetailsHeight != null) extraHeight = GetRowDetailsHeight(i);

//                    Rectangle rowRect = new Rectangle(rowArea.X, y, rowArea.Width, _rowHeight + extraHeight);
//                    if (y + rowRect.Height < rowArea.Y || y > rowArea.Y + rowArea.Height) continue;

//                    bool isGhostRow = (_enableGhostRow && !_allowPagination && i == totalRows - 1);
//                    bool isDirty = _dirtyRows.Contains(i);

//                    DrawRowBackground(g, rowRect, i, isGhostRow, isDirty);
//                    if (!isGhostRow) DrawRowContent(g, rowRect, i, sf);
//                    else DrawGhostRowContent(g, rowRect, sf);

//                    if (extraHeight > 0 && DrawRowDetails != null)
//                    {
//                        Rectangle detailsRect = new Rectangle(rowArea.X + 12, y + _rowHeight, rowArea.Width - 24, extraHeight);
//                        DrawRowDetails(g, detailsRect, i);
//                    }
//                }
//            }

//            if (_selectedRowIndex >= 0 && _selectedRowIndex < totalRows)
//            {
//                int y = rowArea.Y + (_selectedRowIndex * _rowHeight) - _scrollOffset;
//                int extraHeight = _expandedRows.Contains(_selectedRowIndex) && GetRowDetailsHeight != null ? GetRowDetailsHeight(_selectedRowIndex) : 0;
//                Rectangle focusRect = new Rectangle(rowArea.X, y, rowArea.Width - 4, _rowHeight + extraHeight);

//                if (_frozenColumnCount > 0 && _columns.Count > 0)
//                {
//                    float frozenWidth = _columns.Take(_frozenColumnCount).Where(c => c.Visible).Sum(c => c.Width);
//                    focusRect.X += (int)frozenWidth;
//                    focusRect.Width -= (int)frozenWidth;
//                }
//                ControlPaint.DrawFocusRectangle(g, focusRect, GetAccentColor(), GetBackgroundColor());
//            }
//        }

//        private void DrawRowBackground(Graphics g, Rectangle rowRect, int rowIndex, bool isGhost, bool isDirty = false)
//        {
//            bool isHovered = (rowIndex == _hoveredRowIndex && _currentState != ControlState.Pressed);
//            bool isSelected = (rowIndex == _selectedRowIndex);

//            if (isDirty)
//            {
//                using (var dirtyBrush = new SolidBrush(Color.FromArgb(40, 255, 160, 0))) g.FillRectangle(dirtyBrush, rowRect);
//            }

//            using (var sepPen = new Pen(Color.FromArgb(15, GetForegroundColor()), 1)) g.DrawLine(sepPen, rowRect.Left, rowRect.Bottom - 1, rowRect.Right, rowRect.Bottom - 1);

//            switch (_controlStyle)
//            {
//                case DataGridStyle.DashboardPremium:
//                    using (var selBrush = new SolidBrush(Color.FromArgb(20, GetAccentColor())))
//                    using (var hovBrush = new SolidBrush(Color.FromArgb(10, GetAccentColor())))
//                    {
//                        if (isGhost) { using (var ghostBrush = new SolidBrush(Color.FromArgb(5, GetForegroundColor()))) g.FillRectangle(ghostBrush, rowRect); }
//                        else if (isSelected) g.FillRectangle(selBrush, rowRect);
//                        else if (isHovered) g.FillRectangle(hovBrush, rowRect);
//                    }
//                    break;
//                case DataGridStyle.MaterialFlat:
//                    Color matBg = Color.Transparent;
//                    if (isSelected) matBg = Color.FromArgb(255, GetAccentColor());
//                    else if (isHovered) matBg = Color.FromArgb(50, GetForegroundColor());
//                    if (matBg != Color.Transparent) using (var matBrush = new SolidBrush(matBg)) g.FillRectangle(matBrush, rowRect);
//                    break;
//            }
//        }

//        private void DrawRowContent(Graphics g, Rectangle rowRect, int rowIndex, StringFormat sf)
//        {
//            var rowData = GetRowData(rowIndex);
//            if (rowData == null) return;
//            int colX = rowRect.X - _hScrollOffset;

//            Color foreColor = GetForegroundColor();
//            Color backColor = Color.Transparent;

//            foreach (var rule in _formatRules)
//            {
//                int colIdx = _columns.FindIndex(c => c.Name == rule.ColumnName);
//                if (colIdx >= 0 && rowData.Length > colIdx && EvaluateRule(rule.Operator, rowData[colIdx], rule.Value))
//                {
//                    if (rule.BackColor != Color.Empty) backColor = rule.BackColor;
//                    if (rule.ForeColor != Color.Empty) foreColor = rule.ForeColor;
//                }
//            }

//            if (backColor != Color.Transparent)
//            {
//                using (var bgBrush = new SolidBrush(backColor)) g.FillRectangle(bgBrush, rowRect);
//            }

//            using (SolidBrush textBrush = new SolidBrush(foreColor))
//            {
//                for (int i = 0; i < _columns.Count; i++)
//                {
//                    if (!_columns[i].Visible) continue;
//                    float safeColWidth = Math.Max(1, _columns[i].Width - 24);
//                    RectangleF cellRect = new RectangleF(colX + 12, rowRect.Y, safeColWidth, rowRect.Height);

//                    if (cellRect.Right > rowRect.Left && cellRect.Left < rowRect.Right)
//                    {
//                        string val = rowData.Length > i ? rowData[i] : "";

//                        if (_columns[i].ColType == ColumnType.DataBar && double.TryParse(val, out double barVal))
//                        {
//                            double pct = (barVal - _columns[i].MinValue) / Math.Max(1, _columns[i].MaxValue - _columns[i].MinValue);
//                            pct = Math.Max(0, Math.Min(1, pct));
//                            int barWidth = (int)(safeColWidth * pct);
//                            using (var dataBarBrush = new LinearGradientBrush(cellRect, Color.FromArgb(100, GetAccentColor()), Color.FromArgb(255, GetAccentColor()), LinearGradientMode.Horizontal))
//                            {
//                                g.FillRectangle(dataBarBrush, new RectangleF(cellRect.X, cellRect.Y + 4, barWidth, cellRect.Height - 8));
//                            }
//                            g.DrawString(val, _cellFont, textBrush, cellRect, sf);
//                        }
//                        else if (_columns[i].ColType == ColumnType.Sparkline && !string.IsNullOrWhiteSpace(val))
//                        {
//                            var parts = val.Split(',');
//                            var sparkData = parts.Select(p => double.TryParse(p, out double d) ? d : 0).ToArray();
//                            if (sparkData.Length > 1)
//                            {
//                                double min = sparkData.Min();
//                                double max = sparkData.Max();
//                                float stepX = safeColWidth / (sparkData.Length - 1);
//                                using (var sparkPen = new Pen(GetAccentColor(), 1.5f))
//                                {
//                                    PointF[] points = new PointF[sparkData.Length];
//                                    for (int p = 0; p < sparkData.Length; p++)
//                                    {
//                                        float px = cellRect.X + (p * stepX);
//                                        float py = cellRect.Y + cellRect.Height - (float)((sparkData[p] - min) / Math.Max(0.1, max - min)) * (cellRect.Height - 10) - 5;
//                                        points[p] = new PointF(px, py);
//                                    }
//                                    g.DrawLines(sparkPen, points);
//                                }
//                            }
//                        }
//                        else
//                        {
//                            if (!string.IsNullOrEmpty(_searchQuery) && val.IndexOf(_searchQuery, StringComparison.OrdinalIgnoreCase) >= 0)
//                            {
//                                string lowerVal = val.ToLower();
//                                string lowerQuery = _searchQuery.ToLower();
//                                int idx = lowerVal.IndexOf(lowerQuery);
//                                using (Font highlightFont = new Font(_cellFont, FontStyle.Bold))
//                                using (SolidBrush highlightBrush = new SolidBrush(GetAccentColor()))
//                                {
//                                    string before = val.Substring(0, idx);
//                                    string match = val.Substring(idx, _searchQuery.Length);
//                                    string after = val.Substring(idx + _searchQuery.Length);
//                                    g.DrawString(before, _cellFont, textBrush, cellRect, sf);
//                                    SizeF beforeSize = g.MeasureString(before, _cellFont);
//                                    RectangleF matchRect = new RectangleF(cellRect.X + beforeSize.Width, cellRect.Y, Math.Max(1, cellRect.Width - beforeSize.Width), cellRect.Height);
//                                    g.DrawString(match, highlightFont, highlightBrush, matchRect, sf);
//                                    SizeF matchSize = g.MeasureString(match, highlightFont);
//                                    RectangleF afterRect = new RectangleF(matchRect.X + matchSize.Width, cellRect.Y, Math.Max(1, cellRect.Width - (beforeSize.Width + matchSize.Width)), cellRect.Height);
//                                    g.DrawString(after, _cellFont, textBrush, afterRect, sf);
//                                }
//                            }
//                            else g.DrawString(val, _cellFont, textBrush, cellRect, sf);
//                        }
//                    }
//                    colX += (int)_columns[i].Width;
//                }
//            }

//            if (_frozenColumnCount > 0 && _hScrollOffset > 0)
//            {
//                float frozenWidth = _columns.Take(_frozenColumnCount).Where(c => c.Visible).Sum(c => c.Width);
//                Rectangle frozenRect = new Rectangle(rowRect.X, rowRect.Y, (int)frozenWidth, rowRect.Height);

//                using (var frozenBg = new SolidBrush(backColor != Color.Transparent ? backColor : GetBackgroundColor()))
//                using (var frozenLine = new Pen(GetHeaderSeparatorColor(), 2))
//                {
//                    g.FillRectangle(frozenBg, frozenRect);
//                    g.DrawLine(frozenLine, frozenRect.Right, frozenRect.Top, frozenRect.Right, frozenRect.Bottom);

//                    int fColX = rowRect.X;
//                    using (SolidBrush textBrush = new SolidBrush(foreColor))
//                    {
//                        for (int i = 0; i < _frozenColumnCount; i++)
//                        {
//                            if (!_columns[i].Visible) continue;
//                            float safeColWidth = Math.Max(1, _columns[i].Width - 24);
//                            RectangleF cellRect = new RectangleF(fColX + 12, rowRect.Y, safeColWidth, rowRect.Height);
//                            string val = rowData.Length > i ? rowData[i] : "";

//                            if (_columns[i].ColType == ColumnType.DataBar && double.TryParse(val, out double barVal))
//                            {
//                                double pct = (barVal - _columns[i].MinValue) / Math.Max(1, _columns[i].MaxValue - _columns[i].MinValue);
//                                pct = Math.Max(0, Math.Min(1, pct));
//                                int barWidth = (int)(safeColWidth * pct);
//                                using (var dataBarBrush = new LinearGradientBrush(cellRect, Color.FromArgb(100, GetAccentColor()), Color.FromArgb(255, GetAccentColor()), LinearGradientMode.Horizontal))
//                                {
//                                    g.FillRectangle(dataBarBrush, new RectangleF(cellRect.X, cellRect.Y + 4, barWidth, cellRect.Height - 8));
//                                }
//                                g.DrawString(val, _cellFont, textBrush, cellRect, sf);
//                            }
//                            else if (_columns[i].ColType == ColumnType.Sparkline && !string.IsNullOrWhiteSpace(val))
//                            {
//                                var parts = val.Split(',');
//                                var sparkData = parts.Select(p => double.TryParse(p, out double d) ? d : 0).ToArray();
//                                if (sparkData.Length > 1)
//                                {
//                                    double min = sparkData.Min();
//                                    double max = sparkData.Max();
//                                    float stepX = safeColWidth / (sparkData.Length - 1);
//                                    using (var sparkPen = new Pen(GetAccentColor(), 1.5f))
//                                    {
//                                        PointF[] points = new PointF[sparkData.Length];
//                                        for (int p = 0; p < sparkData.Length; p++)
//                                        {
//                                            float px = cellRect.X + (p * stepX);
//                                            float py = cellRect.Y + cellRect.Height - (float)((sparkData[p] - min) / Math.Max(0.1, max - min)) * (cellRect.Height - 10) - 5;
//                                            points[p] = new PointF(px, py);
//                                        }
//                                        g.DrawLines(sparkPen, points);
//                                    }
//                                }
//                            }
//                            else
//                            {
//                                g.DrawString(val, _cellFont, textBrush, cellRect, sf);
//                            }
//                            fColX += (int)_columns[i].Width;
//                        }
//                    }
//                }
//            }
//        }

//        private void DrawGhostRowContent(Graphics g, Rectangle rowRect, StringFormat sf)
//        {
//            int colX = rowRect.X - _hScrollOffset;
//            using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(100, GetForegroundColor())))
//            using (Font italicFont = new Font(_cellFont, FontStyle.Italic))
//            {
//                for (int i = 0; i < _columns.Count; i++)
//                {
//                    if (!_columns[i].Visible) continue;
//                    float safeColWidth = Math.Max(1, _columns[i].Width - 24);
//                    RectangleF cellRect = new RectangleF(colX + 12, rowRect.Y, safeColWidth, rowRect.Height);
//                    if (cellRect.Right > rowRect.Left && cellRect.Left < rowRect.Right)
//                    {
//                        g.DrawString("Enter " + _columns[i].Name + "...", italicFont, textBrush, cellRect, sf);
//                    }
//                    colX += (int)_columns[i].Width;
//                }
//            }
//        }

//        private void DrawPaginationFooter(Graphics g)
//        {
//            Rectangle footerRect = new Rectangle(_contentBounds.X, _contentBounds.Bottom + _footerHeight + 4, _contentBounds.Width, _paginationHeight - 4);
//            using (var bgBrush = new SolidBrush(Color.FromArgb(10, GetForegroundColor())))
//            using (var textBrush = new SolidBrush(GetForegroundColor()))
//            using (var sf = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Center })
//            {
//                g.FillPath(bgBrush, GetRoundedPath(footerRect, 4));

//                string pageText = $"Page {_currentPage} of {TotalPages}   ({_filteredRows.Count} total rows)";
//                g.DrawString(pageText, _cellFont, textBrush, footerRect, sf);

//                _btnPrevPage = new Rectangle(footerRect.Right - 100, footerRect.Y + 5, 40, footerRect.Height - 10);
//                _btnNextPage = new Rectangle(footerRect.Right - 50, footerRect.Y + 5, 40, footerRect.Height - 10);

//                using (var btnBrush = new SolidBrush(GetAccentColor()))
//                using (var btnTextBrush = new SolidBrush(Color.White))
//                {
//                    if (_currentPage > 1) { g.FillPath(btnBrush, GetRoundedPath(_btnPrevPage, 4)); g.DrawString("<", _headerFont, btnTextBrush, _btnPrevPage, sf); }
//                    if (_currentPage < TotalPages) { g.FillPath(btnBrush, GetRoundedPath(_btnNextPage, 4)); g.DrawString(">", _headerFont, btnTextBrush, _btnNextPage, sf); }
//                }
//            }
//        }

//        private void DrawFooterSummaries(Graphics g)
//        {
//            Rectangle footerRect = new Rectangle(_contentBounds.X, _contentBounds.Bottom + 4, _contentBounds.Width, _footerHeight);
//            int colX = footerRect.X - _hScrollOffset;
//            using (var bgBrush = new SolidBrush(Color.FromArgb(_themeMode == ThemeMode.Light ? 240 : 30, GetBackgroundColor())))
//            using (var pen = new Pen(GetHeaderSeparatorColor(), 1))
//            using (var textBrush = new SolidBrush(GetForegroundColor()))
//            using (var boldFont = new Font(_cellFont, FontStyle.Bold))
//            using (var sf = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Near })
//            {
//                g.FillPath(bgBrush, GetRoundedPath(footerRect, 4));
//                g.DrawLine(pen, footerRect.Left, footerRect.Top, footerRect.Right, footerRect.Top);
//                for (int i = 0; i < _columns.Count; i++)
//                {
//                    if (!_columns[i].Visible) continue;
//                    RectangleF cellRect = new RectangleF(colX + 12, footerRect.Y, Math.Max(1, _columns[i].Width - 24), footerRect.Height);
//                    if (cellRect.Right > footerRect.Left && cellRect.Left < footerRect.Right)
//                    {
//                        var summary = _summaries.FirstOrDefault(s => s.ColumnName == _columns[i].Name);
//                        if (summary != null && summary.SummaryType != SummaryType.None)
//                        {
//                            string val = CalculateSummary(summary, i);
//                            g.DrawString(val, boldFont, textBrush, cellRect, sf);
//                        }
//                    }
//                    colX += (int)_columns[i].Width;
//                }
//            }
//        }

//        private string CalculateSummary(ColumnSummary summary, int colIndex)
//        {
//            if (_virtualMode) return "N/A";
//            var values = _filteredRows.Select(r => r.Length > colIndex ? r[colIndex] : null).Where(v => v != null).ToList();
//            if (values.Count == 0) return "";
//            var nums = new List<double>(); foreach (var v in values) if (double.TryParse(v, out double d)) nums.Add(d);
//            if (summary.SummaryType == SummaryType.Count) return values.Count.ToString();
//            if (nums.Count > 0) { switch (summary.SummaryType) { case SummaryType.Sum: return nums.Sum().ToString("N2"); case SummaryType.Avg: return nums.Average().ToString("N2"); case SummaryType.Min: return nums.Min().ToString("N2"); case SummaryType.Max: return nums.Max().ToString("N2"); } }
//            return "";
//        }

//        private void DrawOuterBorder(Graphics g)
//        {
//            using (GraphicsPath path = GetRoundedPath(ClientRectangle, 8))
//            {
//                switch (_controlStyle)
//                {
//                    case DataGridStyle.DashboardPremium: using (var borderPen = new Pen(Color.FromArgb(_themeMode == ThemeMode.Light ? 20 : 40, GetForegroundColor()), 1)) g.DrawPath(borderPen, path); break;
//                    case DataGridStyle.MaterialFlat: break;
//                    case DataGridStyle.SoftNeumorphic: using (var lightPen = new Pen(GetNeumorphicLightColor(), 2)) using (var darkPen = new Pen(GetNeumorphicDarkColor(), 2)) { g.DrawPath(lightPen, path); g.TranslateTransform(1, 1); g.DrawPath(darkPen, path); g.ResetTransform(); } break;
//                    case DataGridStyle.CyberpunkIndustrial: using (var glowPen = new Pen(Color.FromArgb(40, GetAccentColor()), 4)) using (var corePen = new Pen(Color.FromArgb(255, GetAccentColor()), 1)) { g.DrawPath(glowPen, path); g.DrawPath(corePen, path); } break;
//                }
//            }
//        }

//        private void DrawScrollbar(Graphics g)
//        {
//            if (_scrollThumbBounds == Rectangle.Empty) return;
//            using (GraphicsPath thumbPath = GetRoundedPath(_scrollThumbBounds, 3))
//            using (var thumbBrush = new SolidBrush(Color.FromArgb(180, GetAccentColor()))) g.FillPath(thumbBrush, thumbPath);
//        }

//        private void DrawHScrollbar(Graphics g)
//        {
//            if (_hScrollThumbBounds == Rectangle.Empty) return;
//            using (GraphicsPath thumbPath = GetRoundedPath(_hScrollThumbBounds, 3))
//            using (var thumbBrush = new SolidBrush(Color.FromArgb(180, GetAccentColor()))) g.FillPath(thumbBrush, thumbPath);
//        }
//        #endregion

//        #region COLORS
//        private Color GetBackgroundColor() { switch (_controlStyle) { case DataGridStyle.DashboardPremium: return _themeMode == ThemeMode.Light ? Color.FromArgb(248, 250, 252) : Color.FromArgb(22, 22, 26); case DataGridStyle.FluentGlass: return _themeMode == ThemeMode.Light ? Color.FromArgb(243, 244, 246) : Color.FromArgb(28, 28, 32); case DataGridStyle.MaterialFlat: return _themeMode == ThemeMode.Light ? Color.FromArgb(255, 255, 255) : Color.FromArgb(18, 18, 18); case DataGridStyle.SoftNeumorphic: return _themeMode == ThemeMode.Light ? Color.FromArgb(224, 229, 236) : Color.FromArgb(32, 38, 48); case DataGridStyle.CyberpunkIndustrial: return Color.FromArgb(12, 12, 14); default: return Color.White; } }
//        private SolidBrush GetBackgroundBrush() => new SolidBrush(GetBackgroundColor());
//        private Color GetForegroundColor() { switch (_controlStyle) { case DataGridStyle.CyberpunkIndustrial: return Color.FromArgb(230, 240, 255); case DataGridStyle.SoftNeumorphic: return _themeMode == ThemeMode.Light ? Color.FromArgb(50, 60, 70) : Color.FromArgb(220, 230, 240); default: return _themeMode == ThemeMode.Light ? Color.FromArgb(30, 30, 30) : Color.FromArgb(240, 240, 240); } }
//        private Color GetHeaderTextColor() { switch (_controlStyle) { case DataGridStyle.CyberpunkIndustrial: return GetAccentColor(); default: return _themeMode == ThemeMode.Light ? Color.FromArgb(100, 110, 120) : Color.FromArgb(160, 160, 160); } }
//        private Color GetHeaderSeparatorColor() => _themeMode == ThemeMode.Light ? Color.FromArgb(220, 220, 220) : Color.FromArgb(40, 40, 40);
//        private Color GetAccentColor() { switch (_controlStyle) { case DataGridStyle.DashboardPremium: return Color.FromArgb(0, 120, 212); case DataGridStyle.FluentGlass: return Color.FromArgb(0, 180, 255); case DataGridStyle.MaterialFlat: return Color.FromArgb(98, 0, 238); case DataGridStyle.SoftNeumorphic: return Color.FromArgb(255, 87, 51); case DataGridStyle.CyberpunkIndustrial: return Color.FromArgb(0, 255, 204); default: return Color.Blue; } }
//        private Color GetNeumorphicLightColor() => _themeMode == ThemeMode.Light ? Color.FromArgb(255, 255, 255) : Color.FromArgb(48, 54, 64);
//        private Color GetNeumorphicDarkColor() => _themeMode == ThemeMode.Light ? Color.FromArgb(163, 177, 198) : Color.FromArgb(12, 18, 24);
//        #endregion

//        #region HELPERS
//        private GraphicsPath GetRoundedPath(Rectangle rect, int radius) { GraphicsPath path = new GraphicsPath(); if (rect.Width <= 0 || rect.Height <= 0) return path; int r = Math.Max(0, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2)); if (r <= 0) { path.AddRectangle(rect); return path; } path.AddArc(rect.X, rect.Y, r * 2, r * 2, 180, 90); path.AddArc(rect.Right - r * 2, rect.Y, r * 2, r * 2, 270, 90); path.AddArc(rect.Right - r * 2, rect.Bottom - r * 2, r * 2, r * 2, 0, 90); path.AddArc(rect.X, rect.Bottom - r * 2, r * 2, r * 2, 90, 90); path.CloseFigure(); return path; }

//        private bool EvaluateRule(string op, string cellVal, string targetVal)
//        {
//            if (string.IsNullOrEmpty(cellVal) || string.IsNullOrEmpty(targetVal)) return false;
//            if (double.TryParse(cellVal, out double c) && double.TryParse(targetVal, out double t))
//            {
//                switch (op) { case ">": return c > t; case "<": return c < t; case "==": return c == t; case "!=": return c != t; case ">=": return c >= t; case "<=": return c <= t; }
//            }
//            else { switch (op) { case "==": return cellVal == targetVal; case "!=": return cellVal != targetVal; } }
//            return false;
//        }
//        #endregion

//        #region EXPORT & LAYOUT PERSISTENCE
//        public void ShowExportDialog(DataFormat presetFormat = DataFormat.CSV)
//        {
//            using (var sfd = new SaveFileDialog())
//            {
//                sfd.Filter = "CSV (*.csv)|*.csv|JSON (*.json)|*.json|XML (*.xml)|*.xml|PDF (*.pdf)|*.pdf";
//                sfd.FilterIndex = presetFormat == DataFormat.JSON ? 2 : presetFormat == DataFormat.XML ? 3 : presetFormat == DataFormat.PDF ? 4 : 1;

//                if (sfd.ShowDialog() == DialogResult.OK)
//                {
//                    DataFormat format; switch (sfd.FilterIndex) { case 2: format = DataFormat.JSON; break; case 3: format = DataFormat.XML; break; case 4: format = DataFormat.PDF; break; default: format = DataFormat.CSV; break; }
//                    ExportData(sfd.FileName, format);
//                }
//            }
//        }

//        public void ExportData(string filePath, DataFormat format) { try { if (format == DataFormat.CSV) ExportCSV(filePath); else if (format == DataFormat.JSON) ExportJSON(filePath); else if (format == DataFormat.XML) ExportXML(filePath); else if (format == DataFormat.PDF) ExportPDF(filePath); MessageBox.Show("Export successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); } catch (Exception ex) { MessageBox.Show($"Export failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); } }
//        private void ExportCSV(string filePath) { var sb = new StringBuilder(); sb.AppendLine(string.Join(",", _columns.Select(c => c.Name))); foreach (var row in _filteredRows) sb.AppendLine(string.Join(",", row)); File.WriteAllText(filePath, sb.ToString()); }
//        private void ExportJSON(string filePath) { var sb = new StringBuilder(); sb.Append("{\"headers\":["); sb.Append(string.Join(",", _columns.Select(c => $"\"{c.Name}\""))); sb.Append("],\"rows\":["); for (int i = 0; i < _filteredRows.Count; i++) { sb.Append("[" + string.Join(",", _filteredRows[i].Select(c => $"\"{c.Replace("\\", "\\\\").Replace("\"", "\\\"")}\"")) + "]"); if (i < _filteredRows.Count - 1) sb.Append(","); } sb.Append("]}"); File.WriteAllText(filePath, sb.ToString()); }
//        private void ExportXML(string filePath) { var doc = new XDocument(new XElement("GridData")); var headersEl = new XElement("Headers"); foreach (var c in _columns) headersEl.Add(new XElement("Header", c.Name)); doc.Root.Add(headersEl); var rowsEl = new XElement("Rows"); foreach (var row in _filteredRows) { var rowEl = new XElement("Row"); foreach (var cell in row) rowEl.Add(new XElement("Cell", cell)); rowsEl.Add(rowEl); } doc.Root.Add(rowsEl); doc.Save(filePath); }
//        private void ExportPDF(string filePath) { using (var stream = new FileStream(filePath, FileMode.Create)) using (var writer = new StreamWriter(stream)) { writer.Write("%PDF-1.4\n1 0 obj<</Type/Catalog/Pages 2 0 R>>endobj\n2 0 obj<</Type/Pages/Kids[3 0 R]/Count 1>>endobj\n3 0 obj<</Type/Page/Parent 2 0 R/MediaBox[0 0 612 792]/Contents 4 0 R/Resources<</Font<</F1 5 0 R>>>>>>endobj\n"); var content = new StringBuilder(); content.Append("BT /F1 12 Tf 50 750 Td 14 TL\n"); content.Append(string.Join("    ", _columns.Select(c => c.Name)) + " Tj T*\n"); foreach (var row in _filteredRows) content.Append(string.Join("    ", row) + " Tj T*\n"); content.Append("ET\n"); string contentStr = content.ToString(); writer.Write($"4 0 obj<</Length {contentStr.Length}>>stream\n{contentStr}endstream endobj\n5 0 obj<</Type/Font/Subtype/Type1/BaseFont/Helvetica>>endobj\nxref\n0 6\n0000000000 65535 f \n0000000009 00000 n \n0000000058 00000 n \n0000000115 00000 n \n0000000266 00000 n \n0000000356 00000 n \ntrailer<</Size 6/Root 1 0 R>>\nstartxref\n406\n%%EOF"); } }
//        #endregion

//        #region KEYBOARD, MOUSE, UNDO & CLIPBOARD
//        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
//        {
//            if (keyData == (Keys.Control | Keys.C)) { CopyToClipboard(); return true; }
//            if (keyData == (Keys.Control | Keys.V)) { PasteFromClipboard(); return true; }
//            if (keyData == (Keys.Control | Keys.Z)) { Undo(); return true; }
//            if (keyData == (Keys.Control | Keys.Y)) { Redo(); return true; }

//            if (keyData == Keys.Down) { _selectedRowIndex = Math.Min(GetTotalRowCount() - 1, _selectedRowIndex + 1); ScrollToRow(_selectedRowIndex); Invalidate(); return true; }
//            if (keyData == Keys.Up) { _selectedRowIndex = Math.Max(0, _selectedRowIndex - 1); ScrollToRow(_selectedRowIndex); Invalidate(); return true; }
//            if (keyData == Keys.Right) { _hScrollOffset += 50; ClampHScroll(); Invalidate(); return true; }
//            if (keyData == Keys.Left) { _hScrollOffset -= 50; ClampHScroll(); Invalidate(); return true; }
//            if (keyData == Keys.Enter) { ToggleRowDetails(_selectedRowIndex); return true; }

//            return base.ProcessCmdKey(ref msg, keyData);
//        }

//        private void ScrollToRow(int rowIndex)
//        {
//            int visibleHeight = _contentBounds.Height - _headerHeight - _bandHeight;
//            if (rowIndex * _rowHeight < _scrollOffset) _scrollOffset = rowIndex * _rowHeight;
//            else if ((rowIndex + 1) * _rowHeight > _scrollOffset + visibleHeight) _scrollOffset = (rowIndex + 1) * _rowHeight - visibleHeight;
//            ClampScroll();
//        }

//        private void CopyToClipboard()
//        {
//            if (_selectedRowIndex < 0 || _selectedRowIndex >= _pagedRows.Count) return;
//            var row = _pagedRows[_selectedRowIndex];
//            string data = string.Join("\t", row);
//            try { Clipboard.SetText(data); } catch { }
//        }

//        private void PasteFromClipboard()
//        {
//            if (_selectedRowIndex < 0 || !Clipboard.ContainsText()) return;
//            string[] lines = Clipboard.GetText().Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
//            for (int i = 0; i < lines.Length; i++)
//            {
//                int targetRow = _selectedRowIndex + i;
//                if (targetRow >= _pagedRows.Count) break;
//                string[] cells = lines[i].Split('\t');
//                for (int c = 0; c < cells.Length && c < _columns.Count; c++)
//                {
//                    string oldVal = _pagedRows[targetRow].Length > c ? _pagedRows[targetRow][c] : "";
//                    string newVal = cells[c];
//                    _pagedRows[targetRow][c] = newVal;
//                    _undoStack.Push(new UndoState { Row = targetRow, Col = c, OldValue = oldVal, NewValue = newVal });
//                    _redoStack.Clear();
//                    _dirtyRows.Add(targetRow);
//                }
//            }
//            Invalidate();
//        }

//        public void Undo()
//        {
//            if (_undoStack.Count == 0) return;
//            var state = _undoStack.Pop();
//            if (_pagedRows.Count > state.Row && _pagedRows[state.Row].Length > state.Col)
//            {
//                _pagedRows[state.Row][state.Col] = state.OldValue;
//                _redoStack.Push(state);
//                _dirtyRows.Add(state.Row);
//                Invalidate();
//            }
//        }

//        public void Redo()
//        {
//            if (_redoStack.Count == 0) return;
//            var state = _redoStack.Pop();
//            if (_pagedRows.Count > state.Row && _pagedRows[state.Row].Length > state.Col)
//            {
//                _pagedRows[state.Row][state.Col] = state.NewValue;
//                _undoStack.Push(state);
//                _dirtyRows.Add(state.Row);
//                Invalidate();
//            }
//        }

//        protected override void OnMouseMove(MouseEventArgs e)
//        {
//            base.OnMouseMove(e);
//            if (_isScrolling) { UpdateScrollPosition(e.Y); return; }
//            if (_isHScrolling) { UpdateHScrollPosition(e.X); return; }

//            if (_resizingColIndex >= 0 && e.Button == MouseButtons.Left)
//            {
//                float diff = e.X - (_contentBounds.X + _columns.Take(_resizingColIndex).Sum(c => c.Visible ? c.Width : 0)) - _initialColWidth;
//                _columns[_resizingColIndex].Width = Math.Max(20, _initialColWidth + diff);
//                Invalidate();
//                return;
//            }

//            int resizeIdx = GetResizeIndex(e.Location);
//            Cursor = resizeIdx >= 0 ? Cursors.SizeWE : Cursors.Default;

//            int newHoveredRow = GetRowAtPosition(e.Location);
//            int newHoveredCol = GetColIndexAtPosition(e.Location);
//            if (newHoveredRow != _hoveredRowIndex || newHoveredCol != _hoveredColIndex)
//            {
//                _hoveredRowIndex = newHoveredRow;
//                _hoveredColIndex = newHoveredCol;
//                _currentState = newHoveredRow != -1 ? ControlState.Hover : ControlState.Normal;
//                Invalidate();
//            }
//        }

//        private int GetResizeIndex(Point p)
//        {
//            if (p.Y < _contentBounds.Y + _headerHeight + _bandHeight && p.Y > _contentBounds.Y + _bandHeight)
//            {
//                int colX = _contentBounds.X - _hScrollOffset;
//                for (int i = 0; i < _columns.Count; i++)
//                {
//                    if (!_columns[i].Visible) continue;
//                    if (p.X >= colX + _columns[i].Width - 5 && p.X <= colX + _columns[i].Width + 5) return i;
//                    colX += (int)_columns[i].Width;
//                }
//            }
//            return -1;
//        }

//        protected override void OnMouseDown(MouseEventArgs e)
//        {
//            base.OnMouseDown(e);
//            Focus();

//            if (_allowPagination)
//            {
//                if (_btnPrevPage.Contains(e.Location) && _currentPage > 1) { CurrentPage--; return; }
//                if (_btnNextPage.Contains(e.Location) && _currentPage < TotalPages) { CurrentPage++; return; }
//            }

//            int resizeIdx = GetResizeIndex(e.Location);
//            if (resizeIdx >= 0)
//            {
//                _resizingColIndex = resizeIdx;
//                _initialColWidth = _columns[resizeIdx].Width;
//                return;
//            }

//            if (e.Button == MouseButtons.Right && EnableDataContextMenu)
//            {
//                _menuCol = GetColIndexAtPosition(e.Location);
//                _menuRow = GetRowAtPosition(e.Location);

//                if (IsOnHeader(e.Location)) { _headerMenu.Show(this, e.Location); }
//                else
//                {
//                    if (_menuRow != -1) _selectedRowIndex = _menuRow;
//                    _cellMenu.Show(this, e.Location);
//                }
//                Invalidate();
//                return;
//            }

//            if (_scrollThumbBounds.Contains(e.Location) && _scrollThumbBounds != Rectangle.Empty)
//            {
//                _isScrolling = true; Cursor = Cursors.SizeNS; _currentState = ControlState.Pressed; Invalidate(); return;
//            }

//            if (_hScrollThumbBounds.Contains(e.Location) && _hScrollThumbBounds != Rectangle.Empty)
//            {
//                _isHScrolling = true; Cursor = Cursors.SizeWE; _currentState = ControlState.Pressed; Invalidate(); return;
//            }

//            int clickedRow = GetRowAtPosition(e.Location);
//            if (clickedRow != -1)
//            {
//                if (_enableGhostRow && !_allowPagination && clickedRow == GetTotalRowCount() - 1)
//                {
//                    _filteredRows.Add(new string[_columns.Count]);
//                    _rows.Add(new string[_columns.Count]);
//                    _selectedRowIndex = clickedRow;
//                }
//                else _selectedRowIndex = clickedRow;
//                _currentState = ControlState.Pressed; Invalidate();
//            }
//        }

//        protected override void OnMouseUp(MouseEventArgs e)
//        {
//            base.OnMouseUp(e);
//            _isScrolling = false; _isHScrolling = false; _resizingColIndex = -1; Cursor = Cursors.Default;
//            _currentState = _hoveredRowIndex != -1 ? ControlState.Hover : ControlState.Normal;
//            Invalidate();
//        }

//        protected override void OnMouseLeave(EventArgs e)
//        {
//            base.OnMouseLeave(e);
//            _hoveredRowIndex = -1; _hoveredColIndex = -1; _currentState = ControlState.Normal; Cursor = Cursors.Default; Invalidate();
//        }

//        protected override void OnMouseWheel(MouseEventArgs e)
//        {
//            base.OnMouseWheel(e);
//            if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
//            {
//                _hScrollOffset += (e.Delta > 0 ? 50 : -50);
//                ClampHScroll();
//            }
//            else
//            {
//                _kineticVelocity += e.Delta / 4f;
//                if (!_kineticTimer.Enabled) _kineticTimer.Start();
//            }
//        }

//        private void ClampScroll()
//        {
//            int visibleHeight = _contentBounds.Height - _headerHeight - _bandHeight;
//            int totalContentHeight = GetTotalRowCount() * _rowHeight;
//            int maxScroll = Math.Max(0, totalContentHeight - visibleHeight);
//            _scrollOffset = Math.Max(0, Math.Min(_scrollOffset, maxScroll));
//        }

//        private void ClampHScroll()
//        {
//            float totalColWidth = _columns.Where(c => c.Visible).Sum(c => c.Width);
//            int maxScroll = Math.Max(0, (int)(totalColWidth - _contentBounds.Width));
//            _hScrollOffset = Math.Max(0, Math.Min(_hScrollOffset, maxScroll));
//            Invalidate();
//        }

//        private bool IsOnHeader(Point p) { Rectangle headerRect = new Rectangle(_contentBounds.X, _contentBounds.Y + _bandHeight, _contentBounds.Width, _headerHeight); return headerRect.Contains(p); }
//        private int GetColIndexAtPosition(Point p) { int colX = _contentBounds.X - _hScrollOffset; for (int i = 0; i < _columns.Count; i++) { if (!_columns[i].Visible) continue; if (p.X >= colX && p.X < colX + _columns[i].Width) return i; colX += (int)_columns[i].Width; } return -1; }
//        private int GetRowAtPosition(Point p) { if (!_contentBounds.Contains(p)) return -1; int relativeY = p.Y - (_contentBounds.Y + _headerHeight + _bandHeight) + _scrollOffset; if (relativeY < 0) return -1; int rowIndex = relativeY / _rowHeight; if (rowIndex >= 0 && rowIndex < GetTotalRowCount()) return rowIndex; return -1; }
//        private void UpdateScrollPosition(int mouseY) { int visibleHeight = _contentBounds.Height - _headerHeight - _bandHeight; int totalContentHeight = GetTotalRowCount() * _rowHeight; int maxScroll = totalContentHeight - visibleHeight; if (maxScroll <= 0) return; int thumbHeight = _scrollThumbBounds.Height; int trackHeight = _scrollTrackBounds.Height - thumbHeight; int relativeMouseY = mouseY - _scrollTrackBounds.Y - (thumbHeight / 2); relativeMouseY = Math.Max(0, Math.Min(relativeMouseY, trackHeight)); float scrollRatio = (float)relativeMouseY / Math.Max(1, trackHeight); _scrollOffset = (int)(scrollRatio * maxScroll); Invalidate(); }
//        private void UpdateHScrollPosition(int mouseX) { float totalColWidth = _columns.Where(c => c.Visible).Sum(c => c.Width); int maxScroll = (int)(totalColWidth - _contentBounds.Width); if (maxScroll <= 0) return; int thumbWidth = _hScrollThumbBounds.Width; int trackWidth = _hScrollTrackBounds.Width - thumbWidth; int relativeMouseX = mouseX - _hScrollTrackBounds.X - (thumbWidth / 2); relativeMouseX = Math.Max(0, Math.Min(relativeMouseX, trackWidth)); float scrollRatio = (float)relativeMouseX / Math.Max(1, trackWidth); _hScrollOffset = (int)(scrollRatio * maxScroll); Invalidate(); }

//        protected override void Dispose(bool disposing) { if (disposing) { _headerFont?.Dispose(); _cellFont?.Dispose(); _headerMenu?.Dispose(); _cellMenu?.Dispose(); _kineticTimer?.Dispose(); } base.Dispose(disposing); }
//        #endregion
//    }
//}






//using GRIT.UI.Controls.WinForms.DataGrid.Enums;
//using GRIT.UI.Controls.WinForms.DataGrid.Models;
//using System;
//using System.Collections;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.ComponentModel.DataAnnotations;
//using System.Data;
//using System.Diagnostics;
//using System.Diagnostics.CodeAnalysis;
//using System.Drawing;
//using System.Drawing.Drawing2D;
//using System.Drawing.Text;
//using System.IO;
//using System.Linq;
//using System.Reflection;
//using System.Text;
//using System.Text.RegularExpressions;
//using System.Threading.Tasks;
//using System.Windows.Forms;
//using System.Xml.Linq;

//using MethodInvoker = System.Windows.Forms.MethodInvoker;

//namespace GRIT.UI.Controls.WinForms.DataGrid
//{
//    [DebuggerStepThrough]
//    [ToolboxItem(true)]
//    [DefaultProperty("DataSource")]
//    [Description("A highly customized, hardware-accelerated DataGridView replacement with Pagination.")]
//    public partial class ModernDataGridView : Control
//    {
//        #region INTERNAL STRUCTS
//        private struct UndoState { public int Row; public int Col; public string OldValue; public string NewValue; }
//        #endregion

//        #region FIELDS
//        private ThemeMode _themeMode = ThemeMode.Light;
//        private DataGridStyle _controlStyle = DataGridStyle.DashboardPremium;
//        private ControlState _currentState = ControlState.Normal;

//        private List<ColumnInfo> _columns = new List<ColumnInfo>();
//        private List<string[]> _rows = new List<string[]>();
//        private List<string[]> _filteredRows = new List<string[]>();
//        private List<string[]> _pagedRows = new List<string[]>();

//        private HashSet<int> _dirtyRows = new HashSet<int>();
//        private HashSet<int> _expandedRows = new HashSet<int>();
//        private Stack<UndoState> _undoStack = new Stack<UndoState>();
//        private Stack<UndoState> _redoStack = new Stack<UndoState>();

//        private int _hoveredRowIndex = -1;
//        private int _hoveredColIndex = -1;
//        private int _selectedRowIndex = -1;

//        // Context Menu Locks
//        private int _menuRow = -1;
//        private int _menuCol = -1;

//        private int _scrollOffset = 0;
//        private int _hScrollOffset = 0;
//        private int _rowHeight = 42;
//        private int _headerHeight = 48;
//        private int _bandHeight = 0;
//        private int _groupPanelHeight = 0;
//        private int _footerHeight = 0;
//        private int _paginationHeight = 0;

//        private int _frozenColumnCount = 0;
//        private int _frozenRowCount = 0;

//        private Rectangle _contentBounds;
//        private Rectangle _scrollTrackBounds;
//        private Rectangle _scrollThumbBounds;
//        private Rectangle _hScrollTrackBounds;
//        private Rectangle _hScrollThumbBounds;
//        private Rectangle _btnPrevPage;
//        private Rectangle _btnNextPage;

//        private bool _isScrolling = false;
//        private bool _isHScrolling = false;
//        private int _resizingColIndex = -1;
//        private float _initialColWidth = 0;

//        private Font _headerFont;
//        private Font _cellFont;
//        private ContextMenuStrip _headerMenu;
//        private ContextMenuStrip _cellMenu;
//        private Timer _kineticTimer;
//        private float _kineticVelocity = 0;

//        private bool _virtualMode = false;
//        private int _virtualRowCount = 0;
//        private Dictionary<int, string[]> _virtualCache = new Dictionary<int, string[]>();
//        private HashSet<int> _pendingRequests = new HashSet<int>();
//        private Dictionary<Type, PropertyInfo[]> _reflectionCache = new Dictionary<Type, PropertyInfo[]>();

//        private string _searchQuery = "";
//        private List<string> _groupedColumns = new List<string>();
//        private List<Band> _bands = new List<Band>();
//        private List<FormatRule> _formatRules = new List<FormatRule>();
//        private List<ColumnSummary> _summaries = new List<ColumnSummary>();
//        private Dictionary<string, List<string>> _activeFilters = new Dictionary<string, List<string>>();

//        private object _dataSource;
//        private bool _isLoading = false;
//        private bool _debugMode = false;
//        private bool _enableGhostRow = true;

//        private bool _allowPagination = false;
//        private int _pageSize = 50;
//        private int _currentPage = 1;

//        private readonly object _dataLock = new object();
//        #endregion

//        #region EVENTS
//        public event EventHandler DataBindingComplete;
//        public event Func<int, string[]> RetrieveVirtualItem;
//        public event Func<int, int> GetRowDetailsHeight;
//        public event Action<Graphics, Rectangle, int> DrawRowDetails;
//        #endregion

//        #region PROPERTIES
//        [Browsable(false)]
//        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
//        public List<ColumnInfo> Columns { get => _columns; set { _columns = value ?? new List<ColumnInfo>(); Invalidate(); } }

//        [Category("Modern Data")]
//        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
//        public List<FormatRule> FormatRules { get => _formatRules; set { _formatRules = value ?? new List<FormatRule>(); Invalidate(); } }

//        [Category("Modern Data")]
//        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
//        public List<ColumnSummary> Summaries { get => _summaries; set { _summaries = value ?? new List<ColumnSummary>(); Invalidate(); } }

//        [Category("Modern Data")]
//        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
//        public List<Band> Bands { get => _bands; set { _bands = value ?? new List<Band>(); Invalidate(); } }

//        [Category("Modern Data")]
//        [AttributeProvider(typeof(IListSource))]
//        public object DataSource
//        {
//#if NET6_0_OR_GREATER
//            [RequiresUnreferencedCode("Data binding requires runtime reflection which may not be compatible with trimming.")]
//#endif
//            get => _dataSource;

//#if NET6_0_OR_GREATER
//            [RequiresUnreferencedCode("Data binding requires runtime reflection which may not be compatible with trimming.")]
//#endif
//            set { _dataSource = value; ProcessDataSource(); }
//        }

//        [Category("Modern Appearance")]
//        [DefaultValue(ThemeMode.Light)]
//        public ThemeMode Theme { get => _themeMode; set { _themeMode = value; Invalidate(); } }

//        [Category("Modern Appearance")]
//        [DefaultValue(DataGridStyle.DashboardPremium)]
//        public DataGridStyle Style { get => _controlStyle; set { _controlStyle = value; Invalidate(); } }

//        [Browsable(false)]
//        public List<string[]> Rows { get => _rows; set { _rows = value ?? new List<string[]>(); _filteredRows = _rows; _selectedRowIndex = -1; ApplyFiltersAndSearch(); } }

//        [Category("Modern Behavior")]
//        [DefaultValue(false)]
//        public bool AllowPagination { get => _allowPagination; set { _allowPagination = value; ApplyFiltersAndSearch(); } }

//        [Category("Modern Behavior")]
//        [DefaultValue(50)]
//        public int PageSize { get => _pageSize; set { _pageSize = Math.Max(1, value); ApplyFiltersAndSearch(); } }

//        [Browsable(false)]
//        public int CurrentPage { get => _currentPage; set { _currentPage = Math.Max(1, Math.Min(value, TotalPages)); ApplyFiltersAndSearch(); } }

//        [Browsable(false)]
//        public int TotalPages => Math.Max(1, (int)Math.Ceiling((double)_filteredRows.Count / Math.Max(1, _pageSize)));

//        [Category("Modern Behavior")]
//        [DefaultValue(false)]
//        public bool AutoRowHeight { get; set; } = false;

//        [Category("Modern Behavior")]
//        [DefaultValue(true)]
//        public bool EnableDataContextMenu { get; set; } = true;

//        [Category("Modern Behavior")]
//        [DefaultValue(true)]
//        public bool EnableGhostRow { get => _enableGhostRow; set { _enableGhostRow = value; Invalidate(); } }

//        [Category("Modern Behavior")]
//        [DefaultValue(false)]
//        public bool IsLoading { get => _isLoading; set { _isLoading = value; Invalidate(); } }

//        [Category("Modern Behavior")]
//        [DefaultValue(0)]
//        public int FrozenColumnCount { get => _frozenColumnCount; set { _frozenColumnCount = Math.Max(0, value); Invalidate(); } }

//        [Category("Modern Behavior")]
//        [DefaultValue(0)]
//        public int FrozenRowCount { get => _frozenRowCount; set { _frozenRowCount = Math.Max(0, value); Invalidate(); } }

//        [Category("Modern Data")]
//        public string SearchQuery { get => _searchQuery; set { _searchQuery = value; ApplyFiltersAndSearch(); } }
//        #endregion

//        #region CONSTRUCTOR
//        public ModernDataGridView()
//        {
//            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.SupportsTransparentBackColor, true);
//            UpdateFonts();
//            InitializeContextMenus();
//            InitializeKineticScrolling();
//            BackColor = Color.Transparent;
//            Size = new Size(800, 500);
//            AllowDrop = true;
//        }

//        private void UpdateFonts()
//        {
//            _headerFont?.Dispose(); _cellFont?.Dispose();
//            string fontName = "Segoe UI Variable Display";
//            try { using (var testFont = new Font(fontName, 9f)) { if (testFont.Name != fontName) fontName = "Segoe UI"; } _headerFont = new Font(fontName, 10f, FontStyle.Bold); _cellFont = new Font(fontName, 9.5f, FontStyle.Regular); }
//            catch { _headerFont = new Font("Segoe UI", 10f, FontStyle.Bold); _cellFont = new Font("Segoe UI", 9.5f, FontStyle.Regular); }
//        }

//        private void InitializeContextMenus()
//        {
//            _headerMenu = new ContextMenuStrip();
//            _headerMenu.Items.Add("Sort Ascending", null, (s, e) => SortColumn(true));
//            _headerMenu.Items.Add("Sort Descending", null, (s, e) => SortColumn(false));
//            _headerMenu.Items.Add("Clear Sorting", null, (s, e) => { lock (_dataLock) { _filteredRows = _rows.ToList(); } ApplyFiltersAndSearch(); });
//            _headerMenu.Items.Add(new ToolStripSeparator());
//            _headerMenu.Items.Add("Hide Column", null, (s, e) => { if (_menuCol >= 0 && _menuCol < _columns.Count) _columns[_menuCol].Visible = false; Invalidate(); });

//            _cellMenu = new ContextMenuStrip();
//            _cellMenu.Items.Add("Copy", null, (s, e) => CopyToClipboard());
//            _cellMenu.Items.Add("Paste", null, (s, e) => PasteFromClipboard());
//            _cellMenu.Items.Add(new ToolStripSeparator());
//            _cellMenu.Items.Add("Expand/Collapse Details", null, (s, e) => ToggleRowDetails(_menuRow));
//            _cellMenu.Items.Add(new ToolStripSeparator());
//            _cellMenu.Items.Add("Filter By This Value", null, (s, e) => FilterBySelection());
//            _cellMenu.Items.Add("Clear All Filters", null, (s, e) => { _activeFilters.Clear(); ApplyFiltersAndSearch(); });
//            _cellMenu.Items.Add(new ToolStripSeparator());

//            var exportMenu = new ToolStripMenuItem("Export Data");
//            exportMenu.DropDownItems.Add("To CSV...", null, (s, e) => ShowExportDialog(DataFormat.CSV));
//            exportMenu.DropDownItems.Add("To JSON...", null, (s, e) => ShowExportDialog(DataFormat.JSON));
//            exportMenu.DropDownItems.Add("To PDF...", null, (s, e) => ShowExportDialog(DataFormat.PDF));
//            _cellMenu.Items.Add(exportMenu);
//        }

//        private void InitializeKineticScrolling()
//        {
//            _kineticTimer = new Timer { Interval = 16 };
//            _kineticTimer.Tick += (s, e) => { if (Math.Abs(_kineticVelocity) < 0.1f) { _kineticTimer.Stop(); return; } _scrollOffset -= (int)_kineticVelocity; _kineticVelocity *= 0.92f; ClampScroll(); Invalidate(); };
//        }

//        private bool IsDesignerHosted { get { Control ctrl = this; while (ctrl != null) { if (ctrl.Site != null && ctrl.Site.DesignMode) return true; ctrl = ctrl.Parent; } return false; } }
//        #endregion

//        #region ASYNC DATA BINDING & FILTERING
//#if NET6_0_OR_GREATER
//        [RequiresUnreferencedCode("Uses reflection to bind data.")]
//#endif
//        private void ProcessDataSource()
//        {
//            if (IsDisposed || IsDesignerHosted) return;
//            if (_dataSource == null) { _columns.Clear(); Rows = new List<string[]>(); return; }

//            IsLoading = true;

//            Task.Run(() =>
//            {
//                try
//                {
//                    List<ColumnInfo> newCols = new List<ColumnInfo>();
//                    List<string[]> newRows = new List<string[]>();

//                    if (_dataSource is DataTable table)
//                    {
//                        foreach (DataColumn col in table.Columns) newCols.Add(new ColumnInfo { Name = col.ColumnName, Width = 150 });
//                        foreach (DataRow row in table.Rows)
//                        {
//                            var rowData = new string[table.Columns.Count];
//                            for (int i = 0; i < table.Columns.Count; i++) rowData[i] = row[i]?.ToString() ?? "";
//                            newRows.Add(rowData);
//                        }
//                    }
//                    else if (_dataSource is IEnumerable list)
//                    {
//                        object firstItem = null; foreach (var item in list) { firstItem = item; break; }
//                        if (firstItem != null)
//                        {
//                            var type = firstItem.GetType();
//                            if (!_reflectionCache.TryGetValue(type, out var props)) { props = type.GetProperties(); _reflectionCache[type] = props; }

//                            foreach (var prop in props)
//                            {
//                                var displayAttr = prop.GetCustomAttribute<DisplayAttribute>();
//                                string name = (displayAttr != null && !string.IsNullOrEmpty(displayAttr.Name)) ? displayAttr.Name : prop.Name;
//                                string format = "{0}";
//                                if (prop.PropertyType == typeof(DateTime)) format = "{0:yyyy-MM-dd}";
//                                else if (prop.PropertyType == typeof(decimal) || prop.PropertyType == typeof(double)) format = "{0:N2}";
//                                newCols.Add(new ColumnInfo { Name = name, Width = 150, Format = format, DisplayIndex = newCols.Count });
//                            }

//                            foreach (var item in list)
//                            {
//                                var rowData = new string[newCols.Count];
//                                int colIdx = 0;
//                                foreach (var prop in props)
//                                {
//                                    var val = prop.GetValue(item);
//                                    if (val is double[] arr) rowData[colIdx] = string.Join(",", arr);
//                                    else rowData[colIdx] = val == null ? "" : string.Format(newCols[colIdx].Format, val);
//                                    colIdx++;
//                                }
//                                newRows.Add(rowData);
//                            }
//                        }
//                    }

//                    lock (_dataLock)
//                    {
//                        _columns = newCols;
//                        _rows = newRows;
//                        _filteredRows = _rows.ToList();
//                    }

//                    this.BeginInvoke((MethodInvoker)delegate
//                    {
//                        _selectedRowIndex = -1;
//                        ApplyFiltersAndSearch();
//                    });
//                }
//                catch { this.BeginInvoke((MethodInvoker)delegate { IsLoading = false; }); }
//            });
//        }

//        private void ApplyFiltersAndSearch()
//        {
//            if (_virtualMode) { Invalidate(); return; }

//            IsLoading = true;

//            Task.Run(() =>
//            {
//                lock (_dataLock)
//                {
//                    var result = _rows.AsEnumerable();

//                    if (!string.IsNullOrEmpty(_searchQuery))
//                        result = result.Where(r => r != null && r.Any(c => c != null && c.IndexOf(_searchQuery, StringComparison.OrdinalIgnoreCase) >= 0));

//                    if (_activeFilters != null && _activeFilters.Count > 0)
//                    {
//                        foreach (var filter in _activeFilters)
//                        {
//                            int colIndex = _columns.FindIndex(c => c.Name == filter.Key);
//                            if (colIndex >= 0) result = result.Where(r => r != null && r.Length > colIndex && filter.Value.Contains(r[colIndex]));
//                        }
//                    }

//                    var resultList = result.ToList();
//                    _filteredRows = resultList;

//                    if (_allowPagination)
//                    {
//                        int maxPages = Math.Max(1, (int)Math.Ceiling((double)resultList.Count / Math.Max(1, _pageSize)));
//                        _currentPage = Math.Max(1, Math.Min(_currentPage, maxPages));
//                        _pagedRows = resultList.Skip((_currentPage - 1) * _pageSize).Take(_pageSize).ToList();
//                    }
//                    else
//                    {
//                        _pagedRows = resultList;
//                    }
//                }

//                this.BeginInvoke((MethodInvoker)delegate
//                {
//                    _scrollOffset = 0;
//                    IsLoading = false;
//                    Invalidate();
//                    DataBindingComplete?.Invoke(this, EventArgs.Empty); // Announce to UI that columns and data are ready
//                });
//            });
//        }

//        private void SortColumn(bool ascending)
//        {
//            if (_menuCol < 0 || _menuCol >= _columns.Count) return;
//            int colIdx = _menuCol;

//            IsLoading = true;

//            Task.Run(() =>
//            {
//                lock (_dataLock)
//                {
//                    bool isNumeric = _filteredRows.Take(20).Any(r => r.Length > colIdx && double.TryParse(r[colIdx], out _));

//                    if (isNumeric)
//                    {
//                        if (ascending) _filteredRows = _filteredRows.OrderBy(r => r.Length > colIdx && double.TryParse(r[colIdx], out double d) ? d : double.MinValue).ToList();
//                        else _filteredRows = _filteredRows.OrderByDescending(r => r.Length > colIdx && double.TryParse(r[colIdx], out double d) ? d : double.MinValue).ToList();
//                    }
//                    else
//                    {
//                        if (ascending) _filteredRows = _filteredRows.OrderBy(r => r.Length > colIdx ? r[colIdx] : "").ToList();
//                        else _filteredRows = _filteredRows.OrderByDescending(r => r.Length > colIdx ? r[colIdx] : "").ToList();
//                    }

//                    if (_allowPagination)
//                    {
//                        _currentPage = 1;
//                        _pagedRows = _filteredRows.Skip((_currentPage - 1) * _pageSize).Take(_pageSize).ToList();
//                    }
//                    else
//                    {
//                        _pagedRows = _filteredRows;
//                    }
//                }

//                this.BeginInvoke((MethodInvoker)delegate
//                {
//                    _scrollOffset = 0;
//                    IsLoading = false;
//                    Invalidate();
//                });
//            });
//        }
//        #endregion

//        #region HELPERS
//        private void FilterBySelection()
//        {
//            if (_menuRow < 0 || _menuRow >= _pagedRows.Count) return;
//            if (_menuCol < 0 || _menuCol >= _columns.Count) return;

//            string cellVal = _pagedRows[_menuRow][_menuCol];
//            string colName = _columns[_menuCol].Name;
//            _activeFilters[colName] = new List<string> { cellVal };
//            _currentPage = 1;
//            ApplyFiltersAndSearch();
//        }

//        private void EnsureVirtualRow(int rowIndex)
//        {
//            if (_virtualCache.ContainsKey(rowIndex) || _pendingRequests.Contains(rowIndex) || RetrieveVirtualItem == null) return;
//            _pendingRequests.Add(rowIndex);
//            Task.Run(() =>
//            {
//                var data = RetrieveVirtualItem(rowIndex);
//                if (data != null) lock (_virtualCache) { _virtualCache[rowIndex] = data; if (_virtualCache.Count > 1000) _virtualCache.Clear(); }
//                _pendingRequests.Remove(rowIndex);
//                this.BeginInvoke((MethodInvoker)delegate { Invalidate(); });
//            });
//        }

//        public string[] GetRowData(int rowIndex)
//        {
//            if (_virtualMode) { if (_virtualCache.TryGetValue(rowIndex, out var data)) return data; EnsureVirtualRow(rowIndex); return new string[_columns.Count]; }
//            return rowIndex >= 0 && rowIndex < _pagedRows.Count ? _pagedRows[rowIndex] : null;
//        }

//        public int GetTotalRowCount() { return _virtualMode ? _virtualRowCount : _pagedRows.Count + (_enableGhostRow && !_allowPagination ? 1 : 0); }

//        public void ToggleRowDetails(int rowIndex)
//        {
//            if (rowIndex < 0 || rowIndex >= _pagedRows.Count) return;
//            if (_expandedRows.Contains(rowIndex)) _expandedRows.Remove(rowIndex);
//            else _expandedRows.Add(rowIndex);
//            Invalidate();
//        }
//        #endregion

//        #region PAINTING & LAYOUT
//        private void CalculateLayout()
//        {
//            _bandHeight = _bands.Count > 0 ? 30 : 0;
//            _groupPanelHeight = _groupedColumns.Count > 0 ? 40 : 0;
//            _footerHeight = _summaries.Count > 0 ? 36 : 0;
//            _paginationHeight = _allowPagination ? 45 : 0;
//            _headerHeight = 48;

//            int safeWidth = Math.Max(0, Width - 24);
//            int safeHeight = Math.Max(0, Height - 24 - _groupPanelHeight - _footerHeight - _paginationHeight);
//            _contentBounds = new Rectangle(12, 12 + _groupPanelHeight, safeWidth, safeHeight);

//            float totalColWidth = _columns.Where(c => c.Visible).Sum(c => c.Width);
//            int visibleHeight = _contentBounds.Height - _headerHeight - _bandHeight;
//            int totalContentHeight = GetTotalRowCount() * _rowHeight;

//            if (totalContentHeight > visibleHeight && visibleHeight > 0)
//            {
//                int scrollWidth = 6;
//                _scrollTrackBounds = new Rectangle(_contentBounds.Right - scrollWidth - 2, _contentBounds.Y + _headerHeight + _bandHeight + 4, scrollWidth, Math.Max(0, visibleHeight - 8));
//                float scrollRatio = (float)visibleHeight / Math.Max(1, totalContentHeight);
//                int thumbHeight = Math.Max(20, (int)(visibleHeight * scrollRatio));
//                int maxScroll = totalContentHeight - visibleHeight;
//                int thumbY = _scrollTrackBounds.Y + (int)(((float)_scrollOffset / Math.Max(1, maxScroll)) * (_scrollTrackBounds.Height - thumbHeight));
//                _scrollThumbBounds = new Rectangle(_scrollTrackBounds.X, thumbY, scrollWidth, thumbHeight);
//            }
//            else { _scrollTrackBounds = Rectangle.Empty; _scrollThumbBounds = Rectangle.Empty; _scrollOffset = 0; }

//            if (totalColWidth > _contentBounds.Width && _contentBounds.Width > 0)
//            {
//                int hScrollHeight = 6;
//                _hScrollTrackBounds = new Rectangle(_contentBounds.X, _contentBounds.Bottom - hScrollHeight - 2, _contentBounds.Width - (_scrollThumbBounds != Rectangle.Empty ? _scrollThumbBounds.Width + 4 : 0), hScrollHeight);
//                float hScrollRatio = (float)_contentBounds.Width / Math.Max(1, totalColWidth);
//                int hThumbWidth = Math.Max(20, (int)(_contentBounds.Width * hScrollRatio));
//                int hMaxScroll = (int)(totalColWidth - _contentBounds.Width);
//                int hThumbX = _hScrollTrackBounds.X + (int)(((float)_hScrollOffset / Math.Max(1, hMaxScroll)) * (_hScrollTrackBounds.Width - hThumbWidth));
//                _hScrollThumbBounds = new Rectangle(hThumbX, _hScrollTrackBounds.Y, hThumbWidth, hScrollHeight);
//            }
//            else { _hScrollTrackBounds = Rectangle.Empty; _hScrollThumbBounds = Rectangle.Empty; _hScrollOffset = 0; }
//        }

//        protected override void OnPaint(PaintEventArgs e)
//        {
//            if (Width <= 0 || Height <= 0) return;
//            if (IsDesignerHosted && _columns.Count == 0 && _rows.Count == 0)
//            {
//                _columns = new List<ColumnInfo> { new ColumnInfo { Name = "ID", Width = 100 }, new ColumnInfo { Name = "Status", Width = 150 }, new ColumnInfo { Name = "Metric", Width = 200 } };
//                _rows = new List<string[]> { new string[] { "001", "Active", "CPU Load" }, new string[] { "002", "Idle", "Memory" } };
//                _filteredRows = _rows; _pagedRows = _rows;
//            }

//            Graphics g = e.Graphics;
//            g.SmoothingMode = SmoothingMode.AntiAlias;
//            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

//            CalculateLayout();

//            using (SolidBrush bgBrush = GetBackgroundBrush())
//            using (GraphicsPath bgPath = GetRoundedPath(ClientRectangle, 8)) g.FillPath(bgBrush, bgPath);

//            if (_contentBounds.Width > 0 && _contentBounds.Height > 0)
//            {
//                using (GraphicsPath contentClipPath = GetRoundedPath(_contentBounds, 6))
//                {
//                    g.SetClip(contentClipPath);
//                    if (_groupedColumns.Count > 0) DrawGroupingPanel(g);
//                    if (_bands.Count > 0) DrawBands(g);
//                    DrawHeader(g);
//                    if (_isLoading) DrawSkeletonRows(g); else DrawRows(g);
//                    g.ResetClip();
//                }
//            }

//            if (_summaries.Count > 0) DrawFooterSummaries(g);
//            if (_allowPagination) DrawPaginationFooter(g);

//            DrawOuterBorder(g);
//            DrawScrollbar(g);
//            DrawHScrollbar(g);
//        }

//        private void DrawGroupingPanel(Graphics g)
//        {
//            Rectangle panelRect = new Rectangle(_contentBounds.X, _contentBounds.Y - _groupPanelHeight + 2, _contentBounds.Width, _groupPanelHeight - 4);
//            using (var pen = new Pen(GetHeaderSeparatorColor(), 1))
//            using (var brush = new SolidBrush(Color.FromArgb(10, GetAccentColor())))
//            using (var sf = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Near })
//            {
//                g.FillRectangle(brush, panelRect);
//                int x = panelRect.X + 10;
//                foreach (var col in _groupedColumns)
//                {
//                    var size = g.MeasureString(col, _cellFont);
//                    Rectangle tagRect = new Rectangle(x, panelRect.Y + 8, (int)size.Width + 20, 24);
//                    using (var tagPath = GetRoundedPath(tagRect, 4))
//                    using (var tagBrush = new SolidBrush(GetAccentColor()))
//                    using (var textBrush = new SolidBrush(Color.White))
//                    {
//                        g.FillPath(tagBrush, tagPath);
//                        g.DrawString(col, _cellFont, textBrush, new RectangleF(x + 10, panelRect.Y + 8, size.Width, 24), sf);
//                    }
//                    x += tagRect.Width + 8;
//                }
//                g.DrawLine(pen, panelRect.Left, panelRect.Bottom, panelRect.Right, panelRect.Bottom);
//            }
//        }

//        private void DrawBands(Graphics g)
//        {
//            int y = _contentBounds.Y;
//            int colX = _contentBounds.X - _hScrollOffset;
//            using (var brush = new SolidBrush(GetHeaderTextColor()))
//            using (var pen = new Pen(GetHeaderSeparatorColor(), 1))
//            using (var sf = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Center })
//            {
//                foreach (var band in _bands)
//                {
//                    int spanCount = band.Columns.Count;
//                    if (spanCount == 0) continue;
//                    float width = 0;
//                    for (int i = 0; i < _columns.Count; i++)
//                    {
//                        if (band.Columns.Contains(_columns[i].Name)) width += _columns[i].Width;
//                    }
//                    Rectangle bandRect = new Rectangle(colX, y, (int)width, _bandHeight);
//                    if (bandRect.Right > _contentBounds.X && bandRect.Left < _contentBounds.Right)
//                    {
//                        g.DrawString(band.Name, _headerFont, brush, bandRect, sf);
//                        g.DrawRectangle(pen, bandRect);
//                    }
//                    colX += (int)width;
//                }
//            }
//        }

//        private void DrawSkeletonRows(Graphics g)
//        {
//            int y = _contentBounds.Y + _headerHeight + _bandHeight;
//            int visibleCount = (_contentBounds.Height - _headerHeight - _bandHeight) / _rowHeight;
//            int pulse = (int)(Math.Sin(Environment.TickCount / 200.0) * 20 + 30);

//            for (int i = 0; i < visibleCount; i++)
//            {
//                Rectangle rowRect = new Rectangle(_contentBounds.X, y, _contentBounds.Width, _rowHeight);
//                using (var sepPen = new Pen(Color.FromArgb(15, GetForegroundColor()), 1)) g.DrawLine(sepPen, rowRect.Left, rowRect.Bottom - 1, rowRect.Right, rowRect.Bottom - 1);

//                int colX = rowRect.X - _hScrollOffset;
//                foreach (var col in _columns)
//                {
//                    if (!col.Visible) continue;
//                    Rectangle skelRect = new Rectangle(colX + 12, y + (_rowHeight / 2) - 8, (int)col.Width - 24, 16);
//                    if (skelRect.Right > _contentBounds.X && skelRect.Left < _contentBounds.Right)
//                    {
//                        using (var skelBrush = new SolidBrush(Color.FromArgb(pulse, GetForegroundColor()))) g.FillPath(skelBrush, GetRoundedPath(skelRect, 4));
//                    }
//                    colX += (int)col.Width;
//                }
//                y += _rowHeight;
//            }
//        }

//        private void DrawHeader(Graphics g)
//        {
//            Rectangle headerRect = new Rectangle(_contentBounds.X, _contentBounds.Y + _bandHeight, _contentBounds.Width, _headerHeight);
//            int colX = headerRect.X - _hScrollOffset;
//            using (StringFormat sf = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Near, Trimming = StringTrimming.EllipsisCharacter })
//            using (SolidBrush textBrush = new SolidBrush(GetHeaderTextColor()))
//            using (Pen bottomLinePen = new Pen(GetHeaderSeparatorColor(), 1))
//            {
//                for (int i = 0; i < _columns.Count; i++)
//                {
//                    if (!_columns[i].Visible) continue;
//                    RectangleF cellRect = new RectangleF(colX + 12, headerRect.Y, Math.Max(1, _columns[i].Width - 24), headerRect.Height);
//                    if (cellRect.Right > headerRect.Left && cellRect.Left < headerRect.Right)
//                    {
//                        g.DrawString(_columns[i].Name, _headerFont, textBrush, cellRect, sf);
//                        if (_resizingColIndex == i) g.FillRectangle(new SolidBrush(GetAccentColor()), colX + _columns[i].Width - 4, headerRect.Y, 8, headerRect.Height);
//                    }
//                    colX += (int)_columns[i].Width;
//                }
//                g.DrawLine(bottomLinePen, headerRect.Left, headerRect.Bottom - 1, headerRect.Right, headerRect.Bottom - 1);
//            }
//        }

//        private void DrawRows(Graphics g)
//        {
//            if (_rowHeight <= 0) return;
//            Rectangle rowArea = new Rectangle(_contentBounds.X, _contentBounds.Y + _headerHeight + _bandHeight, _contentBounds.Width, _contentBounds.Height - _headerHeight - _bandHeight);
//            if (rowArea.Height <= 0) return;

//            int firstVisibleRow = (int)Math.Floor((double)_scrollOffset / _rowHeight);
//            int visibleRowCount = (int)Math.Ceiling((double)rowArea.Height / _rowHeight) + 2;
//            int totalRows = GetTotalRowCount();

//            using (StringFormat sf = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Near, Trimming = StringTrimming.EllipsisCharacter })
//            {
//                for (int i = firstVisibleRow; i < Math.Min(totalRows, firstVisibleRow + visibleRowCount); i++)
//                {
//                    if (i < 0) continue;
//                    int y = rowArea.Y + (i * _rowHeight) - _scrollOffset;

//                    int extraHeight = 0;
//                    if (_expandedRows.Contains(i) && GetRowDetailsHeight != null) extraHeight = GetRowDetailsHeight(i);

//                    Rectangle rowRect = new Rectangle(rowArea.X, y, rowArea.Width, _rowHeight + extraHeight);
//                    if (y + rowRect.Height < rowArea.Y || y > rowArea.Y + rowArea.Height) continue;

//                    bool isGhostRow = (_enableGhostRow && !_allowPagination && i == totalRows - 1);
//                    bool isDirty = _dirtyRows.Contains(i);

//                    DrawRowBackground(g, rowRect, i, isGhostRow, isDirty);
//                    if (!isGhostRow) DrawRowContent(g, rowRect, i, sf);
//                    else DrawGhostRowContent(g, rowRect, sf);

//                    if (extraHeight > 0 && DrawRowDetails != null)
//                    {
//                        Rectangle detailsRect = new Rectangle(rowArea.X + 12, y + _rowHeight, rowArea.Width - 24, extraHeight);
//                        DrawRowDetails(g, detailsRect, i);
//                    }
//                }
//            }

//            if (_selectedRowIndex >= 0 && _selectedRowIndex < totalRows)
//            {
//                int y = rowArea.Y + (_selectedRowIndex * _rowHeight) - _scrollOffset;
//                int extraHeight = _expandedRows.Contains(_selectedRowIndex) && GetRowDetailsHeight != null ? GetRowDetailsHeight(_selectedRowIndex) : 0;
//                Rectangle focusRect = new Rectangle(rowArea.X, y, rowArea.Width - 4, _rowHeight + extraHeight);

//                if (_frozenColumnCount > 0 && _columns.Count > 0)
//                {
//                    float frozenWidth = _columns.Take(_frozenColumnCount).Where(c => c.Visible).Sum(c => c.Width);
//                    focusRect.X += (int)frozenWidth;
//                    focusRect.Width -= (int)frozenWidth;
//                }
//                ControlPaint.DrawFocusRectangle(g, focusRect, GetAccentColor(), GetBackgroundColor());
//            }
//        }

//        private void DrawRowBackground(Graphics g, Rectangle rowRect, int rowIndex, bool isGhost, bool isDirty = false)
//        {
//            bool isHovered = (rowIndex == _hoveredRowIndex && _currentState != ControlState.Pressed);
//            bool isSelected = (rowIndex == _selectedRowIndex);

//            if (isDirty)
//            {
//                using (var dirtyBrush = new SolidBrush(Color.FromArgb(40, 255, 160, 0))) g.FillRectangle(dirtyBrush, rowRect);
//            }

//            using (var sepPen = new Pen(Color.FromArgb(15, GetForegroundColor()), 1)) g.DrawLine(sepPen, rowRect.Left, rowRect.Bottom - 1, rowRect.Right, rowRect.Bottom - 1);

//            switch (_controlStyle)
//            {
//                case DataGridStyle.DashboardPremium:
//                    using (var selBrush = new SolidBrush(Color.FromArgb(20, GetAccentColor())))
//                    using (var hovBrush = new SolidBrush(Color.FromArgb(10, GetAccentColor())))
//                    {
//                        if (isGhost) { using (var ghostBrush = new SolidBrush(Color.FromArgb(5, GetForegroundColor()))) g.FillRectangle(ghostBrush, rowRect); }
//                        else if (isSelected) g.FillRectangle(selBrush, rowRect);
//                        else if (isHovered) g.FillRectangle(hovBrush, rowRect);
//                    }
//                    break;
//                case DataGridStyle.MaterialFlat:
//                    Color matBg = Color.Transparent;
//                    if (isSelected) matBg = Color.FromArgb(255, GetAccentColor());
//                    else if (isHovered) matBg = Color.FromArgb(50, GetForegroundColor());
//                    if (matBg != Color.Transparent) using (var matBrush = new SolidBrush(matBg)) g.FillRectangle(matBrush, rowRect);
//                    break;
//            }
//        }

//        private void DrawRowContent(Graphics g, Rectangle rowRect, int rowIndex, StringFormat sf)
//        {
//            var rowData = GetRowData(rowIndex);
//            if (rowData == null) return;
//            int colX = rowRect.X - _hScrollOffset;

//            Color foreColor = GetForegroundColor();
//            Color backColor = Color.Transparent;

//            foreach (var rule in _formatRules)
//            {
//                int colIdx = _columns.FindIndex(c => c.Name == rule.ColumnName);
//                if (colIdx >= 0 && rowData.Length > colIdx && EvaluateRule(rule.Operator, rowData[colIdx], rule.Value))
//                {
//                    if (rule.BackColor != Color.Empty) backColor = rule.BackColor;
//                    if (rule.ForeColor != Color.Empty) foreColor = rule.ForeColor;
//                }
//            }

//            if (backColor != Color.Transparent)
//            {
//                using (var bgBrush = new SolidBrush(backColor)) g.FillRectangle(bgBrush, rowRect);
//            }

//            using (SolidBrush textBrush = new SolidBrush(foreColor))
//            {
//                for (int i = 0; i < _columns.Count; i++)
//                {
//                    if (!_columns[i].Visible) continue;
//                    float safeColWidth = Math.Max(1, _columns[i].Width - 24);
//                    RectangleF cellRect = new RectangleF(colX + 12, rowRect.Y, safeColWidth, rowRect.Height);

//                    if (cellRect.Right > rowRect.Left && cellRect.Left < rowRect.Right)
//                    {
//                        string val = rowData.Length > i ? rowData[i] : "";

//                        if (_columns[i].ColType == ColumnType.DataBar && double.TryParse(val, out double barVal))
//                        {
//                            double pct = (barVal - _columns[i].MinValue) / Math.Max(1, _columns[i].MaxValue - _columns[i].MinValue);
//                            pct = Math.Max(0, Math.Min(1, pct));
//                            int barWidth = (int)(safeColWidth * pct);
//                            using (var dataBarBrush = new LinearGradientBrush(cellRect, Color.FromArgb(100, GetAccentColor()), Color.FromArgb(255, GetAccentColor()), LinearGradientMode.Horizontal))
//                            {
//                                g.FillRectangle(dataBarBrush, new RectangleF(cellRect.X, cellRect.Y + 4, barWidth, cellRect.Height - 8));
//                            }
//                            g.DrawString(val, _cellFont, textBrush, cellRect, sf);
//                        }
//                        else if (_columns[i].ColType == ColumnType.Sparkline && !string.IsNullOrWhiteSpace(val))
//                        {
//                            var parts = val.Split(',');
//                            var sparkData = parts.Select(p => double.TryParse(p, out double d) ? d : 0).ToArray();
//                            if (sparkData.Length > 1)
//                            {
//                                double min = sparkData.Min();
//                                double max = sparkData.Max();
//                                float stepX = safeColWidth / (sparkData.Length - 1);
//                                using (var sparkPen = new Pen(GetAccentColor(), 1.5f))
//                                {
//                                    PointF[] points = new PointF[sparkData.Length];
//                                    for (int p = 0; p < sparkData.Length; p++)
//                                    {
//                                        float px = cellRect.X + (p * stepX);
//                                        float py = cellRect.Y + cellRect.Height - (float)((sparkData[p] - min) / Math.Max(0.1, max - min)) * (cellRect.Height - 10) - 5;
//                                        points[p] = new PointF(px, py);
//                                    }
//                                    g.DrawLines(sparkPen, points);
//                                }
//                            }
//                        }
//                        else
//                        {
//                            if (!string.IsNullOrEmpty(_searchQuery) && val.IndexOf(_searchQuery, StringComparison.OrdinalIgnoreCase) >= 0)
//                            {
//                                string lowerVal = val.ToLower();
//                                string lowerQuery = _searchQuery.ToLower();
//                                int idx = lowerVal.IndexOf(lowerQuery);
//                                using (Font highlightFont = new Font(_cellFont, FontStyle.Bold))
//                                using (SolidBrush highlightBrush = new SolidBrush(GetAccentColor()))
//                                {
//                                    string before = val.Substring(0, idx);
//                                    string match = val.Substring(idx, _searchQuery.Length);
//                                    string after = val.Substring(idx + _searchQuery.Length);
//                                    g.DrawString(before, _cellFont, textBrush, cellRect, sf);
//                                    SizeF beforeSize = g.MeasureString(before, _cellFont);
//                                    RectangleF matchRect = new RectangleF(cellRect.X + beforeSize.Width, cellRect.Y, Math.Max(1, cellRect.Width - beforeSize.Width), cellRect.Height);
//                                    g.DrawString(match, highlightFont, highlightBrush, matchRect, sf);
//                                    SizeF matchSize = g.MeasureString(match, highlightFont);
//                                    RectangleF afterRect = new RectangleF(matchRect.X + matchSize.Width, cellRect.Y, Math.Max(1, cellRect.Width - (beforeSize.Width + matchSize.Width)), cellRect.Height);
//                                    g.DrawString(after, _cellFont, textBrush, afterRect, sf);
//                                }
//                            }
//                            else g.DrawString(val, _cellFont, textBrush, cellRect, sf);
//                        }
//                    }
//                    colX += (int)_columns[i].Width;
//                }
//            }

//            if (_frozenColumnCount > 0 && _hScrollOffset > 0)
//            {
//                float frozenWidth = _columns.Take(_frozenColumnCount).Where(c => c.Visible).Sum(c => c.Width);
//                Rectangle frozenRect = new Rectangle(rowRect.X, rowRect.Y, (int)frozenWidth, rowRect.Height);

//                using (var frozenBg = new SolidBrush(backColor != Color.Transparent ? backColor : GetBackgroundColor()))
//                using (var frozenLine = new Pen(GetHeaderSeparatorColor(), 2))
//                {
//                    g.FillRectangle(frozenBg, frozenRect);
//                    g.DrawLine(frozenLine, frozenRect.Right, frozenRect.Top, frozenRect.Right, frozenRect.Bottom);

//                    int fColX = rowRect.X;
//                    using (SolidBrush textBrush = new SolidBrush(foreColor))
//                    {
//                        for (int i = 0; i < _frozenColumnCount; i++)
//                        {
//                            if (!_columns[i].Visible) continue;
//                            float safeColWidth = Math.Max(1, _columns[i].Width - 24);
//                            RectangleF cellRect = new RectangleF(fColX + 12, rowRect.Y, safeColWidth, rowRect.Height);
//                            string val = rowData.Length > i ? rowData[i] : "";

//                            if (_columns[i].ColType == ColumnType.DataBar && double.TryParse(val, out double barVal))
//                            {
//                                double pct = (barVal - _columns[i].MinValue) / Math.Max(1, _columns[i].MaxValue - _columns[i].MinValue);
//                                pct = Math.Max(0, Math.Min(1, pct));
//                                int barWidth = (int)(safeColWidth * pct);
//                                using (var dataBarBrush = new LinearGradientBrush(cellRect, Color.FromArgb(100, GetAccentColor()), Color.FromArgb(255, GetAccentColor()), LinearGradientMode.Horizontal))
//                                {
//                                    g.FillRectangle(dataBarBrush, new RectangleF(cellRect.X, cellRect.Y + 4, barWidth, cellRect.Height - 8));
//                                }
//                                g.DrawString(val, _cellFont, textBrush, cellRect, sf);
//                            }
//                            else if (_columns[i].ColType == ColumnType.Sparkline && !string.IsNullOrWhiteSpace(val))
//                            {
//                                var parts = val.Split(',');
//                                var sparkData = parts.Select(p => double.TryParse(p, out double d) ? d : 0).ToArray();
//                                if (sparkData.Length > 1)
//                                {
//                                    double min = sparkData.Min();
//                                    double max = sparkData.Max();
//                                    float stepX = safeColWidth / (sparkData.Length - 1);
//                                    using (var sparkPen = new Pen(GetAccentColor(), 1.5f))
//                                    {
//                                        PointF[] points = new PointF[sparkData.Length];
//                                        for (int p = 0; p < sparkData.Length; p++)
//                                        {
//                                            float px = cellRect.X + (p * stepX);
//                                            float py = cellRect.Y + cellRect.Height - (float)((sparkData[p] - min) / Math.Max(0.1, max - min)) * (cellRect.Height - 10) - 5;
//                                            points[p] = new PointF(px, py);
//                                        }
//                                        g.DrawLines(sparkPen, points);
//                                    }
//                                }
//                            }
//                            else
//                            {
//                                g.DrawString(val, _cellFont, textBrush, cellRect, sf);
//                            }
//                            fColX += (int)_columns[i].Width;
//                        }
//                    }
//                }
//            }
//        }

//        private void DrawGhostRowContent(Graphics g, Rectangle rowRect, StringFormat sf)
//        {
//            int colX = rowRect.X - _hScrollOffset;
//            using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(100, GetForegroundColor())))
//            using (Font italicFont = new Font(_cellFont, FontStyle.Italic))
//            {
//                for (int i = 0; i < _columns.Count; i++)
//                {
//                    if (!_columns[i].Visible) continue;
//                    float safeColWidth = Math.Max(1, _columns[i].Width - 24);
//                    RectangleF cellRect = new RectangleF(colX + 12, rowRect.Y, safeColWidth, rowRect.Height);
//                    if (cellRect.Right > rowRect.Left && cellRect.Left < rowRect.Right)
//                    {
//                        g.DrawString("Enter " + _columns[i].Name + "...", italicFont, textBrush, cellRect, sf);
//                    }
//                    colX += (int)_columns[i].Width;
//                }
//            }
//        }

//        private void DrawPaginationFooter(Graphics g)
//        {
//            Rectangle footerRect = new Rectangle(_contentBounds.X, _contentBounds.Bottom + _footerHeight + 4, _contentBounds.Width, _paginationHeight - 4);
//            using (var bgBrush = new SolidBrush(Color.FromArgb(10, GetForegroundColor())))
//            using (var textBrush = new SolidBrush(GetForegroundColor()))
//            using (var sf = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Center })
//            {
//                g.FillPath(bgBrush, GetRoundedPath(footerRect, 4));

//                string pageText = $"Page {_currentPage} of {TotalPages}   ({_filteredRows.Count} total rows)";
//                g.DrawString(pageText, _cellFont, textBrush, footerRect, sf);

//                _btnPrevPage = new Rectangle(footerRect.Right - 100, footerRect.Y + 5, 40, footerRect.Height - 10);
//                _btnNextPage = new Rectangle(footerRect.Right - 50, footerRect.Y + 5, 40, footerRect.Height - 10);

//                using (var btnBrush = new SolidBrush(GetAccentColor()))
//                using (var btnTextBrush = new SolidBrush(Color.White))
//                {
//                    if (_currentPage > 1) { g.FillPath(btnBrush, GetRoundedPath(_btnPrevPage, 4)); g.DrawString("<", _headerFont, btnTextBrush, _btnPrevPage, sf); }
//                    if (_currentPage < TotalPages) { g.FillPath(btnBrush, GetRoundedPath(_btnNextPage, 4)); g.DrawString(">", _headerFont, btnTextBrush, _btnNextPage, sf); }
//                }
//            }
//        }

//        private void DrawFooterSummaries(Graphics g)
//        {
//            Rectangle footerRect = new Rectangle(_contentBounds.X, _contentBounds.Bottom + 4, _contentBounds.Width, _footerHeight);
//            int colX = footerRect.X - _hScrollOffset;
//            using (var bgBrush = new SolidBrush(Color.FromArgb(_themeMode == ThemeMode.Light ? 240 : 30, GetBackgroundColor())))
//            using (var pen = new Pen(GetHeaderSeparatorColor(), 1))
//            using (var textBrush = new SolidBrush(GetForegroundColor()))
//            using (var boldFont = new Font(_cellFont, FontStyle.Bold))
//            using (var sf = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Near })
//            {
//                g.FillPath(bgBrush, GetRoundedPath(footerRect, 4));
//                g.DrawLine(pen, footerRect.Left, footerRect.Top, footerRect.Right, footerRect.Top);
//                for (int i = 0; i < _columns.Count; i++)
//                {
//                    if (!_columns[i].Visible) continue;
//                    RectangleF cellRect = new RectangleF(colX + 12, footerRect.Y, Math.Max(1, _columns[i].Width - 24), footerRect.Height);
//                    if (cellRect.Right > footerRect.Left && cellRect.Left < footerRect.Right)
//                    {
//                        var summary = _summaries.FirstOrDefault(s => s.ColumnName == _columns[i].Name);
//                        if (summary != null && summary.SummaryType != SummaryType.None)
//                        {
//                            string val = CalculateSummary(summary, i);
//                            g.DrawString(val, boldFont, textBrush, cellRect, sf);
//                        }
//                    }
//                    colX += (int)_columns[i].Width;
//                }
//            }
//        }

//        private string CalculateSummary(ColumnSummary summary, int colIndex)
//        {
//            if (_virtualMode) return "N/A";
//            var values = _filteredRows.Select(r => r.Length > colIndex ? r[colIndex] : null).Where(v => v != null).ToList();
//            if (values.Count == 0) return "";
//            var nums = new List<double>(); foreach (var v in values) if (double.TryParse(v, out double d)) nums.Add(d);
//            if (summary.SummaryType == SummaryType.Count) return values.Count.ToString();
//            if (nums.Count > 0) { switch (summary.SummaryType) { case SummaryType.Sum: return nums.Sum().ToString("N2"); case SummaryType.Avg: return nums.Average().ToString("N2"); case SummaryType.Min: return nums.Min().ToString("N2"); case SummaryType.Max: return nums.Max().ToString("N2"); } }
//            return "";
//        }

//        private void DrawOuterBorder(Graphics g)
//        {
//            using (GraphicsPath path = GetRoundedPath(ClientRectangle, 8))
//            {
//                switch (_controlStyle)
//                {
//                    case DataGridStyle.DashboardPremium: using (var borderPen = new Pen(Color.FromArgb(_themeMode == ThemeMode.Light ? 20 : 40, GetForegroundColor()), 1)) g.DrawPath(borderPen, path); break;
//                    case DataGridStyle.MaterialFlat: break;
//                    case DataGridStyle.SoftNeumorphic: using (var lightPen = new Pen(GetNeumorphicLightColor(), 2)) using (var darkPen = new Pen(GetNeumorphicDarkColor(), 2)) { g.DrawPath(lightPen, path); g.TranslateTransform(1, 1); g.DrawPath(darkPen, path); g.ResetTransform(); } break;
//                    case DataGridStyle.CyberpunkIndustrial: using (var glowPen = new Pen(Color.FromArgb(40, GetAccentColor()), 4)) using (var corePen = new Pen(Color.FromArgb(255, GetAccentColor()), 1)) { g.DrawPath(glowPen, path); g.DrawPath(corePen, path); } break;
//                }
//            }
//        }

//        private void DrawScrollbar(Graphics g)
//        {
//            if (_scrollThumbBounds == Rectangle.Empty) return;
//            using (GraphicsPath thumbPath = GetRoundedPath(_scrollThumbBounds, 3))
//            using (var thumbBrush = new SolidBrush(Color.FromArgb(180, GetAccentColor()))) g.FillPath(thumbBrush, thumbPath);
//        }

//        private void DrawHScrollbar(Graphics g)
//        {
//            if (_hScrollThumbBounds == Rectangle.Empty) return;
//            using (GraphicsPath thumbPath = GetRoundedPath(_hScrollThumbBounds, 3))
//            using (var thumbBrush = new SolidBrush(Color.FromArgb(180, GetAccentColor()))) g.FillPath(thumbBrush, thumbPath);
//        }
//        #endregion

//        #region COLORS
//        private Color GetBackgroundColor() { switch (_controlStyle) { case DataGridStyle.DashboardPremium: return _themeMode == ThemeMode.Light ? Color.FromArgb(248, 250, 252) : Color.FromArgb(22, 22, 26); case DataGridStyle.FluentGlass: return _themeMode == ThemeMode.Light ? Color.FromArgb(243, 244, 246) : Color.FromArgb(28, 28, 32); case DataGridStyle.MaterialFlat: return _themeMode == ThemeMode.Light ? Color.FromArgb(255, 255, 255) : Color.FromArgb(18, 18, 18); case DataGridStyle.SoftNeumorphic: return _themeMode == ThemeMode.Light ? Color.FromArgb(224, 229, 236) : Color.FromArgb(32, 38, 48); case DataGridStyle.CyberpunkIndustrial: return Color.FromArgb(12, 12, 14); default: return Color.White; } }
//        private SolidBrush GetBackgroundBrush() => new SolidBrush(GetBackgroundColor());
//        private Color GetForegroundColor() { switch (_controlStyle) { case DataGridStyle.CyberpunkIndustrial: return Color.FromArgb(230, 240, 255); case DataGridStyle.SoftNeumorphic: return _themeMode == ThemeMode.Light ? Color.FromArgb(50, 60, 70) : Color.FromArgb(220, 230, 240); default: return _themeMode == ThemeMode.Light ? Color.FromArgb(30, 30, 30) : Color.FromArgb(240, 240, 240); } }
//        private Color GetHeaderTextColor() { switch (_controlStyle) { case DataGridStyle.CyberpunkIndustrial: return GetAccentColor(); default: return _themeMode == ThemeMode.Light ? Color.FromArgb(100, 110, 120) : Color.FromArgb(160, 160, 160); } }
//        private Color GetHeaderSeparatorColor() => _themeMode == ThemeMode.Light ? Color.FromArgb(220, 220, 220) : Color.FromArgb(40, 40, 40);
//        private Color GetAccentColor() { switch (_controlStyle) { case DataGridStyle.DashboardPremium: return Color.FromArgb(0, 120, 212); case DataGridStyle.FluentGlass: return Color.FromArgb(0, 180, 255); case DataGridStyle.MaterialFlat: return Color.FromArgb(98, 0, 238); case DataGridStyle.SoftNeumorphic: return Color.FromArgb(255, 87, 51); case DataGridStyle.CyberpunkIndustrial: return Color.FromArgb(0, 255, 204); default: return Color.Blue; } }
//        private Color GetNeumorphicLightColor() => _themeMode == ThemeMode.Light ? Color.FromArgb(255, 255, 255) : Color.FromArgb(48, 54, 64);
//        private Color GetNeumorphicDarkColor() => _themeMode == ThemeMode.Light ? Color.FromArgb(163, 177, 198) : Color.FromArgb(12, 18, 24);
//        #endregion

//        #region HELPERS
//        private GraphicsPath GetRoundedPath(Rectangle rect, int radius) { GraphicsPath path = new GraphicsPath(); if (rect.Width <= 0 || rect.Height <= 0) return path; int r = Math.Max(0, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2)); if (r <= 0) { path.AddRectangle(rect); return path; } path.AddArc(rect.X, rect.Y, r * 2, r * 2, 180, 90); path.AddArc(rect.Right - r * 2, rect.Y, r * 2, r * 2, 270, 90); path.AddArc(rect.Right - r * 2, rect.Bottom - r * 2, r * 2, r * 2, 0, 90); path.AddArc(rect.X, rect.Bottom - r * 2, r * 2, r * 2, 90, 90); path.CloseFigure(); return path; }

//        private bool EvaluateRule(string op, string cellVal, string targetVal)
//        {
//            if (string.IsNullOrEmpty(cellVal) || string.IsNullOrEmpty(targetVal)) return false;
//            if (double.TryParse(cellVal, out double c) && double.TryParse(targetVal, out double t))
//            {
//                switch (op) { case ">": return c > t; case "<": return c < t; case "==": return c == t; case "!=": return c != t; case ">=": return c >= t; case "<=": return c <= t; }
//            }
//            else { switch (op) { case "==": return cellVal == targetVal; case "!=": return cellVal != targetVal; } }
//            return false;
//        }
//        #endregion

//        #region EXPORT & LAYOUT PERSISTENCE
//        public void ShowExportDialog(DataFormat presetFormat = DataFormat.CSV)
//        {
//            using (var sfd = new SaveFileDialog())
//            {
//                sfd.Filter = "CSV (*.csv)|*.csv|JSON (*.json)|*.json|XML (*.xml)|*.xml|PDF (*.pdf)|*.pdf";
//                sfd.FilterIndex = presetFormat == DataFormat.JSON ? 2 : presetFormat == DataFormat.XML ? 3 : presetFormat == DataFormat.PDF ? 4 : 1;

//                if (sfd.ShowDialog() == DialogResult.OK)
//                {
//                    DataFormat format; switch (sfd.FilterIndex) { case 2: format = DataFormat.JSON; break; case 3: format = DataFormat.XML; break; case 4: format = DataFormat.PDF; break; default: format = DataFormat.CSV; break; }
//                    ExportData(sfd.FileName, format);
//                }
//            }
//        }

//        public void ExportData(string filePath, DataFormat format) { try { if (format == DataFormat.CSV) ExportCSV(filePath); else if (format == DataFormat.JSON) ExportJSON(filePath); else if (format == DataFormat.XML) ExportXML(filePath); else if (format == DataFormat.PDF) ExportPDF(filePath); MessageBox.Show("Export successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); } catch (Exception ex) { MessageBox.Show($"Export failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); } }
//        private void ExportCSV(string filePath) { var sb = new StringBuilder(); sb.AppendLine(string.Join(",", _columns.Select(c => c.Name))); foreach (var row in _filteredRows) sb.AppendLine(string.Join(",", row)); File.WriteAllText(filePath, sb.ToString()); }
//        private void ExportJSON(string filePath) { var sb = new StringBuilder(); sb.Append("{\"headers\":["); sb.Append(string.Join(",", _columns.Select(c => $"\"{c.Name}\""))); sb.Append("],\"rows\":["); for (int i = 0; i < _filteredRows.Count; i++) { sb.Append("[" + string.Join(",", _filteredRows[i].Select(c => $"\"{c.Replace("\\", "\\\\").Replace("\"", "\\\"")}\"")) + "]"); if (i < _filteredRows.Count - 1) sb.Append(","); } sb.Append("]}"); File.WriteAllText(filePath, sb.ToString()); }
//        private void ExportXML(string filePath) { var doc = new XDocument(new XElement("GridData")); var headersEl = new XElement("Headers"); foreach (var c in _columns) headersEl.Add(new XElement("Header", c.Name)); doc.Root.Add(headersEl); var rowsEl = new XElement("Rows"); foreach (var row in _filteredRows) { var rowEl = new XElement("Row"); foreach (var cell in row) rowEl.Add(new XElement("Cell", cell)); rowsEl.Add(rowEl); } doc.Root.Add(rowsEl); doc.Save(filePath); }
//        private void ExportPDF(string filePath) { using (var stream = new FileStream(filePath, FileMode.Create)) using (var writer = new StreamWriter(stream)) { writer.Write("%PDF-1.4\n1 0 obj<</Type/Catalog/Pages 2 0 R>>endobj\n2 0 obj<</Type/Pages/Kids[3 0 R]/Count 1>>endobj\n3 0 obj<</Type/Page/Parent 2 0 R/MediaBox[0 0 612 792]/Contents 4 0 R/Resources<</Font<</F1 5 0 R>>>>>>endobj\n"); var content = new StringBuilder(); content.Append("BT /F1 12 Tf 50 750 Td 14 TL\n"); content.Append(string.Join("    ", _columns.Select(c => c.Name)) + " Tj T*\n"); foreach (var row in _filteredRows) content.Append(string.Join("    ", row) + " Tj T*\n"); content.Append("ET\n"); string contentStr = content.ToString(); writer.Write($"4 0 obj<</Length {contentStr.Length}>>stream\n{contentStr}endstream endobj\n5 0 obj<</Type/Font/Subtype/Type1/BaseFont/Helvetica>>endobj\nxref\n0 6\n0000000000 65535 f \n0000000009 00000 n \n0000000058 00000 n \n0000000115 00000 n \n0000000266 00000 n \n0000000356 00000 n \ntrailer<</Size 6/Root 1 0 R>>\nstartxref\n406\n%%EOF"); } }

//        public string SaveLayout()
//        {
//            var sb = new StringBuilder();
//            sb.Append("{");
//            sb.Append("\"columns\":[");
//            for (int i = 0; i < _columns.Count; i++)
//            {
//                sb.Append($"{{\"name\":\"{EscapeJson(_columns[i].Name)}\",\"width\":{_columns[i].Width},\"visible\":{_columns[i].Visible.ToString().ToLower()},\"displayIndex\":{_columns[i].DisplayIndex}}}");
//                if (i < _columns.Count - 1) sb.Append(",");
//            }
//            sb.Append("],");
//            sb.Append($"\"frozenColumns\":{_frozenColumnCount},");
//            sb.Append($"\"frozenRows\":{_frozenRowCount},");
//            sb.Append($"\"rowHeight\":{_rowHeight}");
//            sb.Append("}");
//            return sb.ToString();
//        }

//        public void LoadLayout(string json)
//        {
//            if (string.IsNullOrEmpty(json)) return;
//            try
//            {
//                var colMatches = Regex.Matches(json, @"\{""name"":""(?<name>[^""]+)"",""width"":(?<width>[\d\.]+),""visible"":(?<vis>true|false),""displayIndex"":(?<idx>\d+)\}");
//                foreach (Match m in colMatches)
//                {
//                    string name = m.Groups["name"].Value;
//                    var col = _columns.FirstOrDefault(c => c.Name == name);
//                    if (col != null)
//                    {
//                        col.Width = float.Parse(m.Groups["width"].Value);
//                        col.Visible = bool.Parse(m.Groups["vis"].Value);
//                        col.DisplayIndex = int.Parse(m.Groups["idx"].Value);
//                    }
//                }

//                _frozenColumnCount = ExtractInt(json, "frozenColumns");
//                _frozenRowCount = ExtractInt(json, "frozenRows");
//                _rowHeight = ExtractInt(json, "rowHeight");

//                _columns = _columns.OrderBy(c => c.DisplayIndex).ToList();
//                Invalidate();
//            }
//            catch { }
//        }

//        private int ExtractInt(string json, string key) { var match = Regex.Match(json, $"\"{key}\":(?<val>\\d+)"); return match.Success ? int.Parse(match.Groups["val"].Value) : 0; }
//        private string EscapeJson(string val) => val.Replace("\\", "\\\\").Replace("\"", "\\\"");
//        #endregion

//        #region KEYBOARD, MOUSE, UNDO & CLIPBOARD
//        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
//        {
//            if (keyData == (Keys.Control | Keys.C)) { CopyToClipboard(); return true; }
//            if (keyData == (Keys.Control | Keys.V)) { PasteFromClipboard(); return true; }
//            if (keyData == (Keys.Control | Keys.Z)) { Undo(); return true; }
//            if (keyData == (Keys.Control | Keys.Y)) { Redo(); return true; }

//            if (keyData == Keys.Down) { _selectedRowIndex = Math.Min(GetTotalRowCount() - 1, _selectedRowIndex + 1); ScrollToRow(_selectedRowIndex); Invalidate(); return true; }
//            if (keyData == Keys.Up) { _selectedRowIndex = Math.Max(0, _selectedRowIndex - 1); ScrollToRow(_selectedRowIndex); Invalidate(); return true; }
//            if (keyData == Keys.Right) { _hScrollOffset += 50; ClampHScroll(); Invalidate(); return true; }
//            if (keyData == Keys.Left) { _hScrollOffset -= 50; ClampHScroll(); Invalidate(); return true; }
//            if (keyData == Keys.Enter) { ToggleRowDetails(_selectedRowIndex); return true; }

//            return base.ProcessCmdKey(ref msg, keyData);
//        }

//        private void ScrollToRow(int rowIndex)
//        {
//            int visibleHeight = _contentBounds.Height - _headerHeight - _bandHeight;
//            if (rowIndex * _rowHeight < _scrollOffset) _scrollOffset = rowIndex * _rowHeight;
//            else if ((rowIndex + 1) * _rowHeight > _scrollOffset + visibleHeight) _scrollOffset = (rowIndex + 1) * _rowHeight - visibleHeight;
//            ClampScroll();
//        }

//        private void CopyToClipboard()
//        {
//            if (_selectedRowIndex < 0 || _selectedRowIndex >= _pagedRows.Count) return;
//            var row = _pagedRows[_selectedRowIndex];
//            string data = string.Join("\t", row);
//            try { Clipboard.SetText(data); } catch { }
//        }

//        private void PasteFromClipboard()
//        {
//            if (_selectedRowIndex < 0 || !Clipboard.ContainsText()) return;
//            string[] lines = Clipboard.GetText().Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
//            for (int i = 0; i < lines.Length; i++)
//            {
//                int targetRow = _selectedRowIndex + i;
//                if (targetRow >= _pagedRows.Count) break;
//                string[] cells = lines[i].Split('\t');
//                for (int c = 0; c < cells.Length && c < _columns.Count; c++)
//                {
//                    string oldVal = _pagedRows[targetRow].Length > c ? _pagedRows[targetRow][c] : "";
//                    string newVal = cells[c];
//                    _pagedRows[targetRow][c] = newVal;
//                    _undoStack.Push(new UndoState { Row = targetRow, Col = c, OldValue = oldVal, NewValue = newVal });
//                    _redoStack.Clear();
//                    _dirtyRows.Add(targetRow);
//                }
//            }
//            Invalidate();
//        }

//        public void Undo()
//        {
//            if (_undoStack.Count == 0) return;
//            var state = _undoStack.Pop();
//            if (_pagedRows.Count > state.Row && _pagedRows[state.Row].Length > state.Col)
//            {
//                _pagedRows[state.Row][state.Col] = state.OldValue;
//                _redoStack.Push(state);
//                _dirtyRows.Add(state.Row);
//                Invalidate();
//            }
//        }

//        public void Redo()
//        {
//            if (_redoStack.Count == 0) return;
//            var state = _redoStack.Pop();
//            if (_pagedRows.Count > state.Row && _pagedRows[state.Row].Length > state.Col)
//            {
//                _pagedRows[state.Row][state.Col] = state.NewValue;
//                _undoStack.Push(state);
//                _dirtyRows.Add(state.Row);
//                Invalidate();
//            }
//        }

//        protected override void OnMouseMove(MouseEventArgs e)
//        {
//            base.OnMouseMove(e);
//            if (_isScrolling) { UpdateScrollPosition(e.Y); return; }
//            if (_isHScrolling) { UpdateHScrollPosition(e.X); return; }

//            if (_resizingColIndex >= 0 && e.Button == MouseButtons.Left)
//            {
//                float diff = e.X - (_contentBounds.X + _columns.Take(_resizingColIndex).Sum(c => c.Visible ? c.Width : 0)) - _initialColWidth;
//                _columns[_resizingColIndex].Width = Math.Max(20, _initialColWidth + diff);
//                Invalidate();
//                return;
//            }

//            int resizeIdx = GetResizeIndex(e.Location);
//            Cursor = resizeIdx >= 0 ? Cursors.SizeWE : Cursors.Default;

//            int newHoveredRow = GetRowAtPosition(e.Location);
//            int newHoveredCol = GetColIndexAtPosition(e.Location);
//            if (newHoveredRow != _hoveredRowIndex || newHoveredCol != _hoveredColIndex)
//            {
//                _hoveredRowIndex = newHoveredRow;
//                _hoveredColIndex = newHoveredCol;
//                _currentState = newHoveredRow != -1 ? ControlState.Hover : ControlState.Normal;
//                Invalidate();
//            }
//        }

//        private int GetResizeIndex(Point p)
//        {
//            if (p.Y < _contentBounds.Y + _headerHeight + _bandHeight && p.Y > _contentBounds.Y + _bandHeight)
//            {
//                int colX = _contentBounds.X - _hScrollOffset;
//                for (int i = 0; i < _columns.Count; i++)
//                {
//                    if (!_columns[i].Visible) continue;
//                    if (p.X >= colX + _columns[i].Width - 5 && p.X <= colX + _columns[i].Width + 5) return i;
//                    colX += (int)_columns[i].Width;
//                }
//            }
//            return -1;
//        }

//        protected override void OnMouseDown(MouseEventArgs e)
//        {
//            base.OnMouseDown(e);
//            Focus();

//            if (_allowPagination)
//            {
//                if (_btnPrevPage.Contains(e.Location) && _currentPage > 1) { CurrentPage--; return; }
//                if (_btnNextPage.Contains(e.Location) && _currentPage < TotalPages) { CurrentPage++; return; }
//            }

//            int resizeIdx = GetResizeIndex(e.Location);
//            if (resizeIdx >= 0)
//            {
//                _resizingColIndex = resizeIdx;
//                _initialColWidth = _columns[resizeIdx].Width;
//                return;
//            }

//            if (e.Button == MouseButtons.Right && EnableDataContextMenu)
//            {
//                _menuCol = GetColIndexAtPosition(e.Location);
//                _menuRow = GetRowAtPosition(e.Location);

//                if (IsOnHeader(e.Location)) { _headerMenu.Show(this, e.Location); }
//                else
//                {
//                    if (_menuRow != -1) _selectedRowIndex = _menuRow;
//                    _cellMenu.Show(this, e.Location);
//                }
//                Invalidate();
//                return;
//            }

//            if (_scrollThumbBounds.Contains(e.Location) && _scrollThumbBounds != Rectangle.Empty)
//            {
//                _isScrolling = true; Cursor = Cursors.SizeNS; _currentState = ControlState.Pressed; Invalidate(); return;
//            }

//            if (_hScrollThumbBounds.Contains(e.Location) && _hScrollThumbBounds != Rectangle.Empty)
//            {
//                _isHScrolling = true; Cursor = Cursors.SizeWE; _currentState = ControlState.Pressed; Invalidate(); return;
//            }

//            int clickedRow = GetRowAtPosition(e.Location);
//            if (clickedRow != -1)
//            {
//                if (_enableGhostRow && !_allowPagination && clickedRow == GetTotalRowCount() - 1)
//                {
//                    _filteredRows.Add(new string[_columns.Count]);
//                    _rows.Add(new string[_columns.Count]);
//                    _selectedRowIndex = clickedRow;
//                }
//                else _selectedRowIndex = clickedRow;
//                _currentState = ControlState.Pressed; Invalidate();
//            }
//        }

//        protected override void OnMouseUp(MouseEventArgs e)
//        {
//            base.OnMouseUp(e);
//            _isScrolling = false; _isHScrolling = false; _resizingColIndex = -1; Cursor = Cursors.Default;
//            _currentState = _hoveredRowIndex != -1 ? ControlState.Hover : ControlState.Normal;
//            Invalidate();
//        }

//        protected override void OnMouseLeave(EventArgs e)
//        {
//            base.OnMouseLeave(e);
//            _hoveredRowIndex = -1; _hoveredColIndex = -1; _currentState = ControlState.Normal; Cursor = Cursors.Default; Invalidate();
//        }

//        protected override void OnMouseWheel(MouseEventArgs e)
//        {
//            base.OnMouseWheel(e);
//            if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
//            {
//                _hScrollOffset += (e.Delta > 0 ? 50 : -50);
//                ClampHScroll();
//            }
//            else
//            {
//                _kineticVelocity += e.Delta / 4f;
//                if (!_kineticTimer.Enabled) _kineticTimer.Start();
//            }
//        }

//        private void ClampScroll()
//        {
//            int visibleHeight = _contentBounds.Height - _headerHeight - _bandHeight;
//            int totalContentHeight = GetTotalRowCount() * _rowHeight;
//            int maxScroll = Math.Max(0, totalContentHeight - visibleHeight);
//            _scrollOffset = Math.Max(0, Math.Min(_scrollOffset, maxScroll));
//        }

//        private void ClampHScroll()
//        {
//            float totalColWidth = _columns.Where(c => c.Visible).Sum(c => c.Width);
//            int maxScroll = Math.Max(0, (int)(totalColWidth - _contentBounds.Width));
//            _hScrollOffset = Math.Max(0, Math.Min(_hScrollOffset, maxScroll));
//            Invalidate();
//        }

//        private bool IsOnHeader(Point p) { Rectangle headerRect = new Rectangle(_contentBounds.X, _contentBounds.Y + _bandHeight, _contentBounds.Width, _headerHeight); return headerRect.Contains(p); }
//        private int GetColIndexAtPosition(Point p) { int colX = _contentBounds.X - _hScrollOffset; for (int i = 0; i < _columns.Count; i++) { if (!_columns[i].Visible) continue; if (p.X >= colX && p.X < colX + _columns[i].Width) return i; colX += (int)_columns[i].Width; } return -1; }
//        private int GetRowAtPosition(Point p) { if (!_contentBounds.Contains(p)) return -1; int relativeY = p.Y - (_contentBounds.Y + _headerHeight + _bandHeight) + _scrollOffset; if (relativeY < 0) return -1; int rowIndex = relativeY / _rowHeight; if (rowIndex >= 0 && rowIndex < GetTotalRowCount()) return rowIndex; return -1; }
//        private void UpdateScrollPosition(int mouseY) { int visibleHeight = _contentBounds.Height - _headerHeight - _bandHeight; int totalContentHeight = GetTotalRowCount() * _rowHeight; int maxScroll = totalContentHeight - visibleHeight; if (maxScroll <= 0) return; int thumbHeight = _scrollThumbBounds.Height; int trackHeight = _scrollTrackBounds.Height - thumbHeight; int relativeMouseY = mouseY - _scrollTrackBounds.Y - (thumbHeight / 2); relativeMouseY = Math.Max(0, Math.Min(relativeMouseY, trackHeight)); float scrollRatio = (float)relativeMouseY / Math.Max(1, trackHeight); _scrollOffset = (int)(scrollRatio * maxScroll); Invalidate(); }
//        private void UpdateHScrollPosition(int mouseX) { float totalColWidth = _columns.Where(c => c.Visible).Sum(c => c.Width); int maxScroll = (int)(totalColWidth - _contentBounds.Width); if (maxScroll <= 0) return; int thumbWidth = _hScrollThumbBounds.Width; int trackWidth = _hScrollTrackBounds.Width - thumbWidth; int relativeMouseX = mouseX - _hScrollTrackBounds.X - (thumbWidth / 2); relativeMouseX = Math.Max(0, Math.Min(relativeMouseX, trackWidth)); float scrollRatio = (float)relativeMouseX / Math.Max(1, trackWidth); _hScrollOffset = (int)(scrollRatio * maxScroll); Invalidate(); }

//        protected override void Dispose(bool disposing) { if (disposing) { _headerFont?.Dispose(); _cellFont?.Dispose(); _headerMenu?.Dispose(); _cellMenu?.Dispose(); _kineticTimer?.Dispose(); } base.Dispose(disposing); }
//        #endregion
//    }
//}















//using GRIT.UI.Controls.WinForms.DataGrid.Enums;
//using GRIT.UI.Controls.WinForms.DataGrid.Models;
//using System;
//using System.Collections;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.ComponentModel.DataAnnotations;
//using System.Data;
//using System.Diagnostics;
//using System.Diagnostics.CodeAnalysis;
//using System.Drawing;
//using System.Drawing.Drawing2D;
//using System.Drawing.Text;
//using System.IO;
//using System.Linq;
//using System.Reflection;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;
//using System.Xml.Linq;

//using MethodInvoker = System.Windows.Forms.MethodInvoker;

//namespace GRIT.UI.Controls.WinForms.DataGrid
//{
//    [DebuggerStepThrough]
//    [ToolboxItem(true)]
//    [DefaultProperty("DataSource")]
//    [Description("A highly customized, hardware-accelerated DataGridView replacement with Virtual Pagination.")]
//    public partial class ModernDataGridView : Control
//    {
//        #region INTERNAL STRUCTS
//        private struct UndoState { public int Row; public int Col; public string OldValue; public string NewValue; }
//        #endregion

//        #region FIELDS
//        private ThemeMode _themeMode = ThemeMode.Light;
//        private DataGridStyle _controlStyle = DataGridStyle.DashboardPremium;
//        private ControlState _currentState = ControlState.Normal;

//        private List<ColumnInfo> _columns = new List<ColumnInfo>();
//        private List<string[]> _rows = new List<string[]>();
//        private List<string[]> _filteredRows = new List<string[]>();
//        private List<string[]> _pagedRows = new List<string[]>();

//        private HashSet<int> _dirtyRows = new HashSet<int>();
//        private HashSet<int> _expandedRows = new HashSet<int>();
//        private Stack<UndoState> _undoStack = new Stack<UndoState>();
//        private Stack<UndoState> _redoStack = new Stack<UndoState>();

//        private int _hoveredRowIndex = -1;
//        private int _hoveredColIndex = -1;
//        private int _selectedRowIndex = -1;

//        private int _menuRow = -1;
//        private int _menuCol = -1;

//        private int _scrollOffset = 0;
//        private int _hScrollOffset = 0;
//        private int _rowHeight = 42;
//        private int _headerHeight = 48;
//        private int _bandHeight = 0;
//        private int _groupPanelHeight = 0;
//        private int _footerHeight = 0;
//        private int _paginationHeight = 0;

//        private int _frozenColumnCount = 0;
//        private int _frozenRowCount = 0;

//        private Rectangle _contentBounds;
//        private Rectangle _scrollTrackBounds;
//        private Rectangle _scrollThumbBounds;
//        private Rectangle _hScrollTrackBounds;
//        private Rectangle _hScrollThumbBounds;
//        private Rectangle _btnPrevPage;
//        private Rectangle _btnNextPage;

//        private bool _isScrolling = false;
//        private bool _isHScrolling = false;
//        private int _resizingColIndex = -1;
//        private float _initialColWidth = 0;

//        private Font _headerFont;
//        private Font _cellFont;
//        private ContextMenuStrip _headerMenu;
//        private ContextMenuStrip _cellMenu;
//        private Timer _kineticTimer;
//        private float _kineticVelocity = 0;

//        private bool _virtualMode = false;
//        private int _virtualRowCount = 0;
//        private Dictionary<int, string[]> _virtualCache = new Dictionary<int, string[]>();
//        private HashSet<int> _pendingRequests = new HashSet<int>();
//        private Dictionary<Type, PropertyInfo[]> _reflectionCache = new Dictionary<Type, PropertyInfo[]>();

//        private string _searchQuery = "";
//        private List<string> _groupedColumns = new List<string>();
//        private List<Band> _bands = new List<Band>();
//        private List<FormatRule> _formatRules = new List<FormatRule>();
//        private List<ColumnSummary> _summaries = new List<ColumnSummary>();
//        private Dictionary<string, List<string>> _activeFilters = new Dictionary<string, List<string>>();

//        private object _dataSource;
//        private bool _isLoading = false;
//        private bool _debugMode = false;
//        private bool _enableGhostRow = true;

//        private bool _allowPagination = false;
//        private int _pageSize = 50;
//        private int _currentPage = 1;

//        private readonly object _dataLock = new object();
//        #endregion

//        #region EVENTS
//        public event EventHandler DataBindingComplete;
//        public event Func<int, string[]> RetrieveVirtualItem;
//        public event Func<int, int> GetRowDetailsHeight;
//        public event Action<Graphics, Rectangle, int> DrawRowDetails;
//        #endregion

//        #region PROPERTIES
//        [Browsable(false)]
//        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
//        public List<ColumnInfo> Columns { get => _columns; set { _columns = value ?? new List<ColumnInfo>(); Invalidate(); } }

//        [Category("Modern Data")]
//        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
//        public List<FormatRule> FormatRules { get => _formatRules; set { _formatRules = value ?? new List<FormatRule>(); Invalidate(); } }

//        [Category("Modern Data")]
//        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
//        public List<ColumnSummary> Summaries { get => _summaries; set { _summaries = value ?? new List<ColumnSummary>(); Invalidate(); } }

//        [Category("Modern Data")]
//        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
//        public List<Band> Bands { get => _bands; set { _bands = value ?? new List<Band>(); Invalidate(); } }

//        [Category("Modern Data")]
//        [AttributeProvider(typeof(IListSource))]
//        public object DataSource
//        {
//#if NET6_0_OR_GREATER
//            [RequiresUnreferencedCode("Data binding requires runtime reflection which may not be compatible with trimming.")]
//#endif
//            get => _dataSource;

//#if NET6_0_OR_GREATER
//            [RequiresUnreferencedCode("Data binding requires runtime reflection which may not be compatible with trimming.")]
//#endif
//            set { _dataSource = value; ProcessDataSource(); }
//        }

//        [Category("Modern Appearance")]
//        [DefaultValue(ThemeMode.Light)]
//        public ThemeMode Theme { get => _themeMode; set { _themeMode = value; Invalidate(); } }

//        [Category("Modern Appearance")]
//        [DefaultValue(DataGridStyle.DashboardPremium)]
//        public DataGridStyle Style { get => _controlStyle; set { _controlStyle = value; Invalidate(); } }

//        [Browsable(false)]
//        public List<string[]> Rows { get => _rows; set { _rows = value ?? new List<string[]>(); _filteredRows = _rows; _selectedRowIndex = -1; ApplyFiltersAndSearch(); } }

//        // VIRTUAL MODE SUPPORT
//        [Category("Modern Behavior")]
//        [DefaultValue(false)]
//        public bool VirtualMode { get => _virtualMode; set { _virtualMode = value; _virtualCache.Clear(); ApplyFiltersAndSearch(); } }

//        [Category("Modern Data")]
//        [DefaultValue(0)]
//        public int VirtualRowCount { get => _virtualRowCount; set { _virtualRowCount = value; ApplyFiltersAndSearch(); } }

//        [Category("Modern Behavior")]
//        [DefaultValue(false)]
//        public bool AllowPagination { get => _allowPagination; set { _allowPagination = value; ApplyFiltersAndSearch(); } }

//        [Category("Modern Behavior")]
//        [DefaultValue(50)]
//        public int PageSize { get => _pageSize; set { _pageSize = Math.Max(1, value); ApplyFiltersAndSearch(); } }

//        [Browsable(false)]
//        public int CurrentPage { get => _currentPage; set { _currentPage = Math.Max(1, Math.Min(value, TotalPages)); _virtualCache.Clear(); ApplyFiltersAndSearch(); } }

//        [Browsable(false)]
//        public int TotalPages => _virtualMode
//            ? Math.Max(1, (int)Math.Ceiling((double)_virtualRowCount / Math.Max(1, _pageSize)))
//            : Math.Max(1, (int)Math.Ceiling((double)_filteredRows.Count / Math.Max(1, _pageSize)));

//        [Category("Modern Behavior")]
//        [DefaultValue(false)]
//        public bool AutoRowHeight { get; set; } = false;

//        [Category("Modern Behavior")]
//        [DefaultValue(true)]
//        public bool EnableDataContextMenu { get; set; } = true;

//        [Category("Modern Behavior")]
//        [DefaultValue(true)]
//        public bool EnableGhostRow { get => _enableGhostRow; set { _enableGhostRow = value; Invalidate(); } }

//        [Category("Modern Behavior")]
//        [DefaultValue(false)]
//        public bool IsLoading { get => _isLoading; set { _isLoading = value; Invalidate(); } }

//        [Category("Modern Behavior")]
//        [DefaultValue(0)]
//        public int FrozenColumnCount { get => _frozenColumnCount; set { _frozenColumnCount = Math.Max(0, value); Invalidate(); } }

//        [Category("Modern Data")]
//        public string SearchQuery { get => _searchQuery; set { _searchQuery = value; ApplyFiltersAndSearch(); } }
//        #endregion

//        #region CONSTRUCTOR
//        public ModernDataGridView()
//        {
//            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.SupportsTransparentBackColor, true);
//            UpdateFonts();
//            InitializeContextMenus();
//            InitializeKineticScrolling();
//            BackColor = Color.Transparent;
//            Size = new Size(800, 500);
//            AllowDrop = true;
//        }

//        private void UpdateFonts()
//        {
//            _headerFont?.Dispose(); _cellFont?.Dispose();
//            string fontName = "Segoe UI Variable Display";
//            try { using (var testFont = new Font(fontName, 9f)) { if (testFont.Name != fontName) fontName = "Segoe UI"; } _headerFont = new Font(fontName, 10f, FontStyle.Bold); _cellFont = new Font(fontName, 9.5f, FontStyle.Regular); }
//            catch { _headerFont = new Font("Segoe UI", 10f, FontStyle.Bold); _cellFont = new Font("Segoe UI", 9.5f, FontStyle.Regular); }
//        }

//        private void InitializeContextMenus()
//        {
//            _headerMenu = new ContextMenuStrip();
//            _headerMenu.Items.Add("Sort Ascending", null, (s, e) => SortColumn(true));
//            _headerMenu.Items.Add("Sort Descending", null, (s, e) => SortColumn(false));
//            _headerMenu.Items.Add("Clear Sorting", null, (s, e) => { lock (_dataLock) { _filteredRows = _rows.ToList(); } ApplyFiltersAndSearch(); });
//            _headerMenu.Items.Add(new ToolStripSeparator());
//            _headerMenu.Items.Add("Hide Column", null, (s, e) => { if (_menuCol >= 0 && _menuCol < _columns.Count) _columns[_menuCol].Visible = false; Invalidate(); });

//            _cellMenu = new ContextMenuStrip();
//            _cellMenu.Items.Add("Copy", null, (s, e) => CopyToClipboard());
//            _cellMenu.Items.Add("Paste", null, (s, e) => PasteFromClipboard());
//            _cellMenu.Items.Add(new ToolStripSeparator());
//            _cellMenu.Items.Add("Expand/Collapse Details", null, (s, e) => ToggleRowDetails(_menuRow));
//            _cellMenu.Items.Add(new ToolStripSeparator());
//            _cellMenu.Items.Add("Filter By This Value", null, (s, e) => FilterBySelection());
//            _cellMenu.Items.Add("Clear All Filters", null, (s, e) => { _activeFilters.Clear(); ApplyFiltersAndSearch(); });
//            _cellMenu.Items.Add(new ToolStripSeparator());

//            var exportMenu = new ToolStripMenuItem("Export Data");
//            exportMenu.DropDownItems.Add("To CSV...", null, (s, e) => ShowExportDialog(DataFormat.CSV));
//            exportMenu.DropDownItems.Add("To JSON...", null, (s, e) => ShowExportDialog(DataFormat.JSON));
//            exportMenu.DropDownItems.Add("To PDF...", null, (s, e) => ShowExportDialog(DataFormat.PDF));
//            _cellMenu.Items.Add(exportMenu);
//        }

//        private void InitializeKineticScrolling()
//        {
//            _kineticTimer = new Timer { Interval = 16 };
//            _kineticTimer.Tick += (s, e) => { if (Math.Abs(_kineticVelocity) < 0.1f) { _kineticTimer.Stop(); return; } _scrollOffset -= (int)_kineticVelocity; _kineticVelocity *= 0.92f; ClampScroll(); Invalidate(); };
//        }

//        private bool IsDesignerHosted { get { Control ctrl = this; while (ctrl != null) { if (ctrl.Site != null && ctrl.Site.DesignMode) return true; ctrl = ctrl.Parent; } return false; } }
//        #endregion

//        #region ASYNC DATA BINDING & FILTERING
//#if NET6_0_OR_GREATER
//        [RequiresUnreferencedCode("Uses reflection to bind data.")]
//#endif
//        private void ProcessDataSource()
//        {
//            if (IsDisposed || IsDesignerHosted || _virtualMode) return;
//            if (_dataSource == null) { _columns.Clear(); Rows = new List<string[]>(); return; }

//            IsLoading = true;

//            Task.Run(() =>
//            {
//                try
//                {
//                    List<ColumnInfo> newCols = new List<ColumnInfo>();
//                    List<string[]> newRows = new List<string[]>();

//                    if (_dataSource is DataTable table)
//                    {
//                        foreach (DataColumn col in table.Columns) newCols.Add(new ColumnInfo { Name = col.ColumnName, Width = 150 });
//                        foreach (DataRow row in table.Rows)
//                        {
//                            var rowData = new string[table.Columns.Count];
//                            for (int i = 0; i < table.Columns.Count; i++) rowData[i] = row[i]?.ToString() ?? "";
//                            newRows.Add(rowData);
//                        }
//                    }
//                    else if (_dataSource is IEnumerable list)
//                    {
//                        object firstItem = null; foreach (var item in list) { firstItem = item; break; }
//                        if (firstItem != null)
//                        {
//                            var type = firstItem.GetType();
//                            if (!_reflectionCache.TryGetValue(type, out var props)) { props = type.GetProperties(); _reflectionCache[type] = props; }

//                            foreach (var prop in props)
//                            {
//                                var displayAttr = prop.GetCustomAttribute<DisplayAttribute>();
//                                string name = (displayAttr != null && !string.IsNullOrEmpty(displayAttr.Name)) ? displayAttr.Name : prop.Name;
//                                string format = "{0}";
//                                if (prop.PropertyType == typeof(DateTime)) format = "{0:yyyy-MM-dd}";
//                                else if (prop.PropertyType == typeof(decimal) || prop.PropertyType == typeof(double)) format = "{0:N2}";
//                                newCols.Add(new ColumnInfo { Name = name, Width = 150, Format = format, DisplayIndex = newCols.Count });
//                            }

//                            foreach (var item in list)
//                            {
//                                var rowData = new string[newCols.Count];
//                                int colIdx = 0;
//                                foreach (var prop in props)
//                                {
//                                    var val = prop.GetValue(item);
//                                    if (val is double[] arr) rowData[colIdx] = string.Join(",", arr);
//                                    else rowData[colIdx] = val == null ? "" : string.Format(newCols[colIdx].Format, val);
//                                    colIdx++;
//                                }
//                                newRows.Add(rowData);
//                            }
//                        }
//                    }

//                    lock (_dataLock)
//                    {
//                        _columns = newCols;
//                        _rows = newRows;
//                        _filteredRows = _rows.ToList();
//                    }

//                    this.BeginInvoke((MethodInvoker)delegate
//                    {
//                        _selectedRowIndex = -1;
//                        ApplyFiltersAndSearch();
//                    });
//                }
//                catch { this.BeginInvoke((MethodInvoker)delegate { IsLoading = false; }); }
//            });
//        }

//        private void ApplyFiltersAndSearch()
//        {
//            if (_virtualMode)
//            {
//                _scrollOffset = 0;
//                Invalidate();
//                DataBindingComplete?.Invoke(this, EventArgs.Empty);
//                return;
//            }

//            IsLoading = true;

//            Task.Run(() =>
//            {
//                lock (_dataLock)
//                {
//                    var result = _rows.AsEnumerable();

//                    if (!string.IsNullOrEmpty(_searchQuery))
//                        result = result.Where(r => r != null && r.Any(c => c != null && c.IndexOf(_searchQuery, StringComparison.OrdinalIgnoreCase) >= 0));

//                    if (_activeFilters != null && _activeFilters.Count > 0)
//                    {
//                        foreach (var filter in _activeFilters)
//                        {
//                            int colIndex = _columns.FindIndex(c => c.Name == filter.Key);
//                            if (colIndex >= 0) result = result.Where(r => r != null && r.Length > colIndex && filter.Value.Contains(r[colIndex]));
//                        }
//                    }

//                    var resultList = result.ToList();
//                    _filteredRows = resultList;

//                    if (_allowPagination)
//                    {
//                        int maxPages = Math.Max(1, (int)Math.Ceiling((double)resultList.Count / Math.Max(1, _pageSize)));
//                        _currentPage = Math.Max(1, Math.Min(_currentPage, maxPages));
//                        _pagedRows = resultList.Skip((_currentPage - 1) * _pageSize).Take(_pageSize).ToList();
//                    }
//                    else
//                    {
//                        _pagedRows = resultList;
//                    }
//                }

//                this.BeginInvoke((MethodInvoker)delegate
//                {
//                    _scrollOffset = 0;
//                    IsLoading = false;
//                    Invalidate();
//                    DataBindingComplete?.Invoke(this, EventArgs.Empty);
//                });
//            });
//        }

//        private void SortColumn(bool ascending)
//        {
//            if (_menuCol < 0 || _menuCol >= _columns.Count) return;
//            if (_virtualMode) return; // Database handles sorting in Virtual Mode

//            int colIdx = _menuCol;
//            IsLoading = true;

//            Task.Run(() =>
//            {
//                lock (_dataLock)
//                {
//                    bool isNumeric = _filteredRows.Take(20).Any(r => r.Length > colIdx && double.TryParse(r[colIdx], out _));

//                    if (isNumeric)
//                    {
//                        if (ascending) _filteredRows = _filteredRows.OrderBy(r => r.Length > colIdx && double.TryParse(r[colIdx], out double d) ? d : double.MinValue).ToList();
//                        else _filteredRows = _filteredRows.OrderByDescending(r => r.Length > colIdx && double.TryParse(r[colIdx], out double d) ? d : double.MinValue).ToList();
//                    }
//                    else
//                    {
//                        if (ascending) _filteredRows = _filteredRows.OrderBy(r => r.Length > colIdx ? r[colIdx] : "").ToList();
//                        else _filteredRows = _filteredRows.OrderByDescending(r => r.Length > colIdx ? r[colIdx] : "").ToList();
//                    }

//                    if (_allowPagination)
//                    {
//                        _currentPage = 1;
//                        _pagedRows = _filteredRows.Skip((_currentPage - 1) * _pageSize).Take(_pageSize).ToList();
//                    }
//                    else
//                    {
//                        _pagedRows = _filteredRows;
//                    }
//                }

//                this.BeginInvoke((MethodInvoker)delegate
//                {
//                    _scrollOffset = 0;
//                    IsLoading = false;
//                    Invalidate();
//                });
//            });
//        }
//        #endregion

//        #region HELPERS (VIRTUAL PAGING SUPPORT)
//        private void FilterBySelection()
//        {
//            if (_menuRow < 0 || _menuRow >= _pagedRows.Count) return;
//            if (_menuCol < 0 || _menuCol >= _columns.Count) return;
//            if (_virtualMode) return;

//            string cellVal = _pagedRows[_menuRow][_menuCol];
//            string colName = _columns[_menuCol].Name;
//            _activeFilters[colName] = new List<string> { cellVal };
//            _currentPage = 1;
//            ApplyFiltersAndSearch();
//        }

//        private void EnsureVirtualRow(int actualRowIndex)
//        {
//            if (_virtualCache.ContainsKey(actualRowIndex) || _pendingRequests.Contains(actualRowIndex) || RetrieveVirtualItem == null) return;
//            _pendingRequests.Add(actualRowIndex);

//            Task.Run(() =>
//            {
//                var data = RetrieveVirtualItem(actualRowIndex);
//                if (data != null)
//                {
//                    lock (_virtualCache)
//                    {
//                        _virtualCache[actualRowIndex] = data;
//                        if (_virtualCache.Count > Math.Max(1000, _pageSize * 3)) _virtualCache.Clear();
//                    }
//                }
//                _pendingRequests.Remove(actualRowIndex);
//                this.BeginInvoke((MethodInvoker)delegate { Invalidate(); });
//            });
//        }

//        public string[] GetRowData(int gridRowIndex)
//        {
//            if (_virtualMode)
//            {
//                int actualRowIndex = _allowPagination ? ((_currentPage - 1) * _pageSize) + gridRowIndex : gridRowIndex;
//                if (_virtualCache.TryGetValue(actualRowIndex, out var data)) return data;
//                EnsureVirtualRow(actualRowIndex);
//                return new string[_columns.Count];
//            }
//            return gridRowIndex >= 0 && gridRowIndex < _pagedRows.Count ? _pagedRows[gridRowIndex] : null;
//        }

//        public int GetTotalRowCount()
//        {
//            if (_virtualMode)
//            {
//                if (_allowPagination)
//                {
//                    int remaining = _virtualRowCount - ((_currentPage - 1) * _pageSize);
//                    return Math.Min(_pageSize, remaining);
//                }
//                return _virtualRowCount;
//            }
//            return _pagedRows.Count + (_enableGhostRow && !_allowPagination ? 1 : 0);
//        }

//        public void ToggleRowDetails(int rowIndex)
//        {
//            if (rowIndex < 0 || rowIndex >= GetTotalRowCount()) return;
//            if (_expandedRows.Contains(rowIndex)) _expandedRows.Remove(rowIndex);
//            else _expandedRows.Add(rowIndex);
//            Invalidate();
//        }
//        #endregion

//        #region PAINTING & LAYOUT
//        private void CalculateLayout()
//        {
//            _bandHeight = _bands.Count > 0 ? 30 : 0;
//            _groupPanelHeight = _groupedColumns.Count > 0 ? 40 : 0;
//            _footerHeight = _summaries.Count > 0 ? 36 : 0;
//            _paginationHeight = _allowPagination ? 45 : 0;
//            _headerHeight = 48;

//            int safeWidth = Math.Max(0, Width - 24);
//            int safeHeight = Math.Max(0, Height - 24 - _groupPanelHeight - _footerHeight - _paginationHeight);
//            _contentBounds = new Rectangle(12, 12 + _groupPanelHeight, safeWidth, safeHeight);

//            float totalColWidth = _columns.Where(c => c.Visible).Sum(c => c.Width);
//            int visibleHeight = _contentBounds.Height - _headerHeight - _bandHeight;
//            int totalContentHeight = GetTotalRowCount() * _rowHeight;

//            if (totalContentHeight > visibleHeight && visibleHeight > 0)
//            {
//                int scrollWidth = 6;
//                _scrollTrackBounds = new Rectangle(_contentBounds.Right - scrollWidth - 2, _contentBounds.Y + _headerHeight + _bandHeight + 4, scrollWidth, Math.Max(0, visibleHeight - 8));
//                float scrollRatio = (float)visibleHeight / Math.Max(1, totalContentHeight);
//                int thumbHeight = Math.Max(20, (int)(visibleHeight * scrollRatio));
//                int maxScroll = totalContentHeight - visibleHeight;
//                int thumbY = _scrollTrackBounds.Y + (int)(((float)_scrollOffset / Math.Max(1, maxScroll)) * (_scrollTrackBounds.Height - thumbHeight));
//                _scrollThumbBounds = new Rectangle(_scrollTrackBounds.X, thumbY, scrollWidth, thumbHeight);
//            }
//            else { _scrollTrackBounds = Rectangle.Empty; _scrollThumbBounds = Rectangle.Empty; _scrollOffset = 0; }

//            if (totalColWidth > _contentBounds.Width && _contentBounds.Width > 0)
//            {
//                int hScrollHeight = 6;
//                _hScrollTrackBounds = new Rectangle(_contentBounds.X, _contentBounds.Bottom - hScrollHeight - 2, _contentBounds.Width - (_scrollThumbBounds != Rectangle.Empty ? _scrollThumbBounds.Width + 4 : 0), hScrollHeight);
//                float hScrollRatio = (float)_contentBounds.Width / Math.Max(1, totalColWidth);
//                int hThumbWidth = Math.Max(20, (int)(_contentBounds.Width * hScrollRatio));
//                int hMaxScroll = (int)(totalColWidth - _contentBounds.Width);
//                int hThumbX = _hScrollTrackBounds.X + (int)(((float)_hScrollOffset / Math.Max(1, hMaxScroll)) * (_hScrollTrackBounds.Width - hThumbWidth));
//                _hScrollThumbBounds = new Rectangle(hThumbX, _hScrollTrackBounds.Y, hThumbWidth, hScrollHeight);
//            }
//            else { _hScrollTrackBounds = Rectangle.Empty; _hScrollThumbBounds = Rectangle.Empty; _hScrollOffset = 0; }
//        }

//        protected override void OnPaint(PaintEventArgs e)
//        {
//            if (Width <= 0 || Height <= 0) return;
//            if (IsDesignerHosted && _columns.Count == 0 && _rows.Count == 0 && !_virtualMode)
//            {
//                _columns = new List<ColumnInfo> { new ColumnInfo { Name = "ID", Width = 100 }, new ColumnInfo { Name = "Status", Width = 150 }, new ColumnInfo { Name = "Metric", Width = 200 } };
//                _rows = new List<string[]> { new string[] { "001", "Active", "CPU Load" }, new string[] { "002", "Idle", "Memory" } };
//                _filteredRows = _rows; _pagedRows = _rows;
//            }

//            Graphics g = e.Graphics;
//            g.SmoothingMode = SmoothingMode.AntiAlias;
//            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

//            CalculateLayout();

//            using (SolidBrush bgBrush = GetBackgroundBrush())
//            using (GraphicsPath bgPath = GetRoundedPath(ClientRectangle, 8)) g.FillPath(bgBrush, bgPath);

//            if (_contentBounds.Width > 0 && _contentBounds.Height > 0)
//            {
//                using (GraphicsPath contentClipPath = GetRoundedPath(_contentBounds, 6))
//                {
//                    g.SetClip(contentClipPath);
//                    if (_groupedColumns.Count > 0) DrawGroupingPanel(g);
//                    if (_bands.Count > 0) DrawBands(g);
//                    DrawHeader(g);
//                    if (_isLoading) DrawSkeletonRows(g); else DrawRows(g);
//                    g.ResetClip();
//                }
//            }

//            if (_summaries.Count > 0 && !_virtualMode) DrawFooterSummaries(g);
//            if (_allowPagination) DrawPaginationFooter(g);

//            DrawOuterBorder(g);
//            DrawScrollbar(g);
//            DrawHScrollbar(g);
//        }

//        private void DrawGroupingPanel(Graphics g)
//        {
//            Rectangle panelRect = new Rectangle(_contentBounds.X, _contentBounds.Y - _groupPanelHeight + 2, _contentBounds.Width, _groupPanelHeight - 4);
//            using (var pen = new Pen(GetHeaderSeparatorColor(), 1))
//            using (var brush = new SolidBrush(Color.FromArgb(10, GetAccentColor())))
//            using (var sf = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Near })
//            {
//                g.FillRectangle(brush, panelRect);
//                int x = panelRect.X + 10;
//                foreach (var col in _groupedColumns)
//                {
//                    var size = g.MeasureString(col, _cellFont);
//                    Rectangle tagRect = new Rectangle(x, panelRect.Y + 8, (int)size.Width + 20, 24);
//                    using (var tagPath = GetRoundedPath(tagRect, 4))
//                    using (var tagBrush = new SolidBrush(GetAccentColor()))
//                    using (var textBrush = new SolidBrush(Color.White))
//                    {
//                        g.FillPath(tagBrush, tagPath);
//                        g.DrawString(col, _cellFont, textBrush, new RectangleF(x + 10, panelRect.Y + 8, size.Width, 24), sf);
//                    }
//                    x += tagRect.Width + 8;
//                }
//                g.DrawLine(pen, panelRect.Left, panelRect.Bottom, panelRect.Right, panelRect.Bottom);
//            }
//        }

//        private void DrawBands(Graphics g)
//        {
//            int y = _contentBounds.Y;
//            int colX = _contentBounds.X - _hScrollOffset;
//            using (var brush = new SolidBrush(GetHeaderTextColor()))
//            using (var pen = new Pen(GetHeaderSeparatorColor(), 1))
//            using (var sf = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Center })
//            {
//                foreach (var band in _bands)
//                {
//                    int spanCount = band.Columns.Count;
//                    if (spanCount == 0) continue;
//                    float width = 0;
//                    for (int i = 0; i < _columns.Count; i++)
//                    {
//                        if (band.Columns.Contains(_columns[i].Name)) width += _columns[i].Width;
//                    }
//                    Rectangle bandRect = new Rectangle(colX, y, (int)width, _bandHeight);
//                    if (bandRect.Right > _contentBounds.X && bandRect.Left < _contentBounds.Right)
//                    {
//                        g.DrawString(band.Name, _headerFont, brush, bandRect, sf);
//                        g.DrawRectangle(pen, bandRect);
//                    }
//                    colX += (int)width;
//                }
//            }
//        }

//        private void DrawSkeletonRows(Graphics g)
//        {
//            int y = _contentBounds.Y + _headerHeight + _bandHeight;
//            int visibleCount = (_contentBounds.Height - _headerHeight - _bandHeight) / _rowHeight;
//            int pulse = (int)(Math.Sin(Environment.TickCount / 200.0) * 20 + 30);

//            for (int i = 0; i < visibleCount; i++)
//            {
//                Rectangle rowRect = new Rectangle(_contentBounds.X, y, _contentBounds.Width, _rowHeight);
//                using (var sepPen = new Pen(Color.FromArgb(15, GetForegroundColor()), 1)) g.DrawLine(sepPen, rowRect.Left, rowRect.Bottom - 1, rowRect.Right, rowRect.Bottom - 1);

//                int colX = rowRect.X - _hScrollOffset;
//                foreach (var col in _columns)
//                {
//                    if (!col.Visible) continue;
//                    Rectangle skelRect = new Rectangle(colX + 12, y + (_rowHeight / 2) - 8, (int)col.Width - 24, 16);
//                    if (skelRect.Right > _contentBounds.X && skelRect.Left < _contentBounds.Right)
//                    {
//                        using (var skelBrush = new SolidBrush(Color.FromArgb(pulse, GetForegroundColor()))) g.FillPath(skelBrush, GetRoundedPath(skelRect, 4));
//                    }
//                    colX += (int)col.Width;
//                }
//                y += _rowHeight;
//            }
//        }

//        private void DrawHeader(Graphics g)
//        {
//            Rectangle headerRect = new Rectangle(_contentBounds.X, _contentBounds.Y + _bandHeight, _contentBounds.Width, _headerHeight);
//            int colX = headerRect.X - _hScrollOffset;
//            using (StringFormat sf = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Near, Trimming = StringTrimming.EllipsisCharacter })
//            using (SolidBrush textBrush = new SolidBrush(GetHeaderTextColor()))
//            using (Pen bottomLinePen = new Pen(GetHeaderSeparatorColor(), 1))
//            {
//                for (int i = 0; i < _columns.Count; i++)
//                {
//                    if (!_columns[i].Visible) continue;
//                    RectangleF cellRect = new RectangleF(colX + 12, headerRect.Y, Math.Max(1, _columns[i].Width - 24), headerRect.Height);
//                    if (cellRect.Right > headerRect.Left && cellRect.Left < headerRect.Right)
//                    {
//                        g.DrawString(_columns[i].Name, _headerFont, textBrush, cellRect, sf);
//                        if (_resizingColIndex == i) g.FillRectangle(new SolidBrush(GetAccentColor()), colX + _columns[i].Width - 4, headerRect.Y, 8, headerRect.Height);
//                    }
//                    colX += (int)_columns[i].Width;
//                }
//                g.DrawLine(bottomLinePen, headerRect.Left, headerRect.Bottom - 1, headerRect.Right, headerRect.Bottom - 1);
//            }
//        }

//        private void DrawRows(Graphics g)
//        {
//            if (_rowHeight <= 0) return;
//            Rectangle rowArea = new Rectangle(_contentBounds.X, _contentBounds.Y + _headerHeight + _bandHeight, _contentBounds.Width, _contentBounds.Height - _headerHeight - _bandHeight);
//            if (rowArea.Height <= 0) return;

//            int firstVisibleRow = (int)Math.Floor((double)_scrollOffset / _rowHeight);
//            int visibleRowCount = (int)Math.Ceiling((double)rowArea.Height / _rowHeight) + 2;
//            int totalRows = GetTotalRowCount();

//            using (StringFormat sf = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Near, Trimming = StringTrimming.EllipsisCharacter })
//            {
//                for (int i = firstVisibleRow; i < Math.Min(totalRows, firstVisibleRow + visibleRowCount); i++)
//                {
//                    if (i < 0) continue;
//                    int y = rowArea.Y + (i * _rowHeight) - _scrollOffset;

//                    int extraHeight = 0;
//                    if (_expandedRows.Contains(i) && GetRowDetailsHeight != null) extraHeight = GetRowDetailsHeight(i);

//                    Rectangle rowRect = new Rectangle(rowArea.X, y, rowArea.Width, _rowHeight + extraHeight);
//                    if (y + rowRect.Height < rowArea.Y || y > rowArea.Y + rowArea.Height) continue;

//                    bool isGhostRow = (_enableGhostRow && !_allowPagination && !_virtualMode && i == totalRows - 1);
//                    bool isDirty = _dirtyRows.Contains(i);

//                    DrawRowBackground(g, rowRect, i, isGhostRow, isDirty);
//                    if (!isGhostRow) DrawRowContent(g, rowRect, i, sf);
//                    else DrawGhostRowContent(g, rowRect, sf);

//                    if (extraHeight > 0 && DrawRowDetails != null)
//                    {
//                        Rectangle detailsRect = new Rectangle(rowArea.X + 12, y + _rowHeight, rowArea.Width - 24, extraHeight);
//                        DrawRowDetails(g, detailsRect, i);
//                    }
//                }
//            }

//            if (_selectedRowIndex >= 0 && _selectedRowIndex < totalRows)
//            {
//                int y = rowArea.Y + (_selectedRowIndex * _rowHeight) - _scrollOffset;
//                int extraHeight = _expandedRows.Contains(_selectedRowIndex) && GetRowDetailsHeight != null ? GetRowDetailsHeight(_selectedRowIndex) : 0;
//                Rectangle focusRect = new Rectangle(rowArea.X, y, rowArea.Width - 4, _rowHeight + extraHeight);

//                if (_frozenColumnCount > 0 && _columns.Count > 0)
//                {
//                    float frozenWidth = _columns.Take(_frozenColumnCount).Where(c => c.Visible).Sum(c => c.Width);
//                    focusRect.X += (int)frozenWidth;
//                    focusRect.Width -= (int)frozenWidth;
//                }
//                ControlPaint.DrawFocusRectangle(g, focusRect, GetAccentColor(), GetBackgroundColor());
//            }
//        }

//        private void DrawRowBackground(Graphics g, Rectangle rowRect, int rowIndex, bool isGhost, bool isDirty = false)
//        {
//            bool isHovered = (rowIndex == _hoveredRowIndex && _currentState != ControlState.Pressed);
//            bool isSelected = (rowIndex == _selectedRowIndex);

//            if (isDirty)
//            {
//                using (var dirtyBrush = new SolidBrush(Color.FromArgb(40, 255, 160, 0))) g.FillRectangle(dirtyBrush, rowRect);
//            }

//            using (var sepPen = new Pen(Color.FromArgb(15, GetForegroundColor()), 1)) g.DrawLine(sepPen, rowRect.Left, rowRect.Bottom - 1, rowRect.Right, rowRect.Bottom - 1);

//            switch (_controlStyle)
//            {
//                case DataGridStyle.DashboardPremium:
//                    using (var selBrush = new SolidBrush(Color.FromArgb(20, GetAccentColor())))
//                    using (var hovBrush = new SolidBrush(Color.FromArgb(10, GetAccentColor())))
//                    {
//                        if (isGhost) { using (var ghostBrush = new SolidBrush(Color.FromArgb(5, GetForegroundColor()))) g.FillRectangle(ghostBrush, rowRect); }
//                        else if (isSelected) g.FillRectangle(selBrush, rowRect);
//                        else if (isHovered) g.FillRectangle(hovBrush, rowRect);
//                    }
//                    break;
//                case DataGridStyle.MaterialFlat:
//                    Color matBg = Color.Transparent;
//                    if (isSelected) matBg = Color.FromArgb(255, GetAccentColor());
//                    else if (isHovered) matBg = Color.FromArgb(50, GetForegroundColor());
//                    if (matBg != Color.Transparent) using (var matBrush = new SolidBrush(matBg)) g.FillRectangle(matBrush, rowRect);
//                    break;
//            }
//        }

//        private void DrawRowContent(Graphics g, Rectangle rowRect, int rowIndex, StringFormat sf)
//        {
//            var rowData = GetRowData(rowIndex);
//            if (rowData == null) return;
//            int colX = rowRect.X - _hScrollOffset;

//            Color foreColor = GetForegroundColor();
//            Color backColor = Color.Transparent;

//            foreach (var rule in _formatRules)
//            {
//                int colIdx = _columns.FindIndex(c => c.Name == rule.ColumnName);
//                if (colIdx >= 0 && rowData.Length > colIdx && EvaluateRule(rule.Operator, rowData[colIdx], rule.Value))
//                {
//                    if (rule.BackColor != Color.Empty) backColor = rule.BackColor;
//                    if (rule.ForeColor != Color.Empty) foreColor = rule.ForeColor;
//                }
//            }

//            if (backColor != Color.Transparent)
//            {
//                using (var bgBrush = new SolidBrush(backColor)) g.FillRectangle(bgBrush, rowRect);
//            }

//            using (SolidBrush textBrush = new SolidBrush(foreColor))
//            {
//                for (int i = 0; i < _columns.Count; i++)
//                {
//                    if (!_columns[i].Visible) continue;
//                    float safeColWidth = Math.Max(1, _columns[i].Width - 24);
//                    RectangleF cellRect = new RectangleF(colX + 12, rowRect.Y, safeColWidth, rowRect.Height);

//                    if (cellRect.Right > rowRect.Left && cellRect.Left < rowRect.Right)
//                    {
//                        string val = rowData.Length > i ? rowData[i] : "";

//                        if (_columns[i].ColType == ColumnType.DataBar && double.TryParse(val, out double barVal))
//                        {
//                            double pct = (barVal - _columns[i].MinValue) / Math.Max(1, _columns[i].MaxValue - _columns[i].MinValue);
//                            pct = Math.Max(0, Math.Min(1, pct));
//                            int barWidth = (int)(safeColWidth * pct);
//                            using (var dataBarBrush = new LinearGradientBrush(cellRect, Color.FromArgb(100, GetAccentColor()), Color.FromArgb(255, GetAccentColor()), LinearGradientMode.Horizontal))
//                            {
//                                g.FillRectangle(dataBarBrush, new RectangleF(cellRect.X, cellRect.Y + 4, barWidth, cellRect.Height - 8));
//                            }
//                            g.DrawString(val, _cellFont, textBrush, cellRect, sf);
//                        }
//                        else if (_columns[i].ColType == ColumnType.Sparkline && !string.IsNullOrWhiteSpace(val))
//                        {
//                            var parts = val.Split(',');
//                            var sparkData = parts.Select(p => double.TryParse(p, out double d) ? d : 0).ToArray();
//                            if (sparkData.Length > 1)
//                            {
//                                double min = sparkData.Min();
//                                double max = sparkData.Max();
//                                float stepX = safeColWidth / (sparkData.Length - 1);
//                                using (var sparkPen = new Pen(GetAccentColor(), 1.5f))
//                                {
//                                    PointF[] points = new PointF[sparkData.Length];
//                                    for (int p = 0; p < sparkData.Length; p++)
//                                    {
//                                        float px = cellRect.X + (p * stepX);
//                                        float py = cellRect.Y + cellRect.Height - (float)((sparkData[p] - min) / Math.Max(0.1, max - min)) * (cellRect.Height - 10) - 5;
//                                        points[p] = new PointF(px, py);
//                                    }
//                                    g.DrawLines(sparkPen, points);
//                                }
//                            }
//                        }
//                        else
//                        {
//                            if (!string.IsNullOrEmpty(_searchQuery) && val.IndexOf(_searchQuery, StringComparison.OrdinalIgnoreCase) >= 0)
//                            {
//                                string lowerVal = val.ToLower();
//                                string lowerQuery = _searchQuery.ToLower();
//                                int idx = lowerVal.IndexOf(lowerQuery);
//                                using (Font highlightFont = new Font(_cellFont, FontStyle.Bold))
//                                using (SolidBrush highlightBrush = new SolidBrush(GetAccentColor()))
//                                {
//                                    string before = val.Substring(0, idx);
//                                    string match = val.Substring(idx, _searchQuery.Length);
//                                    string after = val.Substring(idx + _searchQuery.Length);
//                                    g.DrawString(before, _cellFont, textBrush, cellRect, sf);
//                                    SizeF beforeSize = g.MeasureString(before, _cellFont);
//                                    RectangleF matchRect = new RectangleF(cellRect.X + beforeSize.Width, cellRect.Y, Math.Max(1, cellRect.Width - beforeSize.Width), cellRect.Height);
//                                    g.DrawString(match, highlightFont, highlightBrush, matchRect, sf);
//                                    SizeF matchSize = g.MeasureString(match, highlightFont);
//                                    RectangleF afterRect = new RectangleF(matchRect.X + matchSize.Width, cellRect.Y, Math.Max(1, cellRect.Width - (beforeSize.Width + matchSize.Width)), cellRect.Height);
//                                    g.DrawString(after, _cellFont, textBrush, afterRect, sf);
//                                }
//                            }
//                            else g.DrawString(val, _cellFont, textBrush, cellRect, sf);
//                        }
//                    }
//                    colX += (int)_columns[i].Width;
//                }
//            }

//            if (_frozenColumnCount > 0 && _hScrollOffset > 0)
//            {
//                float frozenWidth = _columns.Take(_frozenColumnCount).Where(c => c.Visible).Sum(c => c.Width);
//                Rectangle frozenRect = new Rectangle(rowRect.X, rowRect.Y, (int)frozenWidth, rowRect.Height);

//                using (var frozenBg = new SolidBrush(backColor != Color.Transparent ? backColor : GetBackgroundColor()))
//                using (var frozenLine = new Pen(GetHeaderSeparatorColor(), 2))
//                {
//                    g.FillRectangle(frozenBg, frozenRect);
//                    g.DrawLine(frozenLine, frozenRect.Right, frozenRect.Top, frozenRect.Right, frozenRect.Bottom);

//                    int fColX = rowRect.X;
//                    using (SolidBrush textBrush = new SolidBrush(foreColor))
//                    {
//                        for (int i = 0; i < _frozenColumnCount; i++)
//                        {
//                            if (!_columns[i].Visible) continue;
//                            float safeColWidth = Math.Max(1, _columns[i].Width - 24);
//                            RectangleF cellRect = new RectangleF(fColX + 12, rowRect.Y, safeColWidth, rowRect.Height);
//                            string val = rowData.Length > i ? rowData[i] : "";

//                            if (_columns[i].ColType == ColumnType.DataBar && double.TryParse(val, out double barVal))
//                            {
//                                double pct = (barVal - _columns[i].MinValue) / Math.Max(1, _columns[i].MaxValue - _columns[i].MinValue);
//                                pct = Math.Max(0, Math.Min(1, pct));
//                                int barWidth = (int)(safeColWidth * pct);
//                                using (var dataBarBrush = new LinearGradientBrush(cellRect, Color.FromArgb(100, GetAccentColor()), Color.FromArgb(255, GetAccentColor()), LinearGradientMode.Horizontal))
//                                {
//                                    g.FillRectangle(dataBarBrush, new RectangleF(cellRect.X, cellRect.Y + 4, barWidth, cellRect.Height - 8));
//                                }
//                                g.DrawString(val, _cellFont, textBrush, cellRect, sf);
//                            }
//                            else if (_columns[i].ColType == ColumnType.Sparkline && !string.IsNullOrWhiteSpace(val))
//                            {
//                                var parts = val.Split(',');
//                                var sparkData = parts.Select(p => double.TryParse(p, out double d) ? d : 0).ToArray();
//                                if (sparkData.Length > 1)
//                                {
//                                    double min = sparkData.Min();
//                                    double max = sparkData.Max();
//                                    float stepX = safeColWidth / (sparkData.Length - 1);
//                                    using (var sparkPen = new Pen(GetAccentColor(), 1.5f))
//                                    {
//                                        PointF[] points = new PointF[sparkData.Length];
//                                        for (int p = 0; p < sparkData.Length; p++)
//                                        {
//                                            float px = cellRect.X + (p * stepX);
//                                            float py = cellRect.Y + cellRect.Height - (float)((sparkData[p] - min) / Math.Max(0.1, max - min)) * (cellRect.Height - 10) - 5;
//                                            points[p] = new PointF(px, py);
//                                        }
//                                        g.DrawLines(sparkPen, points);
//                                    }
//                                }
//                            }
//                            else
//                            {
//                                g.DrawString(val, _cellFont, textBrush, cellRect, sf);
//                            }
//                            fColX += (int)_columns[i].Width;
//                        }
//                    }
//                }
//            }
//        }

//        private void DrawGhostRowContent(Graphics g, Rectangle rowRect, StringFormat sf)
//        {
//            int colX = rowRect.X - _hScrollOffset;
//            using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(100, GetForegroundColor())))
//            using (Font italicFont = new Font(_cellFont, FontStyle.Italic))
//            {
//                for (int i = 0; i < _columns.Count; i++)
//                {
//                    if (!_columns[i].Visible) continue;
//                    float safeColWidth = Math.Max(1, _columns[i].Width - 24);
//                    RectangleF cellRect = new RectangleF(colX + 12, rowRect.Y, safeColWidth, rowRect.Height);
//                    if (cellRect.Right > rowRect.Left && cellRect.Left < rowRect.Right)
//                    {
//                        g.DrawString("Enter " + _columns[i].Name + "...", italicFont, textBrush, cellRect, sf);
//                    }
//                    colX += (int)_columns[i].Width;
//                }
//            }
//        }

//        private void DrawPaginationFooter(Graphics g)
//        {
//            Rectangle footerRect = new Rectangle(_contentBounds.X, _contentBounds.Bottom + _footerHeight + 4, _contentBounds.Width, _paginationHeight - 4);
//            using (var bgBrush = new SolidBrush(Color.FromArgb(10, GetForegroundColor())))
//            using (var textBrush = new SolidBrush(GetForegroundColor()))
//            using (var sf = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Center })
//            {
//                g.FillPath(bgBrush, GetRoundedPath(footerRect, 4));

//                int totalCount = _virtualMode ? _virtualRowCount : _filteredRows.Count;
//                string pageText = $"Page {_currentPage} of {TotalPages}   ({totalCount} total rows)";
//                g.DrawString(pageText, _cellFont, textBrush, footerRect, sf);

//                _btnPrevPage = new Rectangle(footerRect.Right - 100, footerRect.Y + 5, 40, footerRect.Height - 10);
//                _btnNextPage = new Rectangle(footerRect.Right - 50, footerRect.Y + 5, 40, footerRect.Height - 10);

//                using (var btnBrush = new SolidBrush(GetAccentColor()))
//                using (var btnTextBrush = new SolidBrush(Color.White))
//                {
//                    if (_currentPage > 1) { g.FillPath(btnBrush, GetRoundedPath(_btnPrevPage, 4)); g.DrawString("<", _headerFont, btnTextBrush, _btnPrevPage, sf); }
//                    if (_currentPage < TotalPages) { g.FillPath(btnBrush, GetRoundedPath(_btnNextPage, 4)); g.DrawString(">", _headerFont, btnTextBrush, _btnNextPage, sf); }
//                }
//            }
//        }

//        private void DrawFooterSummaries(Graphics g)
//        {
//            Rectangle footerRect = new Rectangle(_contentBounds.X, _contentBounds.Bottom + 4, _contentBounds.Width, _footerHeight);
//            int colX = footerRect.X - _hScrollOffset;
//            using (var bgBrush = new SolidBrush(Color.FromArgb(_themeMode == ThemeMode.Light ? 240 : 30, GetBackgroundColor())))
//            using (var pen = new Pen(GetHeaderSeparatorColor(), 1))
//            using (var textBrush = new SolidBrush(GetForegroundColor()))
//            using (var boldFont = new Font(_cellFont, FontStyle.Bold))
//            using (var sf = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Near })
//            {
//                g.FillPath(bgBrush, GetRoundedPath(footerRect, 4));
//                g.DrawLine(pen, footerRect.Left, footerRect.Top, footerRect.Right, footerRect.Top);
//                for (int i = 0; i < _columns.Count; i++)
//                {
//                    if (!_columns[i].Visible) continue;
//                    RectangleF cellRect = new RectangleF(colX + 12, footerRect.Y, Math.Max(1, _columns[i].Width - 24), footerRect.Height);
//                    if (cellRect.Right > footerRect.Left && cellRect.Left < footerRect.Right)
//                    {
//                        var summary = _summaries.FirstOrDefault(s => s.ColumnName == _columns[i].Name);
//                        if (summary != null && summary.SummaryType != SummaryType.None)
//                        {
//                            string val = CalculateSummary(summary, i);
//                            g.DrawString(val, boldFont, textBrush, cellRect, sf);
//                        }
//                    }
//                    colX += (int)_columns[i].Width;
//                }
//            }
//        }

//        private string CalculateSummary(ColumnSummary summary, int colIndex)
//        {
//            if (_virtualMode) return "N/A";
//            var values = _filteredRows.Select(r => r.Length > colIndex ? r[colIndex] : null).Where(v => v != null).ToList();
//            if (values.Count == 0) return "";
//            var nums = new List<double>(); foreach (var v in values) if (double.TryParse(v, out double d)) nums.Add(d);
//            if (summary.SummaryType == SummaryType.Count) return values.Count.ToString();
//            if (nums.Count > 0) { switch (summary.SummaryType) { case SummaryType.Sum: return nums.Sum().ToString("N2"); case SummaryType.Avg: return nums.Average().ToString("N2"); case SummaryType.Min: return nums.Min().ToString("N2"); case SummaryType.Max: return nums.Max().ToString("N2"); } }
//            return "";
//        }

//        private void DrawOuterBorder(Graphics g)
//        {
//            using (GraphicsPath path = GetRoundedPath(ClientRectangle, 8))
//            {
//                switch (_controlStyle)
//                {
//                    case DataGridStyle.DashboardPremium: using (var borderPen = new Pen(Color.FromArgb(_themeMode == ThemeMode.Light ? 20 : 40, GetForegroundColor()), 1)) g.DrawPath(borderPen, path); break;
//                    case DataGridStyle.MaterialFlat: break;
//                    case DataGridStyle.SoftNeumorphic: using (var lightPen = new Pen(GetNeumorphicLightColor(), 2)) using (var darkPen = new Pen(GetNeumorphicDarkColor(), 2)) { g.DrawPath(lightPen, path); g.TranslateTransform(1, 1); g.DrawPath(darkPen, path); g.ResetTransform(); } break;
//                    case DataGridStyle.CyberpunkIndustrial: using (var glowPen = new Pen(Color.FromArgb(40, GetAccentColor()), 4)) using (var corePen = new Pen(Color.FromArgb(255, GetAccentColor()), 1)) { g.DrawPath(glowPen, path); g.DrawPath(corePen, path); } break;
//                }
//            }
//        }

//        private void DrawScrollbar(Graphics g)
//        {
//            if (_scrollThumbBounds == Rectangle.Empty) return;
//            using (GraphicsPath thumbPath = GetRoundedPath(_scrollThumbBounds, 3))
//            using (var thumbBrush = new SolidBrush(Color.FromArgb(180, GetAccentColor()))) g.FillPath(thumbBrush, thumbPath);
//        }

//        private void DrawHScrollbar(Graphics g)
//        {
//            if (_hScrollThumbBounds == Rectangle.Empty) return;
//            using (GraphicsPath thumbPath = GetRoundedPath(_hScrollThumbBounds, 3))
//            using (var thumbBrush = new SolidBrush(Color.FromArgb(180, GetAccentColor()))) g.FillPath(thumbBrush, thumbPath);
//        }
//        #endregion

//        #region COLORS
//        private Color GetBackgroundColor() { switch (_controlStyle) { case DataGridStyle.DashboardPremium: return _themeMode == ThemeMode.Light ? Color.FromArgb(248, 250, 252) : Color.FromArgb(22, 22, 26); case DataGridStyle.FluentGlass: return _themeMode == ThemeMode.Light ? Color.FromArgb(243, 244, 246) : Color.FromArgb(28, 28, 32); case DataGridStyle.MaterialFlat: return _themeMode == ThemeMode.Light ? Color.FromArgb(255, 255, 255) : Color.FromArgb(18, 18, 18); case DataGridStyle.SoftNeumorphic: return _themeMode == ThemeMode.Light ? Color.FromArgb(224, 229, 236) : Color.FromArgb(32, 38, 48); case DataGridStyle.CyberpunkIndustrial: return Color.FromArgb(12, 12, 14); default: return Color.White; } }
//        private SolidBrush GetBackgroundBrush() => new SolidBrush(GetBackgroundColor());
//        private Color GetForegroundColor() { switch (_controlStyle) { case DataGridStyle.CyberpunkIndustrial: return Color.FromArgb(230, 240, 255); case DataGridStyle.SoftNeumorphic: return _themeMode == ThemeMode.Light ? Color.FromArgb(50, 60, 70) : Color.FromArgb(220, 230, 240); default: return _themeMode == ThemeMode.Light ? Color.FromArgb(30, 30, 30) : Color.FromArgb(240, 240, 240); } }
//        private Color GetHeaderTextColor() { switch (_controlStyle) { case DataGridStyle.CyberpunkIndustrial: return GetAccentColor(); default: return _themeMode == ThemeMode.Light ? Color.FromArgb(100, 110, 120) : Color.FromArgb(160, 160, 160); } }
//        private Color GetHeaderSeparatorColor() => _themeMode == ThemeMode.Light ? Color.FromArgb(220, 220, 220) : Color.FromArgb(40, 40, 40);
//        private Color GetAccentColor() { switch (_controlStyle) { case DataGridStyle.DashboardPremium: return Color.FromArgb(0, 120, 212); case DataGridStyle.FluentGlass: return Color.FromArgb(0, 180, 255); case DataGridStyle.MaterialFlat: return Color.FromArgb(98, 0, 238); case DataGridStyle.SoftNeumorphic: return Color.FromArgb(255, 87, 51); case DataGridStyle.CyberpunkIndustrial: return Color.FromArgb(0, 255, 204); default: return Color.Blue; } }
//        private Color GetNeumorphicLightColor() => _themeMode == ThemeMode.Light ? Color.FromArgb(255, 255, 255) : Color.FromArgb(48, 54, 64);
//        private Color GetNeumorphicDarkColor() => _themeMode == ThemeMode.Light ? Color.FromArgb(163, 177, 198) : Color.FromArgb(12, 18, 24);
//        #endregion

//        #region HELPERS
//        private GraphicsPath GetRoundedPath(Rectangle rect, int radius) { GraphicsPath path = new GraphicsPath(); if (rect.Width <= 0 || rect.Height <= 0) return path; int r = Math.Max(0, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2)); if (r <= 0) { path.AddRectangle(rect); return path; } path.AddArc(rect.X, rect.Y, r * 2, r * 2, 180, 90); path.AddArc(rect.Right - r * 2, rect.Y, r * 2, r * 2, 270, 90); path.AddArc(rect.Right - r * 2, rect.Bottom - r * 2, r * 2, r * 2, 0, 90); path.AddArc(rect.X, rect.Bottom - r * 2, r * 2, r * 2, 90, 90); path.CloseFigure(); return path; }

//        private bool EvaluateRule(string op, string cellVal, string targetVal)
//        {
//            if (string.IsNullOrEmpty(cellVal) || string.IsNullOrEmpty(targetVal)) return false;
//            if (double.TryParse(cellVal, out double c) && double.TryParse(targetVal, out double t))
//            {
//                switch (op) { case ">": return c > t; case "<": return c < t; case "==": return c == t; case "!=": return c != t; case ">=": return c >= t; case "<=": return c <= t; }
//            }
//            else { switch (op) { case "==": return cellVal == targetVal; case "!=": return cellVal != targetVal; } }
//            return false;
//        }
//        #endregion

//        #region EXPORT
//        public void ShowExportDialog(DataFormat presetFormat = DataFormat.CSV)
//        {
//            using (var sfd = new SaveFileDialog())
//            {
//                sfd.Filter = "CSV (*.csv)|*.csv|JSON (*.json)|*.json|XML (*.xml)|*.xml|PDF (*.pdf)|*.pdf";
//                sfd.FilterIndex = presetFormat == DataFormat.JSON ? 2 : presetFormat == DataFormat.XML ? 3 : presetFormat == DataFormat.PDF ? 4 : 1;

//                if (sfd.ShowDialog() == DialogResult.OK)
//                {
//                    DataFormat format; switch (sfd.FilterIndex) { case 2: format = DataFormat.JSON; break; case 3: format = DataFormat.XML; break; case 4: format = DataFormat.PDF; break; default: format = DataFormat.CSV; break; }
//                    ExportData(sfd.FileName, format);
//                }
//            }
//        }

//        public void ExportData(string filePath, DataFormat format) { try { if (format == DataFormat.CSV) ExportCSV(filePath); else if (format == DataFormat.JSON) ExportJSON(filePath); else if (format == DataFormat.XML) ExportXML(filePath); else if (format == DataFormat.PDF) ExportPDF(filePath); MessageBox.Show("Export successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); } catch (Exception ex) { MessageBox.Show($"Export failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); } }
//        private void ExportCSV(string filePath) { var sb = new StringBuilder(); sb.AppendLine(string.Join(",", _columns.Select(c => c.Name))); foreach (var row in _filteredRows) sb.AppendLine(string.Join(",", row)); File.WriteAllText(filePath, sb.ToString()); }
//        private void ExportJSON(string filePath) { var sb = new StringBuilder(); sb.Append("{\"headers\":["); sb.Append(string.Join(",", _columns.Select(c => $"\"{c.Name}\""))); sb.Append("],\"rows\":["); for (int i = 0; i < _filteredRows.Count; i++) { sb.Append("[" + string.Join(",", _filteredRows[i].Select(c => $"\"{c.Replace("\\", "\\\\").Replace("\"", "\\\"")}\"")) + "]"); if (i < _filteredRows.Count - 1) sb.Append(","); } sb.Append("]}"); File.WriteAllText(filePath, sb.ToString()); }
//        private void ExportXML(string filePath) { var doc = new XDocument(new XElement("GridData")); var headersEl = new XElement("Headers"); foreach (var c in _columns) headersEl.Add(new XElement("Header", c.Name)); doc.Root.Add(headersEl); var rowsEl = new XElement("Rows"); foreach (var row in _filteredRows) { var rowEl = new XElement("Row"); foreach (var cell in row) rowEl.Add(new XElement("Cell", cell)); rowsEl.Add(rowEl); } doc.Root.Add(rowsEl); doc.Save(filePath); }
//        private void ExportPDF(string filePath) { using (var stream = new FileStream(filePath, FileMode.Create)) using (var writer = new StreamWriter(stream)) { writer.Write("%PDF-1.4\n1 0 obj<</Type/Catalog/Pages 2 0 R>>endobj\n2 0 obj<</Type/Pages/Kids[3 0 R]/Count 1>>endobj\n3 0 obj<</Type/Page/Parent 2 0 R/MediaBox[0 0 612 792]/Contents 4 0 R/Resources<</Font<</F1 5 0 R>>>>>>endobj\n"); var content = new StringBuilder(); content.Append("BT /F1 12 Tf 50 750 Td 14 TL\n"); content.Append(string.Join("    ", _columns.Select(c => c.Name)) + " Tj T*\n"); foreach (var row in _filteredRows) content.Append(string.Join("    ", row) + " Tj T*\n"); content.Append("ET\n"); string contentStr = content.ToString(); writer.Write($"4 0 obj<</Length {contentStr.Length}>>stream\n{contentStr}endstream endobj\n5 0 obj<</Type/Font/Subtype/Type1/BaseFont/Helvetica>>endobj\nxref\n0 6\n0000000000 65535 f \n0000000009 00000 n \n0000000058 00000 n \n0000000115 00000 n \n0000000266 00000 n \n0000000356 00000 n \ntrailer<</Size 6/Root 1 0 R>>\nstartxref\n406\n%%EOF"); } }
//        #endregion

//        #region KEYBOARD, MOUSE, UNDO & CLIPBOARD
//        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
//        {
//            if (keyData == (Keys.Control | Keys.C)) { CopyToClipboard(); return true; }
//            if (keyData == (Keys.Control | Keys.V)) { PasteFromClipboard(); return true; }
//            if (keyData == (Keys.Control | Keys.Z)) { Undo(); return true; }
//            if (keyData == (Keys.Control | Keys.Y)) { Redo(); return true; }

//            if (keyData == Keys.Down) { _selectedRowIndex = Math.Min(GetTotalRowCount() - 1, _selectedRowIndex + 1); ScrollToRow(_selectedRowIndex); Invalidate(); return true; }
//            if (keyData == Keys.Up) { _selectedRowIndex = Math.Max(0, _selectedRowIndex - 1); ScrollToRow(_selectedRowIndex); Invalidate(); return true; }
//            if (keyData == Keys.Right) { _hScrollOffset += 50; ClampHScroll(); Invalidate(); return true; }
//            if (keyData == Keys.Left) { _hScrollOffset -= 50; ClampHScroll(); Invalidate(); return true; }
//            if (keyData == Keys.Enter) { ToggleRowDetails(_selectedRowIndex); return true; }

//            return base.ProcessCmdKey(ref msg, keyData);
//        }

//        private void ScrollToRow(int rowIndex)
//        {
//            int visibleHeight = _contentBounds.Height - _headerHeight - _bandHeight;
//            if (rowIndex * _rowHeight < _scrollOffset) _scrollOffset = rowIndex * _rowHeight;
//            else if ((rowIndex + 1) * _rowHeight > _scrollOffset + visibleHeight) _scrollOffset = (rowIndex + 1) * _rowHeight - visibleHeight;
//            ClampScroll();
//        }

//        private void CopyToClipboard()
//        {
//            if (_selectedRowIndex < 0 || _selectedRowIndex >= _pagedRows.Count) return;
//            var row = _pagedRows[_selectedRowIndex];
//            string data = string.Join("\t", row);
//            try { Clipboard.SetText(data); } catch { }
//        }

//        private void PasteFromClipboard()
//        {
//            if (_selectedRowIndex < 0 || !Clipboard.ContainsText()) return;
//            string[] lines = Clipboard.GetText().Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
//            for (int i = 0; i < lines.Length; i++)
//            {
//                int targetRow = _selectedRowIndex + i;
//                if (targetRow >= _pagedRows.Count) break;
//                string[] cells = lines[i].Split('\t');
//                for (int c = 0; c < cells.Length && c < _columns.Count; c++)
//                {
//                    string oldVal = _pagedRows[targetRow].Length > c ? _pagedRows[targetRow][c] : "";
//                    string newVal = cells[c];
//                    _pagedRows[targetRow][c] = newVal;
//                    _undoStack.Push(new UndoState { Row = targetRow, Col = c, OldValue = oldVal, NewValue = newVal });
//                    _redoStack.Clear();
//                    _dirtyRows.Add(targetRow);
//                }
//            }
//            Invalidate();
//        }

//        public void Undo()
//        {
//            if (_undoStack.Count == 0) return;
//            var state = _undoStack.Pop();
//            if (_pagedRows.Count > state.Row && _pagedRows[state.Row].Length > state.Col)
//            {
//                _pagedRows[state.Row][state.Col] = state.OldValue;
//                _redoStack.Push(state);
//                _dirtyRows.Add(state.Row);
//                Invalidate();
//            }
//        }

//        public void Redo()
//        {
//            if (_redoStack.Count == 0) return;
//            var state = _redoStack.Pop();
//            if (_pagedRows.Count > state.Row && _pagedRows[state.Row].Length > state.Col)
//            {
//                _pagedRows[state.Row][state.Col] = state.NewValue;
//                _undoStack.Push(state);
//                _dirtyRows.Add(state.Row);
//                Invalidate();
//            }
//        }

//        protected override void OnMouseMove(MouseEventArgs e)
//        {
//            base.OnMouseMove(e);
//            if (_isScrolling) { UpdateScrollPosition(e.Y); return; }
//            if (_isHScrolling) { UpdateHScrollPosition(e.X); return; }

//            if (_resizingColIndex >= 0 && e.Button == MouseButtons.Left)
//            {
//                float diff = e.X - (_contentBounds.X + _columns.Take(_resizingColIndex).Sum(c => c.Visible ? c.Width : 0)) - _initialColWidth;
//                _columns[_resizingColIndex].Width = Math.Max(20, _initialColWidth + diff);
//                Invalidate();
//                return;
//            }

//            int resizeIdx = GetResizeIndex(e.Location);
//            Cursor = resizeIdx >= 0 ? Cursors.SizeWE : Cursors.Default;

//            int newHoveredRow = GetRowAtPosition(e.Location);
//            int newHoveredCol = GetColIndexAtPosition(e.Location);
//            if (newHoveredRow != _hoveredRowIndex || newHoveredCol != _hoveredColIndex)
//            {
//                _hoveredRowIndex = newHoveredRow;
//                _hoveredColIndex = newHoveredCol;
//                _currentState = newHoveredRow != -1 ? ControlState.Hover : ControlState.Normal;
//                Invalidate();
//            }
//        }

//        private int GetResizeIndex(Point p)
//        {
//            if (p.Y < _contentBounds.Y + _headerHeight + _bandHeight && p.Y > _contentBounds.Y + _bandHeight)
//            {
//                int colX = _contentBounds.X - _hScrollOffset;
//                for (int i = 0; i < _columns.Count; i++)
//                {
//                    if (!_columns[i].Visible) continue;
//                    if (p.X >= colX + _columns[i].Width - 5 && p.X <= colX + _columns[i].Width + 5) return i;
//                    colX += (int)_columns[i].Width;
//                }
//            }
//            return -1;
//        }

//        protected override void OnMouseDown(MouseEventArgs e)
//        {
//            base.OnMouseDown(e);
//            Focus();

//            if (_allowPagination)
//            {
//                if (_btnPrevPage.Contains(e.Location) && _currentPage > 1) { CurrentPage--; return; }
//                if (_btnNextPage.Contains(e.Location) && _currentPage < TotalPages) { CurrentPage++; return; }
//            }

//            int resizeIdx = GetResizeIndex(e.Location);
//            if (resizeIdx >= 0)
//            {
//                _resizingColIndex = resizeIdx;
//                _initialColWidth = _columns[resizeIdx].Width;
//                return;
//            }

//            if (e.Button == MouseButtons.Right && EnableDataContextMenu)
//            {
//                _menuCol = GetColIndexAtPosition(e.Location);
//                _menuRow = GetRowAtPosition(e.Location);

//                if (IsOnHeader(e.Location)) { _headerMenu.Show(this, e.Location); }
//                else
//                {
//                    if (_menuRow != -1) _selectedRowIndex = _menuRow;
//                    _cellMenu.Show(this, e.Location);
//                }
//                Invalidate();
//                return;
//            }

//            if (_scrollThumbBounds.Contains(e.Location) && _scrollThumbBounds != Rectangle.Empty)
//            {
//                _isScrolling = true; Cursor = Cursors.SizeNS; _currentState = ControlState.Pressed; Invalidate(); return;
//            }

//            if (_hScrollThumbBounds.Contains(e.Location) && _hScrollThumbBounds != Rectangle.Empty)
//            {
//                _isHScrolling = true; Cursor = Cursors.SizeWE; _currentState = ControlState.Pressed; Invalidate(); return;
//            }

//            int clickedRow = GetRowAtPosition(e.Location);
//            if (clickedRow != -1)
//            {
//                if (_enableGhostRow && !_allowPagination && !_virtualMode && clickedRow == GetTotalRowCount() - 1)
//                {
//                    _filteredRows.Add(new string[_columns.Count]);
//                    _rows.Add(new string[_columns.Count]);
//                    _selectedRowIndex = clickedRow;
//                }
//                else _selectedRowIndex = clickedRow;
//                _currentState = ControlState.Pressed; Invalidate();
//            }
//        }

//        protected override void OnMouseUp(MouseEventArgs e)
//        {
//            base.OnMouseUp(e);
//            _isScrolling = false; _isHScrolling = false; _resizingColIndex = -1; Cursor = Cursors.Default;
//            _currentState = _hoveredRowIndex != -1 ? ControlState.Hover : ControlState.Normal;
//            Invalidate();
//        }

//        protected override void OnMouseLeave(EventArgs e)
//        {
//            base.OnMouseLeave(e);
//            _hoveredRowIndex = -1; _hoveredColIndex = -1; _currentState = ControlState.Normal; Cursor = Cursors.Default; Invalidate();
//        }

//        protected override void OnMouseWheel(MouseEventArgs e)
//        {
//            base.OnMouseWheel(e);
//            if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
//            {
//                _hScrollOffset += (e.Delta > 0 ? 50 : -50);
//                ClampHScroll();
//            }
//            else
//            {
//                _kineticVelocity += e.Delta / 4f;
//                if (!_kineticTimer.Enabled) _kineticTimer.Start();
//            }
//        }

//        private void ClampScroll()
//        {
//            int visibleHeight = _contentBounds.Height - _headerHeight - _bandHeight;
//            int totalContentHeight = GetTotalRowCount() * _rowHeight;
//            int maxScroll = Math.Max(0, totalContentHeight - visibleHeight);
//            _scrollOffset = Math.Max(0, Math.Min(_scrollOffset, maxScroll));
//        }

//        private void ClampHScroll()
//        {
//            float totalColWidth = _columns.Where(c => c.Visible).Sum(c => c.Width);
//            int maxScroll = Math.Max(0, (int)(totalColWidth - _contentBounds.Width));
//            _hScrollOffset = Math.Max(0, Math.Min(_hScrollOffset, maxScroll));
//            Invalidate();
//        }

//        private bool IsOnHeader(Point p) { Rectangle headerRect = new Rectangle(_contentBounds.X, _contentBounds.Y + _bandHeight, _contentBounds.Width, _headerHeight); return headerRect.Contains(p); }
//        private int GetColIndexAtPosition(Point p) { int colX = _contentBounds.X - _hScrollOffset; for (int i = 0; i < _columns.Count; i++) { if (!_columns[i].Visible) continue; if (p.X >= colX && p.X < colX + _columns[i].Width) return i; colX += (int)_columns[i].Width; } return -1; }
//        private int GetRowAtPosition(Point p) { if (!_contentBounds.Contains(p)) return -1; int relativeY = p.Y - (_contentBounds.Y + _headerHeight + _bandHeight) + _scrollOffset; if (relativeY < 0) return -1; int rowIndex = relativeY / _rowHeight; if (rowIndex >= 0 && rowIndex < GetTotalRowCount()) return rowIndex; return -1; }
//        private void UpdateScrollPosition(int mouseY) { int visibleHeight = _contentBounds.Height - _headerHeight - _bandHeight; int totalContentHeight = GetTotalRowCount() * _rowHeight; int maxScroll = totalContentHeight - visibleHeight; if (maxScroll <= 0) return; int thumbHeight = _scrollThumbBounds.Height; int trackHeight = _scrollTrackBounds.Height - thumbHeight; int relativeMouseY = mouseY - _scrollTrackBounds.Y - (thumbHeight / 2); relativeMouseY = Math.Max(0, Math.Min(relativeMouseY, trackHeight)); float scrollRatio = (float)relativeMouseY / Math.Max(1, trackHeight); _scrollOffset = (int)(scrollRatio * maxScroll); Invalidate(); }
//        private void UpdateHScrollPosition(int mouseX) { float totalColWidth = _columns.Where(c => c.Visible).Sum(c => c.Width); int maxScroll = (int)(totalColWidth - _contentBounds.Width); if (maxScroll <= 0) return; int thumbWidth = _hScrollThumbBounds.Width; int trackWidth = _hScrollTrackBounds.Width - thumbWidth; int relativeMouseX = mouseX - _hScrollTrackBounds.X - (thumbWidth / 2); relativeMouseX = Math.Max(0, Math.Min(relativeMouseX, trackWidth)); float scrollRatio = (float)relativeMouseX / Math.Max(1, trackWidth); _hScrollOffset = (int)(scrollRatio * maxScroll); Invalidate(); }

//        protected override void Dispose(bool disposing) { if (disposing) { _headerFont?.Dispose(); _cellFont?.Dispose(); _headerMenu?.Dispose(); _cellMenu?.Dispose(); _kineticTimer?.Dispose(); } base.Dispose(disposing); }
//        #endregion
//    }
//}

















using GRIT.UI.Controls.WinForms.DataGrid.Enums;
using GRIT.UI.Controls.WinForms.DataGrid.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

using MethodInvoker = System.Windows.Forms.MethodInvoker;


namespace GRIT.UI.Controls.WinForms.DataGrid
{
    [DebuggerStepThrough]
    [ToolboxItem(true)]
    [DefaultProperty("DataSource")]
    [Description("A highly customized, hardware-accelerated DataGridView replacement with Virtual Pagination.")]
    public partial class ModernDataGridView : Control
    {
        #region INTERNAL STRUCTS
        private struct UndoState { public int Row; public int Col; public string OldValue; public string NewValue; }
        #endregion

        #region FIELDS
        private ThemeMode _themeMode = ThemeMode.Light;
        private DataGridStyle _controlStyle = DataGridStyle.DashboardPremium;
        private ControlState _currentState = ControlState.Normal;

        private List<ColumnInfo> _columns = new List<ColumnInfo>();
        private List<string[]> _rows = new List<string[]>();
        private List<string[]> _filteredRows = new List<string[]>();
        private List<string[]> _pagedRows = new List<string[]>();

        private HashSet<int> _dirtyRows = new HashSet<int>();
        private HashSet<int> _expandedRows = new HashSet<int>();
        private Stack<UndoState> _undoStack = new Stack<UndoState>();
        private Stack<UndoState> _redoStack = new Stack<UndoState>();

        private int _hoveredRowIndex = -1;
        private int _hoveredColIndex = -1;
        private int _selectedRowIndex = -1;

        private int _menuRow = -1;
        private int _menuCol = -1;

        private int _scrollOffset = 0;
        private int _hScrollOffset = 0;
        private int _rowHeight = 42;
        private int _headerHeight = 48;
        private int _bandHeight = 0;
        private int _groupPanelHeight = 0;
        private int _footerHeight = 0;
        private int _paginationHeight = 0;

        private int _frozenColumnCount = 0;
        private int _frozenRowCount = 0;

        private Rectangle _contentBounds;
        private Rectangle _scrollTrackBounds;
        private Rectangle _scrollThumbBounds;
        private Rectangle _hScrollTrackBounds;
        private Rectangle _hScrollThumbBounds;
        private Rectangle _btnPrevPage;
        private Rectangle _btnNextPage;

        private bool _isScrolling = false;
        private bool _isHScrolling = false;
        private int _resizingColIndex = -1;
        private float _initialColWidth = 0;

        private Font _headerFont;
        private Font _cellFont;
        private ContextMenuStrip _headerMenu;
        private ContextMenuStrip _cellMenu;
        private Timer _kineticTimer;
        private float _kineticVelocity = 0;

        private bool _virtualMode = false;
        private int _virtualRowCount = 0;
        private Dictionary<int, string[]> _virtualCache = new Dictionary<int, string[]>();
        private HashSet<int> _pendingRequests = new HashSet<int>();
        private Dictionary<Type, PropertyInfo[]> _reflectionCache = new Dictionary<Type, PropertyInfo[]>();

        private string _searchQuery = "";
        private List<string> _groupedColumns = new List<string>();
        private List<Band> _bands = new List<Band>();
        private List<FormatRule> _formatRules = new List<FormatRule>();
        private List<ColumnSummary> _summaries = new List<ColumnSummary>();
        private Dictionary<string, List<string>> _activeFilters = new Dictionary<string, List<string>>();

        private object _dataSource;
        private bool _isLoading = false;
        private bool _debugMode = false;
        private bool _enableGhostRow = true;

        private bool _allowPagination = false;
        private int _pageSize = 50;
        private int _currentPage = 1;

        private readonly object _dataLock = new object();
        #endregion

        #region EVENTS
        public event EventHandler DataBindingComplete;
        public event Func<int, string[]> RetrieveVirtualItem;
        public event Func<int, int> GetRowDetailsHeight;
        public event Action<Graphics, Rectangle, int> DrawRowDetails;
        #endregion

        #region PROPERTIES
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<ColumnInfo> Columns { get => _columns; set { _columns = value ?? new List<ColumnInfo>(); Invalidate(); } }

        [Category("Modern Data")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<FormatRule> FormatRules { get => _formatRules; set { _formatRules = value ?? new List<FormatRule>(); Invalidate(); } }

        [Category("Modern Data")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<ColumnSummary> Summaries { get => _summaries; set { _summaries = value ?? new List<ColumnSummary>(); Invalidate(); } }

        [Category("Modern Data")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<Band> Bands { get => _bands; set { _bands = value ?? new List<Band>(); Invalidate(); } }

        [Category("Modern Data")]
        [AttributeProvider(typeof(IListSource))]
        public object DataSource
        {
#if NET6_0_OR_GREATER
            [RequiresUnreferencedCode("Data binding requires runtime reflection which may not be compatible with trimming.")]
#endif
            get => _dataSource;

#if NET6_0_OR_GREATER
            [RequiresUnreferencedCode("Data binding requires runtime reflection which may not be compatible with trimming.")]
#endif
            set { _dataSource = value; ProcessDataSource(); }
        }

        [Category("Modern Appearance")]
        [DefaultValue(ThemeMode.Light)]
        public ThemeMode Theme { get => _themeMode; set { _themeMode = value; Invalidate(); } }

        [Category("Modern Appearance")]
        [DefaultValue(DataGridStyle.DashboardPremium)]
        public DataGridStyle Style { get => _controlStyle; set { _controlStyle = value; Invalidate(); } }

        [Browsable(false)]
        public List<string[]> Rows { get => _rows; set { _rows = value ?? new List<string[]>(); _filteredRows = _rows; _selectedRowIndex = -1; ApplyFiltersAndSearch(); } }

        // VIRTUAL MODE SUPPORT (Now fully Thread-Safe)
        [Category("Modern Behavior")]
        [DefaultValue(false)]
        public bool VirtualMode
        {
            get => _virtualMode;
            set
            {
                _virtualMode = value;
                lock (_dataLock) { _virtualCache.Clear(); _pendingRequests.Clear(); }
                ApplyFiltersAndSearch();
            }
        }

        [Category("Modern Data")]
        [DefaultValue(0)]
        public int VirtualRowCount { get => _virtualRowCount; set { _virtualRowCount = value; ApplyFiltersAndSearch(); } }

        [Category("Modern Behavior")]
        [DefaultValue(false)]
        public bool AllowPagination { get => _allowPagination; set { _allowPagination = value; ApplyFiltersAndSearch(); } }

        [Category("Modern Behavior")]
        [DefaultValue(50)]
        public int PageSize { get => _pageSize; set { _pageSize = Math.Max(1, value); ApplyFiltersAndSearch(); } }

        [Browsable(false)]
        public int CurrentPage
        {
            get => _currentPage;
            set
            {
                _currentPage = Math.Max(1, Math.Min(value, TotalPages));
                lock (_dataLock) { _virtualCache.Clear(); _pendingRequests.Clear(); }
                ApplyFiltersAndSearch();
            }
        }

        [Browsable(false)]
        public int TotalPages => _virtualMode
            ? Math.Max(1, (int)Math.Ceiling((double)_virtualRowCount / Math.Max(1, _pageSize)))
            : Math.Max(1, (int)Math.Ceiling((double)_filteredRows.Count / Math.Max(1, _pageSize)));

        [Category("Modern Behavior")]
        [DefaultValue(false)]
        public bool AutoRowHeight { get; set; } = false;

        [Category("Modern Behavior")]
        [DefaultValue(true)]
        public bool EnableDataContextMenu { get; set; } = true;

        [Category("Modern Behavior")]
        [DefaultValue(true)]
        public bool EnableGhostRow { get => _enableGhostRow; set { _enableGhostRow = value; Invalidate(); } }

        [Category("Modern Behavior")]
        [DefaultValue(false)]
        public bool IsLoading { get => _isLoading; set { _isLoading = value; Invalidate(); } }

        [Category("Modern Behavior")]
        [DefaultValue(0)]
        public int FrozenColumnCount { get => _frozenColumnCount; set { _frozenColumnCount = Math.Max(0, value); Invalidate(); } }

        [Category("Modern Behavior")]
        [DefaultValue(0)]
        public int FrozenRowCount { get => _frozenRowCount; set { _frozenRowCount = Math.Max(0, value); Invalidate(); } }

        [Category("Modern Data")]
        public string SearchQuery { get => _searchQuery; set { _searchQuery = value; ApplyFiltersAndSearch(); } }
        #endregion

        #region CONSTRUCTOR
        public ModernDataGridView()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.SupportsTransparentBackColor, true);
            UpdateFonts();
            InitializeContextMenus();
            InitializeKineticScrolling();
            BackColor = Color.Transparent;
            Size = new Size(800, 500);
            AllowDrop = true;
        }

        private void UpdateFonts()
        {
            _headerFont?.Dispose(); _cellFont?.Dispose();
            string fontName = "Segoe UI Variable Display";
            try { using (var testFont = new Font(fontName, 9f)) { if (testFont.Name != fontName) fontName = "Segoe UI"; } _headerFont = new Font(fontName, 10f, FontStyle.Bold); _cellFont = new Font(fontName, 9.5f, FontStyle.Regular); }
            catch { _headerFont = new Font("Segoe UI", 10f, FontStyle.Bold); _cellFont = new Font("Segoe UI", 9.5f, FontStyle.Regular); }
        }

        private void InitializeContextMenus()
        {
            _headerMenu = new ContextMenuStrip();
            _headerMenu.Items.Add("Sort Ascending", null, (s, e) => SortColumn(true));
            _headerMenu.Items.Add("Sort Descending", null, (s, e) => SortColumn(false));
            _headerMenu.Items.Add("Clear Sorting", null, (s, e) => { lock (_dataLock) { _filteredRows = _rows.ToList(); } ApplyFiltersAndSearch(); });
            _headerMenu.Items.Add(new ToolStripSeparator());
            _headerMenu.Items.Add("Hide Column", null, (s, e) => { if (_menuCol >= 0 && _menuCol < _columns.Count) _columns[_menuCol].Visible = false; Invalidate(); });

            _cellMenu = new ContextMenuStrip();
            _cellMenu.Items.Add("Copy", null, (s, e) => CopyToClipboard());
            _cellMenu.Items.Add("Paste", null, (s, e) => PasteFromClipboard());
            _cellMenu.Items.Add(new ToolStripSeparator());
            _cellMenu.Items.Add("Expand/Collapse Details", null, (s, e) => ToggleRowDetails(_menuRow));
            _cellMenu.Items.Add(new ToolStripSeparator());
            _cellMenu.Items.Add("Filter By This Value", null, (s, e) => FilterBySelection());
            _cellMenu.Items.Add("Clear All Filters", null, (s, e) => { _activeFilters.Clear(); ApplyFiltersAndSearch(); });
            _cellMenu.Items.Add(new ToolStripSeparator());

            var exportMenu = new ToolStripMenuItem("Export Data");
            exportMenu.DropDownItems.Add("To CSV...", null, (s, e) => ShowExportDialog(DataFormat.CSV));
            exportMenu.DropDownItems.Add("To JSON...", null, (s, e) => ShowExportDialog(DataFormat.JSON));
            exportMenu.DropDownItems.Add("To PDF...", null, (s, e) => ShowExportDialog(DataFormat.PDF));
            _cellMenu.Items.Add(exportMenu);
        }

        private void InitializeKineticScrolling()
        {
            _kineticTimer = new Timer { Interval = 16 };
            _kineticTimer.Tick += (s, e) => { if (Math.Abs(_kineticVelocity) < 0.1f) { _kineticTimer.Stop(); return; } _scrollOffset -= (int)_kineticVelocity; _kineticVelocity *= 0.92f; ClampScroll(); Invalidate(); };
        }

        private bool IsDesignerHosted { get { Control ctrl = this; while (ctrl != null) { if (ctrl.Site != null && ctrl.Site.DesignMode) return true; ctrl = ctrl.Parent; } return false; } }
        #endregion

        #region ASYNC DATA BINDING & FILTERING
#if NET6_0_OR_GREATER
        [RequiresUnreferencedCode("Uses reflection to bind data.")]
#endif
        private void ProcessDataSource()
        {
            if (IsDisposed || IsDesignerHosted || _virtualMode) return;
            if (_dataSource == null) { _columns.Clear(); Rows = new List<string[]>(); return; }

            IsLoading = true;

            Task.Run(() =>
            {
                try
                {
                    List<ColumnInfo> newCols = new List<ColumnInfo>();
                    List<string[]> newRows = new List<string[]>();

                    if (_dataSource is DataTable table)
                    {
                        foreach (DataColumn col in table.Columns) newCols.Add(new ColumnInfo { Name = col.ColumnName, Width = 150 });
                        foreach (DataRow row in table.Rows)
                        {
                            var rowData = new string[table.Columns.Count];
                            for (int i = 0; i < table.Columns.Count; i++) rowData[i] = row[i]?.ToString() ?? "";
                            newRows.Add(rowData);
                        }
                    }
                    else if (_dataSource is IEnumerable list)
                    {
                        object firstItem = null; foreach (var item in list) { firstItem = item; break; }
                        if (firstItem != null)
                        {
                            var type = firstItem.GetType();
                            if (!_reflectionCache.TryGetValue(type, out var props)) { props = type.GetProperties(); _reflectionCache[type] = props; }

                            foreach (var prop in props)
                            {
                                var displayAttr = prop.GetCustomAttribute<DisplayAttribute>();
                                string name = (displayAttr != null && !string.IsNullOrEmpty(displayAttr.Name)) ? displayAttr.Name : prop.Name;
                                string format = "{0}";
                                if (prop.PropertyType == typeof(DateTime)) format = "{0:yyyy-MM-dd}";
                                else if (prop.PropertyType == typeof(decimal) || prop.PropertyType == typeof(double)) format = "{0:N2}";
                                newCols.Add(new ColumnInfo { Name = name, Width = 150, Format = format, DisplayIndex = newCols.Count });
                            }

                            foreach (var item in list)
                            {
                                var rowData = new string[newCols.Count];
                                int colIdx = 0;
                                foreach (var prop in props)
                                {
                                    var val = prop.GetValue(item);
                                    if (val is double[] arr) rowData[colIdx] = string.Join(",", arr);
                                    else rowData[colIdx] = val == null ? "" : string.Format(newCols[colIdx].Format, val);
                                    colIdx++;
                                }
                                newRows.Add(rowData);
                            }
                        }
                    }

                    lock (_dataLock)
                    {
                        _columns = newCols;
                        _rows = newRows;
                        _filteredRows = _rows.ToList();
                    }

                    this.BeginInvoke((MethodInvoker)delegate
                    {
                        _selectedRowIndex = -1;
                        ApplyFiltersAndSearch();
                    });
                }
                catch { this.BeginInvoke((MethodInvoker)delegate { IsLoading = false; }); }
            });
        }

        private void ApplyFiltersAndSearch()
        {
            if (_virtualMode)
            {
                _scrollOffset = 0;
                Invalidate();
                DataBindingComplete?.Invoke(this, EventArgs.Empty);
                return;
            }

            IsLoading = true;

            Task.Run(() =>
            {
                lock (_dataLock)
                {
                    var result = _rows.AsEnumerable();

                    if (!string.IsNullOrEmpty(_searchQuery))
                        result = result.Where(r => r != null && r.Any(c => c != null && c.IndexOf(_searchQuery, StringComparison.OrdinalIgnoreCase) >= 0));

                    if (_activeFilters != null && _activeFilters.Count > 0)
                    {
                        foreach (var filter in _activeFilters)
                        {
                            int colIndex = _columns.FindIndex(c => c.Name == filter.Key);
                            if (colIndex >= 0) result = result.Where(r => r != null && r.Length > colIndex && filter.Value.Contains(r[colIndex]));
                        }
                    }

                    var resultList = result.ToList();
                    _filteredRows = resultList;

                    if (_allowPagination)
                    {
                        int maxPages = Math.Max(1, (int)Math.Ceiling((double)resultList.Count / Math.Max(1, _pageSize)));
                        _currentPage = Math.Max(1, Math.Min(_currentPage, maxPages));
                        _pagedRows = resultList.Skip((_currentPage - 1) * _pageSize).Take(_pageSize).ToList();
                    }
                    else
                    {
                        _pagedRows = resultList;
                    }
                }

                this.BeginInvoke((MethodInvoker)delegate
                {
                    _scrollOffset = 0;
                    IsLoading = false;
                    Invalidate();
                    DataBindingComplete?.Invoke(this, EventArgs.Empty);
                });
            });
        }

        private void SortColumn(bool ascending)
        {
            if (_menuCol < 0 || _menuCol >= _columns.Count) return;
            if (_virtualMode) return; // Database handles sorting in Virtual Mode

            int colIdx = _menuCol;
            IsLoading = true;

            Task.Run(() =>
            {
                lock (_dataLock)
                {
                    bool isNumeric = _filteredRows.Take(20).Any(r => r.Length > colIdx && double.TryParse(r[colIdx], out _));

                    if (isNumeric)
                    {
                        if (ascending) _filteredRows = _filteredRows.OrderBy(r => r.Length > colIdx && double.TryParse(r[colIdx], out double d) ? d : double.MinValue).ToList();
                        else _filteredRows = _filteredRows.OrderByDescending(r => r.Length > colIdx && double.TryParse(r[colIdx], out double d) ? d : double.MinValue).ToList();
                    }
                    else
                    {
                        if (ascending) _filteredRows = _filteredRows.OrderBy(r => r.Length > colIdx ? r[colIdx] : "").ToList();
                        else _filteredRows = _filteredRows.OrderByDescending(r => r.Length > colIdx ? r[colIdx] : "").ToList();
                    }

                    if (_allowPagination)
                    {
                        _currentPage = 1;
                        _pagedRows = _filteredRows.Skip((_currentPage - 1) * _pageSize).Take(_pageSize).ToList();
                    }
                    else
                    {
                        _pagedRows = _filteredRows;
                    }
                }

                this.BeginInvoke((MethodInvoker)delegate
                {
                    _scrollOffset = 0;
                    IsLoading = false;
                    Invalidate();
                });
            });
        }
        #endregion

        #region HELPERS (VIRTUAL PAGING SUPPORT THREAD-SAFE)
        private void FilterBySelection()
        {
            if (_menuRow < 0 || _menuRow >= _pagedRows.Count) return;
            if (_menuCol < 0 || _menuCol >= _columns.Count) return;
            if (_virtualMode) return;

            string cellVal = _pagedRows[_menuRow][_menuCol];
            string colName = _columns[_menuCol].Name;
            _activeFilters[colName] = new List<string> { cellVal };
            _currentPage = 1;
            ApplyFiltersAndSearch();
        }

        private void EnsureVirtualRow(int actualRowIndex)
        {
            lock (_dataLock)
            {
                if (_virtualCache.ContainsKey(actualRowIndex) || _pendingRequests.Contains(actualRowIndex) || RetrieveVirtualItem == null) return;
                _pendingRequests.Add(actualRowIndex);
            }

            Task.Run(() =>
            {
                var data = RetrieveVirtualItem(actualRowIndex);

                lock (_dataLock)
                {
                    if (data != null)
                    {
                        _virtualCache[actualRowIndex] = data;
                        if (_virtualCache.Count > Math.Max(1000, _pageSize * 3)) _virtualCache.Clear();
                    }
                    _pendingRequests.Remove(actualRowIndex);
                }

                this.BeginInvoke((MethodInvoker)delegate { Invalidate(); });
            });
        }

        public string[] GetRowData(int gridRowIndex)
        {
            if (_virtualMode)
            {
                int actualRowIndex = _allowPagination ? ((_currentPage - 1) * _pageSize) + gridRowIndex : gridRowIndex;

                lock (_dataLock)
                {
                    if (_virtualCache.TryGetValue(actualRowIndex, out var data)) return data;
                }

                EnsureVirtualRow(actualRowIndex);
                return new string[_columns.Count];
            }
            return gridRowIndex >= 0 && gridRowIndex < _pagedRows.Count ? _pagedRows[gridRowIndex] : null;
        }

        public int GetTotalRowCount()
        {
            if (_virtualMode)
            {
                if (_allowPagination)
                {
                    int remaining = _virtualRowCount - ((_currentPage - 1) * _pageSize);
                    return Math.Min(_pageSize, remaining);
                }
                return _virtualRowCount;
            }
            return _pagedRows.Count + (_enableGhostRow && !_allowPagination ? 1 : 0);
        }

        public void ToggleRowDetails(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= GetTotalRowCount()) return;
            if (_expandedRows.Contains(rowIndex)) _expandedRows.Remove(rowIndex);
            else _expandedRows.Add(rowIndex);
            Invalidate();
        }
        #endregion

        #region PAINTING & LAYOUT
        private void CalculateLayout()
        {
            _bandHeight = _bands.Count > 0 ? 30 : 0;
            _groupPanelHeight = _groupedColumns.Count > 0 ? 40 : 0;
            _footerHeight = _summaries.Count > 0 ? 36 : 0;
            _paginationHeight = _allowPagination ? 45 : 0;
            _headerHeight = 48;

            int safeWidth = Math.Max(0, Width - 24);
            int safeHeight = Math.Max(0, Height - 24 - _groupPanelHeight - _footerHeight - _paginationHeight);
            _contentBounds = new Rectangle(12, 12 + _groupPanelHeight, safeWidth, safeHeight);

            float totalColWidth = _columns.Where(c => c.Visible).Sum(c => c.Width);
            int visibleHeight = _contentBounds.Height - _headerHeight - _bandHeight;
            int totalContentHeight = GetTotalRowCount() * _rowHeight;

            if (totalContentHeight > visibleHeight && visibleHeight > 0)
            {
                int scrollWidth = 6;
                _scrollTrackBounds = new Rectangle(_contentBounds.Right - scrollWidth - 2, _contentBounds.Y + _headerHeight + _bandHeight + 4, scrollWidth, Math.Max(0, visibleHeight - 8));
                float scrollRatio = (float)visibleHeight / Math.Max(1, totalContentHeight);
                int thumbHeight = Math.Max(20, (int)(visibleHeight * scrollRatio));
                int maxScroll = totalContentHeight - visibleHeight;
                int thumbY = _scrollTrackBounds.Y + (int)(((float)_scrollOffset / Math.Max(1, maxScroll)) * (_scrollTrackBounds.Height - thumbHeight));
                _scrollThumbBounds = new Rectangle(_scrollTrackBounds.X, thumbY, scrollWidth, thumbHeight);
            }
            else { _scrollTrackBounds = Rectangle.Empty; _scrollThumbBounds = Rectangle.Empty; _scrollOffset = 0; }

            if (totalColWidth > _contentBounds.Width && _contentBounds.Width > 0)
            {
                int hScrollHeight = 6;
                _hScrollTrackBounds = new Rectangle(_contentBounds.X, _contentBounds.Bottom - hScrollHeight - 2, _contentBounds.Width - (_scrollThumbBounds != Rectangle.Empty ? _scrollThumbBounds.Width + 4 : 0), hScrollHeight);
                float hScrollRatio = (float)_contentBounds.Width / Math.Max(1, totalColWidth);
                int hThumbWidth = Math.Max(20, (int)(_contentBounds.Width * hScrollRatio));
                int hMaxScroll = (int)(totalColWidth - _contentBounds.Width);
                int hThumbX = _hScrollTrackBounds.X + (int)(((float)_hScrollOffset / Math.Max(1, hMaxScroll)) * (_hScrollTrackBounds.Width - hThumbWidth));
                _hScrollThumbBounds = new Rectangle(hThumbX, _hScrollTrackBounds.Y, hThumbWidth, hScrollHeight);
            }
            else { _hScrollTrackBounds = Rectangle.Empty; _hScrollThumbBounds = Rectangle.Empty; _hScrollOffset = 0; }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 0 || Height <= 0) return;
            if (IsDesignerHosted && _columns.Count == 0 && _rows.Count == 0 && !_virtualMode)
            {
                _columns = new List<ColumnInfo> { new ColumnInfo { Name = "ID", Width = 100 }, new ColumnInfo { Name = "Status", Width = 150 }, new ColumnInfo { Name = "Metric", Width = 200 } };
                _rows = new List<string[]> { new string[] { "001", "Active", "CPU Load" }, new string[] { "002", "Idle", "Memory" } };
                _filteredRows = _rows; _pagedRows = _rows;
            }

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            CalculateLayout();

            using (SolidBrush bgBrush = GetBackgroundBrush())
            using (GraphicsPath bgPath = GetRoundedPath(ClientRectangle, 8)) g.FillPath(bgBrush, bgPath);

            if (_contentBounds.Width > 0 && _contentBounds.Height > 0)
            {
                using (GraphicsPath contentClipPath = GetRoundedPath(_contentBounds, 6))
                {
                    g.SetClip(contentClipPath);
                    if (_groupedColumns.Count > 0) DrawGroupingPanel(g);
                    if (_bands.Count > 0) DrawBands(g);
                    DrawHeader(g);
                    if (_isLoading) DrawSkeletonRows(g); else DrawRows(g);
                    g.ResetClip();
                }
            }

            if (_summaries.Count > 0 && !_virtualMode) DrawFooterSummaries(g);
            if (_allowPagination) DrawPaginationFooter(g);

            DrawOuterBorder(g);
            DrawScrollbar(g);
            DrawHScrollbar(g);
        }

        private void DrawGroupingPanel(Graphics g)
        {
            Rectangle panelRect = new Rectangle(_contentBounds.X, _contentBounds.Y - _groupPanelHeight + 2, _contentBounds.Width, _groupPanelHeight - 4);
            using (var pen = new Pen(GetHeaderSeparatorColor(), 1))
            using (var brush = new SolidBrush(Color.FromArgb(10, GetAccentColor())))
            using (var sf = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Near })
            {
                g.FillRectangle(brush, panelRect);
                int x = panelRect.X + 10;
                foreach (var col in _groupedColumns)
                {
                    var size = g.MeasureString(col, _cellFont);
                    Rectangle tagRect = new Rectangle(x, panelRect.Y + 8, (int)size.Width + 20, 24);
                    using (var tagPath = GetRoundedPath(tagRect, 4))
                    using (var tagBrush = new SolidBrush(GetAccentColor()))
                    using (var textBrush = new SolidBrush(Color.White))
                    {
                        g.FillPath(tagBrush, tagPath);
                        g.DrawString(col, _cellFont, textBrush, new RectangleF(x + 10, panelRect.Y + 8, size.Width, 24), sf);
                    }
                    x += tagRect.Width + 8;
                }
                g.DrawLine(pen, panelRect.Left, panelRect.Bottom, panelRect.Right, panelRect.Bottom);
            }
        }

        private void DrawBands(Graphics g)
        {
            int y = _contentBounds.Y;
            int colX = _contentBounds.X - _hScrollOffset;
            using (var brush = new SolidBrush(GetHeaderTextColor()))
            using (var pen = new Pen(GetHeaderSeparatorColor(), 1))
            using (var sf = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Center })
            {
                foreach (var band in _bands)
                {
                    int spanCount = band.Columns.Count;
                    if (spanCount == 0) continue;
                    float width = 0;
                    for (int i = 0; i < _columns.Count; i++)
                    {
                        if (band.Columns.Contains(_columns[i].Name)) width += _columns[i].Width;
                    }
                    Rectangle bandRect = new Rectangle(colX, y, (int)width, _bandHeight);
                    if (bandRect.Right > _contentBounds.X && bandRect.Left < _contentBounds.Right)
                    {
                        g.DrawString(band.Name, _headerFont, brush, bandRect, sf);
                        g.DrawRectangle(pen, bandRect);
                    }
                    colX += (int)width;
                }
            }
        }

        private void DrawSkeletonRows(Graphics g)
        {
            int y = _contentBounds.Y + _headerHeight + _bandHeight;
            int visibleCount = (_contentBounds.Height - _headerHeight - _bandHeight) / _rowHeight;
            int pulse = (int)(Math.Sin(Environment.TickCount / 200.0) * 20 + 30);

            for (int i = 0; i < visibleCount; i++)
            {
                Rectangle rowRect = new Rectangle(_contentBounds.X, y, _contentBounds.Width, _rowHeight);
                using (var sepPen = new Pen(Color.FromArgb(15, GetForegroundColor()), 1)) g.DrawLine(sepPen, rowRect.Left, rowRect.Bottom - 1, rowRect.Right, rowRect.Bottom - 1);

                int colX = rowRect.X - _hScrollOffset;
                foreach (var col in _columns)
                {
                    if (!col.Visible) continue;
                    Rectangle skelRect = new Rectangle(colX + 12, y + (_rowHeight / 2) - 8, (int)col.Width - 24, 16);
                    if (skelRect.Right > _contentBounds.X && skelRect.Left < _contentBounds.Right)
                    {
                        using (var skelBrush = new SolidBrush(Color.FromArgb(pulse, GetForegroundColor()))) g.FillPath(skelBrush, GetRoundedPath(skelRect, 4));
                    }
                    colX += (int)col.Width;
                }
                y += _rowHeight;
            }
        }

        private void DrawHeader(Graphics g)
        {
            Rectangle headerRect = new Rectangle(_contentBounds.X, _contentBounds.Y + _bandHeight, _contentBounds.Width, _headerHeight);
            int colX = headerRect.X - _hScrollOffset;
            using (StringFormat sf = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Near, Trimming = StringTrimming.EllipsisCharacter })
            using (SolidBrush textBrush = new SolidBrush(GetHeaderTextColor()))
            using (Pen bottomLinePen = new Pen(GetHeaderSeparatorColor(), 1))
            {
                for (int i = 0; i < _columns.Count; i++)
                {
                    if (!_columns[i].Visible) continue;
                    RectangleF cellRect = new RectangleF(colX + 12, headerRect.Y, Math.Max(1, _columns[i].Width - 24), headerRect.Height);
                    if (cellRect.Right > headerRect.Left && cellRect.Left < headerRect.Right)
                    {
                        g.DrawString(_columns[i].Name, _headerFont, textBrush, cellRect, sf);
                        if (_resizingColIndex == i) g.FillRectangle(new SolidBrush(GetAccentColor()), colX + _columns[i].Width - 4, headerRect.Y, 8, headerRect.Height);
                    }
                    colX += (int)_columns[i].Width;
                }
                g.DrawLine(bottomLinePen, headerRect.Left, headerRect.Bottom - 1, headerRect.Right, headerRect.Bottom - 1);
            }
        }

        private void DrawRows(Graphics g)
        {
            if (_rowHeight <= 0) return;
            Rectangle rowArea = new Rectangle(_contentBounds.X, _contentBounds.Y + _headerHeight + _bandHeight, _contentBounds.Width, _contentBounds.Height - _headerHeight - _bandHeight);
            if (rowArea.Height <= 0) return;

            int firstVisibleRow = (int)Math.Floor((double)_scrollOffset / _rowHeight);
            int visibleRowCount = (int)Math.Ceiling((double)rowArea.Height / _rowHeight) + 2;
            int totalRows = GetTotalRowCount();

            using (StringFormat sf = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Near, Trimming = StringTrimming.EllipsisCharacter })
            {
                for (int i = firstVisibleRow; i < Math.Min(totalRows, firstVisibleRow + visibleRowCount); i++)
                {
                    if (i < 0) continue;
                    int y = rowArea.Y + (i * _rowHeight) - _scrollOffset;

                    int extraHeight = 0;
                    if (_expandedRows.Contains(i) && GetRowDetailsHeight != null) extraHeight = GetRowDetailsHeight(i);

                    Rectangle rowRect = new Rectangle(rowArea.X, y, rowArea.Width, _rowHeight + extraHeight);
                    if (y + rowRect.Height < rowArea.Y || y > rowArea.Y + rowArea.Height) continue;

                    bool isGhostRow = (_enableGhostRow && !_allowPagination && !_virtualMode && i == totalRows - 1);
                    bool isDirty = _dirtyRows.Contains(i);

                    DrawRowBackground(g, rowRect, i, isGhostRow, isDirty);
                    if (!isGhostRow) DrawRowContent(g, rowRect, i, sf);
                    else DrawGhostRowContent(g, rowRect, sf);

                    if (extraHeight > 0 && DrawRowDetails != null)
                    {
                        Rectangle detailsRect = new Rectangle(rowArea.X + 12, y + _rowHeight, rowArea.Width - 24, extraHeight);
                        DrawRowDetails(g, detailsRect, i);
                    }
                }
            }

            if (_selectedRowIndex >= 0 && _selectedRowIndex < totalRows)
            {
                int y = rowArea.Y + (_selectedRowIndex * _rowHeight) - _scrollOffset;
                int extraHeight = _expandedRows.Contains(_selectedRowIndex) && GetRowDetailsHeight != null ? GetRowDetailsHeight(_selectedRowIndex) : 0;
                Rectangle focusRect = new Rectangle(rowArea.X, y, rowArea.Width - 4, _rowHeight + extraHeight);

                if (_frozenColumnCount > 0 && _columns.Count > 0)
                {
                    float frozenWidth = _columns.Take(_frozenColumnCount).Where(c => c.Visible).Sum(c => c.Width);
                    focusRect.X += (int)frozenWidth;
                    focusRect.Width -= (int)frozenWidth;
                }
                ControlPaint.DrawFocusRectangle(g, focusRect, GetAccentColor(), GetBackgroundColor());
            }
        }

        private void DrawRowBackground(Graphics g, Rectangle rowRect, int rowIndex, bool isGhost, bool isDirty = false)
        {
            bool isHovered = (rowIndex == _hoveredRowIndex && _currentState != ControlState.Pressed);
            bool isSelected = (rowIndex == _selectedRowIndex);

            if (isDirty)
            {
                using (var dirtyBrush = new SolidBrush(Color.FromArgb(40, 255, 160, 0))) g.FillRectangle(dirtyBrush, rowRect);
            }

            using (var sepPen = new Pen(Color.FromArgb(15, GetForegroundColor()), 1)) g.DrawLine(sepPen, rowRect.Left, rowRect.Bottom - 1, rowRect.Right, rowRect.Bottom - 1);

            switch (_controlStyle)
            {
                case DataGridStyle.DashboardPremium:
                    using (var selBrush = new SolidBrush(Color.FromArgb(20, GetAccentColor())))
                    using (var hovBrush = new SolidBrush(Color.FromArgb(10, GetAccentColor())))
                    {
                        if (isGhost) { using (var ghostBrush = new SolidBrush(Color.FromArgb(5, GetForegroundColor()))) g.FillRectangle(ghostBrush, rowRect); }
                        else if (isSelected) g.FillRectangle(selBrush, rowRect);
                        else if (isHovered) g.FillRectangle(hovBrush, rowRect);
                    }
                    break;
                case DataGridStyle.MaterialFlat:
                    Color matBg = Color.Transparent;
                    if (isSelected) matBg = Color.FromArgb(255, GetAccentColor());
                    else if (isHovered) matBg = Color.FromArgb(50, GetForegroundColor());
                    if (matBg != Color.Transparent) using (var matBrush = new SolidBrush(matBg)) g.FillRectangle(matBrush, rowRect);
                    break;
            }
        }

        private void DrawRowContent(Graphics g, Rectangle rowRect, int rowIndex, StringFormat sf)
        {
            var rowData = GetRowData(rowIndex);
            if (rowData == null) return;
            int colX = rowRect.X - _hScrollOffset;

            Color foreColor = GetForegroundColor();
            Color backColor = Color.Transparent;

            foreach (var rule in _formatRules)
            {
                int colIdx = _columns.FindIndex(c => c.Name == rule.ColumnName);
                if (colIdx >= 0 && rowData.Length > colIdx && EvaluateRule(rule.Operator, rowData[colIdx], rule.Value))
                {
                    if (rule.BackColor != Color.Empty) backColor = rule.BackColor;
                    if (rule.ForeColor != Color.Empty) foreColor = rule.ForeColor;
                }
            }

            if (backColor != Color.Transparent)
            {
                using (var bgBrush = new SolidBrush(backColor)) g.FillRectangle(bgBrush, rowRect);
            }

            using (SolidBrush textBrush = new SolidBrush(foreColor))
            {
                for (int i = 0; i < _columns.Count; i++)
                {
                    if (!_columns[i].Visible) continue;
                    float safeColWidth = Math.Max(1, _columns[i].Width - 24);
                    RectangleF cellRect = new RectangleF(colX + 12, rowRect.Y, safeColWidth, rowRect.Height);

                    if (cellRect.Right > rowRect.Left && cellRect.Left < rowRect.Right)
                    {
                        string val = rowData.Length > i ? rowData[i] : "";

                        if (_columns[i].ColType == ColumnType.DataBar && double.TryParse(val, out double barVal))
                        {
                            double pct = (barVal - _columns[i].MinValue) / Math.Max(1, _columns[i].MaxValue - _columns[i].MinValue);
                            pct = Math.Max(0, Math.Min(1, pct));
                            int barWidth = (int)(safeColWidth * pct);
                            using (var dataBarBrush = new LinearGradientBrush(cellRect, Color.FromArgb(100, GetAccentColor()), Color.FromArgb(255, GetAccentColor()), LinearGradientMode.Horizontal))
                            {
                                g.FillRectangle(dataBarBrush, new RectangleF(cellRect.X, cellRect.Y + 4, barWidth, cellRect.Height - 8));
                            }
                            g.DrawString(val, _cellFont, textBrush, cellRect, sf);
                        }
                        else if (_columns[i].ColType == ColumnType.Sparkline && !string.IsNullOrWhiteSpace(val))
                        {
                            var parts = val.Split(',');
                            var sparkData = parts.Select(p => double.TryParse(p, out double d) ? d : 0).ToArray();
                            if (sparkData.Length > 1)
                            {
                                double min = sparkData.Min();
                                double max = sparkData.Max();
                                float stepX = safeColWidth / (sparkData.Length - 1);
                                using (var sparkPen = new Pen(GetAccentColor(), 1.5f))
                                {
                                    PointF[] points = new PointF[sparkData.Length];
                                    for (int p = 0; p < sparkData.Length; p++)
                                    {
                                        float px = cellRect.X + (p * stepX);
                                        float py = cellRect.Y + cellRect.Height - (float)((sparkData[p] - min) / Math.Max(0.1, max - min)) * (cellRect.Height - 10) - 5;
                                        points[p] = new PointF(px, py);
                                    }
                                    g.DrawLines(sparkPen, points);
                                }
                            }
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(_searchQuery) && val.IndexOf(_searchQuery, StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                string lowerVal = val.ToLower();
                                string lowerQuery = _searchQuery.ToLower();
                                int idx = lowerVal.IndexOf(lowerQuery);
                                using (Font highlightFont = new Font(_cellFont, FontStyle.Bold))
                                using (SolidBrush highlightBrush = new SolidBrush(GetAccentColor()))
                                {
                                    string before = val.Substring(0, idx);
                                    string match = val.Substring(idx, _searchQuery.Length);
                                    string after = val.Substring(idx + _searchQuery.Length);
                                    g.DrawString(before, _cellFont, textBrush, cellRect, sf);
                                    SizeF beforeSize = g.MeasureString(before, _cellFont);
                                    RectangleF matchRect = new RectangleF(cellRect.X + beforeSize.Width, cellRect.Y, Math.Max(1, cellRect.Width - beforeSize.Width), cellRect.Height);
                                    g.DrawString(match, highlightFont, highlightBrush, matchRect, sf);
                                    SizeF matchSize = g.MeasureString(match, highlightFont);
                                    RectangleF afterRect = new RectangleF(matchRect.X + matchSize.Width, cellRect.Y, Math.Max(1, cellRect.Width - (beforeSize.Width + matchSize.Width)), cellRect.Height);
                                    g.DrawString(after, _cellFont, textBrush, afterRect, sf);
                                }
                            }
                            else g.DrawString(val, _cellFont, textBrush, cellRect, sf);
                        }
                    }
                    colX += (int)_columns[i].Width;
                }
            }

            if (_frozenColumnCount > 0 && _hScrollOffset > 0)
            {
                float frozenWidth = _columns.Take(_frozenColumnCount).Where(c => c.Visible).Sum(c => c.Width);
                Rectangle frozenRect = new Rectangle(rowRect.X, rowRect.Y, (int)frozenWidth, rowRect.Height);

                using (var frozenBg = new SolidBrush(backColor != Color.Transparent ? backColor : GetBackgroundColor()))
                using (var frozenLine = new Pen(GetHeaderSeparatorColor(), 2))
                {
                    g.FillRectangle(frozenBg, frozenRect);
                    g.DrawLine(frozenLine, frozenRect.Right, frozenRect.Top, frozenRect.Right, frozenRect.Bottom);

                    int fColX = rowRect.X;
                    using (SolidBrush textBrush = new SolidBrush(foreColor))
                    {
                        for (int i = 0; i < _frozenColumnCount; i++)
                        {
                            if (!_columns[i].Visible) continue;
                            float safeColWidth = Math.Max(1, _columns[i].Width - 24);
                            RectangleF cellRect = new RectangleF(fColX + 12, rowRect.Y, safeColWidth, rowRect.Height);
                            string val = rowData.Length > i ? rowData[i] : "";

                            if (_columns[i].ColType == ColumnType.DataBar && double.TryParse(val, out double barVal))
                            {
                                double pct = (barVal - _columns[i].MinValue) / Math.Max(1, _columns[i].MaxValue - _columns[i].MinValue);
                                pct = Math.Max(0, Math.Min(1, pct));
                                int barWidth = (int)(safeColWidth * pct);
                                using (var dataBarBrush = new LinearGradientBrush(cellRect, Color.FromArgb(100, GetAccentColor()), Color.FromArgb(255, GetAccentColor()), LinearGradientMode.Horizontal))
                                {
                                    g.FillRectangle(dataBarBrush, new RectangleF(cellRect.X, cellRect.Y + 4, barWidth, cellRect.Height - 8));
                                }
                                g.DrawString(val, _cellFont, textBrush, cellRect, sf);
                            }
                            else if (_columns[i].ColType == ColumnType.Sparkline && !string.IsNullOrWhiteSpace(val))
                            {
                                var parts = val.Split(',');
                                var sparkData = parts.Select(p => double.TryParse(p, out double d) ? d : 0).ToArray();
                                if (sparkData.Length > 1)
                                {
                                    double min = sparkData.Min();
                                    double max = sparkData.Max();
                                    float stepX = safeColWidth / (sparkData.Length - 1);
                                    using (var sparkPen = new Pen(GetAccentColor(), 1.5f))
                                    {
                                        PointF[] points = new PointF[sparkData.Length];
                                        for (int p = 0; p < sparkData.Length; p++)
                                        {
                                            float px = cellRect.X + (p * stepX);
                                            float py = cellRect.Y + cellRect.Height - (float)((sparkData[p] - min) / Math.Max(0.1, max - min)) * (cellRect.Height - 10) - 5;
                                            points[p] = new PointF(px, py);
                                        }
                                        g.DrawLines(sparkPen, points);
                                    }
                                }
                            }
                            else
                            {
                                g.DrawString(val, _cellFont, textBrush, cellRect, sf);
                            }
                            fColX += (int)_columns[i].Width;
                        }
                    }
                }
            }
        }

        private void DrawGhostRowContent(Graphics g, Rectangle rowRect, StringFormat sf)
        {
            int colX = rowRect.X - _hScrollOffset;
            using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(100, GetForegroundColor())))
            using (Font italicFont = new Font(_cellFont, FontStyle.Italic))
            {
                for (int i = 0; i < _columns.Count; i++)
                {
                    if (!_columns[i].Visible) continue;
                    float safeColWidth = Math.Max(1, _columns[i].Width - 24);
                    RectangleF cellRect = new RectangleF(colX + 12, rowRect.Y, safeColWidth, rowRect.Height);
                    if (cellRect.Right > rowRect.Left && cellRect.Left < rowRect.Right)
                    {
                        g.DrawString("Enter " + _columns[i].Name + "...", italicFont, textBrush, cellRect, sf);
                    }
                    colX += (int)_columns[i].Width;
                }
            }
        }

        private void DrawPaginationFooter(Graphics g)
        {
            Rectangle footerRect = new Rectangle(_contentBounds.X, _contentBounds.Bottom + _footerHeight + 4, _contentBounds.Width, _paginationHeight - 4);
            using (var bgBrush = new SolidBrush(Color.FromArgb(10, GetForegroundColor())))
            using (var textBrush = new SolidBrush(GetForegroundColor()))
            using (var sf = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Center })
            {
                g.FillPath(bgBrush, GetRoundedPath(footerRect, 4));

                int totalCount = _virtualMode ? _virtualRowCount : _filteredRows.Count;
                string pageText = $"Page {_currentPage} of {TotalPages}   ({totalCount} total rows)";
                g.DrawString(pageText, _cellFont, textBrush, footerRect, sf);

                _btnPrevPage = new Rectangle(footerRect.Right - 100, footerRect.Y + 5, 40, footerRect.Height - 10);
                _btnNextPage = new Rectangle(footerRect.Right - 50, footerRect.Y + 5, 40, footerRect.Height - 10);

                using (var btnBrush = new SolidBrush(GetAccentColor()))
                using (var btnTextBrush = new SolidBrush(Color.White))
                {
                    if (_currentPage > 1) { g.FillPath(btnBrush, GetRoundedPath(_btnPrevPage, 4)); g.DrawString("<", _headerFont, btnTextBrush, _btnPrevPage, sf); }
                    if (_currentPage < TotalPages) { g.FillPath(btnBrush, GetRoundedPath(_btnNextPage, 4)); g.DrawString(">", _headerFont, btnTextBrush, _btnNextPage, sf); }
                }
            }
        }

        private void DrawFooterSummaries(Graphics g)
        {
            Rectangle footerRect = new Rectangle(_contentBounds.X, _contentBounds.Bottom + 4, _contentBounds.Width, _footerHeight);
            int colX = footerRect.X - _hScrollOffset;
            using (var bgBrush = new SolidBrush(Color.FromArgb(_themeMode == ThemeMode.Light ? 240 : 30, GetBackgroundColor())))
            using (var pen = new Pen(GetHeaderSeparatorColor(), 1))
            using (var textBrush = new SolidBrush(GetForegroundColor()))
            using (var boldFont = new Font(_cellFont, FontStyle.Bold))
            using (var sf = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Near })
            {
                g.FillPath(bgBrush, GetRoundedPath(footerRect, 4));
                g.DrawLine(pen, footerRect.Left, footerRect.Top, footerRect.Right, footerRect.Top);
                for (int i = 0; i < _columns.Count; i++)
                {
                    if (!_columns[i].Visible) continue;
                    RectangleF cellRect = new RectangleF(colX + 12, footerRect.Y, Math.Max(1, _columns[i].Width - 24), footerRect.Height);
                    if (cellRect.Right > footerRect.Left && cellRect.Left < footerRect.Right)
                    {
                        var summary = _summaries.FirstOrDefault(s => s.ColumnName == _columns[i].Name);
                        if (summary != null && summary.SummaryType != SummaryType.None)
                        {
                            string val = CalculateSummary(summary, i);
                            g.DrawString(val, boldFont, textBrush, cellRect, sf);
                        }
                    }
                    colX += (int)_columns[i].Width;
                }
            }
        }

        private string CalculateSummary(ColumnSummary summary, int colIndex)
        {
            if (_virtualMode) return "N/A";
            var values = _filteredRows.Select(r => r.Length > colIndex ? r[colIndex] : null).Where(v => v != null).ToList();
            if (values.Count == 0) return "";
            var nums = new List<double>(); foreach (var v in values) if (double.TryParse(v, out double d)) nums.Add(d);
            if (summary.SummaryType == SummaryType.Count) return values.Count.ToString();
            if (nums.Count > 0) { switch (summary.SummaryType) { case SummaryType.Sum: return nums.Sum().ToString("N2"); case SummaryType.Avg: return nums.Average().ToString("N2"); case SummaryType.Min: return nums.Min().ToString("N2"); case SummaryType.Max: return nums.Max().ToString("N2"); } }
            return "";
        }

        private void DrawOuterBorder(Graphics g)
        {
            using (GraphicsPath path = GetRoundedPath(ClientRectangle, 8))
            {
                switch (_controlStyle)
                {
                    case DataGridStyle.DashboardPremium: using (var borderPen = new Pen(Color.FromArgb(_themeMode == ThemeMode.Light ? 20 : 40, GetForegroundColor()), 1)) g.DrawPath(borderPen, path); break;
                    case DataGridStyle.MaterialFlat: break;
                    case DataGridStyle.SoftNeumorphic: using (var lightPen = new Pen(GetNeumorphicLightColor(), 2)) using (var darkPen = new Pen(GetNeumorphicDarkColor(), 2)) { g.DrawPath(lightPen, path); g.TranslateTransform(1, 1); g.DrawPath(darkPen, path); g.ResetTransform(); } break;
                    case DataGridStyle.CyberpunkIndustrial: using (var glowPen = new Pen(Color.FromArgb(40, GetAccentColor()), 4)) using (var corePen = new Pen(Color.FromArgb(255, GetAccentColor()), 1)) { g.DrawPath(glowPen, path); g.DrawPath(corePen, path); } break;
                }
            }
        }

        private void DrawScrollbar(Graphics g)
        {
            if (_scrollThumbBounds == Rectangle.Empty) return;
            using (GraphicsPath thumbPath = GetRoundedPath(_scrollThumbBounds, 3))
            using (var thumbBrush = new SolidBrush(Color.FromArgb(180, GetAccentColor()))) g.FillPath(thumbBrush, thumbPath);
        }

        private void DrawHScrollbar(Graphics g)
        {
            if (_hScrollThumbBounds == Rectangle.Empty) return;
            using (GraphicsPath thumbPath = GetRoundedPath(_hScrollThumbBounds, 3))
            using (var thumbBrush = new SolidBrush(Color.FromArgb(180, GetAccentColor()))) g.FillPath(thumbBrush, thumbPath);
        }
        #endregion

        #region COLORS
        private Color GetBackgroundColor() { switch (_controlStyle) { case DataGridStyle.DashboardPremium: return _themeMode == ThemeMode.Light ? Color.FromArgb(248, 250, 252) : Color.FromArgb(22, 22, 26); case DataGridStyle.FluentGlass: return _themeMode == ThemeMode.Light ? Color.FromArgb(243, 244, 246) : Color.FromArgb(28, 28, 32); case DataGridStyle.MaterialFlat: return _themeMode == ThemeMode.Light ? Color.FromArgb(255, 255, 255) : Color.FromArgb(18, 18, 18); case DataGridStyle.SoftNeumorphic: return _themeMode == ThemeMode.Light ? Color.FromArgb(224, 229, 236) : Color.FromArgb(32, 38, 48); case DataGridStyle.CyberpunkIndustrial: return Color.FromArgb(12, 12, 14); default: return Color.White; } }
        private SolidBrush GetBackgroundBrush() => new SolidBrush(GetBackgroundColor());
        private Color GetForegroundColor() { switch (_controlStyle) { case DataGridStyle.CyberpunkIndustrial: return Color.FromArgb(230, 240, 255); case DataGridStyle.SoftNeumorphic: return _themeMode == ThemeMode.Light ? Color.FromArgb(50, 60, 70) : Color.FromArgb(220, 230, 240); default: return _themeMode == ThemeMode.Light ? Color.FromArgb(30, 30, 30) : Color.FromArgb(240, 240, 240); } }
        private Color GetHeaderTextColor() { switch (_controlStyle) { case DataGridStyle.CyberpunkIndustrial: return GetAccentColor(); default: return _themeMode == ThemeMode.Light ? Color.FromArgb(100, 110, 120) : Color.FromArgb(160, 160, 160); } }
        private Color GetHeaderSeparatorColor() => _themeMode == ThemeMode.Light ? Color.FromArgb(220, 220, 220) : Color.FromArgb(40, 40, 40);
        private Color GetAccentColor() { switch (_controlStyle) { case DataGridStyle.DashboardPremium: return Color.FromArgb(0, 120, 212); case DataGridStyle.FluentGlass: return Color.FromArgb(0, 180, 255); case DataGridStyle.MaterialFlat: return Color.FromArgb(98, 0, 238); case DataGridStyle.SoftNeumorphic: return Color.FromArgb(255, 87, 51); case DataGridStyle.CyberpunkIndustrial: return Color.FromArgb(0, 255, 204); default: return Color.Blue; } }
        private Color GetNeumorphicLightColor() => _themeMode == ThemeMode.Light ? Color.FromArgb(255, 255, 255) : Color.FromArgb(48, 54, 64);
        private Color GetNeumorphicDarkColor() => _themeMode == ThemeMode.Light ? Color.FromArgb(163, 177, 198) : Color.FromArgb(12, 18, 24);
        #endregion

        #region HELPERS
        private GraphicsPath GetRoundedPath(Rectangle rect, int radius) { GraphicsPath path = new GraphicsPath(); if (rect.Width <= 0 || rect.Height <= 0) return path; int r = Math.Max(0, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2)); if (r <= 0) { path.AddRectangle(rect); return path; } path.AddArc(rect.X, rect.Y, r * 2, r * 2, 180, 90); path.AddArc(rect.Right - r * 2, rect.Y, r * 2, r * 2, 270, 90); path.AddArc(rect.Right - r * 2, rect.Bottom - r * 2, r * 2, r * 2, 0, 90); path.AddArc(rect.X, rect.Bottom - r * 2, r * 2, r * 2, 90, 90); path.CloseFigure(); return path; }

        private bool EvaluateRule(string op, string cellVal, string targetVal)
        {
            if (string.IsNullOrEmpty(cellVal) || string.IsNullOrEmpty(targetVal)) return false;
            if (double.TryParse(cellVal, out double c) && double.TryParse(targetVal, out double t))
            {
                switch (op) { case ">": return c > t; case "<": return c < t; case "==": return c == t; case "!=": return c != t; case ">=": return c >= t; case "<=": return c <= t; }
            }
            else { switch (op) { case "==": return cellVal == targetVal; case "!=": return cellVal != targetVal; } }
            return false;
        }
        #endregion

        #region EXPORT & LAYOUT PERSISTENCE
        public void ShowExportDialog(DataFormat presetFormat = DataFormat.CSV)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV (*.csv)|*.csv|JSON (*.json)|*.json|XML (*.xml)|*.xml|PDF (*.pdf)|*.pdf";
                sfd.FilterIndex = presetFormat == DataFormat.JSON ? 2 : presetFormat == DataFormat.XML ? 3 : presetFormat == DataFormat.PDF ? 4 : 1;

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    DataFormat format; switch (sfd.FilterIndex) { case 2: format = DataFormat.JSON; break; case 3: format = DataFormat.XML; break; case 4: format = DataFormat.PDF; break; default: format = DataFormat.CSV; break; }
                    ExportData(sfd.FileName, format);
                }
            }
        }

        public void ExportData(string filePath, DataFormat format) { try { if (format == DataFormat.CSV) ExportCSV(filePath); else if (format == DataFormat.JSON) ExportJSON(filePath); else if (format == DataFormat.XML) ExportXML(filePath); else if (format == DataFormat.PDF) ExportPDF(filePath); MessageBox.Show("Export successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); } catch (Exception ex) { MessageBox.Show($"Export failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); } }
        private void ExportCSV(string filePath) { var sb = new StringBuilder(); sb.AppendLine(string.Join(",", _columns.Select(c => c.Name))); foreach (var row in _filteredRows) sb.AppendLine(string.Join(",", row)); File.WriteAllText(filePath, sb.ToString()); }
        private void ExportJSON(string filePath) { var sb = new StringBuilder(); sb.Append("{\"headers\":["); sb.Append(string.Join(",", _columns.Select(c => $"\"{c.Name}\""))); sb.Append("],\"rows\":["); for (int i = 0; i < _filteredRows.Count; i++) { sb.Append("[" + string.Join(",", _filteredRows[i].Select(c => $"\"{c.Replace("\\", "\\\\").Replace("\"", "\\\"")}\"")) + "]"); if (i < _filteredRows.Count - 1) sb.Append(","); } sb.Append("]}"); File.WriteAllText(filePath, sb.ToString()); }
        private void ExportXML(string filePath) { var doc = new XDocument(new XElement("GridData")); var headersEl = new XElement("Headers"); foreach (var c in _columns) headersEl.Add(new XElement("Header", c.Name)); doc.Root.Add(headersEl); var rowsEl = new XElement("Rows"); foreach (var row in _filteredRows) { var rowEl = new XElement("Row"); foreach (var cell in row) rowEl.Add(new XElement("Cell", cell)); rowsEl.Add(rowEl); } doc.Root.Add(rowsEl); doc.Save(filePath); }
        private void ExportPDF(string filePath) { using (var stream = new FileStream(filePath, FileMode.Create)) using (var writer = new StreamWriter(stream)) { writer.Write("%PDF-1.4\n1 0 obj<</Type/Catalog/Pages 2 0 R>>endobj\n2 0 obj<</Type/Pages/Kids[3 0 R]/Count 1>>endobj\n3 0 obj<</Type/Page/Parent 2 0 R/MediaBox[0 0 612 792]/Contents 4 0 R/Resources<</Font<</F1 5 0 R>>>>>>endobj\n"); var content = new StringBuilder(); content.Append("BT /F1 12 Tf 50 750 Td 14 TL\n"); content.Append(string.Join("    ", _columns.Select(c => c.Name)) + " Tj T*\n"); foreach (var row in _filteredRows) content.Append(string.Join("    ", row) + " Tj T*\n"); content.Append("ET\n"); string contentStr = content.ToString(); writer.Write($"4 0 obj<</Length {contentStr.Length}>>stream\n{contentStr}endstream endobj\n5 0 obj<</Type/Font/Subtype/Type1/BaseFont/Helvetica>>endobj\nxref\n0 6\n0000000000 65535 f \n0000000009 00000 n \n0000000058 00000 n \n0000000115 00000 n \n0000000266 00000 n \n0000000356 00000 n \ntrailer<</Size 6/Root 1 0 R>>\nstartxref\n406\n%%EOF"); } }

        public string SaveLayout()
        {
            var sb = new StringBuilder();
            sb.Append("{");
            sb.Append("\"columns\":[");
            for (int i = 0; i < _columns.Count; i++)
            {
                sb.Append($"{{\"name\":\"{EscapeJson(_columns[i].Name)}\",\"width\":{_columns[i].Width},\"visible\":{_columns[i].Visible.ToString().ToLower()},\"displayIndex\":{_columns[i].DisplayIndex}}}");
                if (i < _columns.Count - 1) sb.Append(",");
            }
            sb.Append("],");
            sb.Append($"\"frozenColumns\":{_frozenColumnCount},");
            sb.Append($"\"frozenRows\":{_frozenRowCount},");
            sb.Append($"\"rowHeight\":{_rowHeight}");
            sb.Append("}");
            return sb.ToString();
        }

        public void LoadLayout(string json)
        {
            if (string.IsNullOrEmpty(json)) return;
            try
            {
                var colMatches = Regex.Matches(json, @"\{""name"":""(?<name>[^""]+)"",""width"":(?<width>[\d\.]+),""visible"":(?<vis>true|false),""displayIndex"":(?<idx>\d+)\}");
                foreach (Match m in colMatches)
                {
                    string name = m.Groups["name"].Value;
                    var col = _columns.FirstOrDefault(c => c.Name == name);
                    if (col != null)
                    {
                        col.Width = float.Parse(m.Groups["width"].Value);
                        col.Visible = bool.Parse(m.Groups["vis"].Value);
                        col.DisplayIndex = int.Parse(m.Groups["idx"].Value);
                    }
                }

                _frozenColumnCount = ExtractInt(json, "frozenColumns");
                _frozenRowCount = ExtractInt(json, "frozenRows");
                _rowHeight = ExtractInt(json, "rowHeight");

                _columns = _columns.OrderBy(c => c.DisplayIndex).ToList();
                Invalidate();
            }
            catch { }
        }

        private int ExtractInt(string json, string key) { var match = Regex.Match(json, $"\"{key}\":(?<val>\\d+)"); return match.Success ? int.Parse(match.Groups["val"].Value) : 0; }
        private string EscapeJson(string val) => val.Replace("\\", "\\\\").Replace("\"", "\\\"");
        #endregion

        #region KEYBOARD, MOUSE, UNDO & CLIPBOARD
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.C)) { CopyToClipboard(); return true; }
            if (keyData == (Keys.Control | Keys.V)) { PasteFromClipboard(); return true; }
            if (keyData == (Keys.Control | Keys.Z)) { Undo(); return true; }
            if (keyData == (Keys.Control | Keys.Y)) { Redo(); return true; }

            if (keyData == Keys.Down) { _selectedRowIndex = Math.Min(GetTotalRowCount() - 1, _selectedRowIndex + 1); ScrollToRow(_selectedRowIndex); Invalidate(); return true; }
            if (keyData == Keys.Up) { _selectedRowIndex = Math.Max(0, _selectedRowIndex - 1); ScrollToRow(_selectedRowIndex); Invalidate(); return true; }
            if (keyData == Keys.Right) { _hScrollOffset += 50; ClampHScroll(); Invalidate(); return true; }
            if (keyData == Keys.Left) { _hScrollOffset -= 50; ClampHScroll(); Invalidate(); return true; }
            if (keyData == Keys.Enter) { ToggleRowDetails(_selectedRowIndex); return true; }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void ScrollToRow(int rowIndex)
        {
            int visibleHeight = _contentBounds.Height - _headerHeight - _bandHeight;
            if (rowIndex * _rowHeight < _scrollOffset) _scrollOffset = rowIndex * _rowHeight;
            else if ((rowIndex + 1) * _rowHeight > _scrollOffset + visibleHeight) _scrollOffset = (rowIndex + 1) * _rowHeight - visibleHeight;
            ClampScroll();
        }

        private void CopyToClipboard()
        {
            if (_selectedRowIndex < 0 || _selectedRowIndex >= _pagedRows.Count) return;
            var row = _pagedRows[_selectedRowIndex];
            string data = string.Join("\t", row);
            try { Clipboard.SetText(data); } catch { }
        }

        private void PasteFromClipboard()
        {
            if (_selectedRowIndex < 0 || !Clipboard.ContainsText()) return;
            string[] lines = Clipboard.GetText().Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < lines.Length; i++)
            {
                int targetRow = _selectedRowIndex + i;
                if (targetRow >= _pagedRows.Count) break;
                string[] cells = lines[i].Split('\t');
                for (int c = 0; c < cells.Length && c < _columns.Count; c++)
                {
                    string oldVal = _pagedRows[targetRow].Length > c ? _pagedRows[targetRow][c] : "";
                    string newVal = cells[c];
                    _pagedRows[targetRow][c] = newVal;
                    _undoStack.Push(new UndoState { Row = targetRow, Col = c, OldValue = oldVal, NewValue = newVal });
                    _redoStack.Clear();
                    _dirtyRows.Add(targetRow);
                }
            }
            Invalidate();
        }

        public void Undo()
        {
            if (_undoStack.Count == 0) return;
            var state = _undoStack.Pop();
            if (_pagedRows.Count > state.Row && _pagedRows[state.Row].Length > state.Col)
            {
                _pagedRows[state.Row][state.Col] = state.OldValue;
                _redoStack.Push(state);
                _dirtyRows.Add(state.Row);
                Invalidate();
            }
        }

        public void Redo()
        {
            if (_redoStack.Count == 0) return;
            var state = _redoStack.Pop();
            if (_pagedRows.Count > state.Row && _pagedRows[state.Row].Length > state.Col)
            {
                _pagedRows[state.Row][state.Col] = state.NewValue;
                _undoStack.Push(state);
                _dirtyRows.Add(state.Row);
                Invalidate();
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_isScrolling) { UpdateScrollPosition(e.Y); return; }
            if (_isHScrolling) { UpdateHScrollPosition(e.X); return; }

            if (_resizingColIndex >= 0 && e.Button == MouseButtons.Left)
            {
                float diff = e.X - (_contentBounds.X + _columns.Take(_resizingColIndex).Sum(c => c.Visible ? c.Width : 0)) - _initialColWidth;
                _columns[_resizingColIndex].Width = Math.Max(20, _initialColWidth + diff);
                Invalidate();
                return;
            }

            int resizeIdx = GetResizeIndex(e.Location);
            Cursor = resizeIdx >= 0 ? Cursors.SizeWE : Cursors.Default;

            int newHoveredRow = GetRowAtPosition(e.Location);
            int newHoveredCol = GetColIndexAtPosition(e.Location);
            if (newHoveredRow != _hoveredRowIndex || newHoveredCol != _hoveredColIndex)
            {
                _hoveredRowIndex = newHoveredRow;
                _hoveredColIndex = newHoveredCol;
                _currentState = newHoveredRow != -1 ? ControlState.Hover : ControlState.Normal;
                Invalidate();
            }
        }

        private int GetResizeIndex(Point p)
        {
            if (p.Y < _contentBounds.Y + _headerHeight + _bandHeight && p.Y > _contentBounds.Y + _bandHeight)
            {
                int colX = _contentBounds.X - _hScrollOffset;
                for (int i = 0; i < _columns.Count; i++)
                {
                    if (!_columns[i].Visible) continue;
                    if (p.X >= colX + _columns[i].Width - 5 && p.X <= colX + _columns[i].Width + 5) return i;
                    colX += (int)_columns[i].Width;
                }
            }
            return -1;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();

            if (_allowPagination)
            {
                if (_btnPrevPage.Contains(e.Location) && _currentPage > 1) { CurrentPage--; return; }
                if (_btnNextPage.Contains(e.Location) && _currentPage < TotalPages) { CurrentPage++; return; }
            }

            int resizeIdx = GetResizeIndex(e.Location);
            if (resizeIdx >= 0)
            {
                _resizingColIndex = resizeIdx;
                _initialColWidth = _columns[resizeIdx].Width;
                return;
            }

            if (e.Button == MouseButtons.Right && EnableDataContextMenu)
            {
                _menuCol = GetColIndexAtPosition(e.Location);
                _menuRow = GetRowAtPosition(e.Location);

                if (IsOnHeader(e.Location)) { _headerMenu.Show(this, e.Location); }
                else
                {
                    if (_menuRow != -1) _selectedRowIndex = _menuRow;
                    _cellMenu.Show(this, e.Location);
                }
                Invalidate();
                return;
            }

            if (_scrollThumbBounds.Contains(e.Location) && _scrollThumbBounds != Rectangle.Empty)
            {
                _isScrolling = true; Cursor = Cursors.SizeNS; _currentState = ControlState.Pressed; Invalidate(); return;
            }

            if (_hScrollThumbBounds.Contains(e.Location) && _hScrollThumbBounds != Rectangle.Empty)
            {
                _isHScrolling = true; Cursor = Cursors.SizeWE; _currentState = ControlState.Pressed; Invalidate(); return;
            }

            int clickedRow = GetRowAtPosition(e.Location);
            if (clickedRow != -1)
            {
                if (_enableGhostRow && !_allowPagination && !_virtualMode && clickedRow == GetTotalRowCount() - 1)
                {
                    _filteredRows.Add(new string[_columns.Count]);
                    _rows.Add(new string[_columns.Count]);
                    _selectedRowIndex = clickedRow;
                }
                else _selectedRowIndex = clickedRow;
                _currentState = ControlState.Pressed; Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _isScrolling = false; _isHScrolling = false; _resizingColIndex = -1; Cursor = Cursors.Default;
            _currentState = _hoveredRowIndex != -1 ? ControlState.Hover : ControlState.Normal;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hoveredRowIndex = -1; _hoveredColIndex = -1; _currentState = ControlState.Normal; Cursor = Cursors.Default; Invalidate();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
            {
                _hScrollOffset += (e.Delta > 0 ? 50 : -50);
                ClampHScroll();
            }
            else
            {
                _kineticVelocity += e.Delta / 4f;
                if (!_kineticTimer.Enabled) _kineticTimer.Start();
            }
        }

        private void ClampScroll()
        {
            int visibleHeight = _contentBounds.Height - _headerHeight - _bandHeight;
            int totalContentHeight = GetTotalRowCount() * _rowHeight;
            int maxScroll = Math.Max(0, totalContentHeight - visibleHeight);
            _scrollOffset = Math.Max(0, Math.Min(_scrollOffset, maxScroll));
        }

        private void ClampHScroll()
        {
            float totalColWidth = _columns.Where(c => c.Visible).Sum(c => c.Width);
            int maxScroll = Math.Max(0, (int)(totalColWidth - _contentBounds.Width));
            _hScrollOffset = Math.Max(0, Math.Min(_hScrollOffset, maxScroll));
            Invalidate();
        }

        private bool IsOnHeader(Point p) { Rectangle headerRect = new Rectangle(_contentBounds.X, _contentBounds.Y + _bandHeight, _contentBounds.Width, _headerHeight); return headerRect.Contains(p); }
        private int GetColIndexAtPosition(Point p) { int colX = _contentBounds.X - _hScrollOffset; for (int i = 0; i < _columns.Count; i++) { if (!_columns[i].Visible) continue; if (p.X >= colX && p.X < colX + _columns[i].Width) return i; colX += (int)_columns[i].Width; } return -1; }
        private int GetRowAtPosition(Point p) { if (!_contentBounds.Contains(p)) return -1; int relativeY = p.Y - (_contentBounds.Y + _headerHeight + _bandHeight) + _scrollOffset; if (relativeY < 0) return -1; int rowIndex = relativeY / _rowHeight; if (rowIndex >= 0 && rowIndex < GetTotalRowCount()) return rowIndex; return -1; }
        private void UpdateScrollPosition(int mouseY) { int visibleHeight = _contentBounds.Height - _headerHeight - _bandHeight; int totalContentHeight = GetTotalRowCount() * _rowHeight; int maxScroll = totalContentHeight - visibleHeight; if (maxScroll <= 0) return; int thumbHeight = _scrollThumbBounds.Height; int trackHeight = _scrollTrackBounds.Height - thumbHeight; int relativeMouseY = mouseY - _scrollTrackBounds.Y - (thumbHeight / 2); relativeMouseY = Math.Max(0, Math.Min(relativeMouseY, trackHeight)); float scrollRatio = (float)relativeMouseY / Math.Max(1, trackHeight); _scrollOffset = (int)(scrollRatio * maxScroll); Invalidate(); }
        private void UpdateHScrollPosition(int mouseX) { float totalColWidth = _columns.Where(c => c.Visible).Sum(c => c.Width); int maxScroll = (int)(totalColWidth - _contentBounds.Width); if (maxScroll <= 0) return; int thumbWidth = _hScrollThumbBounds.Width; int trackWidth = _hScrollTrackBounds.Width - thumbWidth; int relativeMouseX = mouseX - _hScrollTrackBounds.X - (thumbWidth / 2); relativeMouseX = Math.Max(0, Math.Min(relativeMouseX, trackWidth)); float scrollRatio = (float)relativeMouseX / Math.Max(1, trackWidth); _hScrollOffset = (int)(scrollRatio * maxScroll); Invalidate(); }

        protected override void Dispose(bool disposing) { if (disposing) { _headerFont?.Dispose(); _cellFont?.Dispose(); _headerMenu?.Dispose(); _cellMenu?.Dispose(); _kineticTimer?.Dispose(); } base.Dispose(disposing); }
        #endregion
    }
}