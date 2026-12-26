using System;
using System.Collections.Generic;
using System.Drawing;

namespace Podargus.UI.WinForms.Theming;

/// <summary>
/// A complete theme palette mapping semantic color keys to Color values.
/// Immutable once created - use ThemePaletteBuilder for modifications.
/// </summary>
public sealed class ThemePalette : IReadOnlyDictionary<string, Color>
{
    private readonly Dictionary<string, Color> _colors;

    internal ThemePalette(Dictionary<string, Color> colors)
    {
        _colors = new Dictionary<string, Color>(colors, StringComparer.OrdinalIgnoreCase);
    }

    public Color this[string key] => _colors[key];

    public IEnumerable<string> Keys => _colors.Keys;

    public IEnumerable<Color> Values => _colors.Values;

    public int Count => _colors.Count;

    public bool ContainsKey(string key) => _colors.ContainsKey(key);

    public bool TryGetValue(string key, out Color value) => _colors.TryGetValue(key, out value);

    public IEnumerator<KeyValuePair<string, Color>> GetEnumerator() => _colors.GetEnumerator();

    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>
    /// Creates a builder for constructing a new ThemePalette.
    /// </summary>
    public static ThemePaletteBuilder CreateBuilder() => new ThemePaletteBuilder();

    /// <summary>
    /// Creates a palette from a dictionary (for deserialization/merging).
    /// </summary>
    public static ThemePalette FromDictionary(IDictionary<string, Color> colors)
    {
        return new ThemePalette(new Dictionary<string, Color>(colors, StringComparer.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Merges another palette on top of this one (overlay wins).
    /// </summary>
    public ThemePalette Merge(ThemePalette overlay)
    {
        var merged = new Dictionary<string, Color>(_colors, StringComparer.OrdinalIgnoreCase);
        foreach (var kvp in overlay._colors)
        {
            merged[kvp.Key] = kvp.Value;
        }
        return new ThemePalette(merged);
    }

    /// <summary>
    /// Returns a new palette with brightness adjusted.
    /// </summary>
    public ThemePalette AdjustBrightness(float factor)
    {
        var adjusted = new Dictionary<string, Color>(StringComparer.OrdinalIgnoreCase);
        foreach (var kvp in _colors)
        {
            adjusted[kvp.Key] = AdjustColorBrightness(kvp.Value, factor);
        }
        return new ThemePalette(adjusted);
    }

    private static Color AdjustColorBrightness(Color color, float factor)
    {
        float r = Compat.Clamp(color.R * factor, 0, 255);
        float g = Compat.Clamp(color.G * factor, 0, 255);
        float b = Compat.Clamp(color.B * factor, 0, 255);
        return Color.FromArgb(color.A, (int)r, (int)g, (int)b);
    }

    /// <summary>
    /// Predefined empty palette (all transparent).
    /// </summary>
    public static ThemePalette Empty { get; } = new ThemePalette(new Dictionary<string, Color>(StringComparer.OrdinalIgnoreCase));
}

/// <summary>
/// Builder for constructing ThemePalette instances fluently.
/// </summary>
public sealed class ThemePaletteBuilder
{
    private readonly Dictionary<string, Color> _colors = new Dictionary<string, Color>(StringComparer.OrdinalIgnoreCase);

    public ThemePaletteBuilder Set(string key, Color value)
    {
        _colors[key] = value;
        return this;
    }

    public ThemePaletteBuilder Set(string key, int r, int g, int b, int a = 255)
    {
        _colors[key] = Color.FromArgb(a, r, g, b);
        return this;
    }

    public ThemePaletteBuilder Set(string key, string hex)
    {
        if (hex.StartsWith("#")) hex = hex.Substring(1);
        if (hex.Length == 6)
        {
            int r = int.Parse(hex.Substring(0, 2), System.Globalization.NumberStyles.HexNumber);
            int g = int.Parse(hex.Substring(2, 2), System.Globalization.NumberStyles.HexNumber);
            int b = int.Parse(hex.Substring(4, 2), System.Globalization.NumberStyles.HexNumber);
            _colors[key] = Color.FromArgb(255, r, g, b);
        }
        else if (hex.Length == 8)
        {
            int a = int.Parse(hex.Substring(0, 2), System.Globalization.NumberStyles.HexNumber);
            int r = int.Parse(hex.Substring(2, 2), System.Globalization.NumberStyles.HexNumber);
            int g = int.Parse(hex.Substring(4, 2), System.Globalization.NumberStyles.HexNumber);
            int b = int.Parse(hex.Substring(6, 2), System.Globalization.NumberStyles.HexNumber);
            _colors[key] = Color.FromArgb(a, r, g, b);
        }
        return this;
    }

    public ThemePaletteBuilder SetMultiple(params (string Key, Color Value)[] pairs)
    {
        foreach (var (key, value) in pairs)
        {
            _colors[key] = value;
        }
        return this;
    }

    public ThemePaletteBuilder CopyFrom(IReadOnlyDictionary<string, Color> source)
    {
        foreach (var kvp in source)
        {
            _colors[kvp.Key] = kvp.Value;
        }
        return this;
    }

    public ThemePalette Build()
    {
        return new ThemePalette(_colors);
    }
}
