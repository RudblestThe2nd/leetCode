// 112 - Path Sum - Easy
// Task: Check whether a binary tree has a root-to-leaf path whose values sum to a target.
// Official link: https://leetcode.com/problems/path-sum/
// Difficulty: Easy
// Question number: 112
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

// Yaklasim 2: Iteratif DFS - yigin ile (dugum, o dugume kadarki toplam) tutma
// Her yigina eklenen eleman icin koktan o dugume kadar biriken toplami
// birlikte saklayip, yaprak dugumde bu toplamin hedefe esit olup olmadigina bakiyoruz.
// Zaman Karmasikligi: O(n) - en kotu durumda tum dugumler gezilir
// Alan Karmasikligi: O(n) - yigin icin en kotu durumda tum dugumler

public class Solution
{
    public bool HasPathSum(TreeNode kok, int hedefToplam)
    {
        if (kok == null)
        {
            return false;
        }

        Stack<TreeNode> dugumYigini = new Stack<TreeNode>();
        Stack<int> toplamYigini = new Stack<int>();

        dugumYigini.Push(kok);
        toplamYigini.Push(kok.deger);

        while (dugumYigini.Count > 0)
        {
            TreeNode simdikiDugum = dugumYigini.Pop();
            int simdikiToplam = toplamYigini.Pop();

            if (simdikiDugum.sol == null && simdikiDugum.sag == null)
            {
                if (simdikiToplam == hedefToplam)
                {
                    return true;
                }
            }

            if (simdikiDugum.sol != null)
            {
                dugumYigini.Push(simdikiDugum.sol);
                toplamYigini.Push(simdikiToplam + simdikiDugum.sol.deger);
            }

            if (simdikiDugum.sag != null)
            {
                dugumYigini.Push(simdikiDugum.sag);
                toplamYigini.Push(simdikiToplam + simdikiDugum.sag.deger);
            }
        }

        return false;
    }
}
