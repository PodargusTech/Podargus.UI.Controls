using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Podargus.UI.WinForms.ModernDialogs;
using Podargus.UI.WinForms.ModernDialogs.Enums;
using Xunit;

namespace Podargus.UI.WinForms.Tests;

public class DialogAndToastTests
{
    private static Form? FindDialog() =>
        Application.OpenForms.Cast<Form>().FirstOrDefault(f => f.GetType().Name == "MessageBoxForm");

    [Fact]
    public void ModernMessageBox_OkButtonClick_ReturnsOk()
    {
        StaTest.Run(() =>
        {
            ModernDialogResult? result = null;
            var timer = new System.Windows.Forms.Timer { Interval = 100 };
            timer.Tick += (_, _) =>
            {
                var dialog = FindDialog();
                if (dialog == null) return;
                timer.Stop();
                var rects = (List<Rectangle>)StaTest.GetField(dialog, "_buttonRects")!;
                var rect = rects[0];
                var center = new Point(rect.X + rect.Width / 2, rect.Y + rect.Height / 2);
                StaTest.Invoke(dialog, "OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, center.X, center.Y, 0));
                StaTest.Invoke(dialog, "OnMouseUp", new MouseEventArgs(MouseButtons.Left, 1, center.X, center.Y, 0));
            };
            timer.Start();
            result = ModernMessageBox.Show("Hello", "Title", MessageBoxButtons.OK, ModernMessageIcon.Info);
            timer.Dispose();

            Assert.Equal(ModernDialogResult.OK, result);
            Assert.Null(FindDialog());
        });
    }

    [Fact]
    public void ModernMessageBox_EscapeKey_ReturnsCancel()
    {
        StaTest.Run(() =>
        {
            var timer = new System.Windows.Forms.Timer { Interval = 100 };
            timer.Tick += (_, _) =>
            {
                var dialog = FindDialog();
                if (dialog == null) return;
                timer.Stop();
                StaTest.Invoke(dialog, "OnKeyDown", new KeyEventArgs(Keys.Escape));
            };
            timer.Start();
            ModernDialogResult result = ModernMessageBox.Show("Are you sure?", "Confirm", MessageBoxButtons.YesNo, ModernMessageIcon.Warning);
            timer.Dispose();

            Assert.Equal(ModernDialogResult.Cancel, result);
        });
    }

    [Fact]
    public void ModernMessageBox_CloseButtonClick_ReturnsCancel()
    {
        StaTest.Run(() =>
        {
            var timer = new System.Windows.Forms.Timer { Interval = 100 };
            timer.Tick += (_, _) =>
            {
                var dialog = FindDialog();
                if (dialog == null) return;
                timer.Stop();
                var closeRect = (Rectangle)StaTest.GetField(dialog, "_closeRect")!;
                var center = new Point(closeRect.X + closeRect.Width / 2, closeRect.Y + closeRect.Height / 2);
                StaTest.Invoke(dialog, "OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, center.X, center.Y, 0));
                StaTest.Invoke(dialog, "OnMouseUp", new MouseEventArgs(MouseButtons.Left, 1, center.X, center.Y, 0));
            };
            timer.Start();
            ModernDialogResult result = ModernMessageBox.Show("Message", "Title", MessageBoxButtons.OKCancel, ModernMessageIcon.None);
            timer.Dispose();

            Assert.Equal(ModernDialogResult.Cancel, result);
        });
    }

    [Fact]
    public void ModernMessageBox_NullMessageAndTitle_DoesNotThrow()
    {
        StaTest.Run(() =>
        {
            var timer = new System.Windows.Forms.Timer { Interval = 100 };
            timer.Tick += (_, _) =>
            {
                var dialog = FindDialog();
                if (dialog == null) return;
                timer.Stop();
                StaTest.Invoke(dialog, "OnKeyDown", new KeyEventArgs(Keys.Escape));
            };
            timer.Start();
            ModernDialogResult result = ModernMessageBox.Show(null!, null!, MessageBoxButtons.OK, ModernMessageIcon.None);
            timer.Dispose();

            Assert.Equal(ModernDialogResult.Cancel, result);
        });
    }

    [Fact]
    public void ModernToast_Show_DisplaysAndClosesAfterDuration()
    {
        StaTest.Run(() =>
        {
            using var host = new Form { Size = new Size(500, 400), StartPosition = FormStartPosition.Manual, Location = new Point(100, 100) };
            host.Show();
            Application.DoEvents();

            ModernToast.Show("Saved", "All changes stored", ToasterType.Success, 80);
            Application.DoEvents();

            Assert.Contains(Application.OpenForms.Cast<Form>(), f => f.GetType().Name == "ToasterForm");

            StaTest.WaitUntil(() => !Application.OpenForms.Cast<Form>().Any(f => f.GetType().Name == "ToasterForm"), 3000);
            var active = (System.Collections.IList)StaTest.GetField(typeof(ModernToast), "_activeToasters")!;
            Assert.Empty(active.Cast<object>());
        });
    }
}
