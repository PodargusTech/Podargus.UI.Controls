using System.Windows.Forms;
using Podargus.UI.WinForms.Actions;
using Podargus.UI.WinForms.Calendar;
using Podargus.UI.WinForms.Feedback;
using Podargus.UI.WinForms.ImageCarousel;
using Podargus.UI.WinForms.Lists;
using Podargus.UI.WinForms.Navigation;
using Podargus.UI.WinForms.Pickers;
using Podargus.UI.WinForms.TrackBar;
using Xunit;

namespace Podargus.UI.WinForms.Tests;

/// <summary>
/// Verifies that interactive controls claim the navigation/activation keys they handle
/// via <see cref="Control.IsInputKey"/>, so WinForms delivers those keys to OnKeyDown
/// instead of filtering them out for focus management. IsInputKey is a pure method, so
/// these tests are deterministic (no foreground window or message pump required).
/// </summary>
public class IsInputKeyClaimTests
{
    private static readonly Keys[] NavigationKeys =
    {
        Keys.Up, Keys.Down, Keys.Left, Keys.Right, Keys.Home, Keys.End, Keys.PageUp, Keys.PageDown
    };

    [Fact]
    public void ListControls_ClaimNavigationKeys()
    {
        StaTest.Run(() =>
        {
            using var listBox = new ModernListBox();
            using var listView = new ModernListView();
            using var treeView = new ModernTreeView();
            using var sidebar = new ModernSidebar();
            using var pagination = new ModernPagination();
            using var calendar = new ModernCalendar();
            using var rangeSlider = new ModernRangeSlider();

            AssertClaimsNavigation(listBox);
            AssertClaimsNavigation(listView);
            AssertClaimsNavigation(treeView);
            AssertClaimsNavigation(sidebar);
            AssertClaimsNavigation(pagination);
            AssertClaimsNavigation(calendar);
            AssertClaimsNavigation(rangeSlider);
        });
    }

    [Fact]
    public void ImageCarousel_ClaimsNavigationKeys()
    {
        StaTest.Run(() =>
        {
            using var carousel = new ModernImageCarousel();
            AssertClaimsNavigation(carousel);
        });
    }

    [Fact]
    public void MenuAndBreadcrumb_ClaimNavigationAndActivationKeys()
    {
        StaTest.Run(() =>
        {
            using var menu = new ModernMenu();
            using var breadcrumb = new ModernBreadcrumb();
            AssertClaimsNavigation(menu);
            AssertClaimsNavigation(breadcrumb);
            Assert.True(Claims(menu, Keys.Enter));
            Assert.True(Claims(menu, Keys.Space));
            Assert.True(Claims(breadcrumb, Keys.Enter));
            Assert.True(Claims(breadcrumb, Keys.Space));
        });
    }

    [Fact]
    public void TreeView_AndCalendar_ClaimActivationKeys()
    {
        StaTest.Run(() =>
        {
            using var treeView = new ModernTreeView();
            using var calendar = new ModernCalendar();
            Assert.True(Claims(treeView, Keys.Enter));
            Assert.True(Claims(treeView, Keys.Space));
            Assert.True(Claims(calendar, Keys.Enter));
            Assert.True(Claims(calendar, Keys.Space));
        });
    }

    [Fact]
    public void ListView_ClaimsSpaceForCheckBoxToggling()
    {
        StaTest.Run(() =>
        {
            using var listView = new ModernListView();
            Assert.True(Claims(listView, Keys.Space));
        });
    }

    [Fact]
    public void Expander_ClaimsActivationKeys()
    {
        StaTest.Run(() =>
        {
            using var expander = new Podargus.UI.WinForms.Expander.ModernExpander();
            Assert.True(Claims(expander, Keys.Enter));
            Assert.True(Claims(expander, Keys.Space));
        });
    }

    [Fact]
    public void Pickers_ClaimOpenAndToggleKeys()
    {
        StaTest.Run(() =>
        {
            using var colorPicker = new ModernColorPicker();
            using var timePicker = new ModernTimePicker();
            using var dropDown = new ModernDropDownButton();
            using var datePicker = new ModernDatePicker();

            foreach (Control picker in new Control[] { colorPicker, timePicker, dropDown, datePicker })
            {
                Assert.True(Claims(picker, Keys.F4), picker.GetType().Name + " should claim F4");
                Assert.True(Claims(picker, Keys.Down), picker.GetType().Name + " should claim Down (Alt+Down)");
                Assert.True(Claims(picker, Keys.Enter), picker.GetType().Name + " should claim Enter");
                Assert.True(Claims(picker, Keys.Space), picker.GetType().Name + " should claim Space");
            }
        });
    }

    [Fact]
    public void Banner_ClaimsEscape()
    {
        StaTest.Run(() =>
        {
            using var banner = new ModernBanner();
            Assert.True(Claims(banner, Keys.Escape));
        });
    }

    private static bool Claims(Control control, Keys key)
    {
        return StaTest.Invoke<bool>(control, "IsInputKey", key);
    }

    private static void AssertClaimsNavigation(Control control)
    {
        foreach (Keys key in NavigationKeys)
        {
            Assert.True(Claims(control, key), $"{control.GetType().Name} should claim {key}");
        }
    }
}
