using System.ComponentModel;
using System.Drawing;
using Xunit;

using ButtonThemeMode = Podargus.UI.WinForms.Button.Enums.ThemeMode;
using ButtonAppearanceStyle = Podargus.UI.WinForms.Button.Enums.ButtonAppearanceStyle;
using ButtonDesignStyle = Podargus.UI.WinForms.Button.Enums.ButtonDesignStyle;
using ToggleThemeMode = Podargus.UI.WinForms.Toggle.Enums.ThemeMode;
using ToggleStyle = Podargus.UI.WinForms.Toggle.Enums.ToggleStyle;
using ProgressThemeMode = Podargus.UI.WinForms.ProgressRing.Enums.ThemeMode;
using ProgressStyle = Podargus.UI.WinForms.ProgressRing.Enums.ProgressStyle;
using TextBoxThemeMode = Podargus.UI.WinForms.TextBox.Enums.ThemeMode;
using TextBoxStyle = Podargus.UI.WinForms.TextBox.Enums.TextBoxStyle;
using TabThemeMode = Podargus.UI.WinForms.TabControl.Enums.ThemeMode;
using TabDesignStyle = Podargus.UI.WinForms.TabControl.Enums.TabDesignStyle;
using TabLayoutStyle = Podargus.UI.WinForms.TabControl.Enums.TabLayoutStyle;
using GridThemeMode = Podargus.UI.WinForms.DataGridView.Enums.ThemeMode;
using GridStyle = Podargus.UI.WinForms.DataGridView.Enums.DataGridStyle;
using ColumnType = Podargus.UI.WinForms.DataGridView.Enums.ColumnType;
using TrackThemeMode = Podargus.UI.WinForms.TrackBar.Enums.ThemeMode;

namespace Podargus.UI.WinForms.Tests;

/// <summary>
/// Basic instantiation and property tests for all controls
/// </summary>
public class ControlInstantiationTests
{
    [Fact]
    public void ModernButton_CanInstantiate_And_SetProperties()
    {
        using var btn = new Podargus.UI.WinForms.Button.ModernButton
        {
            Text = "Test Button",
            Theme = ButtonThemeMode.Dark,
            Style = ButtonAppearanceStyle.Standard,
            ColorStyle = ButtonDesignStyle.DashboardPremium,
            IsPrimary = true,
            BorderRadius = 8,
            BorderWidth = 2,
            Size = new Size(120, 40)
        };

        Assert.Equal("Test Button", btn.Text);
        Assert.Equal(ButtonThemeMode.Dark, btn.Theme);
        Assert.Equal(ButtonAppearanceStyle.Standard, btn.Style);
        Assert.Equal(ButtonDesignStyle.DashboardPremium, btn.ColorStyle);
        Assert.True(btn.IsPrimary);
        Assert.Equal(8, btn.BorderRadius);
        Assert.Equal(2, btn.BorderWidth);
    }

    [Fact]
    public void ModernToggle_CanInstantiate_And_SetProperties()
    {
        using var toggle = new Podargus.UI.WinForms.Toggle.ModernToggle
        {
            Theme = ToggleThemeMode.Light,
            Style = ToggleStyle.DashboardPremium,
            Checked = true,
            Size = new Size(70, 34)
        };

        Assert.Equal(ToggleThemeMode.Light, toggle.Theme);
        Assert.Equal(ToggleStyle.DashboardPremium, toggle.Style);
        Assert.True(toggle.Checked);
    }

    [Fact]
    public void ModernProgressRing_CanInstantiate_And_SetProperties()
    {
        using var ring = new Podargus.UI.WinForms.ProgressRing.ModernProgressRing
        {
            ThemeMode = ProgressThemeMode.Dark,
            ControlStyle = ProgressStyle.DashboardPremium,
            Animated = false,
            Value = 75,
            Size = new Size(64, 64)
        };

        Assert.Equal(ProgressThemeMode.Dark, ring.ThemeMode);
        Assert.Equal(ProgressStyle.DashboardPremium, ring.ControlStyle);
        Assert.Equal(75, ring.Value);
    }

