// 118 - Pascal's Triangle - Easy
// Task: Generate the first numRows of Pascal's triangle.
// Official link: https://leetcode.com/problems/pascals-triangle/
// Difficulty: Easy
// Question number: 118
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

using System.Collections.Generic;

// Yaklasim: Matematiksel kombinasyon formulu (binom katsayisi) kullanan yontem.
// satir[j] = C(satirIndeksi, j) degeri, onceki elemandan turetilerek asamali hesaplanir,
// boylece her satirdaki her deger dogrudan formulle bulunur.
// Zaman Karmasikligi: O(numRows^2) - toplam uretilen eleman sayisi.
// Alan Karmasikligi: O(numRows^2) - sonuc olarak dondurulen tum satirlarin tuttugu alan.
public class Solution
{
    public IList<IList<int>> Generate(int numRows)
    {
        var sonuc = new List<IList<int>>();

        for (int satirIndeksi = 0; satirIndeksi < numRows; satirIndeksi++)
        {
            var satir = new List<int>();
            long suankiDeger = 1;

            for (int sutunIndeksi = 0; sutunIndeksi <= satirIndeksi; sutunIndeksi++)
            {
                satir.Add((int)suankiDeger);

                suankiDeger = suankiDeger * (satirIndeksi - sutunIndeksi) / (sutunIndeksi + 1);
            }

            sonuc.Add(satir);
        }

        return sonuc;
    }
}
