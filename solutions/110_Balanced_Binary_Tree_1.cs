// 110 - Balanced Binary Tree - Easy
// Task: Determine whether a binary tree is height-balanced.
// Official link: https://leetcode.com/problems/balanced-binary-tree/
// Difficulty: Easy
// Question number: 110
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

// Yaklasim 1: Yukaridan asagiya (top-down) - her dugumde derinlik yeniden hesaplama
// Her dugum icin sol ve sag alt agaclarin derinligini ayri ayri hesaplayip
// farklarini kontrol ediyoruz. Basit ama ayni derinlikler tekrar tekrar hesaplanir.
// Zaman Karmasikligi: O(n log n) - en kotu durumda her seviyede derinlik yeniden hesaplanir
// Alan Karmasikligi: O(h) - h agac yuksekligi, cagri yigini icin

public class Solution
{
    public bool IsBalanced(TreeNode kok)
    {
        if (kok == null)
        {
            return true;
        }

        int solDerinlik = Derinlik(kok.sol);
        int sagDerinlik = Derinlik(kok.sag);

        int fark = solDerinlik - sagDerinlik;

        if (fark > 1 || fark < -1)
        {
            return false;
        }

        return IsBalanced(kok.sol) && IsBalanced(kok.sag);
    }

    private int Derinlik(TreeNode dugum)
    {
        if (dugum == null)
        {
            return 0;
        }

        int solDerinlik = Derinlik(dugum.sol);
        int sagDerinlik = Derinlik(dugum.sag);

        int buyukOlan = solDerinlik > sagDerinlik ? solDerinlik : sagDerinlik;

        return buyukOlan + 1;
    }
}
