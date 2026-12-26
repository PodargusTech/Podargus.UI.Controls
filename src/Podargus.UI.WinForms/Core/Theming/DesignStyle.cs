using System;

namespace Podargus.UI.WinForms.Core.Theming;

/// <summary>
/// Canonical visual design presets for the Podargus suite.
/// </summary>
public enum DesignStyle
{
    DashboardPremium,
    FluentGlass,
    MaterialFlat,
    SoftNeumorphic,
    Cyberpunk,
    Custom,

    /// <summary>Compatibility alias for <see cref="Cyberpunk"/>.</summary>
    CyberpunkIndustrial = Cyberpunk
}
