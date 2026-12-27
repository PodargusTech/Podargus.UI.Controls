using System.Diagnostics;

namespace Podargus.UI.WinForms.Navigation;

/// <summary>
/// Represents an entry in a <see cref="ModernMenu"/> or
/// <see cref="Podargus.UI.WinForms.Overlays.ModernContextMenu"/>.
/// </summary>
[DebuggerStepThrough]
public sealed class ModernMenuItem
{
    private string _text = string.Empty;

    /// <summary>
    /// Initializes an empty menu item.
    /// </summary>
    public ModernMenuItem()
    {
    }

    /// <summary>
    /// Initializes a menu item with text and an optional shortcut label.
    /// </summary>
    public ModernMenuItem(string text, string? shortcut = null)
    {
        _text = text ?? string.Empty;
        Shortcut = shortcut;
    }

    /// <summary>
    /// Gets or sets the menu item label.
    /// </summary>
    public string Text
    {
        get => _text;
        set => _text = value ?? string.Empty;
    }

    /// <summary>
    /// Gets or sets the optional shortcut hint shown on the right.
    /// </summary>
    public string? Shortcut { get; set; }

    /// <summary>
    /// Gets or sets whether the item can be invoked.
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Gets or sets whether the item renders as a separator.
    /// </summary>
    public bool IsSeparator { get; set; }

    /// <summary>
    /// Gets or sets whether the item displays a check mark.
    /// </summary>
    public bool IsChecked { get; set; }

    /// <summary>
    /// Gets or sets optional user data associated with the item.
    /// </summary>
    public object? Tag { get; set; }
}
