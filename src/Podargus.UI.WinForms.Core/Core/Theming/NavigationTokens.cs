using System.Drawing;

namespace Podargus.UI.WinForms.Core.Theming;

/// <summary>
/// Immutable semantic tokens used by tab strips and navigation surfaces.
/// </summary>
public sealed class NavigationTokens
{
    public NavigationTokens(Color background, Color headerBackground, Color text, Color hover, Color separator)
    {
        Background = background;
        HeaderBackground = headerBackground;
        Text = text;
        Hover = hover;
        Separator = separator;
    }

    public Color Background { get; }

    public Color HeaderBackground { get; }

    public Color Text { get; }

    public Color Hover { get; }

    public Color Separator { get; }
}
