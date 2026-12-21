// 129 - Sum Root to Leaf Numbers - Medium
// Task: Sum all numbers formed by root-to-leaf paths in a binary tree.
// Official link: https://leetcode.com/problems/sum-root-to-leaf-numbers/
// Difficulty: Medium
// Question number: 129
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

// Yaklasim: Iteratif genislik oncelikli arama (BFS). Kuyrukta (dugum, o ana
// kadar olusan sayi) ciftlerini tutariz, ozyineleme kullanmadan katman katman
// ilerleyip yaprak dugumlere ulasildiginda toplamlari biriktiririz.
// Zaman Karmasikligi: O(n) - her dugum bir kez islenir.
// Alan Karmasikligi: O(n) - kuyrukta en fazla bir katman kadar dugum tutulur.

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
    public int SumNumbers(TreeNode kok)
    {
        if (kok == null)
        {
            return 0;
        }

        int genelToplam = 0;

        Queue<TreeNode> dugumKuyrugu = new Queue<TreeNode>();
        Queue<int> sayiKuyrugu = new Queue<int>();

        dugumKuyrugu.Enqueue(kok);
        sayiKuyrugu.Enqueue(kok.deger);

        while (dugumKuyrugu.Count > 0)
        {
            TreeNode dugum = dugumKuyrugu.Dequeue();
            int mevcutSayi = sayiKuyrugu.Dequeue();

            if (dugum.sol == null && dugum.sag == null)
            {
                genelToplam += mevcutSayi;
                continue;
            }

            if (dugum.sol != null)
            {
                dugumKuyrugu.Enqueue(dugum.sol);
                sayiKuyrugu.Enqueue(mevcutSayi * 10 + dugum.sol.deger);
            }

            if (dugum.sag != null)
            {
                dugumKuyrugu.Enqueue(dugum.sag);
                sayiKuyrugu.Enqueue(mevcutSayi * 10 + dugum.sag.deger);
            }
        }

        return genelToplam;
    }
}
