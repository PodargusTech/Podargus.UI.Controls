namespace Podargus.UI.WinForms.ImageViewer
{
    #region Public Enums

    /// <summary>
    /// Defines the overall color scheme of the viewer.
    /// </summary>
    public enum ThemeMode
    {
        /// <summary>A bright, high-contrast theme.</summary>
        Light,
        /// <summary>A dark, low-glare theme suitable for professional dashboards.</summary>
        Dark
    }

    /// <summary>
    /// Defines the architectural visual style of the viewer's outer card and borders.
    /// </summary>
    public enum ViewerStyle
    {
        DashboardPremium = 1,
        FluentGlass = 2,
        MaterialFlat = 3,
        SoftNeumorphic = 4,
        Cyberpunk = 5,
        Plain = 6
    }

    #endregion
}
