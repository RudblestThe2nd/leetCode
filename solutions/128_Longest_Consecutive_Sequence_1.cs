// 128 - Longest Consecutive Sequence - Medium
// Task: Find the length of the longest consecutive integer sequence in an unsorted array.
// Official link: https://leetcode.com/problems/longest-consecutive-sequence/
// Difficulty: Medium
// Question number: 128
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

// Yaklasim: HashSet ile O(1) arama. Tum sayilari kumeye koyup, sadece bir
// dizinin "baslangici" olan sayilardan (yani bir onceki sayi kumede yoksa)
// baslayarak ileriye dogru ardisik sayilari sayariz.
// Zaman Karmasikligi: O(n) - her sayi en fazla bir kez ic donguye girer.
// Alan Karmasikligi: O(n) - HashSet icin ek bellek.

using System;
using System.Collections.Generic;

public class Solution
{
    public int LongestConsecutive(int[] sayilar)
    {
        HashSet<int> sayiKumesi = new HashSet<int>(sayilar);
        int enUzunDizi = 0;

        foreach (int sayi in sayiKumesi)
        {
            if (sayiKumesi.Contains(sayi - 1))
            {
                continue;
            }

            int mevcutSayi = sayi;
            int mevcutUzunluk = 1;

            while (sayiKumesi.Contains(mevcutSayi + 1))
            {
                mevcutSayi++;
                mevcutUzunluk++;
            }

            enUzunDizi = Math.Max(enUzunDizi, mevcutUzunluk);
        }

        return enUzunDizi;
    }
}
