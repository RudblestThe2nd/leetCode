// 128 - Longest Consecutive Sequence - Medium
// Task: Find the length of the longest consecutive integer sequence in an unsorted array.
// Official link: https://leetcode.com/problems/longest-consecutive-sequence/
// Difficulty: Medium
// Question number: 128
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

// Yaklasim: Once sirala, sonra tek gecis ile ardisik uzunluklari say.
// Siralanmis dizide ayni degerleri atlayip, ardisik farklar 1 olan bolgelerin
// uzunluguna bakariz. HashSet kullanmadan sadece siralama ile cozeriz.
// Zaman Karmasikligi: O(n log n) - siralama adimi baskindir.
// Alan Karmasikligi: O(n) - siralama icin kopya dizi (veya O(log n) yerinde siralama icin).

using System;

public class Solution
{
    public int LongestConsecutive(int[] sayilar)
    {
        if (sayilar == null || sayilar.Length == 0)
        {
            return 0;
        }

        int[] siraliDizi = (int[])sayilar.Clone();
        Array.Sort(siraliDizi);

        int enUzunDizi = 1;
        int mevcutUzunluk = 1;

        for (int indeks = 1; indeks < siraliDizi.Length; indeks++)
        {
            if (siraliDizi[indeks] == siraliDizi[indeks - 1])
            {
                continue;
            }

            if (siraliDizi[indeks] == siraliDizi[indeks - 1] + 1)
            {
                mevcutUzunluk++;
            }
            else
            {
                mevcutUzunluk = 1;
            }

            enUzunDizi = Math.Max(enUzunDizi, mevcutUzunluk);
        }

        return enUzunDizi;
    }
}
