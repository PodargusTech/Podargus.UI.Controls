using System;
using System.Drawing;
using System.Windows.Forms;
using Podargus.UI.WinForms.Core.Theming;
using Podargus.UI.WinForms.Numeric;
using Podargus.UI.WinForms.Selection;
using Podargus.UI.WinForms.Surfaces;
using Xunit;

namespace Podargus.UI.WinForms.Tests;

public class ExpansionWave1Tests
{
    [Fact]
    public void CheckBox_PaintsCheckedAndUncheckedStatesAndFollowsTheme()
    {
        StaTest.Run(() =>
        {
            using var checkBox = new ModernCheckBox { Size = new Size(160, 24), ThemeMode = ThemeMode.Light };
            checkBox.DrawToBitmap(new Bitmap(160, 24), new Rectangle(0, 0, 160, 24));

            Color uncheckedLight = CapturePixel(checkBox, 5, 5);
            checkBox.Checked = true;
            Color checkedLight = CapturePixel(checkBox, 5, 5);

            Assert.NotEqual(uncheckedLight, checkedLight);
            Assert.Equal(ThemeTokenResolver.Resolve(ThemeMode.Light, DesignStyle.DashboardPremium).Primary, checkedLight);

            checkBox.ThemeMode = ThemeMode.Dark;
            Color checkedDark = CapturePixel(checkBox, 5, 5);
            Assert.Equal(ThemeTokenResolver.Resolve(ThemeMode.Dark, DesignStyle.DashboardPremium).Primary, checkedDark);
        });
    }

    [Fact]
    public void CheckBox_ExposesStandardCheckedAndIndeterminateBehavior()
    {
        StaTest.Run(() =>
        {
            using var checkBox = new ModernCheckBox();
            int changed = 0;
            int stateChanged = 0;
            checkBox.CheckedChanged += (_, _) => changed++;
            checkBox.CheckStateChanged += (_, _) => stateChanged++;

            checkBox.Checked = true;
            Assert.True(checkBox.Checked);
            Assert.Equal(1, changed);

            checkBox.ThreeState = true;
            checkBox.CheckState = CheckState.Indeterminate;
            Assert.Equal(CheckState.Indeterminate, checkBox.CheckState);
            Assert.True(changed >= 1);
            Assert.True(stateChanged >= 2);

            using var bitmap = new Bitmap(160, 24);
            checkBox.DrawToBitmap(bitmap, new Rectangle(0, 0, 160, 24));
        });
    }

    [Fact]
    public void RadioButton_PaintsSelectedAndUnselectedStates()
    {
        StaTest.Run(() =>
        {
            using var radio = new ModernRadioButton { Size = new Size(160, 24), ThemeMode = ThemeMode.Light };
            Color unselected = CapturePixel(radio, 11, 12);
            radio.Checked = true;
            Color selectedLight = CapturePixel(radio, 11, 11);
            Color lightBackground = CapturePixel(radio, 6, 12);
            radio.ThemeMode = ThemeMode.Dark;
            Color selectedDark = CapturePixel(radio, 11, 11);
            Color darkBackground = CapturePixel(radio, 6, 12);
            DesignTokens lightTokens = ThemeTokenResolver.Resolve(ThemeMode.Light, DesignStyle.DashboardPremium);
            DesignTokens darkTokens = ThemeTokenResolver.Resolve(ThemeMode.Dark, DesignStyle.DashboardPremium);

            Assert.NotEqual(unselected, selectedLight);
            Assert.Equal(lightTokens.Primary, selectedLight);
            Assert.Equal(darkTokens.Primary, selectedDark);
            Assert.Equal(lightTokens.Surface, lightBackground);
            Assert.Equal(darkTokens.Surface, darkBackground);
        });
    }

