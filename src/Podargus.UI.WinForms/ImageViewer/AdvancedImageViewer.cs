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

namespace Podargus.UI.WinForms.ImageViewer
{
    #region Public Enums

    /// <summary>
    /// Defines the overall color scheme of the viewer.
    /// </summary>
    public enum ThemeMode
    {
        /// <summary>A bright, high-contrast theme.</summary>
        Light,
        /// <summary>A dark, low-glare theme suitable for professional dashboards.</summary>
        Dark
    }

    /// <summary>
    /// Defines the architectural visual style of the viewer's outer card and borders.
    /// </summary>
    public enum ViewerStyle
    {
        DashboardPremium = 1,
        FluentGlass = 2,
        MaterialFlat = 3,
        SoftNeumorphic = 4,
        Cyberpunk = 5,
        Plain = 6
    }

    #endregion

    #region Palette & Event Args

    /// <summary>
    /// Contains the actively generated colors used by the current Theme and Style.
    /// </summary>
    [DebuggerStepThrough]
    public sealed class ViewerPalette
    {
        public Color Canvas { get; internal set; }
        public Color BackdropGlow { get; internal set; }
        public Color ViewportFace { get; internal set; }
        public Color ViewportWell { get; internal set; }
        public Color Border { get; internal set; }
        public Color BorderHighlight { get; internal set; }
        public Color TextPrimary { get; internal set; }
        public Color TextSecondary { get; internal set; }
        public Color TextDim { get; internal set; }
        public Color Accent { get; internal set; }
        public Color AccentAlt { get; internal set; }
        public Color ZoneGood { get; internal set; }
        public Color ZoneWarn { get; internal set; }
        public Color ZoneHot { get; internal set; }
        public Color Grid { get; internal set; }
        public Color Tick { get; internal set; }
        public Color HudBack { get; internal set; }
        public Color HudBorder { get; internal set; }
        public Color HudFore { get; internal set; }
        public Color HudForeDim { get; internal set; }
        public Color Shadow { get; internal set; }
        public Color ShadowLight { get; internal set; }
        public Color ShadowDark { get; internal set; }
        public Color HoverOverlay { get; internal set; }
        public Color FocusRing { get; internal set; }
    }

    /// <summary>
    /// Provides data for the OverlayPaint event, allowing external code to draw annotations over the image.
    /// </summary>
    [DebuggerStepThrough]
    public sealed class OverlayPaintEventArgs : EventArgs
    {
        internal OverlayPaintEventArgs(Graphics graphics, RectangleF imageBounds, float zoom, PointF pan, ViewerPalette palette)
        {
            Graphics = graphics;
            ImageBounds = imageBounds;
            Zoom = zoom;
            Pan = pan;
            Palette = palette;
        }

        /// <summary>The GDI+ drawing surface.</summary>
        public Graphics Graphics { get; private set; }

        /// <summary>The current on-screen boundaries of the image.</summary>
        public RectangleF ImageBounds { get; private set; }

        /// <summary>The current zoom multiplier (1.0 = 100%).</summary>
        public float Zoom { get; private set; }

        /// <summary>The current X,Y translation offset of the image.</summary>
        public PointF Pan { get; private set; }

        /// <summary>The color palette currently used by the viewer.</summary>
        public ViewerPalette Palette { get; private set; }
    }

    #endregion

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

        private struct ViewerLayout
        {
            public RectangleF View;
            public RectangleF Content;
            public float ViewRadius;
            public float ContentRadius;
            public float Dpi;
        }

        private enum ChipAnchor { TopLeft, BottomLeft, BottomRight }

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

            _palette = BuildPalette(_themeMode, _controlStyle);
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
                if (_themeMode == value) return;
                _themeMode = value;
                _palette = BuildPalette(_themeMode, _controlStyle);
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
                _palette = BuildPalette(_themeMode, _controlStyle);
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
            _zoom = ClampF(z, MinZoom, MaxZoom);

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
            float z = ClampF(zoom, MinZoom, MaxZoom);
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

