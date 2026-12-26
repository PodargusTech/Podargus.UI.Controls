using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Podargus.UI.WinForms.ModernDialogs;
using Podargus.UI.WinForms.ModernDialogs.Enums;
using Xunit;

namespace Podargus.UI.WinForms.Tests;

public class DialogOptionsTests
{
    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

    private static Form? FindDialog() =>
        Application.OpenForms.Cast<Form>().FirstOrDefault(f => f.GetType().Name == "MessageBoxForm");

    private static List<Form> FindToasts() =>
        Application.OpenForms.Cast<Form>().Where(f => f.GetType().Name == "ToasterForm").ToList();

    private static ModernDialogResult ShowMessageBox(
        string message,
        string title,
        MessageBoxButtons buttons,
        ModernMessageIcon icon,
        ModernMessageBoxOptions? options,
        Action<Form> verify)
    {
        Exception? failure = null;
        var timer = new System.Windows.Forms.Timer { Interval = 30 };
        timer.Tick += (_, _) =>
        {
            var dialog = FindDialog()!;
            if (dialog == null) return;
            timer.Stop();
            try
            {
                verify(dialog);
            }
            catch (Exception ex)
            {
                failure = ex;
            }
            finally
            {
                if (!dialog.IsDisposed)
                {
                    try { StaTest.Invoke(dialog, "OnKeyDown", new KeyEventArgs(Keys.Escape)); }
                    catch (ObjectDisposedException) { }
                    if (!dialog.IsDisposed) dialog.Close();
                }
            }
        };
        timer.Start();
        ModernDialogResult result = options == null
            ? ModernMessageBox.Show(message, title, buttons, icon)
            : ModernMessageBox.Show(message, title, buttons, icon, options);
        timer.Dispose();
        if (failure != null)
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(failure).Throw();
        return result;
    }

    [Fact]
    public void MessageBoxOptions_ApplyColorsSizeFontsWrapAndPlacement()
    {
        StaTest.Run(() =>
        {
            var options = new ModernMessageBoxOptions
            {
                BackgroundColor = Color.FromArgb(10, 20, 30),
                ForegroundColor = Color.FromArgb(240, 230, 220),
                SecondaryTextColor = Color.FromArgb(200, 180, 160),
                AccentColor = Color.FromArgb(200, 40, 80),
                BorderColor = Color.FromArgb(10, 200, 100),
                Width = 520,
                Height = 300,
                AutoSize = true,
                WrapText = false,
                FontFamily = "Segoe UI",
                FontSize = 12f,
                FontStyle = FontStyle.Italic,
                TitleFontStyle = FontStyle.Bold | FontStyle.Italic,
                Placement = ModernMessageBoxPlacement.Manual,
                Location = new Point(120, 90)
            };

            ModernDialogResult result = ShowMessageBox(
                "A long custom message that must be clipped rather than wrapped when wrapping is disabled.",
                "Custom Dialog",
                MessageBoxButtons.OKCancel,
                ModernMessageIcon.Info,
                options,
                dialog =>
                {
                    Assert.Equal(options.BackgroundColor, (Color)StaTest.GetField(dialog, "_backColor")!);
                    Assert.Equal(options.ForegroundColor, (Color)StaTest.GetField(dialog, "_textColor")!);
                    Assert.Equal(options.SecondaryTextColor, (Color)StaTest.GetField(dialog, "_subTextColor")!);
                    Assert.Equal(options.AccentColor, (Color)StaTest.GetField(dialog, "_accentColor")!);
                    Assert.Equal(options.BorderColor, (Color)StaTest.GetField(dialog, "_borderColor")!);
                    Assert.Equal(new Size(520, 300), dialog.Size);

                    Assert.Equal("Segoe UI", dialog.Font.FontFamily.Name);
                    Assert.Equal(12f, dialog.Font.Size);
                    Assert.Equal(FontStyle.Italic, dialog.Font.Style);
                    var titleFont = (Font)StaTest.GetField(dialog, "_titleFont")!;
                    Assert.Equal(FontStyle.Bold | FontStyle.Italic, titleFont.Style);

                    Assert.Equal(FormStartPosition.Manual, dialog.StartPosition);
                    Assert.Equal(new Point(120, 90), dialog.Location);

                    var messageRect = (Rectangle)StaTest.GetField(dialog, "_messageRect")!;
                    Assert.True(messageRect.Width > 300);
                    Assert.True(messageRect.Bottom <= 300 - 20);
                    var buttonRects = (List<Rectangle>)StaTest.GetField(dialog, "_buttonRects")!;
                    Assert.Equal(2, buttonRects.Count);
                    Assert.All(buttonRects, r => Assert.True(new Rectangle(Point.Empty, dialog.Size).Contains(r)));

                    using (var sf = StaTest.Invoke<StringFormat>(dialog, "CreateTextFormat")!)
                        Assert.True(sf.FormatFlags.HasFlag(StringFormatFlags.NoWrap));

                    using var bitmap = new Bitmap(dialog.Width, dialog.Height);
                    using (var g = Graphics.FromImage(bitmap))
                        StaTest.Invoke(dialog, "OnDraw", g);
                    Assert.Equal(options.BackgroundColor, bitmap.GetPixel(dialog.Width / 2, dialog.Height - 6));
                });

            Assert.Equal(ModernDialogResult.Cancel, result);
        });
    }

