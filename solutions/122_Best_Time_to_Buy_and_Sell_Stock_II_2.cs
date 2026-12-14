// 122 - Best Time to Buy and Sell Stock II - Medium
// Task: Find the maximum profit from as many stock transactions as allowed by the rules.
// Official link: https://leetcode.com/problems/best-time-to-buy-and-sell-stock-ii/
// Difficulty: Medium
// Question number: 122
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

// Yaklasim: Durum tabanli dinamik programlama. Her gun icin iki durum tutulur:
// elde hisse varken en yuksek kar ve elde hisse yokken en yuksek kar.
// Her adimda bu iki durum, onceki gunun degerlerinden guncellenir.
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

        int hisseYokKar = 0;
        int hisseVarKar = -fiyatlar[0];

        for (int indeks = 1; indeks < fiyatlar.Length; indeks++)
        {
            int oncekiHisseYokKar = hisseYokKar;
            int oncekiHisseVarKar = hisseVarKar;

            hisseYokKar = System.Math.Max(oncekiHisseYokKar, oncekiHisseVarKar + fiyatlar[indeks]);
            hisseVarKar = System.Math.Max(oncekiHisseVarKar, oncekiHisseYokKar - fiyatlar[indeks]);
        }

        return hisseYokKar;
    }
}
