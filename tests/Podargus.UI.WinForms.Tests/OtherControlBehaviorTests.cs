using System;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Podargus.UI.WinForms.Core.Animation;
using Podargus.UI.WinForms.Core.Interaction;
using Podargus.UI.WinForms.ImageViewer;
using Podargus.UI.WinForms.ProgressRing;
using Podargus.UI.WinForms.Toggle;
using Podargus.UI.WinForms.TrackBar;
using Xunit;
using RingTheme = Podargus.UI.WinForms.ProgressRing.Enums.ThemeMode;
using SliderLayout = Podargus.UI.WinForms.TrackBar.Enums.TrackBarLayoutMode;
using ToggleTheme = Podargus.UI.WinForms.Toggle.Enums.ThemeMode;

namespace Podargus.UI.WinForms.Tests;

public class OtherControlBehaviorTests
{
    [Fact]
    public void ProgressRing_HiddenIndeterminateDoesNotRunTimer_AndBecomesVisibleStartsIt()
    {
        StaTest.Run(() =>
        {
            using var host = new Form { Size = new Size(300, 300) };
            using var ring = new ModernProgressRing { Size = new Size(80, 80), IsIndeterminate = true };
            Assert.False(AnimationScheduler.IsAnimating(ring)); // ring is not visible yet
            host.Controls.Add(ring);
            host.Show();
            Application.DoEvents();
            Assert.True(AnimationScheduler.IsAnimating(ring));
            ring.IsIndeterminate = false;
            ring.Animated = false;
            Application.DoEvents();
            Assert.False(AnimationScheduler.IsAnimating(ring));
            host.Hide();
            ring.IsIndeterminate = true;
            host.Show();
            Application.DoEvents();
            Assert.True(AnimationScheduler.IsAnimating(ring));
            ring.IsIndeterminate = false;
        });
    }

    [Fact]
    public void TrackBar_LayoutModeChangeResizesAtRuntime_AndCapturesMouse()
    {
        StaTest.Run(() =>
        {
            using var track = new ModernTrackBar { Width = 300 };
            Assert.Equal(SliderLayout.Expanded, track.LayoutMode);
            int expandedHeight = track.Height;
            track.LayoutMode = SliderLayout.Compact;
            Assert.Equal(35, track.Height);
            track.LayoutMode = SliderLayout.Expanded;
            Assert.Equal(expandedHeight, track.Height);

            using var host = new Form { Size = new Size(400, 200) };
            host.Controls.Add(track);
            host.Show();
            Application.DoEvents();
            StaTest.Invoke(track, "OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, 150, 20, 0));
            Assert.True(track.Capture);
            var state = (ControlStateTracker)StaTest.GetField(track, "_state")!;
            Assert.True(state.Pressed);
            StaTest.Invoke(track, "OnMouseUp", new MouseEventArgs(MouseButtons.Left, 1, 150, 20, 0));
            Assert.False(track.Capture);
            Assert.False(state.Pressed);
        });
    }

    [Fact]
    public void ImageViewer_EmptyWheelDoesNotStealInput_LoadAndClearWork()
    {
        StaTest.Run(() =>
        {
            using var host = new Form { Size = new Size(500, 400) };
            using var viewer = new AdvancedImageViewer { Dock = DockStyle.Fill };
            host.Controls.Add(viewer);
            host.Show();
            Application.DoEvents();

            var args = new HandledMouseEventArgs(MouseButtons.None, 0, 50, 50, 120);
            StaTest.Invoke(viewer, "OnMouseWheel", args);
            Assert.False(args.Handled);

            using (var source = new Bitmap(120, 80))
            {
                using (var g = Graphics.FromImage(source)) g.Clear(Color.CornflowerBlue);
                viewer.LoadFromImage(source);
            }
            Assert.NotNull(viewer.Image);
            Assert.Throws<ArgumentException>(() => viewer.LoadFromStream(new System.IO.MemoryStream(new byte[] { 1, 2, 3 })));
            viewer.Clear();
            Assert.Null(viewer.Image);

            // Invalid file content must surface an error rather than silently disappearing.
            string temp = System.IO.Path.GetTempFileName();
            try
            {
                System.IO.File.WriteAllBytes(temp, new byte[] { 1, 2, 3, 4 });
                Assert.ThrowsAny<Exception>(() => viewer.LoadFromFile(temp));
            }
            finally { System.IO.File.Delete(temp); }
        });
    }

    [Fact]
    public void DisabledControls_IgnoreMouseDown()
    {
        StaTest.Run(() =>
        {
            using var button = new Podargus.UI.WinForms.Button.ModernButton { Enabled = false };
            StaTest.Invoke(button, "OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, 5, 5, 0));
            Assert.False((bool)StaTest.GetField(button, "_isPressed")!);

            using var toggle = new ModernToggle { Enabled = false };
            StaTest.Invoke(toggle, "OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, 5, 5, 0));
            Assert.False(toggle.Checked);
        });
    }

    [Fact]
    public void LegacyTabControlAndDialogComponents_DisposeCleanly()
    {
        StaTest.Run(() =>
        {
            using var tab = new Podargus.UI.WinForms.TabControl.ModernTabControl();
            tab.TabPages.Add("One");
            tab.TabPages.Add("Two");
            tab.SelectedIndex = 1;
            using var host = new Form();
            host.Controls.Add(tab);
            host.Show();
            Application.DoEvents();
            tab.Dispose();
            host.Controls.Remove(tab);
            Assert.True(tab.IsDisposed);
        });
    }
}
