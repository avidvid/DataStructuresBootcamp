using DataStructures.Structures;
using DataStructures.Custom;
using FluentAssertions;

namespace DataStructures.Tests;

/// <summary>
/// TESTING STRATEGY — MinHeap
///
/// Heap tests must validate the HEAP PROPERTY, not just peek/pop values.
/// The subtle bugs in heap implementations are usually in HeapifyDown —
/// specifically, choosing the wrong child to swap with.
/// We expose InternalArray to verify the structural invariant directly.
/// </summary>
public class MinHeapTests
{
    [Fact]
    public void Add_SingleItem_PeekReturnsThatItem()
    {
        var heap = new MinHeap<int>();
        heap.Add(5);
        heap.Peek().Should().Be(5);
    }

    [Fact]
    public void Add_MultipleItems_PeekAlwaysReturnsMinimum()
    {
        var heap = new MinHeap<int>();
        heap.Add(10);
        heap.Add(3);
        heap.Add(7);
        heap.Add(1);
        heap.Add(5);

        heap.Peek().Should().Be(1); // Always the minimum
    }

    [Fact]
    public void Remove_ExtractsInAscendingOrder()
    {
        // HeapSort property: successive removes yield sorted output
        var heap = new MinHeap<int>();
        int[] input = { 5, 3, 8, 1, 9, 2, 7 };
        foreach (var n in input) heap.Add(n);

        var result = new List<int>();
        while (!heap.IsEmpty) result.Add(heap.Remove());

        result.Should().BeInAscendingOrder();
        result.Should().BeEquivalentTo(input); // No elements lost
    }

    [Fact]
    public void HeapProperty_AfterAdditions_RootIsAlwaysSmallest()
    {
        // Test the structural invariant: every parent ≤ both children
        var heap = new MinHeap<int>();
        int[] values = { 15, 3, 11, 7, 2, 9, 4 };
        foreach (var v in values) heap.Add(v);

        var arr = heap.InternalArray;
        for (int i = 1; i < arr.Count; i++)
        {
            int parent = (i - 1) / 2;
            arr[parent].Should().BeLessOrEqualTo(arr[i],
                because: $"node {i} (value {arr[i]}) should be >= parent {parent} (value {arr[parent]})");
        }
    }

    [Fact]
    public void Remove_EmptyHeap_Throws()
    {
        var heap = new MinHeap<int>();
        heap.Invoking(h => h.Remove()).Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Add_DuplicateValues_HandledCorrectly()
    {
        // Heaps allow duplicates by definition — test it explicitly
        var heap = new MinHeap<int>();
        heap.Add(5);
        heap.Add(5);
        heap.Add(5);

        heap.Count.Should().Be(3);
        heap.Remove().Should().Be(5);
        heap.Remove().Should().Be(5);
        heap.Count.Should().Be(1);
    }
}

/// <summary>
/// TESTING STRATEGY — PriorityDict
///
/// The critical tests here are around UpdatePriority and lazy deletion.
/// Bugs in lazy deletion manifest as: returning stale values, incorrect counts,
/// or infinite loops when all entries are stale.
/// We test these scenarios explicitly.
/// </summary>
public class PriorityDictTests
{
    [Fact]
    public void Enqueue_MultipleItems_DequeueReturnsLowestPriorityFirst()
    {
        var pd = new PriorityDict<string, int>();
        pd.Enqueue("low-priority-task",    10);
        pd.Enqueue("urgent-task",           1);
        pd.Enqueue("medium-priority-task",  5);

        pd.Dequeue().Key.Should().Be("urgent-task");
        pd.Dequeue().Key.Should().Be("medium-priority-task");
        pd.Dequeue().Key.Should().Be("low-priority-task");
    }

    [Fact]
    public void UpdatePriority_PromotesItemToFront()
    {
        // This is the money test — validates the entire purpose of PriorityDict
        var pd = new PriorityDict<string, int>();
        pd.Enqueue("task-a", 10);
        pd.Enqueue("task-b", 5);
        pd.Enqueue("task-c", 8);

        // Promote task-a from priority 10 to priority 1 (most urgent)
        pd.UpdatePriority("task-a", 1);

        // task-a should now dequeue first despite being inserted with lowest priority
        pd.Dequeue().Key.Should().Be("task-a");
    }

    [Fact]
    public void UpdatePriority_DemotesItem_OtherItemDequeuesFirst()
    {
        var pd = new PriorityDict<string, int>();
        pd.Enqueue("fast-task", 1);
        pd.Enqueue("slow-task", 10);

        // Demote fast-task — it should no longer be first
        pd.UpdatePriority("fast-task", 20);

        pd.Dequeue().Key.Should().Be("slow-task"); // slow-task is now more urgent
    }

    [Fact]
    public void GetPriority_ReturnsCurrentPriority_AfterUpdate()
    {
        // Dictionary lookup must reflect the latest priority, not the stale heap entry
        var pd = new PriorityDict<string, int>();
        pd.Enqueue("task", 10);
        pd.UpdatePriority("task", 2);

        pd.GetPriority("task").Should().Be(2); // Updated value, not original 10
    }

    [Fact]
    public void Remove_ByKey_ItemNoLongerDequeues()
    {
        // Lazy deletion test: removed item's heap entry should be silently skipped
        var pd = new PriorityDict<string, int>();
        pd.Enqueue("task-a", 1);
        pd.Enqueue("task-b", 2);
        pd.Remove("task-a");

        pd.Count.Should().Be(1);
        pd.ContainsKey("task-a").Should().BeFalse();
        pd.Dequeue().Key.Should().Be("task-b"); // task-a's stale entry was discarded
    }

    [Fact]
    public void Enqueue_DuplicateKey_Throws()
    {
        var pd = new PriorityDict<string, int>();
        pd.Enqueue("task", 5);

        pd.Invoking(p => p.Enqueue("task", 3))
          .Should().Throw<InvalidOperationException>()
          .WithMessage("*already exists*");
    }

    [Fact]
    public void Count_ReflectsOnlyValidEntries_NotStaleHeapEntries()
    {
        // Count must reflect dictionary, not raw heap size
        // After multiple updates, heap can have 2n entries but Count should be n
        var pd = new PriorityDict<string, int>();
        pd.Enqueue("a", 5);
        pd.Enqueue("b", 3);

        pd.UpdatePriority("a", 1); // Creates 1 stale entry in heap
        pd.UpdatePriority("b", 2); // Creates 1 stale entry in heap

        pd.Count.Should().Be(2); // 2 valid items, not 4 (which is what the heap has)
    }

    [Fact]
    public void Dequeue_EmptyDict_Throws()
    {
        var pd = new PriorityDict<string, int>();
        pd.Invoking(p => p.Dequeue()).Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void GetAllOrdered_ReturnsSortedByPriority()
    {
        var pd = new PriorityDict<string, int>();
        pd.Enqueue("c", 3);
        pd.Enqueue("a", 1);
        pd.Enqueue("b", 2);

        var ordered = pd.GetAllOrdered().Select(x => x.Key).ToList();
        ordered.Should().Equal("a", "b", "c");
    }
}
