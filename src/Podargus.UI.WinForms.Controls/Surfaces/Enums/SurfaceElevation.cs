namespace Podargus.UI.WinForms.Surfaces;

/// <summary>
/// Visual elevation treatment for surface containers.
/// </summary>
public enum SurfaceElevation
{
    /// <summary>No shadow; the surface sits flush with its parent.</summary>
    Flat,

    /// <summary>Raised surface with an offset shadow.</summary>
    Raised,

    /// <summary>Inset surface rendered with the secondary background token.</summary>
    Sunken
}
