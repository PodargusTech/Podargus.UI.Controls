using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GRIT.UI.Controls.WinForms.ModernDialogs.Helpers
{
    /// <summary>
    /// Base class that uses UpdateLayeredWindow for pixel-perfect HD alpha rendering and smooth fading.
    /// </summary>
    public abstract class LayeredForm : Form
    {
        protected float _opacity = 1f;

        protected LayeredForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.SupportsTransparentBackColor, true);
        }

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= 0x00080000; // WS_EX_LAYERED - Required for UpdateLayeredWindow
                return cp;
            }
        }

        protected void RenderForm()
        {
            if (Width <= 0 || Height <= 0 || !IsHandleCreated) return;

            using (Bitmap bmp = new Bitmap(Width, Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.Clear(Color.Transparent); // Clear background to transparent

                    OnDraw(g);
                }

                IntPtr hdcScreen = GetDC(IntPtr.Zero);
                IntPtr hdcSrc = CreateCompatibleDC(hdcScreen);
                IntPtr hBitmap = bmp.GetHbitmap();
                IntPtr hOldBitmap = SelectObject(hdcSrc, hBitmap);

                BLENDFUNCTION blend = new BLENDFUNCTION
                {
                    BlendOp = AC_SRC_OVER,
                    SourceConstantAlpha = (byte)(255 * _opacity),
                    AlphaFormat = AC_SRC_ALPHA
                };

                Point ptDst = new Point(Left, Top);
                Size sz = new Size(bmp.Width, bmp.Height);
                Point ptSrc = new Point(0, 0);

                UpdateLayeredWindow(this.Handle, hdcScreen, ref ptDst, ref sz, hdcSrc, ref ptSrc, 0, ref blend, ULW_ALPHA);

                SelectObject(hdcSrc, hOldBitmap);
                DeleteObject(hBitmap);
                ReleaseDC(IntPtr.Zero, hdcScreen);
                DeleteDC(hdcSrc);
            }
        }

        protected abstract void OnDraw(Graphics g);

        protected override void OnPaint(PaintEventArgs e) { RenderForm(); }
        protected override void OnResize(EventArgs e) { base.OnResize(e); if (IsHandleCreated) RenderForm(); }

        #region Win32 API
        [DllImport("user32.dll")] static extern IntPtr GetDC(IntPtr hwnd);
        [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr hwnd, IntPtr hdc);
        [DllImport("gdi32.dll")] static extern IntPtr CreateCompatibleDC(IntPtr hdc);
        [DllImport("gdi32.dll")] static extern IntPtr SelectObject(IntPtr hdc, IntPtr hgdiobj);
        [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr hObject);
        [DllImport("gdi32.dll")] static extern bool DeleteDC(IntPtr hdc);
        [DllImport("user32.dll")] static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, ref Point pptDst, ref Size psize, IntPtr hdcSrc, ref Point pptSrc, uint crKey, ref BLENDFUNCTION pblend, uint dwFlags);

        [StructLayout(LayoutKind.Sequential)]
        struct BLENDFUNCTION { public byte BlendOp; public byte BlendFlags; public byte SourceConstantAlpha; public byte AlphaFormat; }

        const byte AC_SRC_OVER = 0;
        const byte AC_SRC_ALPHA = 1;
        const uint ULW_ALPHA = 2;
        #endregion
    }
}
