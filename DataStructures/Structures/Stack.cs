using DataStructures.Core;

namespace DataStructures.Structures;

/// <summary>
/// STACK — Last In, First Out (LIFO)
///
/// SR-ENGINEER NOTE — Mental model:
/// A stack of plates. You always add and remove from the top.
/// The key insight is that restriction IS the feature — by limiting access
/// to one end only, you get a structure that naturally models:
///   - Call stacks (the runtime literally uses this — every method call pushes
///     a frame, every return pops one)
///   - Undo/redo systems (each action is a pushed state)
///   - Expression parsing / balanced bracket validation
///   - DFS graph traversal (iterative version)
///   - Backtracking algorithms
///
/// IMPLEMENTATION CHOICE — Array vs Linked List:
/// We use a List<T> (dynamic array) internally, not a linked list.
/// Linked list gives O(1) push/pop but has pointer overhead per node (~16 bytes
/// on 64-bit) and terrible cache locality — each node is a separate heap allocation.
/// Array gives the same O(1) amortized push/pop (O(n) only on resize, amortized O(1)
/// via doubling strategy) with contiguous memory = cache-friendly = faster in practice.
/// .NET's List<T> already implements the doubling strategy correctly.
///
/// COMPLEXITY SUMMARY:
///   Push    → O(1) amortized
///   Pop     → O(1)
///   Peek    → O(1)
///   Contains→ O(n) — no indexing into a stack; you'd have to scan
///   Space   → O(n)
///
/// WHEN TO REACH FOR THIS IN PRODUCTION:
/// When your algorithm needs "remember where I was before going deeper."
/// If you find yourself writing recursive DFS and worrying about stack overflow
/// on large graphs — convert to iterative with an explicit Stack<T>.
/// </summary>
public class Stack<T> : IDataCollection<T> where T : IComparable<T>
{
    // Internal storage. Index 0 = bottom, Count-1 = top.
    // This means Push/Pop never shift elements — always touch the tail.
    private readonly List<T> _data = new();

    /// <summary>Push an item onto the top. O(1) amortized.</summary>
    public void Add(T item) => _data.Add(item);

    /// <summary>
    /// Pop the top item. O(1).
    /// Throws if empty — a stack underflow is always a logic bug in the caller.
    /// </summary>
    public T Remove()
    {
        if (IsEmpty) throw new InvalidOperationException("Stack underflow: cannot pop from an empty stack.");
        T top = _data[^1]; // C# 8+ index-from-end operator — reads as "last element"
        _data.RemoveAt(_data.Count - 1);
        return top;
    }

    /// <summary>Peek at the top without removing. O(1).</summary>
    public T Peek()
    {
        if (IsEmpty) throw new InvalidOperationException("Cannot peek an empty stack.");
        return _data[^1];
    }

    /// <summary>
    /// O(n) linear scan. You should rarely call Contains on a Stack —
    /// if you need arbitrary lookup, you've picked the wrong structure.
    /// </summary>
    public bool Contains(T item) => _data.Contains(item);

    public int Count => _data.Count;

    // --- Stack-specific API (beyond the base interface) ---

    /// <summary>
    /// Alias for Add — exposes the domain language.
    /// SR NOTE: It's fine to add domain-specific method names on top of the
    /// interface contract. Callers holding a Stack<T> get Push/Pop;
    /// callers holding IDataCollection<T> get Add/Remove. Both work.
    /// </summary>
    public void Push(T item) => Add(item);

    /// <summary>Alias for Remove.</summary>
    public T Pop() => Remove();
}
