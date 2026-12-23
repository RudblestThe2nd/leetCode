// 131 - Palindrome Partitioning - Medium
// Task: Partition a string into all possible lists of palindrome substrings.
// Official link: https://leetcode.com/problems/palindrome-partitioning/
// Difficulty: Medium
// Question number: 131
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

// Yaklasim: Dinamik programlama ile on hesaplama + backtracking. Once tum
// (i, j) araliklarinin palindrom olup olmadigini O(n^2) tablo (matris) ile
// hesaplariz, sonra geri izleme sirasinda palindrom kontrolunu O(1) sureda
// tablodan okuyarak yapariz.
// Zaman Karmasikligi: O(n^2) tablo doldurma + O(n * 2^n) bolunmeleri uretme.
// Alan Karmasikligi: O(n^2) palindrom tablosu icin.

using System;
using System.Collections.Generic;

public class Solution
{
    public IList<IList<string>> Partition(string metin)
    {
        int uzunluk = metin.Length;
        bool[,] palindromTablosu = new bool[uzunluk, uzunluk];

        for (int sag = 0; sag < uzunluk; sag++)
        {
            for (int sol = sag; sol >= 0; sol--)
            {
                if (metin[sol] == metin[sag] && (sag - sol < 2 || palindromTablosu[sol + 1, sag - 1]))
                {
                    palindromTablosu[sol, sag] = true;
                }
            }
        }

        IList<IList<string>> tumBolunmeler = new List<IList<string>>();
        List<string> geciciBolunme = new List<string>();

        GeriIzlemeYap(metin, 0, palindromTablosu, geciciBolunme, tumBolunmeler);

        return tumBolunmeler;
    }

    private void GeriIzlemeYap(string metin, int baslangicIndeksi, bool[,] palindromTablosu, List<string> geciciBolunme, IList<IList<string>> tumBolunmeler)
    {
        int uzunluk = metin.Length;

        if (baslangicIndeksi == uzunluk)
        {
            tumBolunmeler.Add(new List<string>(geciciBolunme));
            return;
        }

        for (int bitisIndeksi = baslangicIndeksi; bitisIndeksi < uzunluk; bitisIndeksi++)
        {
            if (palindromTablosu[baslangicIndeksi, bitisIndeksi])
            {
                string parca = metin.Substring(baslangicIndeksi, bitisIndeksi - baslangicIndeksi + 1);
                geciciBolunme.Add(parca);

                GeriIzlemeYap(metin, bitisIndeksi + 1, palindromTablosu, geciciBolunme, tumBolunmeler);

                geciciBolunme.RemoveAt(geciciBolunme.Count - 1);
            }
        }
    }
}
