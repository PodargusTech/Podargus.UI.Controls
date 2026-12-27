using System.Drawing;
using System.Drawing.Drawing2D;

namespace Podargus.UI.WinForms.Core.Theming;

/// <summary>
/// Immutable semantic tokens used by circular progress and loading controls.
/// </summary>
public sealed class ProgressTokens
{
    public ProgressTokens(Color trackColor, Color startColor, Color endColor, Color textColor, LineCap cap)
    {
        TrackColor = trackColor;
        StartColor = startColor;
        EndColor = endColor;
        TextColor = textColor;
        Cap = cap;
    }

    public Color TrackColor { get; }

    public Color StartColor { get; }

    public Color EndColor { get; }

    public Color TextColor { get; }

    public LineCap Cap { get; }
}
