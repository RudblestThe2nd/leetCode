// 136 - Single Number - Easy
// Task: Find the element that appears once when every other element appears twice.
// Official link: https://leetcode.com/problems/single-number/
// Difficulty: Easy
// Question number: 136
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

using System.Collections.Generic;

// Yaklasim: HashSet kullanarak eleman gorulme durumunu takip etme.
// Bir sayi kumede varsa cikartilir (ikinci kez goruldugu icin ciftini bulduk),
// yoksa kumeye eklenir. Sonunda kumede kalan tek eleman cevaptir.
// Zaman Karmasikligi: O(n) - dizi bir kez taranir.
// Alan Karmasikligi: O(n) - en fazla n/2 eleman kumede tutulabilir.
public class Solution
{
    public int SingleNumber(int[] sayilar)
    {
        var kume = new HashSet<int>();

        foreach (int sayi in sayilar)
        {
            if (kume.Contains(sayi))
            {
                kume.Remove(sayi);
            }
            else
            {
                kume.Add(sayi);
            }
        }

        foreach (int sayi in kume)
        {
            return sayi;
        }

        return 0;
    }
}
