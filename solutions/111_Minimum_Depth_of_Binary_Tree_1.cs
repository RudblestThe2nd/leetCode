// 111 - Minimum Depth of Binary Tree - Easy
// Task: Return the minimum depth from the root to any leaf in a binary tree.
// Official link: https://leetcode.com/problems/minimum-depth-of-binary-tree/
// Difficulty: Easy
// Question number: 111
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

// Yaklasim 1: Recursive DFS
// Bir dugumun tek cocugu varsa, bos olan tarafi yaprak sayilmaz; bu yuzden
// sadece dolu olan tarafin derinligini kullaniyoruz. Iki cocuk da varsa
// kucuk olan derinligi aliyoruz.
// Zaman Karmasikligi: O(n) - en kotu durumda tum dugumler gezilir
// Alan Karmasikligi: O(h) - h agac yuksekligi, cagri yigini icin

public class Solution
{
    public int MinDepth(TreeNode kok)
    {
        if (kok == null)
        {
            return 0;
        }

        if (kok.sol == null && kok.sag == null)
        {
            return 1;
        }

        if (kok.sol == null)
        {
            return MinDepth(kok.sag) + 1;
        }

        if (kok.sag == null)
        {
            return MinDepth(kok.sol) + 1;
        }

        int solDerinlik = MinDepth(kok.sol);
        int sagDerinlik = MinDepth(kok.sag);

        int kucukOlan = solDerinlik < sagDerinlik ? solDerinlik : sagDerinlik;

        return kucukOlan + 1;
    }
}
