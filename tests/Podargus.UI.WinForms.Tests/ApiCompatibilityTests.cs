using System.Collections.Generic;
using Podargus.UI.WinForms.ComboBox;
using Podargus.UI.WinForms.DataGridView;
using Podargus.UI.WinForms.DataGridView.Enums;
using Podargus.UI.WinForms.DataGridView.Models;
using Podargus.UI.WinForms.TrackBar;
using Xunit;

namespace Podargus.UI.WinForms.Tests;

public class ApiCompatibilityTests
{
    [Fact]
    public void TrackBar_NormalizedProperties_AndLegacyAliases_ShareState()
    {
        StaTest.Run(() =>
        {
            using var track = new ModernTrackBar { Minimum = 0, Maximum = 100, Value = 10 };
#pragma warning disable CS0618
            track.ShowConverSion = true;
            track.ConversionAbsVal = 20;
            track.ConversionDivFact = 4;
            track.IsRoundOfValue = true;
            Assert.True(track.ShowConversion);
            Assert.Equal(20, track.ConversionAbsValue);
            Assert.Equal(4, track.ConversionDivFactor);
            Assert.True(track.RoundValue);
            Assert.Equal(-2.5, track.ConverSionVal);
            Assert.Equal(-2.5, track.ConvertkPaToInt(10, 20, 4));
#pragma warning restore CS0618
            Assert.Equal(-2.5, track.ConversionValue);
            Assert.Equal(-2.5, track.ConvertKpaToInt(10, 20, 4));
        });
    }

    [Fact]
    public void Collections_ExposeReadOnlyViewsWithoutReplacingMutableApi()
    {
        StaTest.Run(() =>
        {
            using var combo = new ModernComboBox();
            combo.Items.Add("one");
            combo.Items.Add("two");
            Assert.Equal(2, combo.ItemsView.Count);
            Assert.Equal("one", combo.ItemsView[0]);
            Assert.False(combo.ItemsView is List<object>);
            Assert.Throws<System.NotSupportedException>(() => ((IList<object>)combo.ItemsView)[0] = "three");

            using var grid = new ModernDataGridView();
            grid.Columns = new List<ColumnInfo> { new ColumnInfo { Name = "A", Width = 100 } };
            grid.FormatRules.Add(new FormatRule { ColumnName = "A" });
            grid.Summaries.Add(new ColumnSummary { ColumnName = "A", SummaryType = SummaryType.Sum });
            grid.Bands.Add(new Band { Name = "Band1" });
            grid.Rows = new List<string[]> { new[] { "1" } };
            Assert.Single(grid.ColumnsView);
            Assert.Single(grid.FormatRulesView);
            Assert.Single(grid.SummariesView);
            Assert.Single(grid.BandsView);
            Assert.Single(grid.RowsView);
            Assert.False(grid.ColumnsView is List<ColumnInfo>);
            Assert.False(grid.RowsView is List<string[]>);
        });
    }
}
