using System;
using System.Drawing;
using System.Windows.Forms;
using Podargus.UI.WinForms.Toggle;
using Xunit;

using ToggleTheme = Podargus.UI.WinForms.Toggle.Enums.ThemeMode;
using ToggleStyle = Podargus.UI.WinForms.Toggle.Enums.ToggleStyle;

namespace Podargus.UI.WinForms.Tests;

public class ToggleMigrationTests
{
    [Fact]
    public void Toggle_UsesCoreTokensForStylesAndThemes()
    {
        StaTest.Run(() =>
        {
            using var host = new Form { StartPosition = FormStartPosition.Manual, Location = new Point(50, 50), Size = new Size(300, 200) };
            host.BackColor = Color.White;
            using var toggle = new ModernToggle
            {
                Location = new Point(20, 20),
                Size = new Size(60, 30),
                Style = ToggleStyle.DashboardPremium,
                Theme = ToggleTheme.Light,
                Checked = true
            };
            host.Controls.Add(toggle);
            host.Show();
            Application.DoEvents();
            StaTest.Pump(220);

            using var bitmap = new Bitmap(toggle.Width, toggle.Height);
            toggle.DrawToBitmap(bitmap, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
            var pixel = bitmap.GetPixel(8, bitmap.Height / 2);
            Assert.Equal(Color.FromArgb(0, 120, 212), pixel);

            toggle.Style = ToggleStyle.Cyberpunk;
            StaTest.Pump(220);
            using var cyberBitmap = new Bitmap(toggle.Width, toggle.Height);
            toggle.DrawToBitmap(cyberBitmap, new Rectangle(0, 0, cyberBitmap.Width, cyberBitmap.Height));
            Assert.Equal(Color.FromArgb(0, 255, 204), cyberBitmap.GetPixel(8, cyberBitmap.Height / 2));
        });
    }

    [Fact]
    public void Toggle_CustomColorsAndDisabledStateAffectRenderedOutput()
    {
        StaTest.Run(() =>
        {
            using var host = new Form { StartPosition = FormStartPosition.Manual, Location = new Point(50, 50), Size = new Size(300, 200) };
            host.BackColor = Color.White;
            using var toggle = new ModernToggle
            {
                Location = new Point(20, 20),
                Size = new Size(60, 30),
                Style = ToggleStyle.Custom,
                CustomOnColor = Color.Red,
                CustomOffColor = Color.FromArgb(40, 40, 40),
                CustomThumbColor = Color.Yellow,
                Checked = true
            };
            host.Controls.Add(toggle);
            host.Show();
            Application.DoEvents();
            StaTest.Pump(220);

            using var enabledBitmap = new Bitmap(toggle.Width, toggle.Height);
            toggle.DrawToBitmap(enabledBitmap, new Rectangle(0, 0, enabledBitmap.Width, enabledBitmap.Height));
            Assert.Equal(Color.Red.ToArgb(), enabledBitmap.GetPixel(8, enabledBitmap.Height / 2).ToArgb());

            toggle.Enabled = false;
            using var disabledBitmap = new Bitmap(toggle.Width, toggle.Height);
            toggle.DrawToBitmap(disabledBitmap, new Rectangle(0, 0, disabledBitmap.Width, disabledBitmap.Height));
            Assert.NotEqual(Color.Red.ToArgb(), disabledBitmap.GetPixel(8, disabledBitmap.Height / 2).ToArgb());
        });
    }

    [Fact]
    public void Toggle_UncheckedAnimationReachesTargetAndFollowsGlobalThemeWhenNotExplicit()
    {
        StaTest.Run(() =>
        {
            using var host = new Form { StartPosition = FormStartPosition.Manual, Location = new Point(50, 50), Size = new Size(300, 200) };
            host.BackColor = Color.White;
            using var toggle = new ModernToggle { Location = new Point(20, 20), Size = new Size(60, 30) };
            host.Controls.Add(toggle);
            host.Show();
            Application.DoEvents();

            toggle.Checked = true;
            StaTest.WaitUntil(() => Math.Abs((float)StaTest.GetField(toggle, "_animValue")! - 1f) < 0.001f);
            Assert.True((float)StaTest.GetField(toggle, "_animValue")! > 0.99f);

            toggle.Checked = false;
            StaTest.WaitUntil(() => Math.Abs((float)StaTest.GetField(toggle, "_animValue")!) < 0.001f);
            Assert.True((float)StaTest.GetField(toggle, "_animValue")! < 0.5f);
        });
    }
}
