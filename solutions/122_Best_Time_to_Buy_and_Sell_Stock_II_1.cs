// 122 - Best Time to Buy and Sell Stock II - Medium
// Task: Find the maximum profit from as many stock transactions as allowed by the rules.
// Official link: https://leetcode.com/problems/best-time-to-buy-and-sell-stock-ii/
// Difficulty: Medium
// Question number: 122
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

// Yaklasim: Acgozlu (greedy) yontem. Fiyat bir onceki gune gore arttiginda
// bu farki dogrudan kara ekleriz; bu, her yerel yukselisi ayri bir alim-satim gibi degerlendirmeye esdegerdir.
// Zaman Karmasikligi: O(n) - fiyat dizisi bir defa gezilir.
// Alan Karmasikligi: O(1) - sadece sabit sayida degisken kullanilir.
public class Solution
{
    public int MaxProfit(int[] fiyatlar)
    {
        int toplamKar = 0;

        for (int indeks = 1; indeks < fiyatlar.Length; indeks++)
        {
            if (fiyatlar[indeks] > fiyatlar[indeks - 1])
            {
                toplamKar += fiyatlar[indeks] - fiyatlar[indeks - 1];
            }
        }

        return toplamKar;
    }
}
