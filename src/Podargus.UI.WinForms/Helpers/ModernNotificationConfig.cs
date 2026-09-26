using Podargus.UI.WinForms.Enums;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Podargus.UI.WinForms.Helpers
{
    [DebuggerStepThrough]
    public static class ModernNotificationConfig
    {
        public static ThemeMode Theme { get; set; } = ThemeMode.Dark;
        public static DesignStyle Style { get; set; } = DesignStyle.DashboardPremium;
    }
}
