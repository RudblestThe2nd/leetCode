// 115 - Distinct Subsequences - Hard
// Task: Count how many distinct subsequences of one string equal another string.
// Official link: https://leetcode.com/problems/distinct-subsequences/
// Difficulty: Hard
// Question number: 115
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

// Yaklasim: Tek boyutlu (yuvarlanan/rolling) dinamik programlama dizisi ile alan optimizasyonu.
// Sadece onceki satirin bilgisi gerektigi icin tek bir dizi j'den geriye dogru guncellenir.
// Zaman Karmasikligi: O(m*n) - m ve n sirasiyla s ve t uzunluklari.
// Alan Karmasikligi: O(n) - sadece t uzunlugunda tek boyutlu dizi kullanilir.
public class Solution
{
    public int NumDistinct(string s, string t)
    {
        int uzunlukS = s.Length;
        int uzunlukT = t.Length;

        var dp = new int[uzunlukT + 1];
        dp[0] = 1;

        for (int i = 1; i <= uzunlukS; i++)
        {
            for (int j = uzunlukT; j >= 1; j--)
            {
                if (s[i - 1] == t[j - 1])
                {
                    dp[j] += dp[j - 1];
                }
            }
        }

        return dp[uzunlukT];
    }
}
