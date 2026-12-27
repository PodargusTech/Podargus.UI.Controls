using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Podargus.UI.WinForms.Core.Accessibility;
using Podargus.UI.WinForms.Core.Animation;
using Podargus.UI.WinForms.Core.Design;
using Podargus.UI.WinForms.Core.Dpi;
using Podargus.UI.WinForms.Core.Interaction;
using Podargus.UI.WinForms.Core.Rendering;
using Podargus.UI.WinForms.Core.Theming;
using Podargus.UI.WinForms.Core.Validation;
using Xunit;

namespace Podargus.UI.WinForms.Tests;

public class CoreFoundationTests
{
    [Fact]
    public void ThemeTokenResolver_ResolvesEveryThemeAndStyleWithSemanticColors()
    {
        foreach (ThemeMode theme in Enum.GetValues(typeof(ThemeMode)))
        {
            foreach (DesignStyle style in Enum.GetValues(typeof(DesignStyle)))
            {
                var tokens = ThemeTokenResolver.Resolve(theme, style);
                var expectedStyle = style == DesignStyle.Custom
                    ? DesignStyle.DashboardPremium
                    : style == DesignStyle.CyberpunkIndustrial ? DesignStyle.Cyberpunk : style;

                Assert.Equal(theme, tokens.Theme);
                Assert.Equal(expectedStyle, tokens.Style);
                Assert.NotEqual(Color.Magenta, tokens.Primary);
                Assert.NotEqual(Color.Magenta, tokens.TextPrimary);
                Assert.NotEqual(Color.Magenta, tokens.ScrollbarThumb);
                Assert.NotEqual(Color.Empty, tokens.PanelBackground);
                Assert.NotEqual(Color.Empty, tokens.PanelHeaderHover);
                Assert.NotEqual(Color.Empty, tokens.PanelBorder);
                Assert.NotEqual(Color.Empty, tokens.OverlaySurface);
                Assert.NotNull(tokens.Navigation);
                Assert.NotEqual(Color.Empty, tokens.Navigation.HeaderBackground);
                Assert.NotNull(tokens.Progress);
                Assert.NotEqual(Color.Empty, tokens.Progress.TrackColor);
                Assert.NotEqual(Color.Empty, tokens.Progress.StartColor);
                Assert.NotEqual(Color.Empty, tokens.Progress.EndColor);
                Assert.NotEqual(Color.Empty, tokens.Progress.TextColor);
                Assert.True(tokens.CornerRadius >= 0);
                Assert.True(tokens.AnimationDurationMs > 0);
                Assert.Equal(tokens.UseGlow, style == DesignStyle.Cyberpunk || style == DesignStyle.CyberpunkIndustrial);
            }
        }
    }

    [Fact]
    public void ThemeTokenResolver_ResolvesAllSliderPalettes()
    {
        var special = ThemeTokenResolver.ResolveSlider(SliderTheme.PodargusSpecial);
        var dark = ThemeTokenResolver.ResolveSlider(SliderTheme.DarkMode);
        var light = ThemeTokenResolver.ResolveSlider(SliderTheme.LightMode);
        var neon = ThemeTokenResolver.ResolveSlider(SliderTheme.NeonBlue);
        var emerald = ThemeTokenResolver.ResolveSlider(SliderTheme.EmeraldGreen);

        Assert.Equal(Color.FromArgb(218, 37, 29), special.Start);
        Assert.Equal(Color.FromArgb(255, 87, 34), special.End);
        Assert.Equal(Color.White, dark.Text);
        Assert.Equal(Color.Black, light.Text);
        Assert.Equal(Color.FromArgb(0, 242, 254), neon.Border);
        Assert.Equal(Color.FromArgb(17, 153, 142), emerald.Border);
        Assert.Equal(5, new[] { special.Start, dark.Start, light.Start, neon.Start, emerald.Start }.Distinct().Count());
        Assert.Equal(System.Drawing.Drawing2D.LineCap.Flat, ThemeTokenResolver.Resolve(ThemeMode.Dark, DesignStyle.Cyberpunk).Progress.Cap);
        Assert.Equal(System.Drawing.Drawing2D.LineCap.Round, ThemeTokenResolver.Resolve(ThemeMode.Dark, DesignStyle.DashboardPremium).Progress.Cap);
    }

