// 121 - Best Time to Buy and Sell Stock - Easy
// Task: Find the maximum profit from one stock buy and one later sell.
// Official link: https://leetcode.com/problems/best-time-to-buy-and-sell-stock/
// Difficulty: Easy
// Question number: 121
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

// Yaklasim: Kadane algoritmasina benzer dinamik programlama bakis acisi.
// Ardisik gunler arasindaki fiyat farklari uzerinde en buyuk alt dizi toplami aranir;
// bu, en iyi alis-satis karina denk gelir.
// Zaman Karmasikligi: O(n) - fiyat dizisi bir defa gezilir.
// Alan Karmasikligi: O(1) - sadece sabit sayida degisken kullanilir.
public class Solution
{
    public int MaxProfit(int[] fiyatlar)
    {
        int enYuksekKar = 0;
        int suankiEnIyiToplam = 0;

        for (int indeks = 1; indeks < fiyatlar.Length; indeks++)
        {
            int gunlukFark = fiyatlar[indeks] - fiyatlar[indeks - 1];

            suankiEnIyiToplam = System.Math.Max(0, suankiEnIyiToplam + gunlukFark);
            enYuksekKar = System.Math.Max(enYuksekKar, suankiEnIyiToplam);
        }

        return enYuksekKar;
    }
}
