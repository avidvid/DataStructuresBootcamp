namespace DataStructures.Structures;

/// <summary>
/// TRIE (Prefix Tree) — Specialized string lookup structure.
///
/// SR-ENGINEER NOTE — Why Trie instead of HashMap for strings?
/// HashMap gives O(k) string lookup where k = string length (cost of hashing).
/// Trie also gives O(k) lookup — so why use it?
///
/// THE TRIE ADVANTAGE — prefix operations:
///   - "Does any word start with 'pre'?" — O(prefix length), not O(total words)
///   - "Give me all words starting with 'pre'" — O(prefix + results)
///   - Autocomplete systems: type 3 chars, get all completions
///   - Spell checkers, IP routing tables (CIDR prefix matching), DNA sequence search
///
/// HOW IT WORKS:
/// Each node represents one character. The path from root to a marked node
/// spells out a complete word. Shared prefixes share nodes — "pre", "prefix",
/// "prefer" share the p→r→e path.
///
/// MEMORY TRADEOFF:
/// Each node holds a dictionary of children (up to 26 for lowercase alpha,
/// more for Unicode). For sparse alphabets or short strings, HashMap beats Trie
/// on memory. For dense prefix sharing (e.g., a dictionary of English words),
/// Trie wins on both speed and memory.
///
/// TRIE vs. RADIX TREE (compressed Trie):
/// A radix tree merges single-child chains into one edge ("prefix compression").
/// "abc" → "abd" in a trie = 3 nodes each; in a radix tree = shared "ab" edge
/// + two leaf edges "c" and "d". Radix trees are used in Linux routing tables.
///
/// NOTE: Trie operates on strings specifically, so it doesn't implement
/// IDataCollection&lt;T&gt; — it's a domain-specific structure that demonstrates
/// when a generic interface doesn't fit cleanly.
///
/// COMPLEXITY:
///   Insert   → O(k) where k = word length
///   Search   → O(k)
///   Delete   → O(k)
///   Prefix   → O(p + results) where p = prefix length
///   Space    → O(ALPHABET_SIZE * n * k) worst case
/// </summary>
public class Trie
{
    private readonly TrieNode _root = new();
    private int _wordCount;

    public int WordCount => _wordCount;

    /// <summary>
    /// Insert a word character by character. O(k).
    /// Create nodes as needed, mark terminal at end.
    /// </summary>
    public void Insert(string word)
    {
        if (string.IsNullOrEmpty(word)) throw new ArgumentException("Word cannot be null or empty.");

        var node = _root;
        foreach (char ch in word.ToLower())
        {
            // GetOrCreate pattern — only allocate a node when we actually need it
            if (!node.Children.TryGetValue(ch, out var child))
            {
                child = new TrieNode();
                node.Children[ch] = child;
            }
            node = child;
        }

        // Mark as complete word — a node can be both a word end AND a prefix
        if (!node.IsEndOfWord)
        {
            node.IsEndOfWord = true;
            _wordCount++;
        }
    }

    /// <summary>Exact word search. O(k).</summary>
    public bool Search(string word)
    {
        var node = FindNode(word.ToLower());
        return node?.IsEndOfWord ?? false; // Node exists AND is marked as complete word
    }

    /// <summary>
    /// Prefix check — does any inserted word start with this prefix? O(p).
    /// This is the operation HashMap cannot do efficiently.
    /// </summary>
    public bool StartsWith(string prefix)
    {
        return FindNode(prefix.ToLower()) != null; // Node existing = prefix exists
    }

    /// <summary>
    /// Get all words with a given prefix. O(p + total_chars_in_results).
    /// The autocomplete operation — walk to the prefix node, then DFS.
    /// </summary>
    public IEnumerable<string> GetWordsWithPrefix(string prefix)
    {
        var prefixNode = FindNode(prefix.ToLower());
        if (prefixNode == null) yield break;

        // DFS from the prefix node, collecting all terminal paths
        foreach (var word in CollectWords(prefixNode, prefix.ToLower()))
            yield return word;
    }

    /// <summary>
    /// Delete a word. O(k).
    /// Simply unmarks the terminal flag — does not prune orphaned nodes.
    /// Full pruning (removing leaf nodes that aren't prefixes of other words)
    /// requires a post-order recursive pass. Deferred here for clarity.
    /// </summary>
    public bool Delete(string word)
    {
        var node = FindNode(word.ToLower());
        if (node?.IsEndOfWord != true) return false;
        node.IsEndOfWord = false;
        _wordCount--;
        return true;
    }

    // -------------------------------------------------------------------------
    // Internal helpers
    // -------------------------------------------------------------------------

    private TrieNode? FindNode(string prefix)
    {
        var node = _root;
        foreach (char ch in prefix)
        {
            if (!node.Children.TryGetValue(ch, out node))
                return null;
        }
        return node;
    }

    private IEnumerable<string> CollectWords(TrieNode node, string current)
    {
        if (node.IsEndOfWord) yield return current;
        foreach (var (ch, child) in node.Children)
            foreach (var word in CollectWords(child, current + ch))
                yield return word;
    }

    private class TrieNode
    {
        // Dictionary of children: character → next node
        // Using Dictionary (not array[26]) for Unicode support and memory efficiency
        public Dictionary<char, TrieNode> Children { get; } = new();
        public bool IsEndOfWord { get; set; }
    }
}