    [Fact]
    public void TokenControls_ResolveLocalAmbientAndGlobalThemePrecedence()
    {
        StaTest.Run(() =>
        {
            var manager = Podargus.UI.WinForms.Theming.ThemeManager.Instance;
            var previous = manager.CurrentMode;
            try
            {
                manager.CurrentMode = Podargus.UI.WinForms.Theming.ThemeMode.Light;
                using var card = new ModernCard { ThemeMode = ThemeMode.Dark, DesignStyle = DesignStyle.Cyberpunk };
                using var badge = new ModernBadge();
                using var checkBox = new ModernCheckBox();
                using var radio = new ModernRadioButton();
                using var numeric = new ModernNumericBox();
                using var surface = new ModernSurfacePanel();
                card.Controls.Add(badge);
                card.Controls.Add(checkBox);
                card.Controls.Add(radio);
                card.Controls.Add(numeric);
                card.Controls.Add(surface);

                Assert.Equal(ThemeMode.Dark, badge.EffectiveThemeMode);
                Assert.Equal(DesignStyle.Cyberpunk, badge.EffectiveDesignStyle);
                Assert.Equal(ThemeMode.Dark, checkBox.EffectiveThemeMode);
                Assert.Equal(ThemeMode.Dark, radio.EffectiveThemeMode);
                Assert.Equal(ThemeMode.Dark, numeric.EffectiveThemeMode);
                Assert.Equal(ThemeMode.Dark, surface.EffectiveThemeMode);
                Assert.Equal(ThemeTokenResolver.Resolve(ThemeMode.Dark, DesignStyle.Cyberpunk).Surface, badge.ResolveTokens().Surface);

                badge.ThemeMode = ThemeMode.Light;
                badge.DesignStyle = DesignStyle.MaterialFlat;
                Assert.Equal(ThemeMode.Light, badge.EffectiveThemeMode);
                Assert.Equal(DesignStyle.MaterialFlat, badge.EffectiveDesignStyle);
                Assert.Equal(ThemeTokenResolver.Resolve(ThemeMode.Light, DesignStyle.MaterialFlat).Surface, badge.ResolveTokens().Surface);

                manager.CurrentMode = Podargus.UI.WinForms.Theming.ThemeMode.Dark;
                using var globalBadge = new ModernBadge();
                Assert.Equal(ThemeMode.Dark, globalBadge.EffectiveThemeMode);
                Assert.Equal(DesignStyle.DashboardPremium, globalBadge.EffectiveDesignStyle);

                globalBadge.ThemeMode = ThemeMode.Light;
                Assert.Equal(ThemeMode.Light, globalBadge.EffectiveThemeMode);
            }
            finally
            {
                manager.CurrentMode = previous;
            }
        });
    }

    [Fact]
    public void SurfacePanel_AndCard_PaintTokensAndExposeCardProperties()
    {
        StaTest.Run(() =>
        {
            using var panel = new ModernSurfacePanel
            {
                Size = new Size(120, 70),
                ThemeMode = ThemeMode.Light,
                ShowBorder = false
            };
            Color lightSurface = CapturePixel(panel, 60, 35);
            Assert.Equal(ThemeTokenResolver.Resolve(ThemeMode.Light, DesignStyle.DashboardPremium).Surface, lightSurface);

            panel.ThemeMode = ThemeMode.Dark;
            Color darkSurface = CapturePixel(panel, 60, 35);
            Assert.Equal(ThemeTokenResolver.Resolve(ThemeMode.Dark, DesignStyle.DashboardPremium).Surface, darkSurface);

            using var card = new ModernCard();
            Assert.Equal(SurfaceElevation.Raised, card.Elevation);
            Assert.True(card.ShowHeader);
            Assert.Equal(58, card.HeaderHeight);
            Assert.True(card.ShowHeaderSeparator);
            card.Title = "Revenue";
            card.Subtitle = "Last 30 days";
            card.HeaderHeight = 10;
            Assert.Equal(24, card.HeaderHeight);
            card.HeaderHeight = 64;
            card.ShowHeader = false;
            card.ShowHeaderSeparator = false;
            Assert.False(card.ShowHeader);
            Assert.False(card.ShowHeaderSeparator);
            Assert.Equal("Revenue", card.Title);
            Assert.Equal("Last 30 days", card.Subtitle);
            card.Size = new Size(200, 120);
            using var bitmap = new Bitmap(200, 120);
            card.DrawToBitmap(bitmap, new Rectangle(0, 0, 200, 120));
        });
    }

    [Fact]
    public void Badge_RendersSemanticVariantsAndDisabledState()
    {
        StaTest.Run(() =>
        {
            using var badge = new ModernBadge
            {
                Size = new Size(80, 24),
                ThemeMode = ThemeMode.Light,
                Variant = BadgeVariant.Primary
            };
            DesignTokens tokens = ThemeTokenResolver.Resolve(ThemeMode.Light, DesignStyle.DashboardPremium);
            Assert.Equal(tokens.Primary, CapturePixel(badge, 40, 12));

            badge.Variant = BadgeVariant.Success;
            Assert.Equal(tokens.Success, CapturePixel(badge, 40, 12));

            badge.Variant = BadgeVariant.Neutral;
            Assert.Equal(tokens.BackgroundTertiary, CapturePixel(badge, 40, 12));

            badge.Enabled = false;
            Assert.Equal(tokens.SurfaceDisabled, CapturePixel(badge, 40, 12));

            badge.Enabled = true;
            badge.Text = "Active";
            Size preferred = badge.GetPreferredSize(Size.Empty);
            Assert.True(preferred.Width > 24);
            Assert.True(preferred.Height >= 24);
        });
    }

