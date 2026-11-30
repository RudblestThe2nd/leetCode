// 108 - Convert Sorted Array to Binary Search Tree - Easy
// Task: Convert a sorted array into a height-balanced binary search tree.
// Official link: https://leetcode.com/problems/convert-sorted-array-to-binary-search-tree/
// Difficulty: Easy
// Question number: 108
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

// Kucuk yardimci sinif: yigina koydugumuz her isin hangi dugumu
// ve dizinin hangi araligini temsil ettigini tutar.
public class GorevKaydi
{
    public TreeNode dugum;
    public int solSinir;
    public int sagSinir;

    public GorevKaydi(TreeNode dugum, int solSinir, int sagSinir)
    {
        this.dugum = dugum;
        this.solSinir = solSinir;
        this.sagSinir = sagSinir;
    }
}

// Yaklasim 2: Iteratif - Yigin (stack) ile araliklari isleme
// Recursive cagrilar yerine, her dugumun hangi dizi araligindan
// turetilecegini bir yiginda tutup dongu ile isliyoruz.
// Zaman Karmasikligi: O(n) - her eleman bir kez islenir
// Alan Karmasikligi: O(log n) - dengeli agac icin yigin derinligi

public class Solution
{
    public TreeNode SortedArrayToBST(int[] dizi)
    {
        if (dizi.Length == 0)
        {
            return null;
        }

        int baslangicOrta = (dizi.Length - 1) / 2;
        TreeNode kok = new TreeNode(dizi[baslangicOrta]);

        Stack<GorevKaydi> yigin = new Stack<GorevKaydi>();
        yigin.Push(new GorevKaydi(kok, 0, dizi.Length - 1));

        while (yigin.Count > 0)
        {
            GorevKaydi gorev = yigin.Pop();

            if (gorev.solSinir > gorev.sagSinir)
            {
                continue;
            }

            int ortaIndeks = gorev.solSinir + (gorev.sagSinir - gorev.solSinir) / 2;

            if (gorev.solSinir <= ortaIndeks - 1)
            {
                int solOrta = gorev.solSinir + (ortaIndeks - 1 - gorev.solSinir) / 2;
                gorev.dugum.sol = new TreeNode(dizi[solOrta]);
                yigin.Push(new GorevKaydi(gorev.dugum.sol, gorev.solSinir, ortaIndeks - 1));
            }

            if (ortaIndeks + 1 <= gorev.sagSinir)
            {
                int sagOrta = ortaIndeks + 1 + (gorev.sagSinir - (ortaIndeks + 1)) / 2;
                gorev.dugum.sag = new TreeNode(dizi[sagOrta]);
                yigin.Push(new GorevKaydi(gorev.dugum.sag, ortaIndeks + 1, gorev.sagSinir));
            }
        }

        return kok;
    }
}
