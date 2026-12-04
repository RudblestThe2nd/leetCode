// 113 - Path Sum II - Medium
// Task: Return all root-to-leaf paths whose values sum to a target.
// Official link: https://leetcode.com/problems/path-sum-ii/
// Difficulty: Medium
// Question number: 113
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

using System.Collections.Generic;

public class TreeNode
{
    public int deger;
    public TreeNode sol;
    public TreeNode sag;

    public TreeNode(int deger = 0, TreeNode sol = null, TreeNode sag = null)
    {
        this.deger = deger;
        this.sol = sol;
        this.sag = sag;
    }
}

// Yaklasim: Geriye donusla (backtracking) derinlik oncelikli arama.
// Kok dugumden yaprak dugumlere kadar olan yolu bir listede tutuyoruz.
// Yaprak dugume ulasip toplam hedefe esitse yolun bir kopyasini sonuca ekliyoruz.
// Zaman Karmasikligi: O(n^2) - en kotu durumda her yaprakta yol kopyalanir (n dugum, yol uzunlugu n olabilir).
// Alan Karmasikligi: O(n) - ozyineleme yigini ve gecerli yol icin kullanilan alan.
public class Solution
{
    public IList<IList<int>> PathSum(TreeNode kok, int hedef)
    {
        var sonuc = new List<IList<int>>();
        var gecerliYol = new List<int>();

        GeriyeDon(kok, hedef, gecerliYol, sonuc);

        return sonuc;
    }

    private void GeriyeDon(TreeNode dugum, long kalanToplam, List<int> gecerliYol, List<IList<int>> sonuc)
    {
        if (dugum == null)
        {
            return;
        }

        gecerliYol.Add(dugum.deger);
        kalanToplam -= dugum.deger;

        bool yapraktir = dugum.sol == null && dugum.sag == null;

        if (yapraktir && kalanToplam == 0)
        {
            sonuc.Add(new List<int>(gecerliYol));
        }
        else
        {
            GeriyeDon(dugum.sol, kalanToplam, gecerliYol, sonuc);
            GeriyeDon(dugum.sag, kalanToplam, gecerliYol, sonuc);
        }

        gecerliYol.RemoveAt(gecerliYol.Count - 1);
    }
}
