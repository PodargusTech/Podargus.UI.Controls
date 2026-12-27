using System;
using System.Diagnostics;

namespace Podargus.UI.WinForms.Lists;

/// <summary>
/// Represents a node in a <see cref="ModernTreeView"/>.
/// </summary>
[DebuggerStepThrough]
public sealed class ModernTreeNode
{
    private string _text;
    private bool _isExpanded;
    private ModernTreeNode? _parent;
    private ModernTreeView? _owner;

    /// <summary>
    /// Initializes an empty tree node.
    /// </summary>
    public ModernTreeNode()
        : this(string.Empty)
    {
    }

    /// <summary>
    /// Initializes a tree node with the supplied text.
    /// </summary>
    public ModernTreeNode(string text)
    {
        _text = text ?? string.Empty;
        Nodes = new ModernTreeNodeCollection(this);
    }

    /// <summary>
    /// Gets or sets the node label.
    /// </summary>
    public string Text
    {
        get => _text;
        set
        {
            string next = value ?? string.Empty;
            if (string.Equals(_text, next, StringComparison.Ordinal)) return;
            _text = next;
            _owner?.NotifyNodesChanged();
        }
    }

    /// <summary>
    /// Gets or sets optional user data associated with the node.
    /// </summary>
    public object? Tag { get; set; }

    /// <summary>
    /// Gets or sets whether child nodes are visible.
    /// </summary>
    public bool IsExpanded
    {
        get => _isExpanded;
        set
        {
            if (_isExpanded == value) return;
            _isExpanded = value;
            _owner?.NotifyNodesChanged();
        }
    }

    /// <summary>
    /// Gets the child node collection.
    /// </summary>
    public ModernTreeNodeCollection Nodes { get; }

    internal ModernTreeNode? Parent
    {
        get => _parent;
        set => _parent = value;
    }

    internal ModernTreeView? Owner
    {
        get => _owner;
        set
        {
            if (ReferenceEquals(_owner, value)) return;
            _owner = value;
            for (int i = 0; i < Nodes.Count; i++)
            {
                Nodes[i].Owner = value;
            }
        }
    }
}
