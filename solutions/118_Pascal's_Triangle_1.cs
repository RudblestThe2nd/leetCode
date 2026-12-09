// 118 - Pascal's Triangle - Easy
// Task: Generate the first numRows of Pascal's triangle.
// Official link: https://leetcode.com/problems/pascals-triangle/
// Difficulty: Easy
// Question number: 118
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

using System.Collections.Generic;

// Yaklasim: Satirlari tek tek insa eden yinelemeli yontem.
// Her yeni satir, kendisinden onceki satirdaki komsu degerlerin toplanmasiyla olusturulur.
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

            for (int sutunIndeksi = 0; sutunIndeksi <= satirIndeksi; sutunIndeksi++)
            {
                if (sutunIndeksi == 0 || sutunIndeksi == satirIndeksi)
                {
                    satir.Add(1);
                }
                else
                {
                    var oncekiSatir = sonuc[satirIndeksi - 1];
                    satir.Add(oncekiSatir[sutunIndeksi - 1] + oncekiSatir[sutunIndeksi]);
                }
            }

            sonuc.Add(satir);
        }

        return sonuc;
    }
}
