using System;
using System.Collections.ObjectModel;

namespace Podargus.UI.WinForms.Lists;

/// <summary>
/// A node collection that keeps parent and owner links synchronized.
/// </summary>
public sealed class ModernTreeNodeCollection : Collection<ModernTreeNode>
{
    private readonly ModernTreeNode? _ownerNode;
    private readonly ModernTreeView? _ownerTree;

    internal ModernTreeNodeCollection(ModernTreeNode ownerNode)
    {
        _ownerNode = ownerNode ?? throw new ArgumentNullException(nameof(ownerNode));
    }

    internal ModernTreeNodeCollection(ModernTreeView ownerTree)
    {
        _ownerTree = ownerTree ?? throw new ArgumentNullException(nameof(ownerTree));
    }

    /// <inheritdoc />
    protected override void InsertItem(int index, ModernTreeNode item)
    {
        if (item == null) throw new ArgumentNullException(nameof(item));
        base.InsertItem(index, item);
        Attach(item);
        NotifyOwner();
    }

    /// <inheritdoc />
    protected override void RemoveItem(int index)
    {
        ModernTreeNode old = this[index];
        base.RemoveItem(index);
        Detach(old);
        NotifyOwner();
    }

    /// <inheritdoc />
    protected override void SetItem(int index, ModernTreeNode item)
    {
        if (item == null) throw new ArgumentNullException(nameof(item));
        ModernTreeNode old = this[index];
        if (ReferenceEquals(old, item)) return;
        base.SetItem(index, item);
        Detach(old);
        Attach(item);
        NotifyOwner();
    }

    /// <inheritdoc />
    protected override void ClearItems()
    {
        for (int i = 0; i < Count; i++)
        {
            Detach(this[i]);
        }
        base.ClearItems();
        NotifyOwner();
    }

    private void Attach(ModernTreeNode item)
    {
        item.Parent = _ownerNode;
        item.Owner = _ownerNode != null ? _ownerNode.Owner : _ownerTree;
    }

    private static void Detach(ModernTreeNode item)
    {
        item.Owner = null;
        item.Parent = null;
    }

    private void NotifyOwner()
    {
        ModernTreeView? tree = _ownerNode != null ? _ownerNode.Owner : _ownerTree;
        tree?.NotifyNodesChanged();
    }
}
