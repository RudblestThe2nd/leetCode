// 137 - Single Number II - Medium
// Task: Find the element that appears once when every other element appears three times.
// Official link: https://leetcode.com/problems/single-number-ii/
// Difficulty: Medium
// Question number: 137
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

using System.Collections.Generic;

// Yaklasim: Harita (Dictionary) ile frekans sayma.
// Her sayinin dizide kac kez gectigini bir haritada tutariz, sonunda
// frekansi 1 olan sayiyi bulup dondururuz.
// Zaman Karmasikligi: O(n) - dizi bir kez taranir, harita aramalari O(1) ortalama.
// Alan Karmasikligi: O(n) - farkli sayilar icin harita boyutu.
public class Solution
{
    public int SingleNumber(int[] sayilar)
    {
        var frekansHaritasi = new Dictionary<int, int>();

        foreach (int sayi in sayilar)
        {
            if (frekansHaritasi.ContainsKey(sayi))
            {
                frekansHaritasi[sayi]++;
            }
            else
            {
                frekansHaritasi[sayi] = 1;
            }
        }

        foreach (var eslesme in frekansHaritasi)
        {
            if (eslesme.Value == 1)
            {
                return eslesme.Key;
            }
        }

        return 0;
    }
}
