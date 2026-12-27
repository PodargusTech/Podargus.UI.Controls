using System.Diagnostics;

namespace Podargus.UI.WinForms.Navigation;

/// <summary>
/// Represents an entry in a <see cref="ModernSidebar"/>.
/// </summary>
[DebuggerStepThrough]
public sealed class ModernSidebarItem
{
    private string _text = string.Empty;
    private string? _badgeText;

    /// <summary>
    /// Initializes an empty sidebar item.
    /// </summary>
    public ModernSidebarItem()
    {
    }

    /// <summary>
    /// Initializes a sidebar item with the supplied label.
    /// </summary>
    public ModernSidebarItem(string text, string? badgeText = null)
    {
        _text = text ?? string.Empty;
        _badgeText = badgeText;
    }

    /// <summary>
    /// Gets or sets the item label.
    /// </summary>
    public string Text
    {
        get => _text;
        set => _text = value ?? string.Empty;
    }

    /// <summary>
    /// Gets or sets an optional compact badge label shown on the right.
    /// </summary>
    public string? BadgeText
    {
        get => _badgeText;
        set => _badgeText = value;
    }

    /// <summary>
    /// Gets or sets whether the item can be selected.
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Gets or sets optional user data associated with the item.
    /// </summary>
    public object? Tag { get; set; }
}
