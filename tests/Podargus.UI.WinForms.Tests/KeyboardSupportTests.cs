using System.Drawing;
using System.Windows.Forms;
using Podargus.UI.WinForms.Feedback;
using Podargus.UI.WinForms.Numeric;
using Podargus.UI.WinForms.Selection;
using Xunit;

namespace Podargus.UI.WinForms.Tests;

/// <summary>
/// Verifies keyboard operability of the Phase 5 expansion controls that expose
/// explicit <see cref="Control.OnKeyDown"/> handlers.
/// </summary>
/// <remarks>
/// <see cref="ModernCheckBox"/> and <see cref="ModernRadioButton"/> derive from the
/// WinForms <c>CheckBox</c>/<c>RadioButton</c> base classes, which already provide
/// built-in keyboard support (Space toggles/selects; arrow keys move within a radio
/// group). That behavior is message-driven and depends on the process-wide foreground
/// window, so it cannot be exercised deterministically in a unit test (see AGENTS.md
/// testing rules). It is covered by manual/demo verification instead. Adding explicit
/// key handlers to those controls would double-fire against the base activation path.
/// </remarks>
public class KeyboardSupportTests
{
    [Fact]
    public void ModernBanner_EscapeKey_RaisesDismissed()
    {
        StaTest.Run(() =>
        {
            using var banner = new ModernBanner { Size = new Size(300, 60) };
            int dismissed = 0;
            banner.Dismissed += (_, _) => dismissed++;

            // The banner is keyboard reachable so Escape can dismiss it.
            Assert.True(banner.TabStop);

            StaTest.Invoke(banner, "OnKeyDown", new KeyEventArgs(Keys.Escape));
            Assert.Equal(1, dismissed);

            // Other keys do not dismiss the banner.
            StaTest.Invoke(banner, "OnKeyDown", new KeyEventArgs(Keys.Enter));
            Assert.Equal(1, dismissed);

            // Disabled banners ignore keyboard dismissal.
            banner.Enabled = false;
            StaTest.Invoke(banner, "OnKeyDown", new KeyEventArgs(Keys.Escape));
            Assert.Equal(1, dismissed);
        });
    }

    [Fact]
    public void ModernNumericBox_EditorKeys_StepAndCommitValue()
    {
        StaTest.Run(() =>
        {
            using var numeric = new ModernNumericBox { Minimum = 0, Maximum = 10, Increment = 2, Value = 4 };

            // The editor receives focus automatically, so its key handler is the control's keyboard path.
            StaTest.Invoke(numeric, "Editor_KeyDown", null!, new KeyEventArgs(Keys.Up));
            Assert.Equal(6m, numeric.Value);

            StaTest.Invoke(numeric, "Editor_KeyDown", null!, new KeyEventArgs(Keys.Down));
            Assert.Equal(4m, numeric.Value);

            StaTest.Invoke(numeric, "Editor_KeyDown", null!, new KeyEventArgs(Keys.Down));
            Assert.Equal(2m, numeric.Value);

            // Clamping still applies through the keyboard path.
            StaTest.Invoke(numeric, "Editor_KeyDown", null!, new KeyEventArgs(Keys.Down));
            Assert.Equal(0m, numeric.Value);
            StaTest.Invoke(numeric, "Editor_KeyDown", null!, new KeyEventArgs(Keys.Down));
            Assert.Equal(0m, numeric.Value);
        });
    }
}