    [Fact]
    public void MessageBoxOptions_AutoSizeTrueGrowsHeight_AutoSizeFalseUsesFixedDefaults()
    {
        StaTest.Run(() =>
        {
            int autoHeight = 0;
            ShowMessageBox(
                string.Join(" ", Enumerable.Repeat("Wrapped content", 30)),
                "Auto",
                MessageBoxButtons.OK,
                ModernMessageIcon.None,
                new ModernMessageBoxOptions { Width = 360, WrapText = true },
                dialog => autoHeight = dialog.Height);
            Assert.True(autoHeight > 200, $"Expected auto-sized height > 200, got {autoHeight}");

            ShowMessageBox(
                string.Join(" ", Enumerable.Repeat("Wrapped content", 12)),
                "Fixed",
                MessageBoxButtons.OK,
                ModernMessageIcon.None,
                new ModernMessageBoxOptions { AutoSize = false, WrapText = true },
                dialog => Assert.Equal(new Size(400, 200), dialog.Size));

            var defaults = new ModernMessageBoxOptions();
            Assert.True(defaults.AutoSize);
            Assert.True(defaults.WrapText);
            Assert.Equal(ModernMessageBoxPlacement.CenterParent, defaults.Placement);
        });
    }

    [Fact]
    public void MessageBox_DoubleClickAndMaximizeCommands_NeverMaximizeOrEnterFullScreen()
    {
        StaTest.Run(() =>
        {
            ShowMessageBox(
                "No maximize allowed.",
                "Locked",
                MessageBoxButtons.OK,
                ModernMessageIcon.Warning,
                new ModernMessageBoxOptions(),
                dialog =>
                {
                    Assert.Equal(FormBorderStyle.None, dialog.FormBorderStyle);
                    Assert.False(dialog.MaximizeBox);
                    Assert.False(dialog.MinimizeBox);

                    Size originalSize = dialog.Size;
                    Rectangle originalBounds = dialog.Bounds;
                    Assert.Equal(FormWindowState.Normal, dialog.WindowState);

                    IntPtr lParam = (IntPtr)((40 << 16) | 40);
                    SendMessage(dialog.Handle, 0x00A3, IntPtr.Zero, lParam); // WM_NCLBUTTONDBLCLK
                    SendMessage(dialog.Handle, 0x0203, IntPtr.Zero, lParam); // WM_LBUTTONDBLCLK
                    SendMessage(dialog.Handle, 0x0112, (IntPtr)0xF030, IntPtr.Zero); // WM_SYSCOMMAND / SC_MAXIMIZE
                    Application.DoEvents();

                    StaTest.Invoke(dialog, "OnMouseDoubleClick", new MouseEventArgs(MouseButtons.Left, 2, 10, 10, 0));
                    StaTest.Invoke(dialog, "OnMouseDoubleClick", new MouseEventArgs(MouseButtons.Left, 2, 10, 10, 0));
                    Application.DoEvents();

                    Assert.Equal(FormWindowState.Normal, dialog.WindowState);
                    Assert.Equal(originalSize, dialog.Size);
                    Assert.Equal(originalBounds, dialog.Bounds);
                    Assert.True(Screen.FromControl(dialog).WorkingArea.Width > dialog.Width);
                });
        });
    }