    [Fact]
    public void ModernTextBox_CanInstantiate_And_SetProperties()
    {
        using var tb = new Podargus.UI.WinForms.TextBox.ModernTextBox
        {
            Theme = TextBoxThemeMode.Light,
            Style = TextBoxStyle.DashboardPremium,
            Size = new Size(200, 40),
            PlaceholderText = "Enter text..."
        };

        Assert.Equal(TextBoxThemeMode.Light, tb.Theme);
        Assert.Equal(TextBoxStyle.DashboardPremium, tb.Style);
        Assert.Equal("Enter text...", tb.PlaceholderText);
    }

    [Fact]
    public void ModernTabControl_CanInstantiate_And_SetProperties()
    {
        using var tab = new Podargus.UI.WinForms.TabControl.ModernTabControl
        {
            Theme = TabThemeMode.Light,
            Style = TabDesignStyle.DashboardPremium,
            LayoutStyle = TabLayoutStyle.TopUnderline,
            Size = new Size(400, 300),
            ItemSize = new Size(100, 36)
        };
        tab.TabPages.Add("Tab 1");
        tab.TabPages.Add("Tab 2");

        Assert.Equal(TabThemeMode.Light, tab.Theme);
        Assert.Equal(TabDesignStyle.DashboardPremium, tab.Style);
        Assert.Equal(TabLayoutStyle.TopUnderline, tab.LayoutStyle);
        Assert.Equal(2, tab.TabPages.Count);
    }

    [Fact]
    public void ModernTrackBar_CanInstantiate_And_SetProperties()
    {
        using var track = new Podargus.UI.WinForms.TrackBar.ModernTrackBar
        {
            Theme = TrackThemeMode.LightMode,
            Minimum = 0,
            Maximum = 100,
            Value = 50,
            Size = new Size(300, 60)
        };

        Assert.Equal(TrackThemeMode.LightMode, track.Theme);
        Assert.Equal(0, track.Minimum);
        Assert.Equal(100, track.Maximum);
        Assert.Equal(50, track.Value);
    }

    [Fact]
    public void ModernDataGridView_CanInstantiate_And_SetProperties()
    {
        using var grid = new Podargus.UI.WinForms.DataGridView.ModernDataGridView
        {
            Theme = GridThemeMode.Light,
            Style = GridStyle.DashboardPremium,
            Size = new Size(600, 400)
        };
        grid.Columns.Add(new Podargus.UI.WinForms.DataGridView.Models.ColumnInfo { Name = "ID", Width = 60, ColType = ColumnType.Text });
        grid.Columns.Add(new Podargus.UI.WinForms.DataGridView.Models.ColumnInfo { Name = "Name", Width = 200, ColType = ColumnType.Text });
        grid.Columns.Add(new Podargus.UI.WinForms.DataGridView.Models.ColumnInfo { Name = "Value", Width = 100, ColType = ColumnType.Text });

        Assert.Equal(GridThemeMode.Light, grid.Theme);
        Assert.Equal(GridStyle.DashboardPremium, grid.Style);
        Assert.Equal(3, grid.Columns.Count);
    }
}

/// <summary>
/// Property round-trip tests - verify Designer serialization works correctly
/// </summary>
public class PropertyRoundTripTests
{
    [Fact]
    public void ModernButton_Properties_RoundTrip()
    {
        using var btn = new Podargus.UI.WinForms.Button.ModernButton
        {
            Text = "Test",
            Theme = ButtonThemeMode.Dark,
            Style = ButtonAppearanceStyle.Standard,
            ColorStyle = ButtonDesignStyle.FluentGlass,
            IsPrimary = true,
            BorderRadius = 8,
            BorderWidth = 2,
            Size = new Size(150, 44)
        };

        var props = TypeDescriptor.GetProperties(btn);
        Assert.NotNull(props["Text"]?.GetValue(btn));
        Assert.Equal("Test", props["Text"]?.GetValue(btn));
        Assert.Equal(ButtonThemeMode.Dark, props["Theme"]?.GetValue(btn));
        Assert.Equal(ButtonAppearanceStyle.Standard, props["Style"]?.GetValue(btn));
        Assert.Equal(ButtonDesignStyle.FluentGlass, props["ColorStyle"]?.GetValue(btn));
        Assert.True((bool?)props["IsPrimary"]?.GetValue(btn));
        Assert.Equal(8, Convert.ToInt32(props["BorderRadius"]?.GetValue(btn)));
        Assert.Equal(2f, Convert.ToSingle(props["BorderWidth"]?.GetValue(btn)));
    }

