using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Podargus.UI.WinForms.Core.Animation;
using Podargus.UI.WinForms.Core.Interaction;
using Podargus.UI.WinForms.Expander;
using Podargus.UI.WinForms.Expander.Enums;
using Xunit;

namespace Podargus.UI.WinForms.Tests;

public class ExpanderBehaviorTests
{
    private static Form Host(ModernExpander expander)
    {
        var form = new Form
        {
            StartPosition = FormStartPosition.Manual,
            Location = new Point(80, 80),
            Size = new Size(500, 500)
        };
        expander.Location = new Point(20, 20);
        expander.Size = new Size(400, 200);
        form.Controls.Add(expander);
        form.Show();
        Application.DoEvents();
        return form;
    }

    private static void Paint(ModernExpander expander, Bitmap bitmap)
    {
        using var g = Graphics.FromImage(bitmap);
        StaTest.Invoke(expander, "OnPaint", new PaintEventArgs(g, new Rectangle(0, 0, bitmap.Width, bitmap.Height)));
    }

    [Fact]
    public void Defaults_AreStableAndClampedPropertiesEnforceBounds()
    {
        StaTest.Run(() =>
        {
            using var expander = new ModernExpander();

            Assert.Equal(ThemeMode.Dark, expander.Theme);
            Assert.Equal(ExpanderStyle.DashboardPremium, expander.Style);
            Assert.Equal("Heading", expander.PrimaryText);
            Assert.Equal("Subtitle", expander.SecondaryText);
            Assert.Equal(45, expander.HeaderHeight);
            Assert.Equal(200, expander.ExpandedHeight);
            Assert.Equal(6, expander.BorderRadius);
            Assert.Equal(250, expander.AnimationDuration);
            Assert.True(expander.IsExpanded);
            Assert.Equal(new Padding(2, 47, 2, 2), expander.Padding);

            expander.HeaderHeight = 1;
            Assert.Equal(20, expander.HeaderHeight);
            expander.ExpandedHeight = 10;
            Assert.Equal(expander.HeaderHeight + 10, expander.ExpandedHeight);
            expander.BorderRadius = 100;
            Assert.Equal(30, expander.BorderRadius);
            expander.BorderRadius = -5;
            Assert.Equal(0, expander.BorderRadius);
            expander.AnimationDuration = 1;
            Assert.Equal(50, expander.AnimationDuration);
            expander.AnimationDuration = 5000;
            Assert.Equal(2000, expander.AnimationDuration);

            expander.PrimaryText = null!;
            expander.SecondaryText = null!;
            Assert.Equal(string.Empty, expander.PrimaryText);
            Assert.Equal(string.Empty, expander.SecondaryText);
        });
    }

    [Fact]
    public void IsExpanded_SnapsBeforeHandleCreation_AndRaisesEventOnlyOnChange()
    {
        StaTest.Run(() =>
        {
            using var expander = new ModernExpander();
            int changes = 0;
            expander.ExpandedChanged += (_, _) => changes++;

            expander.IsExpanded = false;
            Assert.False(expander.IsExpanded);
            Assert.Equal(45, expander.Height);
            Assert.Equal(1, changes);

            expander.IsExpanded = false;
            Assert.Equal(1, changes);

            expander.IsExpanded = true;
            Assert.True(expander.IsExpanded);
            Assert.Equal(200, expander.Height);
            Assert.Equal(2, changes);
        });
    }

    [Fact]
    public void IsExpanded_AnimatesAfterHandleCreated_ReachesCollapsedAndExpandedHeights()
    {
        StaTest.Run(() =>
        {
            using var expander = new ModernExpander { AnimationDuration = 80 };
            using var form = Host(expander);
            int changes = 0;
            expander.ExpandedChanged += (_, _) => changes++;

            expander.IsExpanded = false;
            Assert.True(AnimationScheduler.IsAnimating(expander));
            StaTest.WaitUntil(() => expander.Height == expander.HeaderHeight && !AnimationScheduler.IsAnimating(expander), 3000);
            Assert.False(expander.IsExpanded);
            Assert.Equal(1, changes);
            Assert.Equal(45, expander.Height);

            expander.IsExpanded = true;
            Assert.True(AnimationScheduler.IsAnimating(expander));
            StaTest.WaitUntil(() => expander.Height == expander.ExpandedHeight && !AnimationScheduler.IsAnimating(expander), 3000);
            Assert.True(expander.IsExpanded);
            Assert.Equal(2, changes);
            Assert.Equal(200, expander.Height);
        });
    }