    [Fact]
    public void ThemeTokenResolver_ResolvesAllDataGridAndViewerTokenPalettes()
    {
        foreach (ThemeMode theme in Enum.GetValues(typeof(ThemeMode)))
        {
            foreach (DesignStyle style in new[]
            {
                DesignStyle.DashboardPremium,
                DesignStyle.FluentGlass,
                DesignStyle.MaterialFlat,
                DesignStyle.SoftNeumorphic,
                DesignStyle.Cyberpunk,
                DesignStyle.Custom,
                DesignStyle.CyberpunkIndustrial
            })
            {
                DataGridTokens grid = ThemeTokenResolver.ResolveDataGrid(theme, style);
                Assert.NotEqual(Color.Empty, grid.Background);
                Assert.NotEqual(Color.Empty, grid.Foreground);
                Assert.NotEqual(Color.Empty, grid.HeaderText);
                Assert.NotEqual(Color.Empty, grid.HeaderSeparator);
                Assert.NotEqual(Color.Empty, grid.Accent);
            }

            foreach (ViewerTokenStyle style in Enum.GetValues(typeof(ViewerTokenStyle)))
            {
                ViewerTokens viewer = ThemeTokenResolver.ResolveViewer(theme, style);
                Assert.NotEqual(Color.Empty, viewer.Canvas);
                Assert.NotEqual(Color.Empty, viewer.ViewportFace);
                Assert.NotEqual(Color.Empty, viewer.ViewportWell);
                Assert.NotEqual(Color.Empty, viewer.TextPrimary);
                Assert.NotEqual(Color.Empty, viewer.Accent);
                Assert.NotEqual(Color.Empty, viewer.HudBack);
                Assert.NotEqual(Color.Empty, viewer.FocusRing);
            }
        }

        Assert.Equal(Color.FromArgb(0, 120, 212), ThemeTokenResolver.ResolveDataGrid(ThemeMode.Light, DesignStyle.DashboardPremium).Accent);
        Assert.Equal(Color.FromArgb(0, 255, 204), ThemeTokenResolver.ResolveDataGrid(ThemeMode.Dark, DesignStyle.Cyberpunk).Accent);
        Assert.Equal(Color.FromArgb(0x0F, 0x12, 0x18), ThemeTokenResolver.ResolveViewer(ThemeMode.Dark, ViewerTokenStyle.DashboardPremium).Canvas);
        Assert.Equal(Color.FromArgb(0x12, 0x12, 0x12), ThemeTokenResolver.ResolveViewer(ThemeMode.Dark, ViewerTokenStyle.Plain).Canvas);
        Assert.Equal(Color.White.ToArgb(), ThemeTokenResolver.ResolveViewer(ThemeMode.Light, ViewerTokenStyle.Plain).Canvas.ToArgb());
        Assert.Same(ThemeTokenResolver.ResolveViewer(ThemeMode.Dark, ViewerTokenStyle.Cyberpunk), ThemeTokenResolver.ResolveViewer(ThemeMode.Dark, ViewerTokenStyle.Cyberpunk));
    }

    [Fact]
    public void ThemeTokenResolver_CachesTokensAndUsesDistinctStyleAccents()
    {
        var first = ThemeTokenResolver.Resolve(ThemeMode.Dark, DesignStyle.DashboardPremium);
        var second = ThemeTokenResolver.Resolve(ThemeMode.Dark, DesignStyle.DashboardPremium);
        var fluent = ThemeTokenResolver.Resolve(ThemeMode.Dark, DesignStyle.FluentGlass);
        var material = ThemeTokenResolver.Resolve(ThemeMode.Dark, DesignStyle.MaterialFlat);
        var soft = ThemeTokenResolver.Resolve(ThemeMode.Dark, DesignStyle.SoftNeumorphic);
        var cyber = ThemeTokenResolver.Resolve(ThemeMode.Dark, DesignStyle.Cyberpunk);
        var alias = ThemeTokenResolver.Resolve(ThemeMode.Dark, DesignStyle.CyberpunkIndustrial);
        var custom = ThemeTokenResolver.Resolve(ThemeMode.Dark, DesignStyle.Custom);

        Assert.Same(first, second);
        Assert.Equal(4, new[] { first.Primary, fluent.Primary, material.Primary, soft.Primary }.Distinct().Count());
        Assert.Equal(Color.FromArgb(0, 120, 212), first.Primary);
        Assert.Equal(Color.FromArgb(0, 180, 255), fluent.Primary);
        Assert.Equal(Color.FromArgb(98, 0, 238), material.Primary);
        Assert.Equal(Color.FromArgb(255, 87, 51), soft.Primary);
        Assert.Equal(Color.FromArgb(0, 255, 204), cyber.Primary);
        Assert.Same(cyber, alias);
        Assert.Same(first, custom);
        Assert.Equal(0, cyber.CornerRadius);
        Assert.Equal(10, soft.CornerRadius);
    }

