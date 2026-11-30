// 109 - Convert Sorted List to Binary Search Tree - Medium
// Task: Convert a sorted linked list into a height-balanced binary search tree.
// Official link: https://leetcode.com/problems/convert-sorted-list-to-binary-search-tree/
// Difficulty: Medium
// Question number: 109
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

using System.Collections.Generic;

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

// Yaklasim 1: Once diziye kopyala, sonra ortadan bolerek recursive insa et
// Baglantili listeyi bastan sona gezip degerleri bir diziye aktariyoruz,
// ardindan 108. soruda oldugu gibi dizinin ortasini kok secerek
// recursive biciminde dengeli bir agac kuruyoruz.
// Zaman Karmasikligi: O(n) - listeyi kopyalama ve agaci kurma
// Alan Karmasikligi: O(n) - degerleri tutan yardimci dizi

public class Solution
{
    public TreeNode SortedListToBST(ListNode bas)
    {
        List<int> degerler = new List<int>();

        ListNode gecici = bas;

        while (gecici != null)
        {
            degerler.Add(gecici.deger);
            gecici = gecici.sonraki;
        }

        return InsaEt(degerler, 0, degerler.Count - 1);
    }

    private TreeNode InsaEt(List<int> degerler, int solSinir, int sagSinir)
    {
        if (solSinir > sagSinir)
        {
            return null;
        }

        int ortaIndeks = solSinir + (sagSinir - solSinir) / 2;

        TreeNode kok = new TreeNode(degerler[ortaIndeks]);

        kok.sol = InsaEt(degerler, solSinir, ortaIndeks - 1);
        kok.sag = InsaEt(degerler, ortaIndeks + 1, sagSinir);

        return kok;
    }
}
