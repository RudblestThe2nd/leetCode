// 116 - Populating Next Right Pointers in Each Node - Medium
// Task: Connect each node in a perfect binary tree to its next right node.
// Official link: https://leetcode.com/problems/populating-next-right-pointers-in-each-node/
// Difficulty: Medium
// Question number: 116
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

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

// Yaklasim: Kuyruk kullanmadan, kurulmus "sonraki" isaretcilerinden faydalanarak
// bir seviyeden alttaki seviyeye gecis yapan sabit alanli yontem.
// Agac mukemmel oldugu icin her dugumun sol ve sag cocugu ayni anda var olur ya da olmaz.
// Zaman Karmasikligi: O(n) - her dugum sabit sayida ziyaret edilir.
// Alan Karmasikligi: O(1) - ek veri yapisi kullanilmaz (ozyineleme yigini haric).
public class Solution
{
    public Node Connect(Node kok)
    {
        if (kok == null)
        {
            return kok;
        }

        var seviyeninBasi = kok;

        while (seviyeninBasi.sol != null)
        {
            var suankiDugum = seviyeninBasi;

            while (suankiDugum != null)
            {
                suankiDugum.sol.sonraki = suankiDugum.sag;

                if (suankiDugum.sonraki != null)
                {
                    suankiDugum.sag.sonraki = suankiDugum.sonraki.sol;
                }

                suankiDugum = suankiDugum.sonraki;
            }

            seviyeninBasi = seviyeninBasi.sol;
        }

        return kok;
    }
}