    [Fact]
    public void NumericBox_ClampsStepsAndRaisesValueChangedOnlyForRealChanges()
    {
        StaTest.Run(() =>
        {
            using var numeric = new ModernNumericBox();
            int changes = 0;
            numeric.ValueChanged += (_, _) => changes++;

            Assert.Equal(0m, numeric.Value);
            Assert.Equal(0m, numeric.Minimum);
            Assert.Equal(100m, numeric.Maximum);
            Assert.Equal(1m, numeric.Increment);
            Assert.Equal(0, numeric.DecimalPlaces);

            numeric.Value = 150m;
            Assert.Equal(100m, numeric.Value);
            Assert.Equal(1, changes);

            numeric.Value = 150m;
            Assert.Equal(1, changes);

            numeric.Value = -10m;
            Assert.Equal(0m, numeric.Value);
            Assert.Equal(2, changes);

            numeric.Value = 10m;
            Assert.Equal(3, changes);
            numeric.Increment = 0m;
            Assert.Equal(1m, numeric.Increment);
            numeric.Increment = 2.5m;
            numeric.StepForTest(1);
            Assert.Equal(12.5m, numeric.Value);
            numeric.StepForTest(-1);
            Assert.Equal(10m, numeric.Value);

            numeric.DecimalPlaces = 99;
            Assert.Equal(6, numeric.DecimalPlaces);
            numeric.DecimalPlaces = -5;
            Assert.Equal(0, numeric.DecimalPlaces);

            numeric.Minimum = 20m;
            Assert.Equal(20m, numeric.Value);
            numeric.Maximum = 10m;
            Assert.Equal(10m, numeric.Maximum);
            Assert.Equal(10m, numeric.Minimum);
            Assert.Equal(10m, numeric.Value);
        });
    }

    [Fact]
    public void NumericBox_FormatsEditorTextAndHonorsReadOnlyAndButtons()
    {
        StaTest.Run(() =>
        {
            using var numeric = new ModernNumericBox
            {
                ThemeMode = ThemeMode.Dark,
                DecimalPlaces = 2,
                Size = new Size(140, 32)
            };
            numeric.Value = 12.344m;
            Assert.Equal(12.344m, numeric.Value);
            Assert.Equal("12.34", numeric.EditorText());

            numeric.SetEditorText("42.5");
            numeric.CommitEditorForTest();
            Assert.Equal(42.5m, numeric.Value);
            Assert.Equal("42.50", numeric.EditorText());

            numeric.SetEditorText("not a number");
            numeric.CommitEditorForTest();
            Assert.Equal(42.5m, numeric.Value);
            Assert.Equal("42.50", numeric.EditorText());

            numeric.Value = 0m;
            numeric.ClickButtonForTest(up: true);
            Assert.Equal(1m, numeric.Value);
            numeric.ClickButtonForTest(up: false);
            Assert.Equal(0m, numeric.Value);

            numeric.WheelForTest(120);
            Assert.Equal(1m, numeric.Value);
            numeric.WheelForTest(-120);
            Assert.Equal(0m, numeric.Value);

            numeric.ReadOnly = true;
            numeric.Value = 5m;
            numeric.StepForTest(1);
            numeric.ClickButtonForTest(up: true);
            numeric.WheelForTest(120);
            Assert.Equal(5m, numeric.Value);

            numeric.ReadOnly = false;
            numeric.Enabled = false;
            numeric.StepForTest(1);
            Assert.Equal(5m, numeric.Value);
        });
    }

    private static Color CapturePixel(Control control, int x, int y)
    {
        using var bitmap = new Bitmap(control.Width, control.Height);
        control.DrawToBitmap(bitmap, new Rectangle(0, 0, control.Width, control.Height));
        return bitmap.GetPixel(x, y);
    }
}

internal static class Wave1ControlTestExtensions
{
    public static void StepForTest(this ModernNumericBox numeric, int direction)
    {
        StaTest.Invoke(numeric, "Step", direction);
    }

    public static string EditorText(this ModernNumericBox numeric)
    {
        var editor = (System.Windows.Forms.TextBox)StaTest.GetField(numeric, "_editor")!;
        return editor.Text;
    }

    public static void SetEditorText(this ModernNumericBox numeric, string text)
    {
        var editor = (System.Windows.Forms.TextBox)StaTest.GetField(numeric, "_editor")!;
        editor.Text = text;
        editor.Modified = true;
    }

    public static void CommitEditorForTest(this ModernNumericBox numeric)
    {
        StaTest.Invoke(numeric, "CommitEditorText");
    }

    public static void ClickButtonForTest(this ModernNumericBox numeric, bool up)
    {
        int x = numeric.Width - 10;
        int y = up ? 8 : numeric.Height - 8;
        StaTest.Invoke(numeric, "OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, x, y, 0));
    }

    public static void WheelForTest(this ModernNumericBox numeric, int delta)
    {
        StaTest.Invoke(numeric, "OnMouseWheel", new MouseEventArgs(MouseButtons.None, 0, 10, 10, delta));
    }
}
