using System.ComponentModel;
using System.Windows.Forms;

namespace Podargus.UI.WinForms.Core.Design;

/// <summary>
/// Reliable design-time detection for controls hosted in Visual Studio and the designer.
/// </summary>
public static class DesignTime
{
    public static bool IsDesignMode(Control control)
    {
        if (control == null) return false;
        return control.Site?.DesignMode == true || LicenseManager.UsageMode == LicenseUsageMode.Designtime;
    }
}