    [Fact]
    public void ColorUtilities_BlendAlphaAndContrastAreDeterministic()
    {
        Assert.Equal(Color.FromArgb(255, 128, 128, 128), ColorUtilities.Blend(Color.Black, Color.White, 0.5f));
        Assert.Equal(Color.FromArgb(128, 10, 20, 30), ColorUtilities.WithAlpha(Color.FromArgb(10, 20, 30), 128));
        Assert.Equal(Color.White, ColorUtilities.GetContrastText(Color.Black));
        Assert.Equal(Color.FromArgb(16, 20, 28), ColorUtilities.GetContrastText(Color.White));
        Assert.True(ColorUtilities.GetContrastRatio(Color.Black, Color.White) > 20f);
        Assert.Equal(1f, ColorUtilities.GetContrastRatio(Color.Red, Color.Red), 3);
    }

    [Fact]
    public void GraphicsPathFactory_HandlesEmptyAndRoundedBounds()
    {
        using var empty = GraphicsPathFactory.CreateRoundedRectangle(new Rectangle(0, 0, 0, 0), 6);
        Assert.NotNull(empty);

        using var path = GraphicsPathFactory.CreateRoundedRectangle(new Rectangle(10, 20, 100, 40), 8);
        Assert.False(path.PointCount == 0);
        var bounds = path.GetBounds();
        Assert.InRange(bounds.X, 9.99f, 10.01f);
        Assert.InRange(bounds.Y, 19.99f, 20.01f);
        Assert.InRange(bounds.Width, 99.99f, 100.01f);
        Assert.InRange(bounds.Height, 39.99f, 40.01f);
    }

    [Fact]
    public void ControlStateTracker_RaisesEventsAndClearsPressedWhenDisabled()
    {
        using var tracker = new ControlStateTrackerForTest();
        var changes = 0;
        tracker.State.StateChanged += (_, _) => changes++;

        tracker.State.SetHovered(true);
        tracker.State.SetHovered(true);
        tracker.State.SetPressed(true);
        tracker.State.SetFocused(true);
        Assert.Equal(3, changes);

        tracker.State.SetEnabled(false);
        Assert.False(tracker.State.Pressed);
        Assert.False(tracker.State.IsEnabled);
        Assert.Equal(4, changes);

        tracker.State.SetHovered(false);
        tracker.State.SetFocused(false);
        tracker.State.ResetTransient();
        Assert.False(tracker.State.Hovered);
        Assert.False(tracker.State.Pressed);
    }

    [Fact]
    public void AnimationScheduler_InvokesImmediateUpdateAndCompletionForZeroDuration()
    {
        StaTest.Run(() =>
        {
            using var owner = new Control();
            float? updated = null;
            int completed = 0;
            AnimationScheduler.Animate(owner, new object(), 0f, 1f, TimeSpan.Zero, value => updated = value, () => completed++);
            Assert.Equal(1f, updated);
            Assert.Equal(1, completed);

            AnimationScheduler.Animate(owner, new object(), 1f, 1f, TimeSpan.FromSeconds(1), _ => { }, () => completed++);
            Assert.Equal(2, completed);
        });
    }

