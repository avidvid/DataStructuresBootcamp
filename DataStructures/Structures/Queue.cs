using DataStructures.Core;

namespace DataStructures.Structures;

/// <summary>
/// QUEUE — First In, First Out (FIFO)
///
/// SR-ENGINEER NOTE — Mental model:
/// A line at a bank. First person in is first served.
/// Fair ordering by arrival time. This is the key semantic difference from Stack.
///
/// Real-world production uses:
///   - Message queues (RabbitMQ, SQS, Kafka at its core) — producers enqueue,
///     consumers dequeue. The queue absorbs traffic spikes (backpressure).
///   - BFS graph traversal — the level-by-level exploration requires FIFO
///     (if you used LIFO you'd get DFS instead)
///   - Thread pool work queues — tasks are processed in submission order
///   - Rate limiting / request buffering in web servers
///
/// IMPLEMENTATION CHOICE — LinkedList over Array:
/// Unlike Stack, Queue has a genuine reason to prefer LinkedList<T>:
/// you enqueue at the tail and dequeue at the head. On an array, dequeue
/// from the head is O(n) because you shift every element left.
/// LinkedList gives O(1) AddLast (enqueue) and O(1) RemoveFirst (dequeue).
///
/// The alternative is a circular buffer (ring buffer) — O(1) both ends,
/// better cache locality than linked list. .NET's own Queue<T> uses this.
/// We use LinkedList here to make the pointer structure explicit and educational.
/// In production code you'd use System.Collections.Generic.Queue<T>.
///
/// COMPLEXITY SUMMARY:
///   Enqueue → O(1)
///   Dequeue → O(1)
///   Peek    → O(1)
///   Contains→ O(n)
///   Space   → O(n) + pointer overhead per node
/// </summary>
public class Queue<T> : IDataCollection<T> where T : IComparable<T>
{
    // LinkedList gives us O(1) head and tail operations.
    // First node = front of queue (next to dequeue).
    // Last node  = back of queue (most recently enqueued).
    private readonly LinkedList<T> _data = new();

    /// <summary>Enqueue — add to the back. O(1).</summary>
    public void Add(T item) => _data.AddLast(item);

    /// <summary>
    /// Dequeue — remove from the front. O(1).
    /// Throws on empty: silent default(T) returns hide bugs until production.
    /// </summary>
    public T Remove()
    {
        if (IsEmpty) throw new InvalidOperationException("Queue is empty: cannot dequeue.");
        T front = _data.First!.Value;
        _data.RemoveFirst();
        return front;
    }

    /// <summary>Peek at front without removing. O(1).</summary>
    public T Peek()
    {
        if (IsEmpty) throw new InvalidOperationException("Queue is empty: cannot peek.");
        return _data.First!.Value;
    }

    /// <summary>O(n) — walk the linked list. Wrong structure if you need this often.</summary>
    public bool Contains(T item) => _data.Contains(item);

    public int Count => _data.Count;

    // --- Queue-specific domain language ---
    public void Enqueue(T item) => Add(item);
    public T Dequeue() => Remove();
}
