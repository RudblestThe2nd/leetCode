// 107 - Binary Tree Level Order Traversal II - Medium
// Task: Return the bottom-up level-order traversal of a binary tree.
// Official link: https://leetcode.com/problems/binary-tree-level-order-traversal-ii/
// Difficulty: Medium
// Question number: 107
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

// Yaklasim 2: Recursive DFS + seviye indeksine gore doldurma, sonda ters cevirme
// Agaci derinlik oncelikli gezip her dugumu kendi seviye listesine ekliyoruz.
// En sonda tum sonuc listesini ters cevirerek asagidan yukariya siralamayi elde ediyoruz.
// Zaman Karmasikligi: O(n) - her dugume bir kez ugranir
// Alan Karmasikligi: O(n) - cagri yigini ve sonuc listesi icin

public class Solution
{
    public IList<IList<int>> LevelOrderBottom(TreeNode kok)
    {
        List<List<int>> sonuc = new List<List<int>>();

        DerinlikGez(kok, 0, sonuc);

        sonuc.Reverse();

        IList<IList<int>> donusSonucu = new List<IList<int>>();

        foreach (List<int> seviye in sonuc)
        {
            donusSonucu.Add(seviye);
        }

        return donusSonucu;
    }

    private void DerinlikGez(TreeNode dugum, int seviyeIndeksi, List<List<int>> sonuc)
    {
        if (dugum == null)
        {
            return;
        }

        if (sonuc.Count == seviyeIndeksi)
        {
            sonuc.Add(new List<int>());
        }

        sonuc[seviyeIndeksi].Add(dugum.deger);

        DerinlikGez(dugum.sol, seviyeIndeksi + 1, sonuc);
        DerinlikGez(dugum.sag, seviyeIndeksi + 1, sonuc);
    }
}
