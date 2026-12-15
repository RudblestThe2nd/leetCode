// 124 - Binary Tree Maximum Path Sum - Hard
// Task: Find the maximum path sum in a binary tree, where a path may start and end at any nodes.
// Official link: https://leetcode.com/problems/binary-tree-maximum-path-sum/
// Difficulty: Hard
// Question number: 124
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

// Yaklasim: Recursive (ozyinelemeli) DFS. Her dugum icin, o dugumden asagiya
// tek bir kola devam edebilecek en iyi tek yonlu yolu dondururuz; ayni anda
// dugumu tepe noktasi yapan (sol + dugum + sag) yolu global en iyi sonuc ile
// karsilastiririz.
// Zaman Karmasikligi: O(n) - her dugum bir kez ziyaret edilir.
// Alan Karmasikligi: O(h) - h agac yuksekligi, ozyineleme yigini icin.

using System;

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

public class Solution
{
    private int enIyiSonuc;

    public int MaxPathSum(TreeNode kok)
    {
        enIyiSonuc = int.MinValue;
        TekYonluEnIyiYol(kok);
        return enIyiSonuc;
    }

    private int TekYonluEnIyiYol(TreeNode dugum)
    {
        if (dugum == null)
        {
            return 0;
        }

        int solKazanc = Math.Max(0, TekYonluEnIyiYol(dugum.sol));
        int sagKazanc = Math.Max(0, TekYonluEnIyiYol(dugum.sag));

        int tepeYolu = dugum.deger + solKazanc + sagKazanc;
        enIyiSonuc = Math.Max(enIyiSonuc, tepeYolu);

        return dugum.deger + Math.Max(solKazanc, sagKazanc);
    }
}
