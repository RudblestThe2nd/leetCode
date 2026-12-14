// 123 - Best Time to Buy and Sell Stock III - Hard
// Task: Find the maximum profit from at most two stock transactions.
// Official link: https://leetcode.com/problems/best-time-to-buy-and-sell-stock-iii/
// Difficulty: Hard
// Question number: 123
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

// Yaklasim: Durum makinesi (4 degisken ile tek gecis) - dinamik programlamanin
// alan optimizasyonu yapilmis hali. Iki islem icin en iyi kar durumlarini takip ederiz.
// Zaman Karmasikligi: O(n) - dizi bir kez taranir.
// Alan Karmasikligi: O(1) - sabit sayida degisken kullanilir.

using System;

public class Solution
{
    public int MaxProfit(int[] fiyatlar)
    {
        if (fiyatlar == null || fiyatlar.Length == 0)
        {
            return 0;
        }

        int birinciAlisKar = int.MinValue;
        int birinciSatisKar = 0;
        int ikinciAlisKar = int.MinValue;
        int ikinciSatisKar = 0;

        for (int indeks = 0; indeks < fiyatlar.Length; indeks++)
        {
            int fiyat = fiyatlar[indeks];

            birinciAlisKar = Math.Max(birinciAlisKar, -fiyat);
            birinciSatisKar = Math.Max(birinciSatisKar, birinciAlisKar + fiyat);

            ikinciAlisKar = Math.Max(ikinciAlisKar, birinciSatisKar - fiyat);
            ikinciSatisKar = Math.Max(ikinciSatisKar, ikinciAlisKar + fiyat);
        }

        return ikinciSatisKar;
    }
}
