using System.Collections.Generic;

namespace HospitalWeb.DataStructures
{
    public class TrieNode
    {
        public Dictionary<char, TrieNode> Children { get; set; } = new Dictionary<char, TrieNode>();
        public bool IsEndOfWord { get; set; } = false;
    }

    public class Trie
    {
        private readonly TrieNode root;

        public Trie()
        {
            root = new TrieNode();
        }

        // Insertar un nombre en el Trie
        public void Insert(string word)
        {
            var current = root;
            foreach (var ch in word.ToLower())
            {
                if (!current.Children.ContainsKey(ch))
                {
                    current.Children[ch] = new TrieNode();
                }
                current = current.Children[ch];
            }
            current.IsEndOfWord = true;
        }

        // Buscar nombres por prefijo
        public List<string> SearchByPrefix(string prefix)
        {
            var results = new List<string>();
            var current = root;

            foreach (var ch in prefix.ToLower())
            {
                if (!current.Children.ContainsKey(ch))
                {
                    return results; // Prefijo no encontrado
                }
                current = current.Children[ch];
            }

            DFS(current, prefix.ToLower(), results);
            return results;
        }

        // Recorrido en profundidad para obtener todas las palabras
        private void DFS(TrieNode node, string prefix, List<string> results)
        {
            if (node.IsEndOfWord)
            {
                results.Add(prefix);
            }

            foreach (var child in node.Children)
            {
                DFS(child.Value, prefix + child.Key, results);
            }
        }
    }
}
