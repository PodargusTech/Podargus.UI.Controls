using Podargus.UI.WinForms.ModernDialogs.Enums;

using CoreDesignStyle = Podargus.UI.WinForms.Core.Theming.DesignStyle;
using CoreThemeMode = Podargus.UI.WinForms.Core.Theming.ThemeMode;
using DesignTokens = Podargus.UI.WinForms.Core.Theming.DesignTokens;
using ThemeTokenResolver = Podargus.UI.WinForms.Core.Theming.ThemeTokenResolver;

namespace Podargus.UI.WinForms.ModernDialogs.Helpers
{
    /// <summary>
    /// Maps the legacy notification configuration onto shared semantic design tokens.
    /// </summary>
    internal static class ModernDialogThemeResolver
    {
        public static DesignTokens ResolveTokens()
        {
            CoreThemeMode theme = ModernNotificationConfig.Theme == NotificationThemeMode.Light
                ? CoreThemeMode.Light
                : CoreThemeMode.Dark;

            CoreDesignStyle style = ModernNotificationConfig.Style switch
            {
                NotificationDesignStyle.FluentGlass => CoreDesignStyle.FluentGlass,
                NotificationDesignStyle.MaterialFlat => CoreDesignStyle.MaterialFlat,
                NotificationDesignStyle.SoftNeumorphic => CoreDesignStyle.SoftNeumorphic,
                NotificationDesignStyle.CyberpunkIndustrial => CoreDesignStyle.Cyberpunk,
                _ => CoreDesignStyle.DashboardPremium
            };

            return ThemeTokenResolver.Resolve(theme, style);
        }
    }
}