    [Fact]
    public void ToastOptions_ApplyColorsSizeFontsAndPlacement()
    {
        StaTest.Run(() =>
        {
            using var host = new Form { Size = new Size(500, 400), StartPosition = FormStartPosition.Manual, Location = new Point(100, 100) };
            host.Show();
            Application.DoEvents();

            var options = new ModernToastOptions
            {
                BackgroundColor = Color.FromArgb(11, 22, 33),
                ForegroundColor = Color.FromArgb(240, 230, 220),
                SecondaryTextColor = Color.FromArgb(200, 180, 160),
                BorderColor = Color.FromArgb(12, 34, 56),
                AccentColor = Color.FromArgb(200, 40, 80),
                Width = 420,
                Height = 160,
                WrapText = true,
                FontFamily = "Segoe UI",
                FontSize = 11f,
                FontStyle = FontStyle.Italic,
                TitleFontStyle = FontStyle.Bold | FontStyle.Italic,
                Placement = ModernToastPlacement.TopLeft
            };

            ModernToast.Show("Custom Toast", "A custom styled toast body", ToasterType.Warning, 4000, options);
            Application.DoEvents();

            var toast = Application.OpenForms.Cast<Form>().LastOrDefault(f => f.GetType().Name == "ToasterForm");
            Assert.NotNull(toast);
            Rectangle area = Screen.FromControl(toast!).WorkingArea;
            Assert.Equal(new Size(420, 160), toast!.Size);
            Assert.Equal(new Point(area.Left + 20, area.Top + 20), toast.Location);
            Assert.Equal(Color.FromArgb(11, 22, 33), (Color)StaTest.GetField(toast, "_backColor")!);
            Assert.Equal(Color.FromArgb(240, 230, 220), (Color)StaTest.GetField(toast, "_textColor")!);
            Assert.Equal(Color.FromArgb(200, 180, 160), (Color)StaTest.GetField(toast, "_subTextColor")!);
            Assert.Equal(Color.FromArgb(200, 40, 80), (Color)StaTest.GetField(toast, "_borderColor")!);
            Assert.Equal(Color.FromArgb(12, 34, 56), (Color)StaTest.GetField(toast, "_outerBorderColor")!);
            Assert.Equal("Segoe UI", toast.Font.FontFamily.Name);
            Assert.Equal(11f, toast.Font.Size);
            Assert.Equal(FontStyle.Italic, toast.Font.Style);
            var titleFont = (Font)StaTest.GetField(toast, "_titleFont")!;
            Assert.Equal(FontStyle.Bold | FontStyle.Italic, titleFont.Style);

            using (var bitmap = new Bitmap(toast.Width, toast.Height))
            using (var g = Graphics.FromImage(bitmap))
            {
                StaTest.Invoke(toast, "OnDraw", g);
                Assert.Equal(options.BackgroundColor, bitmap.GetPixel(toast.Width / 2, toast.Height - 6));
            }

            var closeRect = (Rectangle)StaTest.GetField(toast, "_closeRect")!;
            var closePoint = new Point(closeRect.X + closeRect.Width / 2, closeRect.Y + closeRect.Height / 2);
            StaTest.Invoke(toast, "OnMouseUp", new MouseEventArgs(MouseButtons.Left, 1, closePoint.X, closePoint.Y, 0));
            StaTest.WaitUntil(() => FindToasts().Count == 0, 3000);
            var active = (IList)StaTest.GetField(typeof(ModernToast), "_activeToasters")!;
            Assert.Empty(active.Cast<object>());
        });
    }

