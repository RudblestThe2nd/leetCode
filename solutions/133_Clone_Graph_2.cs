// 133 - Clone Graph - Medium
// Task: Create a deep copy of an undirected graph.
// Official link: https://leetcode.com/problems/clone-graph/
// Difficulty: Medium
// Question number: 133
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

using System.Collections.Generic;

// Standart LeetCode Node tanimi (alan adlari Turkce yapildi).
public class Node
{
    public int deger;
    public IList<Node> komsular;

    public Node()
    {
        deger = 0;
        komsular = new List<Node>();
    }

    public Node(int _deger)
    {
        deger = _deger;
        komsular = new List<Node>();
    }

    public Node(int _deger, List<Node> _komsular)
    {
        deger = _deger;
        komsular = _komsular;
    }
}

// Yaklasim: DFS (Derinlik Oncelikli Arama) ile ozyinelemeli kopyalama.
// Her dugum icin bir kopya olusturup harita uzerinden takip ediyoruz,
// sonra her komsuya ozyinelemeli olarak gidip kopyalarini baglaniyoruz.
// Zaman Karmasikligi: O(V + E) - her dugum ve her kenar bir kez ziyaret edilir.
// Alan Karmasikligi: O(V) - harita ve ozyineleme yigini (call stack) icin.
public class Solution
{
    private Dictionary<Node, Node> harita = new Dictionary<Node, Node>();

    public Node CloneGraph(Node dugum)
    {
        if (dugum == null)
        {
            return null;
        }

        if (harita.ContainsKey(dugum))
        {
            return harita[dugum];
        }

        var kopyaDugum = new Node(dugum.deger);
        harita[dugum] = kopyaDugum;

        foreach (var komsu in dugum.komsular)
        {
            kopyaDugum.komsular.Add(CloneGraph(komsu));
        }

        return kopyaDugum;
    }
}
