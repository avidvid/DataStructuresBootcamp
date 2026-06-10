using DataStructures.Core;

namespace DataStructures.Structures;

/// <summary>
/// BINARY SEARCH TREE (BST) — Ordered dynamic set.
///
/// SR-ENGINEER NOTE — The BST bargain:
/// A BST gives you sorted order + O(log n) operations — but only if balanced.
/// This is the critical caveat every senior engineer must internalize:
/// inserting sorted data into a naïve BST degrades it to a linked list (O(n)).
/// Example: insert 1,2,3,4,5 → every node is a right child → depth = n.
///
/// Production trees solve this with self-balancing:
///   - AVL Tree: strict balance (height difference ≤ 1), faster lookup
///   - Red-Black Tree: loose balance, faster insert/delete
///   - .NET's SortedDictionary&lt;K,V&gt; uses a Red-Black Tree internally
///   - .NET's SortedSet&lt;T&gt; also Red-Black Tree
///
/// This implementation is an unbalanced BST for educational clarity.
/// The algorithms (insert, search, delete) are identical to balanced trees —
/// only the rotation logic differs.
///
/// BST INVARIANT (must hold after every operation):
///   For any node N:
///     All nodes in N's left subtree  have values &lt; N
///     All nodes in N's right subtree have values &gt; N
///
/// THE HARD OPERATION — DELETE with two children:
/// When deleting a node with two children, you can't just remove it —
/// you'd disconnect the tree. Solution: replace the deleted node's value
/// with its IN-ORDER SUCCESSOR (smallest node in right subtree), then
/// delete the successor from the right subtree (which has at most one child,
/// making it easier). This preserves BST invariant.
///
/// Production uses:
///   - Any scenario needing sorted iteration: range queries, rank queries
///   - "Find all users with age between 25 and 35" — BST range scan O(k + log n)
///   - Database indexes (B-Tree is a generalization of BST for disk I/O)
///
/// COMPLEXITY (balanced):
///   Add      → O(log n)
///   Remove   → O(log n)
///   Contains → O(log n)
///   Min/Max  → O(log n)
///   InOrder  → O(n) — yields sorted sequence
///   Space    → O(n)
/// </summary>
public class BinarySearchTree<T> : IDataCollection<T> where T : IComparable<T>
{
    private Node? _root;
    private int _count;

    public int Count => _count;

    /// <summary>
    /// Insert into BST. O(log n) balanced, O(n) worst-case skewed.
    /// Iterative (not recursive) to avoid stack overflow on large trees.
    /// </summary>
    public void Add(T item)
    {
        if (_root == null) { _root = new Node(item); _count++; return; }

        var current = _root;
        while (true)
        {
            int cmp = item.CompareTo(current.Value);
            if (cmp == 0) return; // No duplicates — set semantics

            if (cmp < 0)
            {
                if (current.Left == null) { current.Left = new Node(item); _count++; return; }
                current = current.Left;
            }
            else
            {
                if (current.Right == null) { current.Right = new Node(item); _count++; return; }
                current = current.Right;
            }
        }
    }

    /// <summary>
    /// Remove minimum element (interface contract: remove "primary" element).
    /// For a BST, the minimum is the leftmost node.
    /// </summary>
    public T Remove()
    {
        if (IsEmpty) throw new InvalidOperationException("BST is empty.");
        T min = Peek();
        Remove(min);
        return min;
    }

    /// <summary>
    /// Remove a specific value. The three-case deletion algorithm. O(log n).
    /// Case 1: No children — just unlink the node.
    /// Case 2: One child — replace node with its child.
    /// Case 3: Two children — replace value with in-order successor, delete successor.
    /// </summary>
    public bool Remove(T item)
    {
        _root = DeleteRecursive(_root, item, out bool found);
        if (found) _count--;
        return found;
    }

    private Node? DeleteRecursive(Node? node, T item, out bool found)
    {
        if (node == null) { found = false; return null; }

        int cmp = item.CompareTo(node.Value);

        if (cmp < 0)
        {
            node.Left = DeleteRecursive(node.Left, item, out found);
        }
        else if (cmp > 0)
        {
            node.Right = DeleteRecursive(node.Right, item, out found);
        }
        else
        {
            // Found the node to delete
            found = true;

            if (node.Left == null) return node.Right;  // Case 1 & 2: no left child
            if (node.Right == null) return node.Left;  // Case 2: no right child

            // Case 3: two children — find in-order successor (min of right subtree)
            T successor = FindMin(node.Right);
            node.Value = successor;                                      // Replace value
            node.Right = DeleteRecursive(node.Right, successor, out _); // Delete successor
        }

        return node;
    }

    /// <summary>Peek at minimum (leftmost node). O(log n).</summary>
    public T Peek()
    {
        if (IsEmpty) throw new InvalidOperationException("BST is empty.");
        return FindMin(_root!);
    }

    private T FindMin(Node node)
    {
        while (node.Left != null) node = node.Left;
        return node.Value;
    }

    /// <summary>BST search: go left if smaller, right if larger. O(log n).</summary>
    public bool Contains(T item)
    {
        var current = _root;
        while (current != null)
        {
            int cmp = item.CompareTo(current.Value);
            if (cmp == 0) return true;
            current = cmp < 0 ? current.Left : current.Right;
        }
        return false;
    }

    /// <summary>
    /// In-order traversal yields elements in sorted ascending order.
    /// This is the BST superpower — no other structure gives you sorted
    /// iteration this cheaply without pre-sorting.
    /// </summary>
    public IEnumerable<T> InOrder()
    {
        // Iterative in-order using explicit stack (avoids recursion depth issues)
        var stack = new System.Collections.Generic.Stack<Node>();
        var current = _root;

        while (current != null || stack.Count > 0)
        {
            while (current != null) { stack.Push(current); current = current.Left; }
            current = stack.Pop();
            yield return current.Value;
            current = current.Right;
        }
    }

    // -------------------------------------------------------------------------
    // Node — internal tree cell
    // -------------------------------------------------------------------------
    private class Node(T value)
    {
        public T Value = value;
        public Node? Left, Right;
    }
}
