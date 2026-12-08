// 117 - Populating Next Right Pointers in Each Node II - Medium
// Task: Connect each node in any binary tree to its next right node on the same level.
// Official link: https://leetcode.com/problems/populating-next-right-pointers-in-each-node-ii/
// Difficulty: Medium
// Question number: 117
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

using System.Collections.Generic;

public class Node
{
    public int deger;
    public Node sol;
    public Node sag;
    public Node sonraki;

    public Node(int deger = 0, Node sol = null, Node sag = null, Node sonraki = null)
    {
        this.deger = deger;
        this.sol = sol;
        this.sag = sag;
        this.sonraki = sonraki;
    }
}

// Yaklasim: Genislik oncelikli arama (BFS), her seviyeyi bir kuyruk ile gezip
// ayni seviyedeki ardisik dugumleri birbirine baglar. Agac mukemmel olmadigindan
// her dugumde cocuklarin varligi tek tek kontrol edilir.
// Zaman Karmasikligi: O(n) - her dugum bir defa kuyruga girer ve cikar.
// Alan Karmasikligi: O(n) - en kalabalik seviyedeki dugum sayisi kadar kuyruk alani.
public class Solution
{
    public Node Connect(Node kok)
    {
        if (kok == null)
        {
            return kok;
        }

        var kuyruk = new Queue<Node>();
        kuyruk.Enqueue(kok);

        while (kuyruk.Count > 0)
        {
            int seviyeBoyutu = kuyruk.Count;
            Node oncekiDugum = null;

            for (int i = 0; i < seviyeBoyutu; i++)
            {
                var suankiDugum = kuyruk.Dequeue();

                if (oncekiDugum != null)
                {
                    oncekiDugum.sonraki = suankiDugum;
                }

                oncekiDugum = suankiDugum;

                if (suankiDugum.sol != null)
                {
                    kuyruk.Enqueue(suankiDugum.sol);
                }

                if (suankiDugum.sag != null)
                {
                    kuyruk.Enqueue(suankiDugum.sag);
                }
            }
        }

        return kok;
    }
}
