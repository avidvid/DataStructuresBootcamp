using DataStructures.Structures;
using FluentAssertions;

namespace DataStructures.Tests;

/// <summary>
/// TESTING STRATEGY — Stack
///
/// SR-ENGINEER NOTE on test philosophy:
/// We test BEHAVIOR (contract), not implementation.
/// A test that asserts "_data.Count == 3" is coupled to implementation.
/// A test that asserts "Pop() returns last pushed item" tests the contract.
/// This means you can swap the internal List for a LinkedList and all tests pass.
///
/// Three categories every data structure needs:
///   1. Happy path — normal usage works correctly
///   2. Boundary conditions — empty, single element, large N
///   3. Error conditions — what happens when the caller misuses the structure
///
/// We use FluentAssertions for readability:
///   result.Should().Be(5) reads like a sentence.
///   Assert.Equal(5, result) doesn't.
/// At code review, readable tests communicate intent — critical when a test
/// fails 6 months later and someone needs to understand what broke.
/// </summary>
public class StackTests
{
    // -------------------------------------------------------------------------
    // Happy path
    // -------------------------------------------------------------------------

    [Fact]
    public void Push_SingleItem_PeekReturnsThatItem()
    {
        var stack = new Stack<int>();
        stack.Push(42);
        stack.Peek().Should().Be(42);
        stack.Count.Should().Be(1);
    }

    [Fact]
    public void Push_MultipleItems_PopReturnsLIFOOrder()
    {
        // LIFO: last pushed = first popped. This is THE contract of a stack.
        var stack = new Stack<int>();
        stack.Push(1);
        stack.Push(2);
        stack.Push(3);

        stack.Pop().Should().Be(3);
        stack.Pop().Should().Be(2);
        stack.Pop().Should().Be(1);
    }

    [Fact]
    public void Pop_ReducesCount()
    {
        var stack = new Stack<int>();
        stack.Push(10);
        stack.Push(20);

        stack.Pop();

        stack.Count.Should().Be(1);
    }

    [Fact]
    public void Peek_DoesNotRemoveItem()
    {
        // Peek is read-only — Count must not change
        var stack = new Stack<int>();
        stack.Push(99);

        _ = stack.Peek();

        stack.Count.Should().Be(1);
        stack.Peek().Should().Be(99); // Still there
    }

    [Fact]
    public void Contains_ExistingItem_ReturnsTrue()
    {
        var stack = new Stack<string>();
        stack.Push("alpha");
        stack.Push("beta");

        stack.Contains("alpha").Should().BeTrue();
    }

    [Fact]
    public void Contains_NonExistingItem_ReturnsFalse()
    {
        var stack = new Stack<string>();
        stack.Push("alpha");

        stack.Contains("gamma").Should().BeFalse();
    }

    // -------------------------------------------------------------------------
    // Boundary conditions
    // -------------------------------------------------------------------------

    [Fact]
    public void NewStack_IsEmpty()
    {
        var stack = new Stack<int>();
        stack.IsEmpty.Should().BeTrue();
        stack.Count.Should().Be(0);
    }

    [Fact]
    public void Push_ThenPop_LeavesStackEmpty()
    {
        var stack = new Stack<int>();
        stack.Push(1);
        stack.Pop();

        stack.IsEmpty.Should().BeTrue();
    }

    [Fact]
    public void Push_LargeNumberOfItems_MaintainsLIFO()
    {
        // Validates the amortized O(1) resize doesn't corrupt order
        var stack = new Stack<int>();
        const int n = 10_000;

        for (int i = 0; i < n; i++) stack.Push(i);

        for (int i = n - 1; i >= 0; i--)
            stack.Pop().Should().Be(i);
    }

    // -------------------------------------------------------------------------
    // Error conditions — the structure must fail loudly, not silently
    // -------------------------------------------------------------------------

    [Fact]
    public void Pop_EmptyStack_ThrowsInvalidOperationException()
    {
        var stack = new Stack<int>();

        // FluentAssertions exception testing — reads clearly, captures exception for inspection
        stack.Invoking(s => s.Pop())
             .Should().Throw<InvalidOperationException>()
             .WithMessage("*underflow*"); // Verify the message is meaningful
    }

    [Fact]
    public void Peek_EmptyStack_ThrowsInvalidOperationException()
    {
        var stack = new Stack<int>();

        stack.Invoking(s => s.Peek())
             .Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void AddRemove_InterfaceAliases_WorkIdenticallyToPushPop()
    {
        // Verify interface contract is honored — Add/Remove = Push/Pop
        IDataCollection<int> collection = new Stack<int>();
        collection.Add(7);
        collection.Add(8);

        collection.Remove().Should().Be(8); // LIFO via interface
    }
}
