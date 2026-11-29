// 108 - Convert Sorted Array to Binary Search Tree - Easy
// Task: Convert a sorted array into a height-balanced binary search tree.
// Official link: https://leetcode.com/problems/convert-sorted-array-to-binary-search-tree/
// Difficulty: Easy
// Question number: 108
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

// Yaklasim 1: Recursive - Ortadaki elemani kok secme
// Dizinin ortasindaki elemani kok yapip, sol yariyi sol alt agaca,
// sag yariyi sag alt agaca recursive olarak atiyoruz. Bu sayede
// agac otomatik olarak yukseklik bakimindan dengeli olur.
// Zaman Karmasikligi: O(n) - her eleman bir kez islenir
// Alan Karmasikligi: O(log n) - dengeli agacin cagri yigini derinligi

public class Solution
{
    public TreeNode SortedArrayToBST(int[] dizi)
    {
        return InsaEt(dizi, 0, dizi.Length - 1);
    }

    private TreeNode InsaEt(int[] dizi, int solSinir, int sagSinir)
    {
        if (solSinir > sagSinir)
        {
            return null;
        }

        int ortaIndeks = solSinir + (sagSinir - solSinir) / 2;

        TreeNode kok = new TreeNode(dizi[ortaIndeks]);

        kok.sol = InsaEt(dizi, solSinir, ortaIndeks - 1);
        kok.sag = InsaEt(dizi, ortaIndeks + 1, sagSinir);

        return kok;
    }
}
