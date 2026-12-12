// 120 - Triangle - Medium
// Task: Find the minimum path sum from top to bottom in a triangle of numbers.
// Official link: https://leetcode.com/problems/triangle/
// Difficulty: Medium
// Question number: 120
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

using System.Collections.Generic;

// Yaklasim: Tek boyutlu (yuvarlanan/rolling) dizi ile alan optimizasyonu yapilmis
// asagidan yukariya dinamik programlama. Sadece bir alttaki satirin sonucu gerektigi icin
// tek bir dizi guncellenerek kullanilir.
// Zaman Karmasikligi: O(n^2) - n, ucgendeki satir sayisi.
// Alan Karmasikligi: O(n) - sadece tek bir satir uzunlugunda dizi kullanilir.
public class Solution
{
    public int MinimumTotal(IList<IList<int>> ucgen)
    {
        int satirSayisi = ucgen.Count;
        var dp = new int[satirSayisi];

        for (int sutunIndeksi = 0; sutunIndeksi < ucgen[satirSayisi - 1].Count; sutunIndeksi++)
        {
            dp[sutunIndeksi] = ucgen[satirSayisi - 1][sutunIndeksi];
        }

        for (int satirIndeksi = satirSayisi - 2; satirIndeksi >= 0; satirIndeksi--)
        {
            for (int sutunIndeksi = 0; sutunIndeksi <= satirIndeksi; sutunIndeksi++)
            {
                int enIyiAltToplam = System.Math.Min(dp[sutunIndeksi], dp[sutunIndeksi + 1]);
                dp[sutunIndeksi] = ucgen[satirIndeksi][sutunIndeksi] + enIyiAltToplam;
            }
        }

        return dp[0];
    }
}