        #region Rendering Pipeline

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (IsDesignTime)
            {
                try { PaintCore(e.Graphics); }
                catch (Exception ex) { PaintDesignFailure(e.Graphics, ex); }
            }
            else
            {
                PaintCore(e.Graphics);
            }
        }

        private bool IsDesignTime
        {
            get { return Site != null && Site.DesignMode; }
        }

        private void PaintDesignFailure(Graphics g, Exception ex)
        {
            Debug.WriteLine("[PanZoomViewer design-time paint failure]\r\n" + ex);
            try
            {
                g.SmoothingMode = SmoothingMode.None;
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                using (SolidBrush bg = new SolidBrush(Color.FromArgb(255, 34, 18, 28)))
                    g.FillRectangle(bg, ClientRectangle);

                using (Font f = new Font(FontFamily.GenericMonospace, 8.5f, FontStyle.Regular, GraphicsUnit.Point))
                using (SolidBrush t = new SolidBrush(Color.FromArgb(255, 255, 105, 97)))
                using (SolidBrush w = new SolidBrush(Color.White))
                using (StringFormat fmt = new StringFormat())
                {
                    fmt.Trimming = StringTrimming.EllipsisCharacter;

                    g.DrawString("PANZOOMVIEWER — DESIGN-TIME PAINT FAILURE", f, t, 12f, 12f, fmt);
                    g.DrawString(ex.GetType().Name + ": " + ex.Message, f, w, 12f, 30f, fmt);

                    string[] frames = ex.StackTrace?.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries) ?? Array.Empty<string>();
                    float y = 48f;
                    int shown = Math.Min(10, frames.Length);
                    for (int i = 0; i < shown; i++)
                    {
                        g.DrawString(frames[i].Trim(), f, w, 12f, y, fmt);
                        y += 15f;
                        if (y > Height - 18f) break;
                    }
                }
            }
            catch { }
        }

        private void PaintCore(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.CompositingQuality = CompositingQuality.HighQuality;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            if (Width < 6 || Height < 6)
            {
                using (SolidBrush b = new SolidBrush(_palette.Canvas)) g.FillRectangle(b, ClientRectangle);
                return;
            }

            ViewerPalette pal = _palette;
            ViewerLayout lay = ComputeLayout();

            EnsureChromeCache(lay);
            if (_chromeCache != null) g.DrawImageUnscaled(_chromeCache, 0, 0);
            else
            {
                DrawCanvasLayer(g, pal, lay);
                DrawCardLayer(g, pal, lay);
            }

            DrawZoomStrip(g, pal, lay);
            DrawContentLayer(g, pal, lay);

            EventHandler<Graphics>? legacy = OnCustomPaint;
            if (legacy != null) legacy(this, g);

            EventHandler<OverlayPaintEventArgs>? overlay = OverlayPaint;
            if (overlay != null)
            {
                OverlayPaintEventArgs args = new OverlayPaintEventArgs(
                    g, GetImageScreenBounds(), _zoom, _pan, pal);
                overlay(this, args);
            }

            DrawHudLayer(g, pal, lay);
            DrawStateLayer(g, pal, lay);

            if (_imageLostPending)
            {
                _imageLostPending = false;
                EventHandler? lost = ImageLost;
                if (lost != null)
                {
                    if (IsHandleCreated && !IsDisposed)
                    {
                        try
                        {
                            BeginInvoke((MethodInvoker)(() =>
                            {
                                if (!IsDisposed) ImageLost?.Invoke(this, EventArgs.Empty);
                            }));
                        }
                        catch (InvalidOperationException ex) { System.Diagnostics.Debug.WriteLine(ex); }
                    }
                    else lost(this, EventArgs.Empty);
                }
            }
        }

        #endregion

        #region Performance Engine & Chrome Cache

        private void InvalidateChrome()
        {
            if (_chromeCache != null) { _chromeCache.Dispose(); _chromeCache = null; }
            Invalidate();
        }

        private void EnsureChromeCache(ViewerLayout lay)
        {
            if (_chromeCache != null &&
                _chromeCache.Width == Width &&
                _chromeCache.Height == Height) return;

            if (_chromeCache != null) { _chromeCache.Dispose(); _chromeCache = null; }

            Bitmap bmp = new Bitmap(Math.Max(1, Width), Math.Max(1, Height), PixelFormat.Format32bppPArgb);
            using (Graphics cg = Graphics.FromImage(bmp))
            {
                cg.SmoothingMode = SmoothingMode.AntiAlias;
                cg.InterpolationMode = InterpolationMode.HighQualityBicubic;
                cg.PixelOffsetMode = PixelOffsetMode.HighQuality;
                cg.CompositingQuality = CompositingQuality.HighQuality;

                DrawCanvasLayer(cg, _palette, lay);
                DrawCardLayer(cg, _palette, lay);
            }
            _chromeCache = bmp;
        }

        #endregion

        #region Render Layers

        private void DrawCanvasLayer(Graphics g, ViewerPalette pal, ViewerLayout lay)
        {
            RectangleF client = new RectangleF(0f, 0f, Width, Height);
            using (SolidBrush b = new SolidBrush(pal.Canvas)) g.FillRectangle(b, client);

            if (_controlStyle == ViewerStyle.Plain) return;

            if (pal.BackdropGlow.A > 0)
            {
                using (LinearGradientBrush lg = new LinearGradientBrush(
                    client, pal.BackdropGlow, Color.FromArgb(0, pal.BackdropGlow), 118f))
                {
                    g.FillRectangle(lg, client);
                }
            }

            if (_controlStyle == ViewerStyle.MaterialFlat)
            {
                using (SolidBrush accent = new SolidBrush(pal.Accent))
                    g.FillRectangle(accent, 0f, 0f, Width, 4f * lay.Dpi);
            }
        }

        private void DrawCardLayer(Graphics g, ViewerPalette pal, ViewerLayout lay)
        {
            switch (_controlStyle)
            {
                case ViewerStyle.Plain: return;
                case ViewerStyle.FluentGlass: DrawGlassCard(g, pal, lay); break;
                case ViewerStyle.MaterialFlat: DrawMaterialCard(g, pal, lay); break;
                case ViewerStyle.SoftNeumorphic: DrawNeumorphicCard(g, pal, lay); break;
                case ViewerStyle.Cyberpunk: DrawCyberCard(g, pal, lay); break;
                default: DrawDashboardCard(g, pal, lay); break;
            }
        }

        private void DrawDashboardCard(Graphics g, ViewerPalette pal, ViewerLayout lay)
        {
            RectangleF v = lay.View;
            float r = lay.ViewRadius;

            DrawSoftShadow(g, v, r, pal.Shadow, 7f * lay.Dpi, 4);

            Color borderColor = (_hover && Enabled) ? Lerp(pal.Border, pal.Accent, 0.45f) : pal.Border;
            using (GraphicsPath face = BuildRoundedPath(v, r))
            {
                using (SolidBrush fill = new SolidBrush(pal.ViewportFace)) g.FillPath(fill, face);
                using (Pen border = new Pen(borderColor, 1f)) g.DrawPath(border, face);
            }

            g.SetClip(new RectangleF(v.X, v.Y + v.Height * 0.55f, v.Width, v.Height * 0.45f));
            using (GraphicsPath ip = BuildRoundedPath(Deflate(v, 1.4f), Math.Max(1f, r - 1.4f)))
            using (Pen hi = new Pen(Color.FromArgb(80, pal.BorderHighlight), 1f))
            {
                g.DrawPath(hi, ip);
            }
            g.ResetClip();
        }

        private void DrawZoomStrip(Graphics g, ViewerPalette pal, ViewerLayout lay)
        {
            if (_controlStyle != ViewerStyle.DashboardPremium) return;

            RectangleF v = lay.View;
            float r = lay.ViewRadius;
            float stripW = v.Width - 2f * r;
            if (stripW <= 4f) return;

            RectangleF strip = new RectangleF(v.X + r, v.Y + 1.5f, stripW, 3f);
            using (GraphicsPath sp = BuildRoundedPath(strip, 1.5f))
            using (SolidBrush sb = new SolidBrush(Color.FromArgb(210, ZoomZoneColor(pal))))
            {
                g.FillPath(sb, sp);
            }
        }

        private void DrawGlassCard(Graphics g, ViewerPalette pal, ViewerLayout lay)
        {
            RectangleF v = lay.View;
            float r = lay.ViewRadius;

            DrawSoftShadow(g, v, r, pal.Shadow, 5f * lay.Dpi, 3);

            using (GraphicsPath p1 = BuildRoundedPath(v, r))
            using (SolidBrush l1 = new SolidBrush(pal.ViewportFace))
            {
                g.FillPath(l1, p1);
            }
            using (GraphicsPath p2 = BuildRoundedPath(Deflate(v, 4f * lay.Dpi), Math.Max(2f, r - 4f * lay.Dpi)))
            using (SolidBrush l2 = new SolidBrush(pal.ViewportFace))
            {
                g.FillPath(l2, p2);
            }

            if (v.Width > 1f && v.Height > 1f)
            {
                using (LinearGradientBrush lb = new LinearGradientBrush(
                    v, Color.FromArgb(150, pal.BorderHighlight),
                    Color.FromArgb(28, pal.BorderHighlight), 90f))
                using (Pen border = new Pen(lb, 1.2f))
                using (GraphicsPath bp = BuildRoundedPath(Deflate(v, 0.6f), Math.Max(2f, r - 0.6f)))
                {
                    g.DrawPath(border, bp);
                }
            }

            int glow = _pressed ? 3 : (_hover && Enabled ? 2 : 0);
            for (int i = glow; i >= 1; i--)
            {
                using (GraphicsPath gp = BuildRoundedPath(Expand(v, 1.4f * i), r + 1.4f * i))
                using (Pen pen = new Pen(Color.FromArgb(80 / i, pal.Accent), 1.4f))
                {
                    g.DrawPath(pen, gp);
                }
            }
        }

        private void DrawMaterialCard(Graphics g, ViewerPalette pal, ViewerLayout lay)
        {
            using (GraphicsPath face = BuildRoundedPath(lay.View, lay.ViewRadius))
            using (SolidBrush fill = new SolidBrush(pal.ViewportFace))
            {
                g.FillPath(fill, face);
            }
        }

        private void DrawNeumorphicCard(Graphics g, ViewerPalette pal, ViewerLayout lay)
        {
            RectangleF v = lay.View;
            float r = lay.ViewRadius;
            bool pressed = _pressed && Enabled;
            float off = (pressed ? 2.0f : (_hover && Enabled ? 2.8f : 3.4f)) * lay.Dpi;

            Color tlC = pressed ? pal.ShadowDark : pal.ShadowLight;
            Color brC = pressed ? pal.ShadowLight : pal.ShadowDark;

            for (int i = 2; i >= 1; i--)
            {
                float o = off * (i == 2 ? 1.5f : 0.7f);
                int pct = i == 2 ? 55 : 115;

                using (GraphicsPath pTL = BuildRoundedPath(OffsetRect(v, -o, -o), r))
                using (SolidBrush bTL = new SolidBrush(AlphaScale(tlC, pct)))
                {
                    g.FillPath(bTL, pTL);
                }
                using (GraphicsPath pBR = BuildRoundedPath(OffsetRect(v, o, o), r))
                using (SolidBrush bBR = new SolidBrush(AlphaScale(brC, pct)))
                {
                    g.FillPath(bBR, pBR);
                }
            }

            using (GraphicsPath face = BuildRoundedPath(v, r))
            {
                using (SolidBrush fill = new SolidBrush(pal.ViewportFace)) g.FillPath(fill, face);
                using (Pen hair = new Pen(Color.FromArgb(70, pal.BorderHighlight), 1f)) g.DrawPath(hair, face);
            }

            using (GraphicsPath well = BuildRoundedPath(lay.Content, lay.ContentRadius))
            {
                using (SolidBrush wb = new SolidBrush(pal.ViewportWell)) g.FillPath(wb, well);

                Color topCol = pressed ? pal.ShadowLight : pal.ShadowDark;
                Color botCol = pressed ? pal.ShadowDark : pal.ShadowLight;

                g.SetClip(new RectangleF(lay.Content.X, lay.Content.Y,
                                         lay.Content.Width, lay.Content.Height * 0.5f));
                using (Pen tp = new Pen(topCol, 2.2f)) g.DrawPath(tp, well);
                g.ResetClip();

                g.SetClip(new RectangleF(lay.Content.X, lay.Content.Y + lay.Content.Height * 0.5f,
                                         lay.Content.Width, lay.Content.Height * 0.5f));
                using (Pen bt = new Pen(botCol, 2.2f)) g.DrawPath(bt, well);
                g.ResetClip();
            }
        }

        private void DrawCyberCard(Graphics g, ViewerPalette pal, ViewerLayout lay)
        {
            RectangleF v = lay.View;
            float r = lay.ViewRadius;

            using (GraphicsPath face = BuildRoundedPath(v, r))
            using (SolidBrush fill = new SolidBrush(pal.ViewportFace))
            {
                g.FillPath(fill, face);
            }

            int glow = _pressed ? 3 : (_hover && Enabled ? 2 : 1);
            for (int i = glow; i >= 1; i--)
            {
                using (GraphicsPath gp = BuildRoundedPath(Expand(v, 1.4f * i + 1f), r + 1.4f * i + 1f))
                using (Pen pen = new Pen(Color.FromArgb(70 / i, pal.Accent), 1.6f))
                {
                    g.DrawPath(pen, gp);
                }
            }

            using (GraphicsPath core = BuildRoundedPath(Deflate(v, 0.8f), Math.Max(2f, r - 0.8f)))
            using (Pen neon = new Pen(pal.Accent, 1.7f))
            {
                g.DrawPath(neon, core);
            }

            DrawCornerBrackets(g, v, 16f * lay.Dpi, 2.6f, Color.FromArgb(220, pal.AccentAlt));
        }

        private void DrawContentLayer(Graphics g, ViewerPalette pal, ViewerLayout lay)
        {
            RectangleF c = lay.Content;
            if (c.Width < 2f || c.Height < 2f) return;

            using (GraphicsPath clip = BuildRoundedPath(c, lay.ContentRadius))
            {
                g.SetClip(clip);

                using (SolidBrush well = new SolidBrush(pal.ViewportWell)) g.FillPath(well, clip);

                if (!TryDrawImage(g, pal, lay) && _controlStyle != ViewerStyle.Plain)
                    DrawEmptyState(g, pal, lay);

                if (_controlStyle == ViewerStyle.DashboardPremium)
                    DrawEdgeTicks(g, pal, c, lay.Dpi);

                if (_controlStyle == ViewerStyle.Cyberpunk && _showScanlines)
                    DrawScanlines(g, pal, c);

                if (_controlStyle == ViewerStyle.MaterialFlat && Enabled)
                {
                    int alpha = _pressed ? 14 : (_hover ? 7 : 0);
                    if (alpha > 0)
                    {
                        using (SolidBrush ov = new SolidBrush(Color.FromArgb(alpha, pal.HoverOverlay)))
                            g.FillPath(ov, clip);
                    }
                }

                g.ResetClip();
            }
        }

        private bool TryDrawImage(Graphics g, ViewerPalette pal, ViewerLayout lay)
        {
            if (_image == null) return false;

            g.InterpolationMode = _enhanceImage
                ? InterpolationMode.HighQualityBicubic
                : InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;

            bool drawn = false;
            try
            {
                int iw = _image.Width;
                int ih = _image.Height;

                RectangleF screen = new RectangleF(_pan.X, _pan.Y, iw * _zoom, ih * _zoom);
                RectangleF vis = RectangleF.Intersect(screen, lay.Content);

                if (vis.Width > 0f && vis.Height > 0f)
                {
                    RectangleF src = new RectangleF(
                        (vis.X - _pan.X) / _zoom,
                        (vis.Y - _pan.Y) / _zoom,
                        vis.Width / _zoom,
                        vis.Height / _zoom);
                    src = ClampToSource(src, iw, ih);

                    g.DrawImage(_image, vis, src, GraphicsUnit.Pixel);

                    if (_controlStyle != ViewerStyle.Plain)
                    {
                        using (Pen ip = new Pen(Color.FromArgb(70, pal.TextDim), 1f))
                            g.DrawRectangle(ip, screen.X, screen.Y, screen.Width, screen.Height);

                        if (_controlStyle == ViewerStyle.Cyberpunk)
                            DrawCornerBrackets(g, screen, 10f, 2.2f, Color.FromArgb(200, pal.AccentAlt));
                    }

                    drawn = true;
                }
                else if (screen.Width > 0f && screen.Height > 0f)
                {
                    drawn = true;
                }
            }
            catch (ArgumentException ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                _image?.Dispose();
                _image = null;
                _needsAutoFit = true;
                _imageLostPending = true;
                _hudSourceText = "—";
            }
            finally
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            }

            return drawn;
        }

        private static RectangleF ClampToSource(RectangleF r, int iw, int ih)
        {
            float x = ClampF(r.X, 0f, iw);
            float y = ClampF(r.Y, 0f, ih);
            float right = ClampF(r.Right, x, iw);
            float bottom = ClampF(r.Bottom, y, ih);
            return RectangleF.FromLTRB(x, y, right, bottom);
        }

        private void DrawEmptyState(Graphics g, ViewerPalette pal, ViewerLayout lay)
        {
            RectangleF c = lay.Content;
            float s = lay.Dpi;

            using (GraphicsPath gridPath = new GraphicsPath())
            using (Pen grid = new Pen(pal.Grid, 1f))
            {
                float step = 28f * s;
                for (float x = c.X + step; x < c.Right; x += step)
                {
                    gridPath.AddLine(x, c.Y, x, c.Bottom);
                    gridPath.StartFigure();
                }
                for (float y = c.Y + step; y < c.Bottom; y += step)
                {
                    gridPath.AddLine(c.X, y, c.Right, y);
                    gridPath.StartFigure();
                }
                if (gridPath.PointCount > 0) g.DrawPath(grid, gridPath);
            }

            bool cyber = _controlStyle == ViewerStyle.Cyberpunk;
            float cx = c.X + c.Width / 2f;
            float cy = c.Y + c.Height / 2f;

            RectangleF body = new RectangleF(cx - 43f * s, cy - 24f * s, 86f * s, 60f * s);
            RectangleF bump = new RectangleF(cx - 15f * s, cy - 35f * s, 30f * s, 13f * s);
            float lensR = 13f * s;
            float innerR = 5f * s;
            float lensCy = cy + 6f * s;
            Color stroke = Color.FromArgb(165, pal.TextSecondary);

            using (GraphicsPath bodyPath = BuildRoundedPath(body, 12f * s))
            using (GraphicsPath bumpPath = BuildRoundedPath(bump, 5f * s))
            using (Pen pen = new Pen(stroke, 2.6f))
            {
                g.DrawPath(pen, bumpPath);
                g.DrawPath(pen, bodyPath);
                using (SolidBrush fill = new SolidBrush(pal.ViewportWell))
                {
                    g.FillPath(fill, bumpPath);
                    g.FillPath(fill, bodyPath);
                }
                g.DrawEllipse(pen, cx - lensR, lensCy - lensR, lensR * 2f, lensR * 2f);
                using (SolidBrush fill2 = new SolidBrush(pal.ViewportWell))
                    g.FillEllipse(fill2, cx - lensR, lensCy - lensR, lensR * 2f, lensR * 2f);
                using (Pen inner = new Pen(Color.FromArgb(120, pal.TextSecondary), 2f))
                    g.DrawEllipse(inner, cx - innerR, lensCy - innerR, innerR * 2f, innerR * 2f);
            }

            string title = cyber ? "NO SIGNAL" : "NO IMAGE LOADED";
            string hint = cyber ? "AWAITING INPUT · DROP FILE TO SCAN"
                                : "Drag & drop an image file, or assign the Image property";
            float ty = body.Bottom + 22f * s;

            Font tf = GetFont(cyber, 10.5f, FontStyle.Bold);
            Font sf = GetFont(false, 8.75f, FontStyle.Regular);

            using (StringFormat fmt = new StringFormat())
            {
                fmt.Alignment = StringAlignment.Center;
                fmt.LineAlignment = StringAlignment.Near;
                fmt.FormatFlags |= StringFormatFlags.NoWrap;

                using (SolidBrush tb = new SolidBrush(pal.TextSecondary))
                    g.DrawString(title, tf, tb, cx, ty, fmt);
                using (SolidBrush sb = new SolidBrush(pal.TextDim))
                    g.DrawString(hint, sf, sb, cx, ty + 19f * s, fmt);
            }
        }

        private void DrawHudLayer(Graphics g, ViewerPalette pal, ViewerLayout lay)
        {
            if (_controlStyle == ViewerStyle.Plain || !_showHud || !Enabled) return;
            RectangleF c = lay.Content;
            if (c.Width < 160f || c.Height < 96f) return;

            Font capFont = GetFont(false, 6.75f, FontStyle.Bold);
            Font valFont = GetFont(true, 10f, FontStyle.Bold);

            using (StringFormat fmt = new StringFormat(
                StringFormatFlags.NoWrap | StringFormatFlags.MeasureTrailingSpaces))
            {
                SizeF capS = MeasureCached(g, "SOURCE", capFont, fmt, ref _mCapSrc, ref _szCapSrc);
                SizeF valS = MeasureCached(g, _hudSourceText, valFont, fmt, ref _mValSrc, ref _szValSrc);
                DrawHudChip(g, pal, lay, ChipAnchor.TopLeft, "SOURCE", _hudSourceText,
                            capFont, valFont, capS, valS,
                            _image != null ? pal.Accent : pal.TextDim, false, pal.TextDim);

                bool flat = _controlStyle == ViewerStyle.MaterialFlat;
                Color zone = ZoomZoneColor(pal);

                SizeF capZ = MeasureCached(g, "ZOOM", capFont, fmt, ref _mCapZoom, ref _szCapZoom);
                SizeF valZ = MeasureCached(g, _hudZoomText, valFont, fmt, ref _mValZoom, ref _szValZoom);
                DrawHudChip(g, pal, lay, ChipAnchor.BottomRight, "ZOOM", _hudZoomText,
                            capFont, valFont, capZ, valZ,
                            flat ? (Color?)null : zone, true, flat ? pal.HudFore : zone);

                if (_hover && _image != null && _hudProbeText.Length > 0)
                {
                    SizeF capP = MeasureCached(g, "PROBE", capFont, fmt, ref _mCapProbe, ref _szCapProbe);
                    SizeF valP = MeasureCached(g, _hudProbeText, valFont, fmt, ref _mValProbe, ref _szValProbe);
                    DrawHudChip(g, pal, lay, ChipAnchor.BottomLeft, "PROBE", _hudProbeText,
                                capFont, valFont, capP, valP,
                                null, false, pal.TextDim);
                }
            }
        }

        private SizeF MeasureCached(Graphics g, string text, Font font, StringFormat fmt,
                                    ref string? key, ref SizeF size)
        {
            if (!ReferenceEquals(key, text))
            {
                size = g.MeasureString(text, font, int.MaxValue, fmt);
                key = text;
            }
            return size;
        }

        private void DrawHudChip(Graphics g, ViewerPalette pal, ViewerLayout lay, ChipAnchor anchor,
                                 string caption, string value, Font capFont, Font valFont,
                                 SizeF capS, SizeF valS,
                                 Color? dot, bool showBar, Color barColor)
        {
            float dpi = lay.Dpi;
            RectangleF c = lay.Content;
            float padX = 9f * dpi;
            float padY = 6f * dpi;

            float dotW = dot.HasValue ? 14f * dpi : 0f;
            float w = Math.Max(capS.Width, valS.Width) + dotW + padX * 2f;
            float h = padY + capS.Height + 2f * dpi + valS.Height + (showBar ? 6f * dpi : 0f) + padY;

            if (w > c.Width - 12f || h > c.Height - 12f) return;

            float inset = 10f * dpi;
            PointF loc;
            switch (anchor)
            {
                case ChipAnchor.BottomLeft: loc = new PointF(c.X + inset, c.Bottom - inset - h); break;
                case ChipAnchor.BottomRight: loc = new PointF(c.Right - inset - w, c.Bottom - inset - h); break;
                default: loc = new PointF(c.X + inset, c.Y + inset); break;
            }
            RectangleF chip = new RectangleF(loc.X, loc.Y, w, h);

            using (GraphicsPath path = BuildRoundedPath(chip, 7f * dpi))
            {
                using (SolidBrush bg = new SolidBrush(pal.HudBack)) g.FillPath(bg, path);
                if (pal.HudBorder.A > 0)
                {
                    using (Pen bp = new Pen(pal.HudBorder, 1f)) g.DrawPath(bp, path);
                }

                if (_controlStyle == ViewerStyle.SoftNeumorphic)
                {
                    g.SetClip(new RectangleF(chip.X, chip.Y, chip.Width, chip.Height * 0.5f));
                    using (Pen tp = new Pen(pal.ShadowDark, 1f)) g.DrawPath(tp, path);
                    g.ResetClip();
                    g.SetClip(new RectangleF(chip.X, chip.Y + chip.Height * 0.5f,
                                             chip.Width, chip.Height * 0.5f));
                    using (Pen bt = new Pen(pal.ShadowLight, 1f)) g.DrawPath(bt, path);
                    g.ResetClip();
                }
            }

            using (StringFormat fmt = new StringFormat(StringFormatFlags.NoWrap))
            {
                float tx = chip.X + padX;
                using (SolidBrush capBrush = new SolidBrush(pal.HudForeDim))
                    g.DrawString(caption, capFont, capBrush, tx, chip.Y + padY, fmt);

                float vy = chip.Y + padY + capS.Height + 2f * dpi;
                using (SolidBrush valBrush = new SolidBrush(pal.HudFore))
                    g.DrawString(value, valFont, valBrush, tx, vy, fmt);

                if (dot.HasValue)
                {
                    float d = 6.8f * dpi;
                    using (SolidBrush db = new SolidBrush(dot.Value))
                        g.FillEllipse(db, chip.Right - padX - d, vy + valS.Height / 2f - d / 2f, d, d);
                }

                if (showBar)
                {
                    float by = chip.Bottom - padY - 2.2f * dpi;
                    float trackW = w - padX * 2f;

                    using (GraphicsPath track = BuildRoundedPath(
                        new RectangleF(tx, by, trackW, 3f * dpi), 1.5f * dpi))
                    using (SolidBrush tb = new SolidBrush(Color.FromArgb(70, pal.HudFore)))
                        g.FillPath(tb, track);

                    float t = ZoomBarT();
                    if (t > 0.01f)
                    {
                        using (GraphicsPath fill = BuildRoundedPath(
                            new RectangleF(tx, by, trackW * t, 3f * dpi), 1.5f * dpi))
                        using (SolidBrush fb = new SolidBrush(barColor))
                            g.FillPath(fb, fill);
                    }
                }
            }
        }

        private void DrawStateLayer(Graphics g, ViewerPalette pal, ViewerLayout lay)
        {
            if (_controlStyle == ViewerStyle.Plain) return;

            if (_showCrosshair && _hover && !_panning && Enabled &&
                (_controlStyle == ViewerStyle.Cyberpunk || _controlStyle == ViewerStyle.DashboardPremium))
            {
                using (GraphicsPath clip = BuildRoundedPath(lay.Content, lay.ContentRadius))
                {
                    g.SetClip(clip);
                    float px = _hoverPos.X;
                    float py = _hoverPos.Y;
                    float gap = 11f * lay.Dpi;

                    using (Pen pen = new Pen(Color.FromArgb(115, pal.Accent), 1f))
                    {
                        g.DrawLine(pen, lay.Content.X, py, px - gap, py);
                        g.DrawLine(pen, px + gap, py, lay.Content.Right, py);
                        g.DrawLine(pen, px, lay.Content.Y, px, py - gap);
                        g.DrawLine(pen, px, py + gap, px, lay.Content.Bottom);
                    }
                    using (Pen cp = new Pen(Color.FromArgb(190, pal.Accent), 1.2f))
                        g.DrawEllipse(cp, px - 3.5f, py - 3.5f, 7f, 7f);

                    g.ResetClip();
                }
            }

            if (Focused && Enabled)
            {
                using (GraphicsPath fp = BuildRoundedPath(Expand(lay.View, 3f), lay.ViewRadius + 3f))
                using (Pen pen = new Pen(Color.FromArgb(215, pal.FocusRing), 1.4f))
                    g.DrawPath(pen, fp);
            }

            if (!Enabled)
            {
                using (SolidBrush veil = new SolidBrush(Color.FromArgb(110, pal.Canvas)))
                    g.FillRectangle(veil, 0f, 0f, Width, Height);
            }
        }

        private static void DrawEdgeTicks(Graphics g, ViewerPalette pal, RectangleF c, float dpi)
        {
            SmoothingMode prev = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.None;

            using (GraphicsPath minorPath = new GraphicsPath())
            using (GraphicsPath majorPath = new GraphicsPath())
            using (Pen minor = new Pen(Color.FromArgb(110, pal.Tick), 1f))
            using (Pen major = new Pen(Color.FromArgb(210, pal.Tick), 1f))
            {
                float step = 9f * dpi;

                int i = 0;
                for (float x = c.X + 3f; x < c.Right - 2f; x += step)
                {
                    GraphicsPath target = (i % 5 == 0) ? majorPath : minorPath;
                    float len = (i % 5 == 0) ? 7f * dpi : 4f * dpi;
                    target.AddLine(x, c.Y + 1f, x, c.Y + 1f + len);
                    target.StartFigure();
                    i++;
                }

                i = 0;
                for (float y = c.Y + 3f; y < c.Bottom - 2f; y += step)
                {
                    GraphicsPath target = (i % 5 == 0) ? majorPath : minorPath;
                    float len = (i % 5 == 0) ? 7f * dpi : 4f * dpi;
                    target.AddLine(c.X + 1f, y, c.X + 1f + len, y);
                    target.StartFigure();
                    i++;
                }

                if (minorPath.PointCount > 0) g.DrawPath(minor, minorPath);
                if (majorPath.PointCount > 0) g.DrawPath(major, majorPath);
            }

            g.SmoothingMode = prev;
        }

        private static void DrawScanlines(Graphics g, ViewerPalette pal, RectangleF c)
        {
            SmoothingMode prev = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.None;

            using (GraphicsPath path = new GraphicsPath())
            using (Pen pen = new Pen(Color.FromArgb(9, pal.Accent), 1f))
            {
                for (float y = c.Y + 2f; y < c.Bottom; y += 4f)
                {
                    path.AddLine(c.X, y, c.Right, y);
                    path.StartFigure();
                }
                if (path.PointCount > 0) g.DrawPath(pen, path);
            }

            g.SmoothingMode = prev;
        }

        private static void DrawCornerBrackets(Graphics g, RectangleF rect, float len, float width, Color color)
        {
            using (Pen pen = new Pen(color, width))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;

                float l = rect.Left, t = rect.Top, r = rect.Right, b = rect.Bottom;

                g.DrawLine(pen, l, t, l + len, t); g.DrawLine(pen, l, t, l, t + len);
                g.DrawLine(pen, r, t, r - len, t); g.DrawLine(pen, r, t, r, t + len);
                g.DrawLine(pen, l, b, l + len, b); g.DrawLine(pen, l, b, l, b - len);
                g.DrawLine(pen, r, b, r - len, b); g.DrawLine(pen, r, b, r, b - len);
            }
        }

        private static void DrawSoftShadow(Graphics g, RectangleF rect, float radius, Color shadow,
                                           float depth, int steps)
        {
            int layerAlpha = Math.Max(4, shadow.A / steps);
            for (int i = steps; i >= 1; i--)
            {
                float off = 1f + (depth * (i - 1) / steps);
                using (GraphicsPath p = BuildRoundedPath(OffsetRect(rect, 0f, off), radius + i * 0.7f))
                using (SolidBrush b = new SolidBrush(Color.FromArgb(layerAlpha, shadow)))
                {
                    g.FillPath(b, p);
                }
            }
        }

        #endregion

        #region Layout & Geometry Engine

        private ViewerLayout ComputeLayout()
        {
            float dpi = Math.Max(1f, _dpiScale);

            if (_controlStyle == ViewerStyle.Plain)
            {
                RectangleF plain = new RectangleF(0f, 0f, Width, Height);
                return new ViewerLayout
                {
                    View = plain,
                    Content = plain,
                    ViewRadius = 0f,
                    ContentRadius = 0f,
                    Dpi = dpi
                };
            }

            float padMul = _controlStyle == ViewerStyle.MaterialFlat ? 1.45f : 1f;
            float basePad = Math.Min(Width, Height) * 0.035f;
            float pad = Math.Max(11f * dpi, Math.Min(26f * dpi, basePad)) * padMul;

            float maxPad = Math.Min(Math.Max(0f, (Width - 2f) / 2f),
                                    Math.Max(0f, (Height - 2f) / 2f));
            pad = Math.Min(pad, maxPad);

            RectangleF view = RectangleF.FromLTRB(pad, pad,
                Math.Max(pad + 2f, Width - pad),
                Math.Max(pad + 2f, Height - pad));

            float radius;
            float inset;
            switch (_controlStyle)
            {
                case ViewerStyle.FluentGlass: radius = 14f * dpi; inset = 1.5f * dpi; break;
                case ViewerStyle.MaterialFlat: radius = 3f * dpi; inset = 0.75f * dpi; break;
                case ViewerStyle.SoftNeumorphic: radius = 20f * dpi; inset = 11f * dpi; break;
                case ViewerStyle.Cyberpunk: radius = 8f * dpi; inset = 1.25f * dpi; break;
                default: radius = 10f * dpi; inset = 1.25f * dpi; break;
            }

            float maxInset = Math.Min(Math.Max(0f, (view.Width - 2f) / 2f),
                                      Math.Max(0f, (view.Height - 2f) / 2f));
            inset = Math.Min(inset, maxInset);

            float cr = Math.Max(1f, radius - inset - 0.5f);
            float minDim = Math.Min(view.Width, view.Height);
            if (cr * 2f > minDim) cr = minDim / 2f;

            return new ViewerLayout
            {
                View = view,
                Content = Deflate(view, inset),
                ViewRadius = radius,
                ContentRadius = cr,
                Dpi = dpi
            };
        }

        private Color ZoomZoneColor(ViewerPalette pal)
        {
            if (_zoom < 2f) return pal.ZoneGood;
            if (_zoom < 8f) return pal.ZoneWarn;
            return pal.ZoneHot;
        }

        private float ZoomBarT()
        {
            double lo = Math.Log10((double)_minZoom);
            double hi = Math.Log10((double)_maxZoom);
            if (hi - lo < 0.0001) return 0f;

            double t = (Math.Log10((double)_zoom) - lo) / (hi - lo);
            if (t < 0.0) t = 0.0;
            if (t > 1.0) t = 1.0;
            return (float)t;
        }

        private static GraphicsPath BuildRoundedPath(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();

            float w = rect.Width;
            float h = rect.Height;
            if (float.IsNaN(w) || float.IsNaN(h) || float.IsInfinity(w) || float.IsInfinity(h))
                return path;
            if (w < 0f) w = 0f;
            if (h < 0f) h = 0f;
            if (float.IsNaN(radius) || radius < 0f) radius = 0f;
            if (w < 0.5f || h < 0.5f) return path;

            rect = new RectangleF(rect.X, rect.Y, w, h);

            float maxR = Math.Min(w, h) / 2f;
            if (radius < 0.5f) { path.AddRectangle(rect); return path; }
            if (radius > maxR) radius = maxR;

            float d = radius * 2f;
            path.AddArc(rect.X, rect.Y, d, d, 180f, 90f);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270f, 90f);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0f, 90f);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90f, 90f);
            path.CloseFigure();
            return path;
        }

        private static RectangleF Deflate(RectangleF r, float v)
        { return new RectangleF(r.X + v, r.Y + v, r.Width - 2f * v, r.Height - 2f * v); }

        private static RectangleF Expand(RectangleF r, float v)
        { return new RectangleF(r.X - v, r.Y - v, r.Width + 2f * v, r.Height + 2f * v); }

        private static RectangleF OffsetRect(RectangleF r, float dx, float dy)
        { return new RectangleF(r.X + dx, r.Y + dy, r.Width, r.Height); }

        private static Color Lerp(Color a, Color b, float t)
        {
            return Color.FromArgb(
                a.R + (int)((b.R - a.R) * t),
                a.G + (int)((b.G - a.G) * t),
                a.B + (int)((b.B - a.B) * t));
        }

        private static Color AlphaScale(Color c, int percent)
        {
            int a = (int)(c.A * percent / 100.0);
            if (a > 255) a = 255;
            return Color.FromArgb(a, c);
        }

        private static float ClampF(float v, float lo, float hi)
        {
            if (float.IsNaN(v)) return lo;
            return v < lo ? lo : (v > hi ? hi : v);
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

        #region Palette Engine

        private static ViewerPalette BuildPalette(ThemeMode theme, ViewerStyle style)
        {
            bool dark = theme == ThemeMode.Dark;
            switch (style)
            {
                case ViewerStyle.Plain:
                    {
                        ViewerPalette p = DashboardPalette(dark);
                        p.Canvas = dark ? C(0x121212) : C(0xFFFFFF);
                        p.ViewportFace = p.Canvas;
                        p.ViewportWell = p.Canvas;
                        p.BackdropGlow = Color.FromArgb(0, Color.Black);
                        p.Shadow = Color.FromArgb(0, Color.Black);
                        return p;
                    }
                case ViewerStyle.FluentGlass: return GlassPalette(dark);
                case ViewerStyle.MaterialFlat: return MaterialPalette(dark);
                case ViewerStyle.SoftNeumorphic: return NeumorphicPalette(dark);
                case ViewerStyle.Cyberpunk: return CyberPalette();
                default: return DashboardPalette(dark);
            }
        }

        private static Color C(int rgb)
        { return Color.FromArgb(255, (rgb >> 16) & 0xFF, (rgb >> 8) & 0xFF, rgb & 0xFF); }

        private static ViewerPalette DashboardPalette(bool dark)
        {
            if (dark)
            {
                return new ViewerPalette
                {
                    Canvas = C(0x0F1218),
                    BackdropGlow = Color.FromArgb(0, Color.White),
                    ViewportFace = C(0x151A22),
                    ViewportWell = C(0x11151C),
                    Border = C(0x28303E),
                    BorderHighlight = Color.White,
                    TextPrimary = C(0xE8EDF5),
                    TextSecondary = C(0x97A3B5),
                    TextDim = C(0x5E6A80),
                    Accent = C(0x4C8DFF),
                    AccentAlt = C(0x38BDF8),
                    ZoneGood = C(0x2FBF71),
                    ZoneWarn = C(0xF5A524),
                    ZoneHot = C(0xEF4B4B),
                    Grid = C(0x1B202A),
                    Tick = C(0x7A87A0),
                    HudBack = Color.FromArgb(190, C(0x0B0E14)),
                    HudBorder = Color.FromArgb(60, Color.White),
                    HudFore = C(0xE8EDF5),
                    HudForeDim = C(0x97A3B5),
                    Shadow = Color.FromArgb(150, Color.Black),
                    ShadowLight = Color.FromArgb(0, Color.White),
                    ShadowDark = Color.FromArgb(0, Color.Black),
                    HoverOverlay = Color.White,
                    FocusRing = C(0x4C8DFF)
                };
            }
            return new ViewerPalette
            {
                Canvas = C(0xF3F5F9),
                BackdropGlow = Color.FromArgb(0, Color.White),
                ViewportFace = C(0xFFFFFF),
                ViewportWell = C(0xFAFBFE),
                Border = C(0xDCE3EE),
                BorderHighlight = Color.White,
                TextPrimary = C(0x16202F),
                TextSecondary = C(0x5F6C7E),
                TextDim = C(0x9AA6B8),
                Accent = C(0x2563EB),
                AccentAlt = C(0x0EA5E9),
                ZoneGood = C(0x16A34A),
                ZoneWarn = C(0xD97706),
                ZoneHot = C(0xDC2626),
                Grid = C(0xE7ECF4),
                Tick = C(0xB9C4D4),
                HudBack = Color.FromArgb(172, C(0xF9FBFE)),
                HudBorder = Color.FromArgb(170, Color.White),
                HudFore = C(0x16202F),
                HudForeDim = C(0x5F6C7E),
                Shadow = Color.FromArgb(30, C(0x0E1626)),
                ShadowLight = Color.FromArgb(0, Color.White),
                ShadowDark = Color.FromArgb(0, Color.Black),
                HoverOverlay = Color.Black,
                FocusRing = C(0x2563EB)
            };
        }

        private static ViewerPalette GlassPalette(bool dark)
        {
            if (dark)
            {
                return new ViewerPalette
                {
                    Canvas = C(0x171B24),
                    BackdropGlow = Color.FromArgb(38, C(0x00C8FF)),
                    ViewportFace = Color.FromArgb(46, C(0x2A3140)),
                    ViewportWell = Color.FromArgb(235, C(0x1B2029)),
                    Border = Color.FromArgb(0, Color.White),
                    BorderHighlight = Color.White,
                    TextPrimary = C(0xEBF1FB),
                    TextSecondary = C(0x9BA8BD),
                    TextDim = C(0x63718A),
                    Accent = C(0x00C8FF),
                    AccentAlt = C(0x7C6CFF),
                    ZoneGood = C(0x1FBF6B),
                    ZoneWarn = C(0xF5A524),
                    ZoneHot = C(0xF4506C),
                    Grid = Color.FromArgb(26, C(0x6E82A6)),
                    Tick = Color.FromArgb(80, C(0x5D6F92)),
                    HudBack = Color.FromArgb(125, C(0x0E1219)),
                    HudBorder = Color.FromArgb(140, Color.White),
                    HudFore = C(0xEBF1FB),
                    HudForeDim = C(0x9BA8BD),
                    Shadow = Color.FromArgb(80, Color.Black),
                    ShadowLight = Color.FromArgb(0, Color.White),
                    ShadowDark = Color.FromArgb(0, Color.Black),
                    HoverOverlay = C(0x00C8FF),
                    FocusRing = C(0x00C8FF)
                };
            }
            return new ViewerPalette
            {
                Canvas = C(0xE8EEF7),
                BackdropGlow = Color.FromArgb(70, Color.White),
                ViewportFace = Color.FromArgb(52, Color.White),
                ViewportWell = Color.FromArgb(150, Color.White),
                Border = Color.FromArgb(0, Color.White),
                BorderHighlight = Color.White,
                TextPrimary = C(0x0F2440),
                TextSecondary = C(0x5D6F8C),
                TextDim = C(0x8FA0B8),
                Accent = C(0x0A84FF),
                AccentAlt = C(0x7C5CFF),
                ZoneGood = C(0x0E9F6E),
                ZoneWarn = C(0xF0A63A),
                ZoneHot = C(0xE5484D),
                Grid = Color.FromArgb(24, C(0x2A3C5E)),
                Tick = Color.FromArgb(80, C(0x334666)),
                HudBack = Color.FromArgb(150, Color.White),
                HudBorder = Color.FromArgb(200, Color.White),
                HudFore = C(0x0F2440),
                HudForeDim = C(0x5D6F8C),
                Shadow = Color.FromArgb(55, C(0x1E2E4C)),
                ShadowLight = Color.FromArgb(0, Color.White),
                ShadowDark = Color.FromArgb(0, Color.Black),
                HoverOverlay = C(0x0A84FF),
                FocusRing = C(0x0A84FF)
            };
        }

        private static ViewerPalette MaterialPalette(bool dark)
        {
            if (dark)
            {
                return new ViewerPalette
                {
                    Canvas = C(0x121212),
                    BackdropGlow = Color.FromArgb(0, Color.White),
                    ViewportFace = C(0x1E1E1E),
                    ViewportWell = C(0x1A1A1A),
                    Border = Color.FromArgb(0, Color.White),
                    BorderHighlight = Color.FromArgb(0, Color.White),
                    TextPrimary = C(0xF2F2F2),
                    TextSecondary = C(0xB0B0B0),
                    TextDim = C(0x8A8A8A),
                    Accent = C(0xBB86FC),
                    AccentAlt = C(0x03DAC6),
                    ZoneGood = C(0x66BB6A),
                    ZoneWarn = C(0xFFB74D),
                    ZoneHot = C(0xEF5350),
                    Grid = C(0x232323),
                    Tick = C(0x2E2E2E),
                    HudBack = C(0xBB86FC),
                    HudBorder = Color.FromArgb(0, Color.White),
                    HudFore = C(0x141218),
                    HudForeDim = Color.FromArgb(150, C(0x141218)),
                    Shadow = Color.FromArgb(0, Color.Black),
                    ShadowLight = Color.FromArgb(0, Color.White),
                    ShadowDark = Color.FromArgb(0, Color.Black),
                    HoverOverlay = Color.White,
                    FocusRing = C(0xBB86FC)
                };
            }
            return new ViewerPalette
            {
                Canvas = C(0xF5F5F5),
                BackdropGlow = Color.FromArgb(0, Color.White),
                ViewportFace = C(0xFFFFFF),
                ViewportWell = C(0xFFFFFF),
                Border = Color.FromArgb(0, Color.White),
                BorderHighlight = Color.FromArgb(0, Color.White),
                TextPrimary = C(0x212121),
                TextSecondary = C(0x757575),
                TextDim = C(0x9E9E9E),
                Accent = C(0x6200EE),
                AccentAlt = C(0x03DAC6),
                ZoneGood = C(0x2E7D32),
                ZoneWarn = C(0xEF6C00),
                ZoneHot = C(0xC62828),
                Grid = C(0xEEEEEE),
                Tick = C(0xE0E0E0),
                HudBack = C(0x6200EE),
                HudBorder = Color.FromArgb(0, Color.White),
                HudFore = Color.White,
                HudForeDim = Color.FromArgb(178, Color.White),
                Shadow = Color.FromArgb(0, Color.Black),
                ShadowLight = Color.FromArgb(0, Color.White),
                ShadowDark = Color.FromArgb(0, Color.Black),
                HoverOverlay = Color.Black,
                FocusRing = C(0x6200EE)
            };
        }

        private static ViewerPalette NeumorphicPalette(bool dark)
        {
            if (dark)
            {
                return new ViewerPalette
                {
                    Canvas = C(0x2A2F3A),
                    BackdropGlow = Color.FromArgb(0, Color.White),
                    ViewportFace = C(0x2A2F3A),
                    ViewportWell = C(0x252A33),
                    Border = Color.FromArgb(0, Color.White),
                    BorderHighlight = Color.FromArgb(30, Color.White),
                    TextPrimary = C(0xD6DCE8),
                    TextSecondary = C(0x8791A6),
                    TextDim = C(0x5F6879),
                    Accent = C(0x7C8CF8),
                    AccentAlt = C(0x9EA8FA),
                    ZoneGood = C(0x58B87E),
                    ZoneWarn = C(0xC9A55A),
                    ZoneHot = C(0xC96A5E),
                    Grid = Color.FromArgb(24, C(0x6A748C)),
                    Tick = Color.FromArgb(60, C(0x6A748C)),
                    HudBack = C(0x2A2F3A),
                    HudBorder = Color.FromArgb(0, Color.White),
                    HudFore = C(0xD6DCE8),
                    HudForeDim = C(0x8791A6),
                    Shadow = Color.FromArgb(70, C(0x1C2028)),
                    ShadowLight = Color.FromArgb(130, C(0x3B4250)),
                    ShadowDark = Color.FromArgb(160, C(0x1C2028)),
                    HoverOverlay = Color.White,
                    FocusRing = C(0x7C8CF8)
                };
            }
            return new ViewerPalette
            {
                Canvas = C(0xE4E9F1),
                BackdropGlow = Color.FromArgb(0, Color.White),
                ViewportFace = C(0xE4E9F1),
                ViewportWell = C(0xDCE2EC),
                Border = Color.FromArgb(0, Color.White),
                BorderHighlight = Color.White,
                TextPrimary = C(0x47536E),
                TextSecondary = C(0x8B96AD),
                TextDim = C(0xA9B3C7),
                Accent = C(0x6C7BF2),
                AccentAlt = C(0x9BA6F5),
                ZoneGood = C(0x6FBF8E),
                ZoneWarn = C(0xD2A24C),
                ZoneHot = C(0xD26A5C),
                Grid = Color.FromArgb(26, C(0x9FACC6)),
                Tick = Color.FromArgb(60, C(0x9FACC6)),
                HudBack = C(0xE4E9F1),
                HudBorder = Color.FromArgb(0, Color.White),
                HudFore = C(0x47536E),
                HudForeDim = C(0x8B96AD),
                Shadow = Color.FromArgb(60, C(0xC3CDDF)),
                ShadowLight = Color.FromArgb(210, Color.White),
                ShadowDark = Color.FromArgb(170, C(0xC3CDDF)),
                HoverOverlay = Color.White,
                FocusRing = C(0x6C7BF2)
            };
        }

        private static ViewerPalette CyberPalette()
        {
            return new ViewerPalette
            {
                Canvas = C(0x05070A),
                BackdropGlow = Color.FromArgb(22, C(0x00E5FF)),
                ViewportFace = C(0x0A0D13),
                ViewportWell = C(0x080A10),
                Border = C(0x00E5FF),
                BorderHighlight = Color.FromArgb(0, Color.White),
                TextPrimary = C(0xD9F5FF),
                TextSecondary = C(0x6E8CA0),
                TextDim = C(0x45586A),
                Accent = C(0x00E5FF),
                AccentAlt = C(0xFF2E97),
                ZoneGood = C(0x00FFA3),
                ZoneWarn = C(0xFFE066),
                ZoneHot = C(0xFF3860),
                Grid = Color.FromArgb(22, C(0x00E5FF)),
                Tick = Color.FromArgb(80, C(0x00E5FF)),
                HudBack = Color.FromArgb(200, C(0x05080E)),
                HudBorder = Color.FromArgb(90, C(0x00E5FF)),
                HudFore = C(0xD9F5FF),
                HudForeDim = C(0x5E7E93),
                Shadow = Color.FromArgb(140, Color.Black),
                ShadowLight = Color.FromArgb(0, Color.White),
                ShadowDark = Color.FromArgb(0, Color.Black),
                HoverOverlay = C(0x00E5FF),
                FocusRing = C(0xFF2E97)
            };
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
            if (!IsDesignTime && Enabled && !Focused) Focus();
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
            try
            {
                using (Graphics probe = CreateGraphics())
                {
                    _dpiScale = Math.Max(1f, probe.DpiX / 96f);
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); _dpiScale = 1f; }
            InvalidateChrome();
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
