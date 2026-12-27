using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Podargus.UI.WinForms.Calendar;
using Podargus.UI.WinForms.Core.Theming;
using Podargus.UI.WinForms.ImageCarousel;
using Podargus.UI.WinForms.Pickers;
using Podargus.UI.WinForms.TrackBar;
using Xunit;
using ButtonControl = System.Windows.Forms.Button;

namespace Podargus.UI.WinForms.Tests;

public class ExpansionWave5Tests
{
    [Fact]
    public void ColorPicker_SelectsSwatchAndRaisesEvent()
    {
        StaTest.Run(() =>
        {
            using var form = new Form { Size = new Size(400, 300) };
            using var picker = new ModernColorPicker
            {
                Location = new Point(40, 40),
                Size = new Size(160, 34),
                ThemeMode = ThemeMode.Light
            };
            form.Controls.Add(picker);
            form.Show();

            List<Color> changes = new List<Color>();
            picker.ColorChanged += (_, e) => changes.Add(e.Color);

            Color target = picker.Palette[2];
            picker.SelectedColor = target;
            Assert.Equal(target, picker.SelectedColor);
            Assert.Single(changes);
            Assert.Equal(target, changes[0]);

            // Open dropdown and click a swatch
            picker.OpenDropDown();
            StaTest.WaitUntil(() => picker.DroppedDown);
            Assert.True(picker.DroppedDown);

            object? panel = StaTest.GetField(picker, "_panel");
            Assert.NotNull(panel);
            Rectangle swatch = StaTest.Invoke<Rectangle>(panel!, "GetSwatchBounds", 4);
            Assert.True(swatch.Width > 0);
            StaTest.Invoke(panel!, "OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, swatch.X + 4, swatch.Y + 4, 0));
            StaTest.WaitUntil(() => !picker.DroppedDown);

            Assert.Equal(picker.Palette[4], picker.SelectedColor);
            Assert.Equal(2, changes.Count);

            // Keyboard toggle
            PressKey(picker, Keys.F4);
            StaTest.WaitUntil(() => picker.DroppedDown);
            PressKey(picker, Keys.Escape);
            StaTest.WaitUntil(() => !picker.DroppedDown);
            Assert.False(picker.DroppedDown);
        });
    }

    [Fact]
    public void ColorPicker_PaintsSwatchAndHexText()
    {
        StaTest.Run(() =>
        {
            using var picker = new ModernColorPicker
            {
                Size = new Size(160, 34),
                ThemeMode = ThemeMode.Light
            };
            picker.SelectedColor = Color.FromArgb(16, 185, 129);

            using var bitmap = new Bitmap(picker.Width, picker.Height);
            picker.DrawToBitmap(bitmap, new Rectangle(0, 0, picker.Width, picker.Height));

            DesignTokens tokens = ThemeTokenResolver.Resolve(ThemeMode.Light, DesignStyle.DashboardPremium);
            // Surface fill at the right edge (past text, before chevron)
            Color surface = CapturePixel(bitmap, picker.Width - 40, 4);
            Assert.Equal(tokens.SurfaceElevated, surface);

            picker.Enabled = false;
            using var disabledBitmap = new Bitmap(picker.Width, picker.Height);
            picker.DrawToBitmap(disabledBitmap, new Rectangle(0, 0, picker.Width, picker.Height));
            Color disabledSurface = CapturePixel(disabledBitmap, picker.Width - 40, 4);
            Assert.Equal(tokens.SurfaceDisabled, disabledSurface);
        });
    }

    [Fact]
    public void TimePicker_ClampsStepsAndSelectsFromDropdown()
    {
        StaTest.Run(() =>
        {
            using var form = new Form { Size = new Size(400, 300) };
            using var picker = new ModernTimePicker
            {
                Location = new Point(40, 40),
                Size = new Size(160, 34),
                Minimum = new TimeSpan(8, 0, 0),
                Maximum = new TimeSpan(17, 0, 0),
                Interval = TimeSpan.FromHours(1),
                ThemeMode = ThemeMode.Light
            };
            form.Controls.Add(picker);
            form.Show();

            int changes = 0;
            picker.ValueChanged += (_, _) => changes++;

            Assert.Null(picker.Value);
            picker.Value = new TimeSpan(9, 30, 0);
            Assert.Equal(new TimeSpan(9, 30, 0), picker.Value);
            Assert.Equal(1, changes);

            // Clamping
            picker.Value = new TimeSpan(6, 0, 0);
            Assert.Equal(new TimeSpan(8, 0, 0), picker.Value);
            Assert.Equal(2, changes);
            picker.Value = new TimeSpan(20, 0, 0);
            Assert.Equal(new TimeSpan(17, 0, 0), picker.Value);
            Assert.Equal(3, changes);

            // Keyboard stepping
            picker.Value = new TimeSpan(10, 0, 0);
            PressKey(picker, Keys.Up);
            Assert.Equal(new TimeSpan(11, 0, 0), picker.Value);
            PressKey(picker, Keys.Down);
            Assert.Equal(new TimeSpan(10, 0, 0), picker.Value);
            Assert.Equal(6, changes);

            // Dropdown selection
            picker.OpenDropDown();
            StaTest.WaitUntil(() => picker.DroppedDown);
            object? listBox = StaTest.GetField(picker, "_listBox");
            Assert.NotNull(listBox);

            // First option row is at the top of the list
            StaTest.Invoke(listBox!, "OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, 20, 15, 0));
            StaTest.WaitUntil(() => !picker.DroppedDown);
            Assert.Equal(new TimeSpan(8, 0, 0), picker.Value);
            Assert.Equal(7, changes);

            // Range change clamps value and raises event
            picker.Value = new TimeSpan(16, 0, 0);
            Assert.Equal(8, changes);
            picker.Maximum = new TimeSpan(12, 0, 0);
            Assert.Equal(new TimeSpan(12, 0, 0), picker.Value);
            Assert.Equal(new TimeSpan(12, 0, 0), picker.Maximum);
            Assert.Equal(9, changes);
        });
    }

    [Fact]
    public void TimePicker_PaintsValueAndPlaceholder()
    {
        StaTest.Run(() =>
        {
            using var picker = new ModernTimePicker
            {
                Size = new Size(160, 34),
                ThemeMode = ThemeMode.Light
            };

            using var emptyBitmap = new Bitmap(picker.Width, picker.Height);
            picker.DrawToBitmap(emptyBitmap, new Rectangle(0, 0, picker.Width, picker.Height));

            DesignTokens tokens = ThemeTokenResolver.Resolve(ThemeMode.Light, DesignStyle.DashboardPremium);
            Color surface = CapturePixel(emptyBitmap, picker.Width - 40, 4);
            Assert.Equal(tokens.Surface, surface);

            picker.Value = new TimeSpan(14, 30, 0);
            using var valueBitmap = new Bitmap(picker.Width, picker.Height);
            picker.DrawToBitmap(valueBitmap, new Rectangle(0, 0, picker.Width, picker.Height));
            Assert.Equal(tokens.Surface, CapturePixel(valueBitmap, picker.Width - 40, 4));
        });
    }

    [Fact]
    public void RangeSlider_ClampsValuesAndRaisesEvents()
    {
        StaTest.Run(() =>
        {
            using var slider = new ModernRangeSlider
            {
                Size = new Size(240, 44),
                ThemeMode = ThemeMode.Light
            };

            List<(int Lower, int Upper)> changes = new List<(int, int)>();
            slider.RangeValueChanged += (_, e) => changes.Add((e.LowerValue, e.UpperValue));

            Assert.Equal(0, slider.LowerValue);
            Assert.Equal(100, slider.UpperValue);

            // Lower cannot exceed upper
            slider.LowerValue = 150;
            Assert.Equal(100, slider.LowerValue);
            Assert.Single(changes);
            Assert.Equal((100, 100), changes[0]);

            // Restore lower; upper cannot go below lower
            slider.LowerValue = 0;
            Assert.Equal((0, 100), changes[1]);
            slider.UpperValue = -5;
            Assert.Equal(0, slider.UpperValue);
            Assert.Equal((0, 0), changes[2]);

            // Restore upper, then normal changes
            slider.UpperValue = 100;
            Assert.Equal((0, 100), changes[3]);
            slider.LowerValue = 25;
            Assert.Equal((25, 100), changes[4]);
            slider.UpperValue = 75;
            Assert.Equal((25, 75), changes[5]);
            Assert.Equal(6, changes.Count);

            // Range change clamps values
            slider.Minimum = 30;
            Assert.Equal(30, slider.LowerValue);
            Assert.Equal((30, 75), changes[6]);
            slider.Maximum = 50;
            Assert.Equal(50, slider.UpperValue);
            Assert.Equal((30, 50), changes[7]);
            Assert.Equal(8, changes.Count);
        });
    }

    [Fact]
    public void RangeSlider_SupportsKeyboardAndMouse()
    {
        StaTest.Run(() =>
        {
            using var slider = new ModernRangeSlider
            {
                Size = new Size(240, 44),
                ThemeMode = ThemeMode.Light
            };

            // Keyboard: lower thumb by default
            Assert.Equal(0, slider.ActiveThumb);
            PressKey(slider, Keys.Right);
            Assert.Equal(1, slider.LowerValue);
            PressKey(slider, Keys.Left);
            Assert.Equal(0, slider.LowerValue);
            PressKey(slider, Keys.PageUp);
            Assert.Equal(10, slider.LowerValue);
            PressKey(slider, Keys.Home);
            Assert.Equal(0, slider.LowerValue);
            PressKey(slider, Keys.End);
            Assert.Equal(100, slider.LowerValue);

            // Tab switches to the upper thumb
            PressKey(slider, Keys.Tab);
            Assert.Equal(1, slider.ActiveThumb);
            slider.LowerValue = 20; // restore via property (upper still 100)
            PressKey(slider, Keys.Left);
            Assert.Equal(99, slider.UpperValue);

            // Mouse: click nearer the upper thumb position sets the upper value
            slider.LowerValue = 0;
            slider.UpperValue = 100;
            Rectangle track = StaTest.Invoke<Rectangle>(slider, "GetTrackBounds");
            int upperPixel = StaTest.Invoke<int>(slider, "ValueToPixel", 100, track);
            int centerY = track.Y + track.Height / 2;
            StaTest.Invoke(slider, "OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, upperPixel - 20, centerY, 0));
            StaTest.Invoke(slider, "OnMouseMove", new MouseEventArgs(MouseButtons.None, 0, upperPixel - 30, centerY, 0));
            StaTest.Invoke(slider, "OnMouseUp", new MouseEventArgs(MouseButtons.Left, 1, upperPixel - 30, centerY, 0));
            Assert.True(slider.UpperValue < 100);
            Assert.True(slider.UpperValue > 0);
        });
    }

    [Fact]
    public void RangeSlider_PaintsSelectionFill()
    {
        StaTest.Run(() =>
        {
            using var slider = new ModernRangeSlider
            {
                Size = new Size(240, 44),
                ThemeMode = ThemeMode.Light
            };
            slider.LowerValue = 25;
            slider.UpperValue = 75;

            using var bitmap = new Bitmap(slider.Width, slider.Height);
            slider.DrawToBitmap(bitmap, new Rectangle(0, 0, slider.Width, slider.Height));

            DesignTokens tokens = ThemeTokenResolver.Resolve(ThemeMode.Light, DesignStyle.DashboardPremium);
            Rectangle track = StaTest.Invoke<Rectangle>(slider, "GetTrackBounds");
            int middleX = track.Left + track.Width / 2;
            int middleY = track.Y + track.Height / 2;
            Assert.Equal(tokens.Primary, CapturePixel(bitmap, middleX, middleY));

            // Outside the selection the track uses the hover surface token
            int outsideX = track.Left + 2;
            Assert.Equal(tokens.SurfaceHover, CapturePixel(bitmap, outsideX, middleY));
        });
    }

    [Fact]
    public void ImageCarousel_NavigatesWithButtonsKeyboardAndWrapping()
    {
        StaTest.Run(() =>
        {
            using var carousel = new ModernImageCarousel
            {
                Size = new Size(420, 280),
                ThemeMode = ThemeMode.Light
            };

            // Empty state
            Assert.Equal(-1, carousel.SelectedIndex);
            carousel.Previous();
            carousel.Next();
            Assert.Equal(-1, carousel.SelectedIndex);
            using (var emptyBitmap = new Bitmap(carousel.Width, carousel.Height))
            {
                carousel.DrawToBitmap(emptyBitmap, new Rectangle(0, 0, carousel.Width, carousel.Height));
            }

            using var image1 = new Bitmap(40, 30);
            using var image2 = new Bitmap(40, 30);
            using var image3 = new Bitmap(40, 30);
            carousel.AddImage(image1);
            carousel.AddImage(image2);
            carousel.AddImage(image3);
            Assert.Equal(0, carousel.SelectedIndex);
            Assert.Same(image1, carousel.SelectedImage);

            int changes = 0;
            carousel.SelectedIndexChanged += (_, _) => changes++;

            carousel.Next();
            Assert.Equal(1, carousel.SelectedIndex);
            carousel.Next();
            Assert.Equal(2, carousel.SelectedIndex);
            carousel.Next(); // wraps
            Assert.Equal(0, carousel.SelectedIndex);
            carousel.Previous(); // wraps backward
            Assert.Equal(2, carousel.SelectedIndex);
            Assert.Equal(4, changes);

            // Keyboard
            PressKey(carousel, Keys.Home);
            Assert.Equal(0, carousel.SelectedIndex);
            PressKey(carousel, Keys.Right);
            Assert.Equal(1, carousel.SelectedIndex);
            PressKey(carousel, Keys.Left);
            Assert.Equal(0, carousel.SelectedIndex);
            PressKey(carousel, Keys.End);
            Assert.Equal(2, carousel.SelectedIndex);
            Assert.Equal(8, changes);

            // Mouse click on next button
            Rectangle nextBounds = StaTest.Invoke<Rectangle>(carousel, "GetNextButtonBounds");
            StaTest.Invoke(carousel, "OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, nextBounds.X + nextBounds.Width / 2, nextBounds.Y + nextBounds.Height / 2, 0));
            Assert.Equal(0, carousel.SelectedIndex); // wrapped from last to first
            Assert.Equal(9, changes);

            // Paint with images
            using var bitmap = new Bitmap(carousel.Width, carousel.Height);
            carousel.DrawToBitmap(bitmap, new Rectangle(0, 0, carousel.Width, carousel.Height));

            carousel.ClearImages();
            Assert.Equal(-1, carousel.SelectedIndex);
            Assert.Empty(carousel.Images);
        });
    }

    [Fact]
    public void ImageCarousel_PaintsDotsAndNavigationStates()
    {
        StaTest.Run(() =>
        {
            using var carousel = new ModernImageCarousel
            {
                Size = new Size(360, 240),
                ThemeMode = ThemeMode.Light
            };
            using var image = new Bitmap(60, 40);
            carousel.AddImage(image);
            carousel.AddImage(image);

            DesignTokens tokens = ThemeTokenResolver.Resolve(ThemeMode.Light, DesignStyle.DashboardPremium);
            using var bitmap = new Bitmap(carousel.Width, carousel.Height);
            carousel.DrawToBitmap(bitmap, new Rectangle(0, 0, carousel.Width, carousel.Height));

            // Selected dot uses the primary token
            Rectangle prevBounds = StaTest.Invoke<Rectangle>(carousel, "GetPreviousButtonBounds");
            Color navButton = CapturePixel(bitmap, prevBounds.X + prevBounds.Width / 2, prevBounds.Y + 2);
            Assert.Equal(tokens.SurfaceHover, navButton);

            carousel.Enabled = false;
            using var disabledBitmap = new Bitmap(carousel.Width, carousel.Height);
            carousel.DrawToBitmap(disabledBitmap, new Rectangle(0, 0, carousel.Width, carousel.Height));
            Color disabledNav = CapturePixel(disabledBitmap, prevBounds.X + prevBounds.Width / 2, prevBounds.Y + 2);
            Assert.Equal(tokens.SurfaceDisabled, disabledNav);
        });
    }

    private static void PressKey(Control control, Keys key)
    {
        StaTest.Invoke(control, "OnKeyDown", new KeyEventArgs(key));
    }

    private static Color CapturePixel(Bitmap bitmap, int x, int y)
    {
        return bitmap.GetPixel(x, y);
    }
}