    [Fact]
    public void ToastOptions_AutoSizeAndWrapText_AdjustDimensions()
    {
        StaTest.Run(() =>
        {
            using var host = new Form { Size = new Size(500, 400), StartPosition = FormStartPosition.Manual, Location = new Point(100, 100) };
            host.Show();
            Application.DoEvents();

            var defaults = new ModernToastOptions();
            Assert.False(defaults.AutoSize);
            Assert.True(defaults.WrapText);
            Assert.Equal(ModernToastPlacement.BottomRight, defaults.Placement);

            ModernToast.Show("Auto Height", string.Join(" ", Enumerable.Repeat("Wrapped words", 15)), ToasterType.Info, 5000,
                new ModernToastOptions { AutoSize = true, Width = 300, WrapText = true });
            Application.DoEvents();
            var wrapped = FindToasts().Single();
            Assert.Equal(300, wrapped.Width);
            Assert.True(wrapped.Height > 90, $"Expected auto-grown height, got {wrapped.Height}");
            wrapped.Close();
            StaTest.Pump(20);

            ModernToast.Show("Auto Width", new string('W', 55), ToasterType.Info, 5000,
                new ModernToastOptions { AutoSize = true, WrapText = false, FontSize = 12f });
            Application.DoEvents();
            var unwrapped = FindToasts().Single();
            Assert.True(unwrapped.Width > 350, $"Expected auto-grown width, got {unwrapped.Width}");
            Assert.Equal(90, unwrapped.Height);
            unwrapped.Close();
            StaTest.Pump(20);
            Assert.Empty(FindToasts());
        });
    }

    [Fact]
    public void ToastOptions_PlacementsAndStacking_StayInsideWorkingArea()
    {
        StaTest.Run(() =>
        {
            using var host = new Form { Size = new Size(500, 400), StartPosition = FormStartPosition.Manual, Location = new Point(100, 100) };
            host.Show();
            Application.DoEvents();
            Rectangle area = Screen.FromControl(host).WorkingArea;

            foreach (var placement in new[]
                     {
                         ModernToastPlacement.BottomRight,
                         ModernToastPlacement.BottomLeft,
                         ModernToastPlacement.TopRight,
                         ModernToastPlacement.TopLeft,
                         ModernToastPlacement.Center
                     })
            {
                ModernToast.Show("Placement", placement.ToString(), ToasterType.Info, 5000,
                    new ModernToastOptions { Placement = placement, Width = 300, Height = 80 });
                Application.DoEvents();
                var toast = FindToasts().Single();
                var expected = placement switch
                {
                    ModernToastPlacement.BottomRight => new Point(area.Right - 300 - 20, area.Bottom - 80 - 20),
                    ModernToastPlacement.BottomLeft => new Point(area.Left + 20, area.Bottom - 80 - 20),
                    ModernToastPlacement.TopRight => new Point(area.Right - 300 - 20, area.Top + 20),
                    ModernToastPlacement.TopLeft => new Point(area.Left + 20, area.Top + 20),
                    _ => new Point(area.Left + (area.Width - 300) / 2, area.Top + (area.Height - 80) / 2)
                };
                Assert.Equal(expected, toast.Location);
                toast.Close();
                StaTest.Pump(20);
            }

            ModernToast.Show("First", "Older toast", ToasterType.Info, 5000,
                new ModernToastOptions { Placement = ModernToastPlacement.TopLeft, Width = 300, Height = 80 });
            ModernToast.Show("Second", "Newer toast", ToasterType.Success, 5000,
                new ModernToastOptions { Placement = ModernToastPlacement.TopLeft, Width = 300, Height = 80 });
            Application.DoEvents();
            var stack = FindToasts();
            Assert.Equal(2, stack.Count);
            var older = stack.Single(f => (string)StaTest.GetField(f, "_title")! == "First");
            var newer = stack.Single(f => (string)StaTest.GetField(f, "_title")! == "Second");
            Assert.Equal(area.Left + 20, newer.Left);
            Assert.Equal(area.Top + 20, newer.Top);
            Assert.Equal(area.Left + 20, older.Left);
            Assert.Equal(newer.Bottom + 10, older.Top);
            Assert.True(older.Bottom <= area.Bottom);

            var manualPoint = new Point(140, 130);
            ModernToast.Show("Manual", "Positioned", ToasterType.Warning, 5000,
                new ModernToastOptions { Placement = ModernToastPlacement.Manual, Location = manualPoint, Width = 260, Height = 70 });
            Application.DoEvents();
            var manual = FindToasts().Single(f => (string)StaTest.GetField(f, "_title")! == "Manual");
            Assert.Equal(manualPoint, manual.Location);

            foreach (var toast in FindToasts()) toast.Close();
            StaTest.Pump(30);
            Assert.Empty(FindToasts());
            var active = (IList)StaTest.GetField(typeof(ModernToast), "_activeToasters")!;
            Assert.Empty(active.Cast<object>());
        });
    }
}
