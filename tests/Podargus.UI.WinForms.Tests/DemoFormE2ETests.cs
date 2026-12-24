using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Podargus.UI.WinForms.ComboBox;
using Podargus.UI.WinForms.DataGridView;
using Podargus.UI.WinForms.ImageViewer;
using Podargus.UI.WinForms.TabControl;
using Xunit;
using WinForm.Client8._0;

namespace Podargus.UI.WinForms.Tests;

public class AllControlsDemoFormE2ETests
{
    [Fact]
    public void DemoForm_ShowsLoadsDataAndImage_PaintsEveryTab_AndRespondsToThemesAndResize()
    {
        StaTest.Run(() =>
        {
            using var form = new AllControlsDemoForm();
            form.Show();
            Application.DoEvents();

            var tabs = (ModernTabControl)StaTest.GetField(form, "_mainTabs")!;
            var grid = (ModernDataGridView)StaTest.GetField(form, "_grid")!;
            var viewer = (AdvancedImageViewer)StaTest.GetField(form, "_viewer")!;
            var themeCombo = (ModernComboBox)StaTest.GetField(form, "_cmbTheme")!;

            Assert.Equal(6, tabs.TabCount);
            StaTest.WaitUntil(() => !grid.IsLoading && grid.GetTotalRowCount() > 0, 8000);
            Assert.NotNull(viewer.Image);

            // Render every tab to a bitmap to exercise all paint paths.
            using var bmp = new Bitmap(Math.Max(1, form.Width), Math.Max(1, form.Height));
            for (int i = 0; i < tabs.TabCount; i++)
            {
                tabs.SelectedIndex = i;
                Application.DoEvents();
                form.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));
            }

            // Switch to Light theme and ensure global palette actually changes the form.
            Color darkBack = form.BackColor;
            themeCombo.SelectedIndex = 1;
            Application.DoEvents();
            Assert.NotEqual(darkBack, form.BackColor);
            Assert.True(form.BackColor.R > 200, $"Expected light background, got {form.BackColor}");

            // Narrow resize should shrink responsive rows instead of leaving 1140px fixed content.
            form.Size = new Size(form.MinimumSize.Width, form.MinimumSize.Height);
            Application.DoEvents();
            var root = form.Controls.OfType<Control>().SelectMany(c => c.Controls.OfType<Control>())
                .SelectMany(c => c.Controls.OfType<Control>()).OfType<FlowLayoutPanel>()
                .FirstOrDefault(p => p.Tag as string == "surface");
            if (root != null)
            {
                var wideRow = root.Controls.OfType<FlowLayoutPanel>().FirstOrDefault(c => !c.AutoSize && c.Width > 0);
                if (wideRow != null) Assert.True(wideRow.Width <= form.Width, $"Row width {wideRow.Width} exceeds form width {form.Width}");
            }

            // Open and close a dropdown in the demo form to verify popup lifecycle.
            var combo = ((Control)form).Controls.OfType<Control>().SelectMany(AllControls).OfType<ModernComboBox>().FirstOrDefault(c => c.Items.Count > 1);
            Assert.NotNull(combo);
            combo!.DroppedDown = true;
            StaTest.Pump(80);
            Assert.True(combo.DroppedDown);
            combo.DroppedDown = false;
            StaTest.Pump(50);
            Assert.False(combo.DroppedDown);

            form.Close();
        });
    }

    private static System.Collections.Generic.IEnumerable<Control> AllControls(Control parent)
    {
        foreach (Control child in parent.Controls)
        {
            yield return child;
            foreach (var nested in AllControls(child)) yield return nested;
        }
    }
}
