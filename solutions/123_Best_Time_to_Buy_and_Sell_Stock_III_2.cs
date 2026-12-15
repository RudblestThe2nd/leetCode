// 123 - Best Time to Buy and Sell Stock III - Hard
// Task: Find the maximum profit from at most two stock transactions.
// Official link: https://leetcode.com/problems/best-time-to-buy-and-sell-stock-iii/
// Difficulty: Hard
// Question number: 123
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

// Yaklasim: Sol/Sag dizi tabanli dinamik programlama. Soldan saga giderek her
// gun icin "tek islemle en fazla ne kadar kar" elde edilir hesaplanir, sagdan
// sola giderek de ayni hesap tersten yapilir. Sonra iki taraf birlestirilir.
// Zaman Karmasikligi: O(n) - dizi uc kez taranir (dogrusal).
// Alan Karmasikligi: O(n) - iki yardimci dizi kullanilir.

using System;

public class Solution
{
    public int MaxProfit(int[] fiyatlar)
    {
        int uzunluk = fiyatlar.Length;
        if (uzunluk == 0)
        {
            return 0;
        }

        int[] solKarlar = new int[uzunluk];
        int[] sagKarlar = new int[uzunluk];

        int enDusukFiyat = fiyatlar[0];
        for (int indeks = 1; indeks < uzunluk; indeks++)
        {
            enDusukFiyat = Math.Min(enDusukFiyat, fiyatlar[indeks]);
            solKarlar[indeks] = Math.Max(solKarlar[indeks - 1], fiyatlar[indeks] - enDusukFiyat);
        }

        int enYuksekFiyat = fiyatlar[uzunluk - 1];
        for (int indeks = uzunluk - 2; indeks >= 0; indeks--)
        {
            enYuksekFiyat = Math.Max(enYuksekFiyat, fiyatlar[indeks]);
            sagKarlar[indeks] = Math.Max(sagKarlar[indeks + 1], enYuksekFiyat - fiyatlar[indeks]);
        }

        int enIyiToplamKar = 0;
        for (int indeks = 0; indeks < uzunluk; indeks++)
        {
            int toplamKar = solKarlar[indeks] + sagKarlar[indeks];
            enIyiToplamKar = Math.Max(enIyiToplamKar, toplamKar);
        }

        return enIyiToplamKar;
    }
}
