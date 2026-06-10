using DataStructures.Structures;
using FluentAssertions;

namespace DataStructures.Tests;

public class BinarySearchTreeTests
{
    [Fact]
    public void Add_MultipleItems_ContainsAllOfThem()
    {
        var bst = new BinarySearchTree<int>();
        int[] values = { 5, 3, 7, 1, 4, 6, 8 };
        foreach (var v in values) bst.Add(v);

        foreach (var v in values)
            bst.Contains(v).Should().BeTrue();
    }

    [Fact]
    public void InOrder_YieldsSortedAscendingSequence()
    {
        // This is the BST superpower — in-order = sorted with no extra work
        var bst = new BinarySearchTree<int>();
        int[] values = { 5, 3, 7, 1, 4, 6, 8 };
        foreach (var v in values) bst.Add(v);

        bst.InOrder().Should().BeInAscendingOrder();
        bst.InOrder().Should().BeEquivalentTo(values);
    }

    [Fact]
    public void Remove_LeafNode_TreeRemainsValid()
    {
        var bst = new BinarySearchTree<int>();
        int[] values = { 5, 3, 7 };
        foreach (var v in values) bst.Add(v);

        bst.Remove(3); // leaf node

        bst.Contains(3).Should().BeFalse();
        bst.Contains(5).Should().BeTrue();
        bst.Contains(7).Should().BeTrue();
        bst.InOrder().Should().BeInAscendingOrder();
    }

    [Fact]
    public void Remove_NodeWithTwoChildren_TreeRemainsValid()
    {
        // The hard case — uses in-order successor replacement
        var bst = new BinarySearchTree<int>();
        int[] values = { 5, 3, 7, 1, 4, 6, 8 };
        foreach (var v in values) bst.Add(v);

        bst.Remove(5); // root with two children

        bst.Contains(5).Should().BeFalse();
        bst.InOrder().Should().BeInAscendingOrder(); // BST invariant preserved
        bst.Count.Should().Be(values.Length - 1);
    }

    [Fact]
    public void Add_SkewedInput_StillMaintainsBSTInvariant()
    {
        // Sorted insertion → worst case tree (linked list shape), but invariant holds
        var bst = new BinarySearchTree<int>();
        for (int i = 1; i <= 100; i++) bst.Add(i);

        bst.Count.Should().Be(100);
        bst.Contains(50).Should().BeTrue();
        bst.Contains(101).Should().BeFalse();
        bst.InOrder().Should().BeInAscendingOrder();
    }

    [Fact]
    public void Peek_ReturnsMinimum()
    {
        var bst = new BinarySearchTree<int>();
        bst.Add(5); bst.Add(2); bst.Add(8);
        bst.Peek().Should().Be(2);
    }
}

public class HashMapTests
{
    [Fact]
    public void Add_Items_ContainsReturnsTrueForAll()
    {
        var map = new HashMap<string>();
        map.Add("apple"); map.Add("banana"); map.Add("cherry");

        map.Contains("apple").Should().BeTrue();
        map.Contains("banana").Should().BeTrue();
        map.Contains("cherry").Should().BeTrue();
    }

    [Fact]
    public void Contains_NonExistingItem_ReturnsFalse()
    {
        var map = new HashMap<string>();
        map.Add("apple");
        map.Contains("mango").Should().BeFalse();
    }

    [Fact]
    public void Add_DuplicateItems_CountDoesNotIncrease()
    {
        // Set semantics: duplicates are silently ignored
        var map = new HashMap<int>();
        map.Add(1); map.Add(1); map.Add(1);
        map.Count.Should().Be(1);
    }

    [Fact]
    public void Remove_ExistingItem_ContainsReturnsFalse()
    {
        var map = new HashMap<int>();
        map.Add(42);
        map.Remove(42).Should().BeTrue();
        map.Contains(42).Should().BeFalse();
        map.Count.Should().Be(0);
    }

    [Fact]
    public void Add_ManyItems_TriggersResizeWithoutLosingData()
    {
        // Tests that rehashing after load factor exceeded preserves all elements
        var map = new HashMap<int>();
        const int n = 1000; // Well above initial capacity of 16

        for (int i = 0; i < n; i++) map.Add(i);

        map.Count.Should().Be(n);
        for (int i = 0; i < n; i++)
            map.Contains(i).Should().BeTrue($"item {i} should survive resize");
    }

