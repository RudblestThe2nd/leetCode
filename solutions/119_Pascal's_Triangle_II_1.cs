// 119 - Pascal's Triangle II - Easy
// Task: Return a specific row of Pascal's triangle.
// Official link: https://leetcode.com/problems/pascals-triangle-ii/
// Difficulty: Easy
// Question number: 119
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

using System.Collections.Generic;

// Yaklasim: Tek bir dizi uzerinde yerinde (in-place) guncelleme yapan yinelemeli yontem.
// Her adimda dizi sagdan sola guncellenir, boylece daha once guncellenmemis eski degerler kullanilir.
// Zaman Karmasikligi: O(rowIndex^2) - toplamda uretilen ve guncellenen eleman sayisi.
// Alan Karmasikligi: O(rowIndex) - sadece tek bir satir icin dizi kullanilir.
public class Solution
{
    public IList<int> GetRow(int rowIndex)
    {
        var satir = new int[rowIndex + 1];
        satir[0] = 1;

        for (int satirIndeksi = 1; satirIndeksi <= rowIndex; satirIndeksi++)
        {
            for (int sutunIndeksi = satirIndeksi; sutunIndeksi > 0; sutunIndeksi--)
            {
                satir[sutunIndeksi] += satir[sutunIndeksi - 1];
            }
        }

        return satir;
    }
}
