using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Podargus.UI.WinForms.Core.Animation;
using Podargus.UI.WinForms.Core.Design;
using Podargus.UI.WinForms.Core.Rendering;
using Podargus.UI.WinForms.ImageViewer.Engine;
using Podargus.UI.WinForms.ImageViewer.Models;
using Podargus.UI.WinForms.ImageViewer.Rendering;

using GlobalThemeManager = Podargus.UI.WinForms.Theming.ThemeManager;
using GlobalThemeMode = Podargus.UI.WinForms.Theming.ThemeMode;

namespace Podargus.UI.WinForms.ImageViewer
{

    #region Control Implementation

    /// <summary>
    /// A high-performance, double-buffered WinForms image viewer control supporting smooth mouse panning, zooming, and dynamic styling.
    /// </summary>
    [ToolboxItem(true)]
    [ToolboxBitmap(typeof(AdvancedImageViewer), "AdvancedImageViewer.bmp")]
    [Description("Reference-quality pan/zoom image surface — pixel-perfect by default, six design styles including Plain.")]
    [DebuggerStepThrough]
    public partial class AdvancedImageViewer : UserControl
    {
        #region Core Data & State Fields

        private Bitmap? _image;
        private float _zoom = 1f;
        private PointF _pan = PointF.Empty;
        private bool _needsAutoFit = true;

        private bool _hover;
        private bool _pressed;
        private bool _panning;
        private Point _lastMouse;
        private Point _hoverPos;
        private bool _imageLostPending;

        private ThemeMode _themeMode = ThemeMode.Dark;
        private bool _themeModeExplicitlySet;
        private bool _themeEventsSubscribed;
        private ViewerStyle _controlStyle = ViewerStyle.DashboardPremium;
        private ViewerPalette _palette;

        private bool _showHud = true;
        private bool _showScanlines = true;
        private bool _showCrosshair = true;
        private bool _enhanceImage = false;
        private float _minZoom = 0.05f;
        private float _maxZoom = 100f;
        private float _dpiScale = 1f;

        private Bitmap? _chromeCache;

        private string _hudZoomText = "100 %";
        private string _hudSourceText = "—";
        private string _hudProbeText = "";
        private int _probeX = int.MinValue;
        private int _probeY = int.MinValue;

        private string? _mCapSrc; private SizeF _szCapSrc;
        private string? _mValSrc; private SizeF _szValSrc;
        private string? _mCapZoom; private SizeF _szCapZoom;
        private string? _mValZoom; private SizeF _szValZoom;
        private string? _mCapProbe; private SizeF _szCapProbe;
        private string? _mValProbe; private SizeF _szValProbe;

        private readonly Dictionary<string, Font?> _fontCache = new Dictionary<string, Font?>();
        private static string? _uiFamily;
        private static string? _monoFamily;

        private static readonly string[] UiFontCandidates = { "Segoe UI Variable Display", "Segoe UI Workspace", "Segoe UI", "Arial" };
        private static readonly string[] MonoFontCandidates = { "Cascadia Code", "Cascadia Mono", "JetBrains Mono", "Consolas", "Courier New" };

        #endregion

        #region Construction

        /// <summary>
        /// Initializes a new instance of the AdvancedImageViewer control with double-buffering enabled.
        /// </summary>
        public AdvancedImageViewer()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.DoubleBuffer |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.Selectable, true);
            UpdateStyles();

            TabStop = true;
            AllowDrop = true;
            Cursor = Cursors.Cross;

