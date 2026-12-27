using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Linq;
using System.Windows.Forms;
using Podargus.UI.WinForms.Core.Design;
using Podargus.UI.WinForms.Core.Rendering;
using Podargus.UI.WinForms.ImageViewer.Engine;
using Podargus.UI.WinForms.ImageViewer.Models;

namespace Podargus.UI.WinForms.ImageViewer
{
    public partial class AdvancedImageViewer
    {
        #region Rendering Pipeline

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (DesignTime.IsDesignMode(this))
            {
                try { PaintCore(e.Graphics); }
                catch (Exception ex) { PaintDesignFailure(e.Graphics, ex); }
            }
            else
            {
                PaintCore(e.Graphics);
            }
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

            Color borderColor = (_hover && Enabled) ? ViewerGeometry.Lerp(pal.Border, pal.Accent, 0.45f) : pal.Border;
            using (GraphicsPath face = ViewerGeometry.BuildRoundedPath(v, r))
            {
                using (SolidBrush fill = new SolidBrush(pal.ViewportFace)) g.FillPath(fill, face);
                using (Pen border = new Pen(borderColor, 1f)) g.DrawPath(border, face);
            }

            g.SetClip(new RectangleF(v.X, v.Y + v.Height * 0.55f, v.Width, v.Height * 0.45f));
            using (GraphicsPath ip = ViewerGeometry.BuildRoundedPath(ViewerGeometry.Deflate(v, 1.4f), Math.Max(1f, r - 1.4f)))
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
            using (GraphicsPath sp = ViewerGeometry.BuildRoundedPath(strip, 1.5f))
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

            using (GraphicsPath p1 = ViewerGeometry.BuildRoundedPath(v, r))
            using (SolidBrush l1 = new SolidBrush(pal.ViewportFace))
            {
                g.FillPath(l1, p1);
            }
            using (GraphicsPath p2 = ViewerGeometry.BuildRoundedPath(ViewerGeometry.Deflate(v, 4f * lay.Dpi), Math.Max(2f, r - 4f * lay.Dpi)))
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
                using (GraphicsPath bp = ViewerGeometry.BuildRoundedPath(ViewerGeometry.Deflate(v, 0.6f), Math.Max(2f, r - 0.6f)))
                {
                    g.DrawPath(border, bp);
                }
            }

            int glow = _pressed ? 3 : (_hover && Enabled ? 2 : 0);
            for (int i = glow; i >= 1; i--)
            {
                using (GraphicsPath gp = ViewerGeometry.BuildRoundedPath(ViewerGeometry.Expand(v, 1.4f * i), r + 1.4f * i))
                using (Pen pen = new Pen(Color.FromArgb(80 / i, pal.Accent), 1.4f))
                {
                    g.DrawPath(pen, gp);
                }
            }
        }

        private void DrawMaterialCard(Graphics g, ViewerPalette pal, ViewerLayout lay)
        {
            using (GraphicsPath face = ViewerGeometry.BuildRoundedPath(lay.View, lay.ViewRadius))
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

                using (GraphicsPath pTL = ViewerGeometry.BuildRoundedPath(ViewerGeometry.OffsetRect(v, -o, -o), r))
                using (SolidBrush bTL = new SolidBrush(ViewerGeometry.AlphaScale(tlC, pct)))
                {
                    g.FillPath(bTL, pTL);
                }
                using (GraphicsPath pBR = ViewerGeometry.BuildRoundedPath(ViewerGeometry.OffsetRect(v, o, o), r))
                using (SolidBrush bBR = new SolidBrush(ViewerGeometry.AlphaScale(brC, pct)))
                {
                    g.FillPath(bBR, pBR);
                }
            }

            using (GraphicsPath face = ViewerGeometry.BuildRoundedPath(v, r))
            {
                using (SolidBrush fill = new SolidBrush(pal.ViewportFace)) g.FillPath(fill, face);
                using (Pen hair = new Pen(Color.FromArgb(70, pal.BorderHighlight), 1f)) g.DrawPath(hair, face);
            }

            using (GraphicsPath well = ViewerGeometry.BuildRoundedPath(lay.Content, lay.ContentRadius))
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

            using (GraphicsPath face = ViewerGeometry.BuildRoundedPath(v, r))
            using (SolidBrush fill = new SolidBrush(pal.ViewportFace))
            {
                g.FillPath(fill, face);
            }

            int glow = _pressed ? 3 : (_hover && Enabled ? 2 : 1);
            for (int i = glow; i >= 1; i--)
            {
                using (GraphicsPath gp = ViewerGeometry.BuildRoundedPath(ViewerGeometry.Expand(v, 1.4f * i + 1f), r + 1.4f * i + 1f))
                using (Pen pen = new Pen(Color.FromArgb(70 / i, pal.Accent), 1.6f))
                {
                    g.DrawPath(pen, gp);
                }
            }

            using (GraphicsPath core = ViewerGeometry.BuildRoundedPath(ViewerGeometry.Deflate(v, 0.8f), Math.Max(2f, r - 0.8f)))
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

            using (GraphicsPath clip = ViewerGeometry.BuildRoundedPath(c, lay.ContentRadius))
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
            float x = ViewerGeometry.ClampF(r.X, 0f, iw);
            float y = ViewerGeometry.ClampF(r.Y, 0f, ih);
            float right = ViewerGeometry.ClampF(r.Right, x, iw);
            float bottom = ViewerGeometry.ClampF(r.Bottom, y, ih);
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

            using (GraphicsPath bodyPath = ViewerGeometry.BuildRoundedPath(body, 12f * s))
            using (GraphicsPath bumpPath = ViewerGeometry.BuildRoundedPath(bump, 5f * s))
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

            using (GraphicsPath path = ViewerGeometry.BuildRoundedPath(chip, 7f * dpi))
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

                    using (GraphicsPath track = ViewerGeometry.BuildRoundedPath(
                        new RectangleF(tx, by, trackW, 3f * dpi), 1.5f * dpi))
                    using (SolidBrush tb = new SolidBrush(Color.FromArgb(70, pal.HudFore)))
                        g.FillPath(tb, track);

                    float t = ZoomBarT();
                    if (t > 0.01f)
                    {
                        using (GraphicsPath fill = ViewerGeometry.BuildRoundedPath(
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
                using (GraphicsPath clip = ViewerGeometry.BuildRoundedPath(lay.Content, lay.ContentRadius))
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
                using (GraphicsPath fp = ViewerGeometry.BuildRoundedPath(ViewerGeometry.Expand(lay.View, 3f), lay.ViewRadius + 3f))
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
                using (GraphicsPath p = ViewerGeometry.BuildRoundedPath(ViewerGeometry.OffsetRect(rect, 0f, off), radius + i * 0.7f))
                using (SolidBrush b = new SolidBrush(Color.FromArgb(layerAlpha, shadow)))
                {
                    g.FillPath(b, p);
                }
            }
        }

        #endregion
    }
}
