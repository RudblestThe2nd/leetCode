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

// Yaklasim: BFS (Genislik Oncelikli Arama) ile kopyalama.
// Baslangic dugumunden kuyruk yardimiyla tum grafi gezip, her dugum icin
// bir kopya olusturuyoruz ve harita (Dictionary) ile orijinal -> kopya eslemesini takip ediyoruz.
// Zaman Karmasikligi: O(V + E) - her dugum ve her kenar bir kez islenir.
// Alan Karmasikligi: O(V) - harita ve kuyruk icin.
public class Solution
{
    public Node CloneGraph(Node dugum)
    {
        if (dugum == null)
        {
            return null;
        }

        var harita = new Dictionary<Node, Node>();
        var kuyruk = new Queue<Node>();

        harita[dugum] = new Node(dugum.deger);
        kuyruk.Enqueue(dugum);

        while (kuyruk.Count > 0)
        {
            var guncelDugum = kuyruk.Dequeue();

            foreach (var komsu in guncelDugum.komsular)
            {
                if (!harita.ContainsKey(komsu))
                {
                    harita[komsu] = new Node(komsu.deger);
                    kuyruk.Enqueue(komsu);
                }

                harita[guncelDugum].komsular.Add(harita[komsu]);
            }
        }

        return harita[dugum];
    }
}
