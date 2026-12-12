// 121 - Best Time to Buy and Sell Stock - Easy
// Task: Find the maximum profit from one stock buy and one later sell.
// Official link: https://leetcode.com/problems/best-time-to-buy-and-sell-stock/
// Difficulty: Easy
// Question number: 121
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

// Yaklasim: Tek gecisli (single pass), su ana kadarki en dusuk fiyati takip eden yontem.
// Her gun icin, o gun satildiginda elde edilecek kar hesaplanir ve en buyugu saklanir.
// Zaman Karmasikligi: O(n) - fiyat dizisi bir defa gezilir.
// Alan Karmasikligi: O(1) - sadece sabit sayida degisken kullanilir.
public class Solution
{
    public int MaxProfit(int[] fiyatlar)
    {
        if (fiyatlar.Length == 0)
        {
            return 0;
        }

        int enDusukFiyat = fiyatlar[0];
        int enYuksekKar = 0;

        for (int indeks = 1; indeks < fiyatlar.Length; indeks++)
        {
            int suankiKar = fiyatlar[indeks] - enDusukFiyat;

            if (suankiKar > enYuksekKar)
            {
                enYuksekKar = suankiKar;
            }

            if (fiyatlar[indeks] < enDusukFiyat)
            {
                enDusukFiyat = fiyatlar[indeks];
            }
        }

        return enYuksekKar;
    }
}
