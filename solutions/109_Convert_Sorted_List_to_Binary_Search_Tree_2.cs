// 109 - Convert Sorted List to Binary Search Tree - Medium
// Task: Convert a sorted linked list into a height-balanced binary search tree.
// Official link: https://leetcode.com/problems/convert-sorted-list-to-binary-search-tree/
// Difficulty: Medium
// Question number: 109
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

public class ListNode
{
    public int deger;
    public ListNode sonraki;

    public ListNode(int deger = 0, ListNode sonraki = null)
    {
        this.deger = deger;
        this.sonraki = sonraki;
    }
}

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

// Yaklasim 2: Once eleman sayisini say, sonra simulated-inorder ile insa et
// Listenin toplam uzunlugunu buluyoruz. Ardindan bir isaretci ile listeyi
// inorder sirayla (sol - kok - sag) taklit ederek dugumleri olustur; bu sayede
// diziye kopyalamaya gerek kalmadan dogrudan baglantili listeden agac kurulur.
// Zaman Karmasikligi: O(n) - liste bir kez uzunluk icin, bir kez insa icin gezilir
// Alan Karmasikligi: O(log n) - dengeli agacin cagri yigini derinligi

public class Solution
{
    private ListNode simdikiDugum;

    public TreeNode SortedListToBST(ListNode bas)
    {
        int uzunluk = 0;
        ListNode gecici = bas;

        while (gecici != null)
        {
            uzunluk++;
            gecici = gecici.sonraki;
        }

        simdikiDugum = bas;

        return InsaEt(0, uzunluk - 1);
    }

    private TreeNode InsaEt(int solSinir, int sagSinir)
    {
        if (solSinir > sagSinir)
        {
            return null;
        }

        int ortaIndeks = solSinir + (sagSinir - solSinir) / 2;

        TreeNode solAgac = InsaEt(solSinir, ortaIndeks - 1);

        TreeNode kok = new TreeNode(simdikiDugum.deger);
        kok.sol = solAgac;

        simdikiDugum = simdikiDugum.sonraki;

        kok.sag = InsaEt(ortaIndeks + 1, sagSinir);

        return kok;
    }
}
