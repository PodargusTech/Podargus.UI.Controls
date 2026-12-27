using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Podargus.UI.WinForms.ComboBox;
using Podargus.UI.WinForms.DataGridView;
using Podargus.UI.WinForms.ImageViewer;
using Podargus.UI.WinForms.ModernDialogs;
using Podargus.UI.WinForms.ModernDialogs.Enums;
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

            Assert.Equal(7, tabs.TabCount);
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

    [Fact]
    public void DemoForm_ViewerSelectors_AndDialogOptionExplorers_ApplyOptionsToRealControls()
    {
        StaTest.Run(() =>
        {
            using var form = new AllControlsDemoForm();
            form.Show();
            Application.DoEvents();

            var tabs = (ModernTabControl)StaTest.GetField(form, "_mainTabs")!;
            var viewer = (AdvancedImageViewer)StaTest.GetField(form, "_viewer")!;
            var status = (Label)StaTest.GetField(form, "_dialogStatus")!;

            tabs.SelectedIndex = 4;
            Application.DoEvents();
            var styleCombo = FindControl<ModernComboBox>(form, "cmbViewerStyle")!;
            var themeCombo = FindControl<ModernComboBox>(form, "cmbViewerTheme")!;
            Assert.Contains("Plain", styleCombo.Items.Cast<object>().Select(o => o.ToString()));
            styleCombo.SelectedIndex = styleCombo.Items.IndexOf("Plain");
            themeCombo.SelectedIndex = themeCombo.Items.IndexOf("Light");
            Application.DoEvents();
            Assert.Equal(ViewerStyle.Plain, viewer.ControlStyle);
            Assert.Equal(Podargus.UI.WinForms.ImageViewer.ThemeMode.Light, viewer.ThemeMode);

            // Global selectors still resync the viewer's own selectors.
            var headerTheme = (ModernComboBox)StaTest.GetField(form, "_cmbTheme")!;
            headerTheme.SelectedIndex = 1;
            Application.DoEvents();
            Assert.Equal("DashboardPremium", styleCombo.SelectedItem?.ToString());

            tabs.SelectedIndex = 5;
            Application.DoEvents();
            var msgAuto = FindControl<CheckBox>(form, "msgOptionsAutoSize")!;
            var toastAuto = FindControl<CheckBox>(form, "toastOptionsAutoSize")!;
            var toastWrap = FindControl<CheckBox>(form, "toastOptionsWrapText")!;
            Assert.True(msgAuto.Checked);
            Assert.False(toastAuto.Checked);
            Assert.True(toastWrap.Checked);
            Assert.NotNull(FindControl<ModernComboBox>(form, "msgOptionsPlacement"));
            Assert.NotNull(FindControl<ModernComboBox>(form, "toastOptionsPlacement"));

            var toastPlacement = FindControl<ModernComboBox>(form, "toastOptionsPlacement")!;
            var toastBg = FindControl<ModernComboBox>(form, "toastOptionsBackground")!;
            toastPlacement.SelectedIndex = toastPlacement.Items.IndexOf("TopLeft");
            toastBg.SelectedIndex = toastBg.Items.IndexOf("Crimson");
            Click(FindButton(form, "Show Toast With Options"));
            Application.DoEvents();

            var toast = Application.OpenForms.Cast<Form>().LastOrDefault(f => f.GetType().Name == "ToasterForm");
            Assert.NotNull(toast);
            Assert.Equal(ModernToastPlacement.TopLeft, (ModernToastPlacement)toast!.GetType().GetProperty("Placement")!.GetValue(toast)!);
            Assert.Equal(Color.FromArgb(220, 55, 75), (Color)StaTest.GetField(toast, "_backColor")!);
            Assert.Contains("Placement=TopLeft", status.Text);
            foreach (var open in Application.OpenForms.Cast<Form>().Where(f => f.GetType().Name == "ToasterForm").ToList()) open.Close();
            StaTest.Pump(60);

            var msgPlacement = FindControl<ModernComboBox>(form, "msgOptionsPlacement")!;
            var msgBg = FindControl<ModernComboBox>(form, "msgOptionsBackground")!;
            FindControl<NumericUpDown>(form, "msgOptionsWidth")!.Value = 520;
            FindControl<NumericUpDown>(form, "msgOptionsLocationX")!.Value = 160;
            FindControl<NumericUpDown>(form, "msgOptionsLocationY")!.Value = 130;
            msgPlacement.SelectedIndex = msgPlacement.Items.IndexOf("Manual");
            msgBg.SelectedIndex = msgBg.Items.IndexOf("Deep Navy");

            Exception? failure = null;
            var timer = new System.Windows.Forms.Timer { Interval = 30 };
            timer.Tick += (_, _) =>
            {
                var dialog = Application.OpenForms.Cast<Form>().FirstOrDefault(f => f.GetType().Name == "MessageBoxForm");
                if (dialog == null) return;
                timer.Stop();
                try
                {
                    var options = (ModernMessageBoxOptions)StaTest.GetField(dialog, "_options")!;
                    Assert.Equal(Color.FromArgb(18, 26, 46), options.BackgroundColor!.Value);
                    Assert.Equal(520, options.Width!.Value);
                    Assert.Equal(ModernMessageBoxPlacement.Manual, options.Placement);
                    Assert.Equal(new Point(160, 130), dialog.Location);
                    Assert.Equal(520, dialog.Width);
                    Assert.Equal(Color.FromArgb(18, 26, 46), (Color)StaTest.GetField(dialog, "_backColor")!);
                }
                catch (Exception ex)
                {
                    failure = ex;
                }
                finally
                {
                    if (!dialog.IsDisposed)
                    {
                        try { StaTest.Invoke(dialog, "OnKeyDown", new KeyEventArgs(Keys.Escape)); }
                        catch (ObjectDisposedException) { }
                        if (!dialog.IsDisposed) dialog.Close();
                    }
                }
            };
            timer.Start();
            Click(FindButton(form, "Show MessageBox With Options"));
            timer.Dispose();
            if (failure != null) throw new Xunit.Sdk.XunitException($"{failure.Message} :: {failure}");
            Assert.Contains("Options MessageBox returned", status.Text);

            form.Close();
        });
    }

    private static T? FindControl<T>(Control root, string name) where T : Control
    {
        return AllControls(root).OfType<T>().FirstOrDefault(c => c.Name == name);
    }

    private static System.Windows.Forms.Button? FindButton(Control root, string text)
    {
        return AllControls(root).OfType<System.Windows.Forms.Button>().FirstOrDefault(b => b.Text == text);
    }

    private static void Click(System.Windows.Forms.Button? button)
    {
        Assert.NotNull(button);
        StaTest.Invoke(button!, "OnClick", EventArgs.Empty);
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
