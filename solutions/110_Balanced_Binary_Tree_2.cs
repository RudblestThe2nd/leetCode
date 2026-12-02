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

// Yaklasim 2: Asagidan yukariya (bottom-up) - tek gecis, erken cikis
// Derinligi hesaplarken ayni zamanda dengesizlik bulundugunda -1 dondurup
// yukari dogru yayiyoruz. Boylece agac tek bir gecis ile kontrol edilir.
// Zaman Karmasikligi: O(n) - her dugume bir kez ugranir
// Alan Karmasikligi: O(h) - h agac yuksekligi, cagri yigini icin

public class Solution
{
    public bool IsBalanced(TreeNode kok)
    {
        return DengeliDerinlik(kok) != -1;
    }

    private int DengeliDerinlik(TreeNode dugum)
    {
        if (dugum == null)
        {
            return 0;
        }

        int solDerinlik = DengeliDerinlik(dugum.sol);

        if (solDerinlik == -1)
        {
            return -1;
        }

        int sagDerinlik = DengeliDerinlik(dugum.sag);

        if (sagDerinlik == -1)
        {
            return -1;
        }

        int fark = solDerinlik - sagDerinlik;

        if (fark > 1 || fark < -1)
        {
            return -1;
        }

        int buyukOlan = solDerinlik > sagDerinlik ? solDerinlik : sagDerinlik;

        return buyukOlan + 1;
    }
}