    [Fact]
    public void LoadFactor_StaysReasonable_AfterManyInserts()
    {
        var map = new HashMap<int>();
        for (int i = 0; i < 500; i++) map.Add(i);
        map.LoadFactor.Should().BeLessThan(0.75);
    }
}

public class TrieTests
{
    [Fact]
    public void Insert_ThenSearch_FindsExactWord()
    {
        var trie = new Trie();
        trie.Insert("hello");
        trie.Search("hello").Should().BeTrue();
    }

    [Fact]
    public void Search_Prefix_ReturnsFalse_IfNotFullWord()
    {
        // "hel" is a prefix of "hello" but not a complete word
        var trie = new Trie();
        trie.Insert("hello");
        trie.Search("hel").Should().BeFalse();
        trie.StartsWith("hel").Should().BeTrue(); // But prefix check passes
    }

    [Fact]
    public void GetWordsWithPrefix_ReturnsAllMatchingWords()
    {
        var trie = new Trie();
        string[] words = { "prefix", "prefixed", "prefer", "prepare", "prevent", "apple" };
        foreach (var w in words) trie.Insert(w);

        var results = trie.GetWordsWithPrefix("pre").ToList();

        results.Should().Contain("prefix");
        results.Should().Contain("prefixed");
        results.Should().Contain("prefer");
        results.Should().Contain("prepare");
        results.Should().Contain("prevent");
        results.Should().NotContain("apple"); // Doesn't start with "pre"
    }

    [Fact]
    public void Delete_Word_SearchReturnsFalse_PrefixStillWorks()
    {
        var trie = new Trie();
        trie.Insert("prefix");
        trie.Insert("prefixed");

        trie.Delete("prefix");

        trie.Search("prefix").Should().BeFalse(); // Deleted
        trie.Search("prefixed").Should().BeTrue(); // "prefixed" still intact
        trie.StartsWith("pre").Should().BeTrue();  // Prefix path still exists
    }

    [Fact]
    public void Insert_CaseInsensitive_FindsWord()
    {
        var trie = new Trie();
        trie.Insert("Hello");
        trie.Search("hello").Should().BeTrue(); // Normalized to lowercase
    }
}

public class GraphTests
{
    [Fact]
    public void BFS_FindsAllReachableNodes()
    {
        var graph = new Graph<int>();
        graph.AddEdge(1, 2); graph.AddEdge(1, 3);
        graph.AddEdge(2, 4); graph.AddEdge(3, 5);

        var visited = graph.BFS(1).ToList();
        visited.Should().Contain(new[] { 1, 2, 3, 4, 5 });
    }

    [Fact]
    public void DFS_FindsAllReachableNodes()
    {
        var graph = new Graph<int>();
        graph.AddEdge(1, 2); graph.AddEdge(1, 3);
        graph.AddEdge(2, 4); graph.AddEdge(3, 5);

        var visited = graph.DFS(1).ToList();
        visited.Should().Contain(new[] { 1, 2, 3, 4, 5 });
    }

    [Fact]
    public void ShortestPath_ReturnsMinimumHops()
    {
        var graph = new Graph<string>();
        graph.AddEdge("A", "B"); graph.AddEdge("B", "C");
        graph.AddEdge("A", "D"); graph.AddEdge("D", "C");

        var path = graph.ShortestPath("A", "C");

        path.Should().NotBeNull();
        path!.Count.Should().Be(3); // A → B → C or A → D → C (both length 3)
        path.First().Should().Be("A");
        path.Last().Should().Be("C");
    }

    [Fact]
    public void ShortestPath_NoPath_ReturnsNull()
    {
        var graph = new Graph<int>();
        graph.AddVertex(1);
        graph.AddVertex(2); // Disconnected — no edge between 1 and 2

        graph.ShortestPath(1, 2).Should().BeNull();
    }

    [Fact]
    public void HasCycle_DirectedGraphWithCycle_ReturnsTrue()
    {
        var graph = new Graph<int>(isDirected: true);
        graph.AddEdge(1, 2); graph.AddEdge(2, 3); graph.AddEdge(3, 1); // Cycle: 1→2→3→1

        graph.HasCycle().Should().BeTrue();
    }

    [Fact]
    public void HasCycle_DAG_ReturnsFalse()
    {
        // DAG = Directed Acyclic Graph (dependency trees are DAGs)
        var graph = new Graph<int>(isDirected: true);
        graph.AddEdge(1, 2); graph.AddEdge(2, 3); graph.AddEdge(1, 3);

        graph.HasCycle().Should().BeFalse();
    }
}
