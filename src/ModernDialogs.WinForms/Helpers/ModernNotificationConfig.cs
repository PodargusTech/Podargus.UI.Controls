using GRIT.UI.Controls.WinForms.ModernDialogs.Enums;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GRIT.UI.Controls.WinForms.ModernDialogs.Helpers
{
    [DebuggerStepThrough]
    public static class ModernNotificationConfig
    {
        public static NotificationThemeMode Theme { get; set; } = NotificationThemeMode.Dark;
        public static NotificationDesignStyle Style { get; set; } = NotificationDesignStyle.DashboardPremium;
    }
}
