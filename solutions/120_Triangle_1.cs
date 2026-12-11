// 120 - Triangle - Medium
// Task: Find the minimum path sum from top to bottom in a triangle of numbers.
// Official link: https://leetcode.com/problems/triangle/
// Difficulty: Medium
// Question number: 120
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

using System.Collections.Generic;

// Yaklasim: Asagidan yukariya (bottom-up) 2 boyutlu dinamik programlama tablosu.
// dp[i][j], (i, j) konumundan ucgenin en altina kadar olan minimum yol toplamini tutar.
// Zaman Karmasikligi: O(n^2) - n, ucgendeki satir sayisi.
// Alan Karmasikligi: O(n^2) - iki boyutlu dp tablosu icin kullanilan alan.
public class Solution
{
    public int MinimumTotal(IList<IList<int>> ucgen)
    {
        int satirSayisi = ucgen.Count;
        var dp = new int[satirSayisi][];

        for (int i = 0; i < satirSayisi; i++)
        {
            dp[i] = new int[ucgen[i].Count];
        }

        for (int sutunIndeksi = 0; sutunIndeksi < ucgen[satirSayisi - 1].Count; sutunIndeksi++)
        {
            dp[satirSayisi - 1][sutunIndeksi] = ucgen[satirSayisi - 1][sutunIndeksi];
        }

        for (int satirIndeksi = satirSayisi - 2; satirIndeksi >= 0; satirIndeksi--)
        {
            for (int sutunIndeksi = 0; sutunIndeksi <= satirIndeksi; sutunIndeksi++)
            {
                int enIyiAltToplam = System.Math.Min(dp[satirIndeksi + 1][sutunIndeksi], dp[satirIndeksi + 1][sutunIndeksi + 1]);
                dp[satirIndeksi][sutunIndeksi] = ucgen[satirIndeksi][sutunIndeksi] + enIyiAltToplam;
            }
        }

        return dp[0][0];
    }
}
