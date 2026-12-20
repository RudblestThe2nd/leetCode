// 129 - Sum Root to Leaf Numbers - Medium
// Task: Sum all numbers formed by root-to-leaf paths in a binary tree.
// Official link: https://leetcode.com/problems/sum-root-to-leaf-numbers/
// Difficulty: Medium
// Question number: 129
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

// Yaklasim: Recursive (ozyinelemeli) DFS. Kokten yaprağa giderken yol boyunca
// olusan sayiyi tasiyoruz (mevcutSayi * 10 + dugum.deger). Yaprak dugume
// ulasildiginda bu sayiyi toplama ekleriz.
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
    public int SumNumbers(TreeNode kok)
    {
        return YolToplamiHesapla(kok, 0);
    }

    private int YolToplamiHesapla(TreeNode dugum, int mevcutSayi)
    {
        if (dugum == null)
        {
            return 0;
        }

        int yeniSayi = mevcutSayi * 10 + dugum.deger;

        if (dugum.sol == null && dugum.sag == null)
        {
            return yeniSayi;
        }

        int solToplam = YolToplamiHesapla(dugum.sol, yeniSayi);
        int sagToplam = YolToplamiHesapla(dugum.sag, yeniSayi);

        return solToplam + sagToplam;
    }
}
