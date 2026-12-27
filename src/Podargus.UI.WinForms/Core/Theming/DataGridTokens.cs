using System.Drawing;

namespace Podargus.UI.WinForms.Core.Theming;

/// <summary>
/// Immutable semantic tokens used by the data grid.
/// </summary>
public sealed class DataGridTokens
{
    public DataGridTokens(
        Color background,
        Color foreground,
        Color headerText,
        Color headerSeparator,
        Color accent,
        Color neumorphicLight,
        Color neumorphicDark)
    {
        Background = background;
        Foreground = foreground;
        HeaderText = headerText;
        HeaderSeparator = headerSeparator;
        Accent = accent;
        NeumorphicLight = neumorphicLight;
        NeumorphicDark = neumorphicDark;
    }

    public Color Background { get; }

    public Color Foreground { get; }

    public Color HeaderText { get; }

    public Color HeaderSeparator { get; }

    public Color Accent { get; }

    public Color NeumorphicLight { get; }

    public Color NeumorphicDark { get; }
}
