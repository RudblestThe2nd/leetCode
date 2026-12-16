// 124 - Binary Tree Maximum Path Sum - Hard
// Task: Find the maximum path sum in a binary tree, where a path may start and end at any nodes.
// Official link: https://leetcode.com/problems/binary-tree-maximum-path-sum/
// Difficulty: Hard
// Question number: 124
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

// Yaklasim: Iteratif post-order DFS (kendi yigin/stack yapimizla, sistem
// ozyinelemesi kullanmadan). Her dugumun cocuklarindan gelen tek yonlu en iyi
// kazanci bir harita (dictionary) icinde saklariz, dugumler cocuklarindan
// sonra islenir (post-order sirasi).
// Zaman Karmasikligi: O(n) - her dugum bir kez islenir.
// Alan Karmasikligi: O(n) - yigin ve harita icin ek bellek.

using System;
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

public class Solution
{
    public int MaxPathSum(TreeNode kok)
    {
        if (kok == null)
        {
            return 0;
        }

        int enIyiSonuc = int.MinValue;

        Stack<TreeNode> yigin = new Stack<TreeNode>();
        Stack<TreeNode> postOrderSirasi = new Stack<TreeNode>();
        Dictionary<TreeNode, int> tekYonluKazanc = new Dictionary<TreeNode, int>();

        yigin.Push(kok);
        while (yigin.Count > 0)
        {
            TreeNode dugum = yigin.Pop();
            postOrderSirasi.Push(dugum);

            if (dugum.sol != null)
            {
                yigin.Push(dugum.sol);
            }
            if (dugum.sag != null)
            {
                yigin.Push(dugum.sag);
            }
        }

        while (postOrderSirasi.Count > 0)
        {
            TreeNode dugum = postOrderSirasi.Pop();

            int solKazanc = dugum.sol != null && tekYonluKazanc.ContainsKey(dugum.sol)
                ? Math.Max(0, tekYonluKazanc[dugum.sol])
                : 0;

            int sagKazanc = dugum.sag != null && tekYonluKazanc.ContainsKey(dugum.sag)
                ? Math.Max(0, tekYonluKazanc[dugum.sag])
                : 0;

            int tepeYolu = dugum.deger + solKazanc + sagKazanc;
            enIyiSonuc = Math.Max(enIyiSonuc, tepeYolu);

            tekYonluKazanc[dugum] = dugum.deger + Math.Max(solKazanc, sagKazanc);
        }

        return enIyiSonuc;
    }
}