    [Fact]
    public void ModernToggle_Properties_RoundTrip()
    {
        using var toggle = new Podargus.UI.WinForms.Toggle.ModernToggle
        {
            Theme = ToggleThemeMode.Light,
            Style = ToggleStyle.DashboardPremium,
            Checked = true,
            Size = new Size(70, 34)
        };

        var props = TypeDescriptor.GetProperties(toggle);
        Assert.Equal(ToggleThemeMode.Light, props["Theme"]?.GetValue(toggle));
        Assert.Equal(ToggleStyle.DashboardPremium, props["Style"]?.GetValue(toggle));
        Assert.True((bool?)props["Checked"]?.GetValue(toggle));
    }

    [Fact]
    public void ModernProgressRing_Properties_RoundTrip()
    {
        using var ring = new Podargus.UI.WinForms.ProgressRing.ModernProgressRing
        {
            ThemeMode = ProgressThemeMode.Dark,
            ControlStyle = ProgressStyle.DashboardPremium,
            Animated = false,
            Value = 75,
            Size = new Size(64, 64)
        };

        var props = TypeDescriptor.GetProperties(ring);
        Assert.Equal(ProgressThemeMode.Dark, props["ThemeMode"]?.GetValue(ring));
        Assert.Equal(ProgressStyle.DashboardPremium, props["ControlStyle"]?.GetValue(ring));
        Assert.Equal(75.0, props["Value"]?.GetValue(ring));
    }
}

/// <summary>
/// Theme/Style combination tests - verify all combinations can be set
/// </summary>
public class ThemeStyleCombinationTests
{
    [Theory]
    [InlineData(ButtonThemeMode.Light, ButtonAppearanceStyle.Standard, ButtonDesignStyle.DashboardPremium)]
    [InlineData(ButtonThemeMode.Light, ButtonAppearanceStyle.Pill, ButtonDesignStyle.FluentGlass)]
    [InlineData(ButtonThemeMode.Light, ButtonAppearanceStyle.Leaf, ButtonDesignStyle.MaterialFlat)]
    [InlineData(ButtonThemeMode.Light, ButtonAppearanceStyle.CutCorners, ButtonDesignStyle.SoftNeumorphic)]
    [InlineData(ButtonThemeMode.Light, ButtonAppearanceStyle.Hexagon, ButtonDesignStyle.Cyberpunk)]
    [InlineData(ButtonThemeMode.Dark, ButtonAppearanceStyle.Standard, ButtonDesignStyle.DashboardPremium)]
    [InlineData(ButtonThemeMode.Dark, ButtonAppearanceStyle.Pill, ButtonDesignStyle.FluentGlass)]
    [InlineData(ButtonThemeMode.Dark, ButtonAppearanceStyle.Leaf, ButtonDesignStyle.MaterialFlat)]
    [InlineData(ButtonThemeMode.Dark, ButtonAppearanceStyle.CutCorners, ButtonDesignStyle.SoftNeumorphic)]
    [InlineData(ButtonThemeMode.Dark, ButtonAppearanceStyle.Hexagon, ButtonDesignStyle.Cyberpunk)]
    public void ModernButton_AllThemeStyleCombinations_CanSet(ButtonThemeMode theme, ButtonAppearanceStyle style, ButtonDesignStyle colorStyle)
    {
        using var btn = new Podargus.UI.WinForms.Button.ModernButton
        {
            Text = "Combo Test",
            Theme = theme,
            Style = style,
            ColorStyle = colorStyle,
            Size = new Size(130, 42)
        };

        Assert.Equal(theme, btn.Theme);
        Assert.Equal(style, btn.Style);
        Assert.Equal(colorStyle, btn.ColorStyle);
    }
}
