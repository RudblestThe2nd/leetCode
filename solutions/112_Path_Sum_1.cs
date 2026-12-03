// 112 - Path Sum - Easy
// Task: Check whether a binary tree has a root-to-leaf path whose values sum to a target.
// Official link: https://leetcode.com/problems/path-sum/
// Difficulty: Easy
// Question number: 112
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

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

// Yaklasim 1: Recursive DFS - kalan hedefi asagi tasima
// Her adimda hedef degerden mevcut dugumun degerini cikarip kalan hedefi
// cocuklara aktariyoruz. Yaprak dugume ulasildiginda kalan hedef sifirsa
// yol bulunmus olur.
// Zaman Karmasikligi: O(n) - en kotu durumda tum dugumler gezilir
// Alan Karmasikligi: O(h) - h agac yuksekligi, cagri yigini icin

public class Solution
{
    public bool HasPathSum(TreeNode kok, int hedefToplam)
    {
        if (kok == null)
        {
            return false;
        }

        int kalanHedef = hedefToplam - kok.deger;

        if (kok.sol == null && kok.sag == null)
        {
            return kalanHedef == 0;
        }

        return HasPathSum(kok.sol, kalanHedef) || HasPathSum(kok.sag, kalanHedef);
    }
}
