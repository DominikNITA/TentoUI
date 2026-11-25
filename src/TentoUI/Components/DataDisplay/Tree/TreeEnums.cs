namespace TentoUI;

/// <summary>Represents a node in a hierarchical tree data structure.</summary>
public class TreeDataNode
{
    /// <summary>Unique key identifying the tree node.</summary>
    public string Key { get; set; } = string.Empty;
    /// <summary>Display title of the tree node.</summary>
    public string Title { get; set; } = string.Empty;
    /// <summary>Optional icon identifier for the node.</summary>
    public string? Icon { get; set; }
    /// <summary>Whether interaction with this node is disabled.</summary>
    public bool Disabled { get; set; }
    /// <summary>Whether this node is a leaf node with no expandable children.</summary>
    public bool IsLeaf { get; set; }
    /// <summary>Child nodes nested under this node.</summary>
    public System.Collections.Generic.List<TreeDataNode> Children { get; set; } = new();

    /// <summary>Initializes a new empty <see cref="TreeDataNode"/> instance.</summary>
    public TreeDataNode() { }

    /// <summary>Initializes a new <see cref="TreeDataNode"/> with the specified key, title, children, and leaf state.</summary>
    /// <param name="key">Unique key identifying the tree node.</param>
    /// <param name="title">Display title of the tree node.</param>
    /// <param name="children">Optional initial child nodes.</param>
    /// <param name="isLeaf">Whether the node is a leaf node.</param>
    public TreeDataNode(string key, string title, IEnumerable<TreeDataNode>? children = null, bool isLeaf = false)
    {
        Key = key;
        Title = title;
        IsLeaf = isLeaf;
        if (children != null)
        {
            Children.AddRange(children);
        }
    }
}
