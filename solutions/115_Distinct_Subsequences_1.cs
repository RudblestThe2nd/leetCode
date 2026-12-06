// 115 - Distinct Subsequences - Hard
// Task: Count how many distinct subsequences of one string equal another string.
// Official link: https://leetcode.com/problems/distinct-subsequences/
// Difficulty: Hard
// Question number: 115
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

// Yaklasim: Klasik 2 boyutlu dinamik programlama tablosu.
// dp[i][j], s dizisinin ilk i karakteri icinde t dizisinin ilk j karakterinin
// kac farkli alt dizi olarak gectigini tutar.
// Zaman Karmasikligi: O(m*n) - m ve n sirasiyla s ve t uzunluklari.
// Alan Karmasikligi: O(m*n) - iki boyutlu tablo icin kullanilan alan.
public class Solution
{
    public int NumDistinct(string s, string t)
    {
        int uzunlukS = s.Length;
        int uzunlukT = t.Length;

        var dp = new int[uzunlukS + 1, uzunlukT + 1];

        for (int i = 0; i <= uzunlukS; i++)
        {
            dp[i, 0] = 1;
        }

        for (int i = 1; i <= uzunlukS; i++)
        {
            for (int j = 1; j <= uzunlukT; j++)
            {
                dp[i, j] = dp[i - 1, j];

                if (s[i - 1] == t[j - 1])
                {
                    dp[i, j] += dp[i - 1, j - 1];
                }
            }
        }

        return dp[uzunlukS, uzunlukT];
    }
}