            _palette = ViewerPaletteFactory.Build(ResolveEffectiveTheme(), _controlStyle);
        }

        private ThemeMode ResolveEffectiveTheme()
        {
            if (_themeModeExplicitlySet) return _themeMode;
            return GlobalThemeManager.Instance.CurrentMode == GlobalThemeMode.Dark
                ? ThemeMode.Dark
                : ThemeMode.Light;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether to use smooth HighQualityBicubic interpolation (true) or crisp NearestNeighbor pixel-perfect rendering (false).
        /// </summary>
        [Category("Behavior")]
        [Description("false (default): pixel-perfect display — the image looks exactly as it is, zero resampling blur, fastest rendering. true: high-quality smooth scaling for photographs.")]
        [DefaultValue(false)]
        public bool EnhanceImage
        {
            get { return _enhanceImage; }
            set { if (_enhanceImage == value) return; _enhanceImage = value; Invalidate(); }
        }

        /// <summary>
        /// Legacy compatibility property mapping to the EnhanceImage switch.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public InterpolationMode Interpolation
        {
            get
            {
                return _enhanceImage ? InterpolationMode.HighQualityBicubic : InterpolationMode.NearestNeighbor;
            }
            set { EnhanceImage = (value != InterpolationMode.NearestNeighbor); }
        }

        /// <summary>
        /// Gets or sets the Light or Dark surface theme of the control.
        /// </summary>
        [Category("Appearance")]
        [Description("Light or Dark surface theme.")]
        [DefaultValue(ThemeMode.Dark)]
        public ThemeMode ThemeMode
        {
            get { return _themeMode; }
            set
            {
                if (_themeMode == value && _themeModeExplicitlySet) return;
                _themeMode = value;
                _themeModeExplicitlySet = true;
                _palette = ViewerPaletteFactory.Build(ResolveEffectiveTheme(), _controlStyle);
                InvalidateChrome();
            }
        }

        /// <summary>
        /// Gets or sets the architectural visual design system of the viewer.
        /// </summary>
        [Category("Appearance")]
        [Description("Visual design system.")]
        [DefaultValue(ViewerStyle.DashboardPremium)]
        public ViewerStyle ControlStyle
        {
            get { return _controlStyle; }
            set
            {
                if (_controlStyle == value) return;
                _controlStyle = value;
                _palette = ViewerPaletteFactory.Build(ResolveEffectiveTheme(), _controlStyle);
                InvalidateChrome();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether to show the minimal readout chips.
        /// </summary>
        [Category("Appearance")]
        [Description("Shows the minimal readout chips.")]
        [DefaultValue(true)]
        public bool ShowHud
        {
            get { return _showHud; }
            set { if (_showHud == value) return; _showHud = value; Invalidate(); }
        }

        /// <summary>
        /// Gets or sets a value indicating whether to show subtle CRT scanlines when using the Cyberpunk style.
        /// </summary>
        [Category("Appearance")]
        [Description("Cyberpunk style: subtle CRT scanline film.")]
        [DefaultValue(true)]
        public bool ShowScanlines
        {
            get { return _showScanlines; }
            set { if (_showScanlines == value) return; _showScanlines = value; Invalidate(); }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the precision crosshair tracks the cursor.
        /// </summary>
        [Category("Appearance")]
        [Description("Precision crosshair follows the cursor (Dashboard & Cyberpunk).")]
        [DefaultValue(true)]
        public bool ShowCrosshair
        {
            get { return _showCrosshair; }
            set { if (_showCrosshair == value) return; _showCrosshair = value; Invalidate(); }
        }

        /// <summary>
        /// Gets or sets the absolute minimum zoom scale permitted.
        /// </summary>
        [Category("Behavior")]
        [Description("Lower zoom clamp.")]
        [DefaultValue(0.05f)]
        public float MinZoom
        {
            get { return _minZoom; }
            set { _minZoom = Math.Max(0.01f, value); Invalidate(); }
        }

        /// <summary>
        /// Gets or sets the absolute maximum zoom scale permitted.
        /// </summary>
        [Category("Behavior")]
        [Description("Upper zoom clamp.")]
        [DefaultValue(100f)]
        public float MaxZoom
        {
            get { return _maxZoom; }
            set { _maxZoom = Math.Max(_minZoom * 2f, value); Invalidate(); }
        }

        /// <summary>
        /// Gets or sets the bitmap image currently displayed in the viewer.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Description("Displayed bitmap. Ownership transfers to the control; the previous bitmap is disposed on replacement.")]
        public Bitmap? Image
        {
            get { return _image; }
            set
            {
                if (ReferenceEquals(_image, value)) return;
                Bitmap? old = _image;
                _image = value;

                if (_image != null && _needsAutoFit)
                {
                    try { AutoFit(); }
                    catch { /* a bitmap that dies between decode and fit */ }
                }

                UpdateSourceText();
                if (old != null) old.Dispose();
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets the current programmatic zoom scale.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float Zoom
        {
            get { return _zoom; }
            set { SetZoom(value, new PointF(Width / 2f, Height / 2f)); }
        }

        /// <summary>
        /// Gets or sets the current programmatic panning offset.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public PointF PanOffset
        {
            get { return _pan; }
            set { _pan = value; Invalidate(); }
        }

        #endregion

        #region Events

        /// <summary>Legacy hook — Graphics in control-space (same signature as the previous control).</summary>
        public event EventHandler<Graphics>? OnCustomPaint;

        /// <summary>Modern overlay hook — Graphics, image bounds, zoom, pan, active palette.</summary>
        public event EventHandler<OverlayPaintEventArgs>? OverlayPaint;

        /// <summary>Raised when the assigned bitmap was found dead at draw time.</summary>
        public event EventHandler? ImageLost;

        #endregion

        #region Loading API

        /// <summary>Loads from a file path. The file is NOT kept locked after this returns.</summary>
        public void LoadFromFile(string path)
        {
            Image = DecodeFile(path);
        }

        /// <summary>Decodes off the UI thread; the decoded frame is applied on the UI thread. Call from the UI thread.</summary>
        public async Task LoadFromFileAsync(string path)
        {
            if (string.IsNullOrEmpty(path)) throw new ArgumentException("Path must not be empty.", "path");

            Bitmap decoded = await Task.Run(() => DecodeFile(path));

            if (IsDisposed || Disposing) { decoded.Dispose(); return; }
            Image = decoded;
        }

        /// <summary>Loads from any stream (file, memory, network). The stream may close immediately after this returns.</summary>
        public void LoadFromStream(Stream stream)
        {
            if (stream == null) throw new ArgumentNullException("stream");

            using (System.Drawing.Image decoded = System.Drawing.Image.FromStream(stream, false, true))
            {
                Image = new Bitmap(decoded);
            }
        }

        /// <summary>Loads from raw encoded bytes (BMP / PNG / JPEG / GIF / TIFF).</summary>
        public void LoadFromBytes(byte[] data)
        {
            if (data == null) throw new ArgumentNullException("data");
            using (MemoryStream ms = new MemoryStream(data, false))
            {
                LoadFromStream(ms);
            }
        }

        /// <summary>Loads from any System.Drawing.Image. The source stays caller-owned; the viewer keeps an independent copy.</summary>
        public void LoadFromImage(System.Drawing.Image image)
        {
            if (image == null) throw new ArgumentNullException("image");
            Image = new Bitmap(image);
        }

        /// <summary>Thread-safe assignment — safe to call directly from a camera/capture thread. The frame is marshalled to the UI thread and ownership transfers.</summary>
        public void PostImage(Bitmap frame)
        {
            if (frame == null) return;
            if (IsDisposed) { frame.Dispose(); return; }

            if (IsHandleCreated && InvokeRequired)
            {
                BeginInvoke((Action)delegate
                {
                    if (IsDisposed) { frame.Dispose(); return; }
                    Image = frame;
                });
            }
            else
            {
                Image = frame;
            }
        }

        /// <summary>Removes the current bitmap WITHOUT disposing it — ownership returns to the caller.</summary>
        public Bitmap? DetachImage()
        {
            Bitmap? bmp = _image;
            _image = null;
            _needsAutoFit = true;
            _hudSourceText = "—";
            _hudProbeText = "";
            _probeX = int.MinValue;
            _probeY = int.MinValue;
            Invalidate();
            return bmp;
        }

        /// <summary>Clears the viewer back to the empty state.</summary>
        public void Clear()
        {
            Bitmap? old = _image;
            _image = null;
            _needsAutoFit = true;
            _hudSourceText = "—";
            _hudProbeText = "";
            _probeX = int.MinValue;
            _probeY = int.MinValue;
            if (old != null) old.Dispose();
            Invalidate();
        }

        private static Bitmap DecodeFile(string path)
        {
            using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (System.Drawing.Image tmp = System.Drawing.Image.FromStream(fs, false, true))
            {
                return new Bitmap(tmp);
            }
        }

        #endregion

        #region Public Methods & Coordinate Transforms

        /// <summary>
        /// Automatically calculates the optimal zoom and pan to fit the entire image cleanly within the viewport.
        /// </summary>
        public void AutoFit()
        {
            if (_image == null || Width < 20 || Height < 20) return;

            ViewerLayout lay = ComputeLayout();
            RectangleF c = lay.Content;

            float z = Math.Min(c.Width / _image.Width, c.Height / _image.Height);
            _zoom = ViewerGeometry.ClampF(z, MinZoom, MaxZoom);

            float dw = _image.Width * _zoom;
            float dh = _image.Height * _zoom;
            _pan = new PointF(c.X + (c.Width - dw) / 2f, c.Y + (c.Height - dh) / 2f);

            _needsAutoFit = false;
            UpdateZoomText();
            Invalidate();
        }

        /// <summary>
        /// Sets a specific zoom level, scaling relative to the provided anchor point.
        /// </summary>
        public void SetZoom(float zoom, PointF anchor)
        {
            float z = ViewerGeometry.ClampF(zoom, MinZoom, MaxZoom);
            if (z == _zoom) return;

            float k = z / _zoom;
            _pan = new PointF(
                anchor.X - (anchor.X - _pan.X) * k,
                anchor.Y - (anchor.Y - _pan.Y) * k);
            _zoom = z;
            UpdateZoomText();
            Invalidate();
        }

        /// <summary>
        /// Programmatically offsets the camera pan by a specific X and Y amount.
        /// </summary>
        public void PanBy(float dx, float dy)
        {
            _pan = new PointF(_pan.X + dx, _pan.Y + dy);
            Invalidate();
        }

        /// <summary>Returns the actively calculated style and theme palette.</summary>
        public ViewerPalette GetPalette() { return _palette; }

        /// <summary>Converts a screen pixel coordinate into the true X/Y pixel coordinate of the raw image.</summary>
        public PointF ScreenToImageF(PointF screenPoint)
        {
            return new PointF((screenPoint.X - _pan.X) / _zoom,
                              (screenPoint.Y - _pan.Y) / _zoom);
        }

        /// <summary>Converts a screen pixel coordinate into the true X/Y pixel coordinate of the raw image.</summary>
        public Point ScreenToImage(Point screenPoint)
        {
            return new Point(
                (int)Math.Round((screenPoint.X - _pan.X) / _zoom),
                (int)Math.Round((screenPoint.Y - _pan.Y) / _zoom));
        }

        /// <summary>Converts an image rectangle into screen coordinates based on current zoom and pan.</summary>
        public RectangleF ImageToScreenF(RectangleF imageRect)
        {
            return new RectangleF(
                imageRect.X * _zoom + _pan.X,
                imageRect.Y * _zoom + _pan.Y,
                imageRect.Width * _zoom,
                imageRect.Height * _zoom);
        }

        /// <summary>Converts an image rectangle into screen coordinates based on current zoom and pan.</summary>
        public Rectangle ImageToScreen(Rectangle imageRect)
        {
            RectangleF f = ImageToScreenF(imageRect);
            return new Rectangle(
                (int)Math.Round(f.X), (int)Math.Round(f.Y),
                (int)Math.Round(f.Width), (int)Math.Round(f.Height));
        }

        /// <summary>Gets the current on-screen rectangular boundary of the drawn image.</summary>
        public RectangleF GetImageScreenBounds()
        {
            if (_image == null) return RectangleF.Empty;
            try
            {
                return new RectangleF(_pan.X, _pan.Y, _image.Width * _zoom, _image.Height * _zoom);
            }
            catch { return RectangleF.Empty; }
        }

        #endregion


        #region Layout & Geometry Engine

        private ViewerLayout ComputeLayout()
        {
            return ViewerLayoutEngine.Compute(Width, Height, _dpiScale, _controlStyle);
        }

        #endregion

        #region HUD Text Updates

        private void UpdateZoomText()
        {
            _hudZoomText = (_zoom * 100f).ToString("0.#") + " %";
        }

        private void UpdateSourceText()
        {
            try
            {
                _hudSourceText = _image != null
                    ? string.Format("{0} × {1}", _image.Width, _image.Height)
                    : "—";
            }
            catch { _hudSourceText = "—"; }
        }

        private bool UpdateProbeText()
        {
            if (_image == null) return false;
            try
            {
                PointF ip = ScreenToImageF(_hoverPos);
                int px = (int)Math.Round(ip.X);
                int py = (int)Math.Round(ip.Y);
                if (px != _probeX || py != _probeY)
                {
                    _probeX = px;
                    _probeY = py;
                    _hudProbeText = string.Format("X {0}   Y {1}", px, py);
                    return true;
                }
            }
            catch { }
            return false;
        }

        #endregion


        #region Font Engine

        private static string UiFamily
        {
            get
            {
                if (_uiFamily == null) _uiFamily = ResolveFontFamily(UiFontCandidates);
                return _uiFamily!;
            }
        }

        private static string MonoFamily
        {
            get
            {
                if (_monoFamily == null) _monoFamily = ResolveFontFamily(MonoFontCandidates);
                return _monoFamily!;
            }
        }

        private static string ResolveFontFamily(string[] candidates)
        {
            try
            {
                using (InstalledFontCollection installed = new InstalledFontCollection())
                {
                    HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    foreach (FontFamily family in installed.Families) names.Add(family.Name);
                    foreach (string candidate in candidates)
                        if (names.Contains(candidate)) return candidate;
                }
            }
            catch { }
            return candidates[candidates.Length - 1];
        }

        private Font GetFont(bool mono, float sizePt, FontStyle style)
        {
            string family = mono ? MonoFamily : UiFamily;
            string key = family + "|" + sizePt.ToString("0.###") + "|" + (int)style;

            if (_fontCache.TryGetValue(key, out Font? font) && font != null)
                return font;

            try
            {
                font = new Font(family, sizePt, style, GraphicsUnit.Point);
            }
            catch
            {
                font = new Font(FontFamily.GenericSansSerif, sizePt, style, GraphicsUnit.Point);
            }
            _fontCache[key] = font;
            return font!;
        }

        #endregion

        #region Input Handling - Mouse

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _hover = true;
            if (!DesignTime.IsDesignMode(this) && Enabled && !Focused) Focus();
            InvalidateChrome();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hover = false;
            InvalidateChrome();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (!Enabled) return;
            Focus();

            if (e.Button == MouseButtons.Left || e.Button == MouseButtons.Middle)
            {
                _panning = true;
                _pressed = true;
                _lastMouse = e.Location;
                Cursor = Cursors.SizeAll;
                InvalidateChrome();
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            _hoverPos = e.Location;
            if (!Enabled) return;

            bool needsRepaint = false;

            if (_panning)
            {
                _pan.X += e.X - _lastMouse.X;
                _pan.Y += e.Y - _lastMouse.Y;
                _lastMouse = e.Location;
                needsRepaint = true;
            }

            if (UpdateProbeText()) needsRepaint = true;

            bool crosshairActive = _showCrosshair &&
                (_controlStyle == ViewerStyle.DashboardPremium || _controlStyle == ViewerStyle.Cyberpunk);

            if (needsRepaint || crosshairActive) Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _panning = false;
            _pressed = false;
            Cursor = Cursors.Cross;
            InvalidateChrome();
        }

        protected override void OnMouseCaptureChanged(EventArgs e)
        {
            base.OnMouseCaptureChanged(e);
            if (_panning)
            {
                _panning = false;
                _pressed = false;
                Cursor = Cursors.Cross;
                InvalidateChrome();
            }
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            if (_image == null || !Enabled) return;
            if (e is HandledMouseEventArgs hme) hme.Handled = true;
            base.OnMouseWheel(e);

            float factor = e.Delta > 0 ? 1.12f : 1f / 1.12f;
            SetZoom(_zoom * factor, new PointF(e.X, e.Y));
        }

        protected override void OnDoubleClick(EventArgs e)
        {
            base.OnDoubleClick(e);
            AutoFit();
        }

        #endregion

        #region Input Handling - Keyboard

        protected override bool IsInputKey(Keys keyData)
        {
            switch (keyData & Keys.KeyCode)
            {
                case Keys.Left:
                case Keys.Right:
                case Keys.Up:
                case Keys.Down:
                    return true;
            }
            return base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (!Enabled) return;

            float step = e.Shift ? 96f : 24f;
            switch (e.KeyCode)
            {
                case Keys.Left: PanBy(-step, 0f); e.Handled = true; break;
                case Keys.Right: PanBy(step, 0f); e.Handled = true; break;
                case Keys.Up: PanBy(0f, -step); e.Handled = true; break;
                case Keys.Down: PanBy(0f, step); e.Handled = true; break;
                case Keys.Add:
                case Keys.Oemplus: SetZoom(_zoom * 1.25f, ViewportCenter()); e.Handled = true; break;
                case Keys.Subtract:
                case Keys.OemMinus: SetZoom(_zoom / 1.25f, ViewportCenter()); e.Handled = true; break;
                case Keys.D0:
                case Keys.NumPad0: SetZoom(1f, ViewportCenter()); e.Handled = true; break;
                case Keys.Home:
                case Keys.F: AutoFit(); e.Handled = true; break;
            }
        }

        private PointF ViewportCenter() { return new PointF(Width / 2f, Height / 2f); }

        #endregion

        #region Drag & Drop

        protected override void OnDragEnter(DragEventArgs e)
        {
            base.OnDragEnter(e);
            if (e.Data?.GetDataPresent(DataFormats.FileDrop) == true) e.Effect = DragDropEffects.Copy;
        }

        protected override void OnDragDrop(DragEventArgs e)
        {
            base.OnDragDrop(e);
            if (!Enabled) return;

            string[]? files = e.Data?.GetData(DataFormats.FileDrop) as string[];
            if (files != null && files.Length > 0)
            {
                try { LoadFromFile(files[0]); }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); }
            }
        }

        #endregion

        #region Lifecycle & Dispose

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            SubscribeThemeEvents();
            try
            {
                using (Graphics probe = CreateGraphics())
                {
                    _dpiScale = Math.Max(1f, probe.DpiX / 96f);
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); _dpiScale = 1f; }

            if (!_themeModeExplicitlySet)
            {
                _palette = ViewerPaletteFactory.Build(ResolveEffectiveTheme(), _controlStyle);
            }
            InvalidateChrome();
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            UnsubscribeThemeEvents();
            base.OnHandleDestroyed(e);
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
                if (InvokeRequired)
                {
                    BeginInvoke((Action)(() =>
                    {
                        if (IsDisposed || _themeModeExplicitlySet) return;
                        _palette = ViewerPaletteFactory.Build(ResolveEffectiveTheme(), _controlStyle);
                        InvalidateChrome();
                    }));
                    return;
                }
                _palette = ViewerPaletteFactory.Build(ResolveEffectiveTheme(), _controlStyle);
                InvalidateChrome();
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (_chromeCache != null) { _chromeCache.Dispose(); _chromeCache = null; }
            if (_image != null && _needsAutoFit) AutoFit();
            Invalidate();
        }

        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            InvalidateChrome();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                UnsubscribeThemeEvents();
                AnimationScheduler.CancelAll(this);
                if (_chromeCache != null) { _chromeCache.Dispose(); _chromeCache = null; }
                foreach (Font? font in _fontCache.Values) font?.Dispose();
                _fontCache.Clear();
                if (_image != null) { _image.Dispose(); _image = null; }
            }
            base.Dispose(disposing);
        }

        #endregion
    }
}
#endregion