    [Fact]
    public void MouseHeaderClick_AndKeyboard_EnterSpace_ToggleExpandedState()
    {
        StaTest.Run(() =>
        {
            using var expander = new ModernExpander { AnimationDuration = 60 };
            using var form = Host(expander);
            int changes = 0;
            expander.ExpandedChanged += (_, _) => changes++;

            StaTest.Invoke(expander, "OnMouseMove", new MouseEventArgs(MouseButtons.None, 0, 50, 15, 0));
            var state = (ControlStateTracker)StaTest.GetField(expander, "_state")!;
            Assert.True(state.Hovered);
            StaTest.Invoke(expander, "OnMouseMove", new MouseEventArgs(MouseButtons.None, 0, 50, 150, 0));
            Assert.False(state.Hovered);

            // Body click must not toggle; header click must.
            StaTest.Invoke(expander, "OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, 50, 150, 0));
            Assert.True(expander.IsExpanded);
            StaTest.Invoke(expander, "OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, 50, 15, 0));
            Assert.False(expander.IsExpanded);

            var enter = new KeyEventArgs(Keys.Enter);
            StaTest.Invoke(expander, "OnKeyDown", enter);
            Assert.True(expander.IsExpanded);
            Assert.True(enter.Handled);
            Assert.True(enter.SuppressKeyPress);

            var space = new KeyEventArgs(Keys.Space);
            StaTest.Invoke(expander, "OnKeyDown", space);
            Assert.False(expander.IsExpanded);
            Assert.True(space.Handled);

            var other = new KeyEventArgs(Keys.A);
            StaTest.Invoke(expander, "OnKeyDown", other);
            Assert.False(expander.IsExpanded);
            Assert.False(other.Handled);
            Assert.Equal(3, changes);
        });
    }

    [Fact]
    public void OnPaint_RendersThemedStylesAndCustomPalette()
    {
        StaTest.Run(() =>
        {
            using var expander = new ModernExpander { Size = new Size(400, 200), Theme = ThemeMode.Dark };
            using var bitmap = new Bitmap(400, 200);

            Paint(expander, bitmap);
            Color darkPixel = bitmap.GetPixel(200, 150);
            Assert.Equal(Color.FromArgb(24, 24, 30), darkPixel);

            expander.Theme = ThemeMode.Light;
            Paint(expander, bitmap);
            Assert.Equal(Color.FromArgb(248, 250, 252), bitmap.GetPixel(200, 150));

            expander.Style = ExpanderStyle.Cyberpunk;
            Assert.Equal(0, expander.BorderRadius);
            expander.AnimationDuration = 50;
            Paint(expander, bitmap);
            Assert.Equal(Color.FromArgb(12, 12, 14), bitmap.GetPixel(200, 150));

            expander.Style = ExpanderStyle.Custom;
            expander.CustomBackColor = Color.FromArgb(10, 80, 40);
            expander.BorderRadius = 12;
            Paint(expander, bitmap);
            Assert.Equal(Color.FromArgb(10, 80, 40), bitmap.GetPixel(200, 150));

            foreach (ExpanderStyle style in Enum.GetValues(typeof(ExpanderStyle)))
            {
                expander.Style = style;
                Paint(expander, bitmap);
                Assert.NotEqual(Color.Empty, bitmap.GetPixel(200, 150));
            }
        });
    }

    [Fact]
    public void StyleChanges_UpdateBorderRadius_AndDisposeStopsTimerAndReleasesFonts()
    {
        StaTest.Run(() =>
        {
            using var expander = new ModernExpander { AnimationDuration = 100 };
            using var form = Host(expander);

            expander.Style = ExpanderStyle.SoftNeumorphic;
            Assert.Equal(10, expander.BorderRadius);
            expander.Style = ExpanderStyle.Cyberpunk;
            Assert.Equal(0, expander.BorderRadius);
            expander.Style = ExpanderStyle.FluentGlass;
            Assert.Equal(6, expander.BorderRadius);

            // Force cached fonts to be created.
            Paint(expander, new Bitmap(400, 200));
            var bold = (Font?)StaTest.GetField(expander, "_boldFont");
            var regular = (Font?)StaTest.GetField(expander, "_regFont");
            Assert.NotNull(bold);
            Assert.NotNull(regular);

            expander.IsExpanded = false;
            Assert.True(AnimationScheduler.IsAnimating(expander));
            expander.Dispose();
            Assert.False(AnimationScheduler.IsAnimating(expander));
            Assert.Null(StaTest.GetField(expander, "_boldFont"));
            Assert.Null(StaTest.GetField(expander, "_regFont"));
            form.Close();
        });
    }
}
