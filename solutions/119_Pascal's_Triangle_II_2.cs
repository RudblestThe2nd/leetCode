// 119 - Pascal's Triangle II - Easy
// Task: Return a specific row of Pascal's triangle.
// Official link: https://leetcode.com/problems/pascals-triangle-ii/
// Difficulty: Easy
// Question number: 119
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

using System.Collections.Generic;

// Yaklasim: Matematiksel kombinasyon formulu (binom katsayisi) ile dogrudan hesaplama.
// Onceki bir ozyineleme veya tam ucgen tablosu tutulmadan, satirdaki her deger
// bir onceki degerden turetilerek hesaplanir.
// Zaman Karmasikligi: O(rowIndex) - satirdaki her eleman icin sabit islem.
// Alan Karmasikligi: O(rowIndex) - sadece istenen satir icin dizi kullanilir.
public class Solution
{
    public IList<int> GetRow(int rowIndex)
    {
        var satir = new List<int>();
        long suankiDeger = 1;

        for (int sutunIndeksi = 0; sutunIndeksi <= rowIndex; sutunIndeksi++)
        {
            satir.Add((int)suankiDeger);

            suankiDeger = suankiDeger * (rowIndex - sutunIndeksi) / (sutunIndeksi + 1);
        }

        return satir;
    }
}