    [Fact]
    public void AnimationScheduler_CompletesRunningAnimationAndCancelsCleanly()
    {
        StaTest.Run(() =>
        {
            using var host = new Form { Size = new Size(200, 120) };
            using var owner = new Control { Size = new Size(40, 40) };
            host.Controls.Add(owner);
            host.Show();
            Application.DoEvents();

            var key = new object();
            float value = 0f;
            int completed = 0;
            AnimationScheduler.Animate(owner, key, 0f, 1f, TimeSpan.FromMilliseconds(30), v => value = v, () => completed++);
            StaTest.WaitUntil(() => completed == 1);
            Assert.Equal(1f, value);

            int cancelledCompleted = 0;
            AnimationScheduler.Animate(owner, new object(), 0f, 1f, TimeSpan.FromSeconds(5), _ => { }, () => cancelledCompleted++);
            AnimationScheduler.CancelAll(owner);
            StaTest.Pump(60);
            Assert.Equal(0, cancelledCompleted);

            Assert.Throws<ArgumentNullException>(() => AnimationScheduler.Animate(null!, new object(), 0, 1, TimeSpan.Zero, _ => { }));
            Assert.Throws<ArgumentNullException>(() => AnimationScheduler.Cancel(owner, null!));

            int ticks = 0;
            var tickerKey = new object();
            AnimationScheduler.StartTicker(owner, tickerKey, _ => ticks++);
            Assert.True(AnimationScheduler.IsAnimating(owner, tickerKey));
            StaTest.WaitUntil(() => ticks > 0);
            AnimationScheduler.StopTicker(owner, tickerKey);
            Assert.False(AnimationScheduler.IsAnimating(owner, tickerKey));
            int afterStop = ticks;
            StaTest.Pump(60);
            Assert.Equal(afterStop, ticks);
        });
    }

    [Fact]
    public void DpiHelper_UsesControlDeviceDpiAndRejectsNull()
    {
        StaTest.Run(() =>
        {
            using var control = new Control();
            float expectedScale = control.DeviceDpi > 0 ? control.DeviceDpi / 96f : 1f;
            Assert.Equal(expectedScale, DpiHelper.GetScale(control), 3);
            Assert.Equal((int)Math.Round(20 * expectedScale), DpiHelper.Scale(control, 20));
            Assert.Throws<ArgumentNullException>(() => DpiHelper.GetScale(null!));
        });
    }

    [Fact]
    public void ValidationModel_AndDesignTime_ExposeExpectedDefaults()
    {
        var message = new ValidationMessage("Name", "Required", ValidationState.Error);
        Assert.Equal("Name", message.PropertyName);
        Assert.Equal("Required", message.Message);
        Assert.Equal(ValidationState.Error, message.State);

        using var control = new Control();
        Assert.False(DesignTime.IsDesignMode(control));
        Assert.False(DesignTime.IsDesignMode(null!));

        var states = AccessibleStateHelper.GetCommonStates(enabled: true, focused: true, pressed: true);
        Assert.True(states.HasFlag(AccessibleStates.Focusable));
        Assert.True(states.HasFlag(AccessibleStates.Focused));
        Assert.True(states.HasFlag(AccessibleStates.Pressed));
        Assert.False(states.HasFlag(AccessibleStates.Unavailable));
        var disabled = AccessibleStateHelper.GetCommonStates(enabled: false, focused: false, pressed: false);
        Assert.True(disabled.HasFlag(AccessibleStates.Unavailable));
    }

    [Fact]
    public void CoreFolder_DoesNotReferenceControlNamespaces()
    {
        var sourceDir = GetSourceDirectory();
        var coreDir = Path.Combine(sourceDir, "src", "Podargus.UI.WinForms.Core");
        Assert.True(Directory.Exists(coreDir), $"Core directory not found: {coreDir}");

        var forbidden = new[]
        {
            "Podargus.UI.WinForms.Button",
            "Podargus.UI.WinForms.ComboBox",
            "Podargus.UI.WinForms.DataGridView",
            "Podargus.UI.WinForms.Expander",
            "Podargus.UI.WinForms.ImageViewer",
            "Podargus.UI.WinForms.ModernDialogs",
            "Podargus.UI.WinForms.ProgressRing",
            "Podargus.UI.WinForms.TabControl",
            "Podargus.UI.WinForms.TextBox",
            "Podargus.UI.WinForms.Toggle",
            "Podargus.UI.WinForms.TrackBar"
        };

        foreach (var file in Directory.GetFiles(coreDir, "*.cs", SearchOption.AllDirectories)
                     .Where(path => !path.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase)
                                    && !path.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase)))
        {
            var text = File.ReadAllText(file);
            foreach (var namespaceName in forbidden)
            {
                Assert.DoesNotContain(namespaceName, text, StringComparison.Ordinal);
            }
        }
    }

    private static string GetSourceDirectory([System.Runtime.CompilerServices.CallerFilePath] string sourceFile = "")
    {
        return Path.GetFullPath(Path.Combine(Path.GetDirectoryName(sourceFile)!, "..", ".."));
    }

    private sealed class ControlStateTrackerForTest : IDisposable
    {
        public ControlStateTracker State { get; } = new ControlStateTracker();

        public void Dispose()
        {
        }
    }
}
