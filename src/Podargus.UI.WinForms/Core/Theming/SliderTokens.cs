using System.Drawing;

namespace Podargus.UI.WinForms.Core.Theming;

/// <summary>
/// Legacy slider palettes centralized in Core so individual controls do not own RGB tables.
/// </summary>
public enum SliderTheme
{
    PodargusSpecial,
    DarkMode,
    LightMode,
    NeonBlue,
    EmeraldGreen
}

/// <summary>
/// Immutable semantic tokens used by slider/track controls.
/// </summary>
public sealed class SliderTokens
{
    public SliderTokens(Color start, Color end, Color empty, Color thumb, Color border, Color text, Color minMax)
    {
        Start = start;
        End = end;
        Empty = empty;
        Thumb = thumb;
        Border = border;
        Text = text;
        MinMax = minMax;
    }

    public Color Start { get; }

    public Color End { get; }

    public Color Empty { get; }

    public Color Thumb { get; }

    public Color Border { get; }

    public Color Text { get; }

    public Color MinMax { get; }
}
