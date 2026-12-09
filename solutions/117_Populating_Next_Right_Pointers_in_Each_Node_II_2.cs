// 117 - Populating Next Right Pointers in Each Node II - Medium
// Task: Connect each node in any binary tree to its next right node on the same level.
// Official link: https://leetcode.com/problems/populating-next-right-pointers-in-each-node-ii/
// Difficulty: Medium
// Question number: 117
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

// Yaklasim: Sabit alanli yontem. Bir alttaki seviyeyi olusturmak icin
// gecici bir "sahte bas" dugumu kullanilir ve o seviyedeki dugumler sirayla zincire eklenir.
// Agac mukemmel olmadigi icin cocuklarin varligi ayrica kontrol edilir.
// Zaman Karmasikligi: O(n) - her dugum sabit sayida ziyaret edilir.
// Alan Karmasikligi: O(1) - ek veri yapisi kullanilmaz (ozyineleme yigini haric).
public class Solution
{
    public Node Connect(Node kok)
    {
        var suankiSeviye = kok;

        while (suankiSeviye != null)
        {
            var sahteBas = new Node();
            var altSeviyeKuyruguSonu = sahteBas;

            var suankiDugum = suankiSeviye;

            while (suankiDugum != null)
            {
                if (suankiDugum.sol != null)
                {
                    altSeviyeKuyruguSonu.sonraki = suankiDugum.sol;
                    altSeviyeKuyruguSonu = altSeviyeKuyruguSonu.sonraki;
                }

                if (suankiDugum.sag != null)
                {
                    altSeviyeKuyruguSonu.sonraki = suankiDugum.sag;
                    altSeviyeKuyruguSonu = altSeviyeKuyruguSonu.sonraki;
                }

                suankiDugum = suankiDugum.sonraki;
            }

            suankiSeviye = sahteBas.sonraki;
        }

        return kok;
    }
}
