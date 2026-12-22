// 131 - Palindrome Partitioning - Medium
// Task: Partition a string into all possible lists of palindrome substrings.
// Official link: https://leetcode.com/problems/palindrome-partitioning/
// Difficulty: Medium
// Question number: 131
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

// Yaklasim: Backtracking (geri izleme). Dizenin her bir noktasindan itibaren
// olasi tum on ekleri deneriz, palindrom olan bir on ek bulunca onu gecici
// listeye ekleyip kalan kismi ozyineli olarak isleriz, sonra geri aliriz.
// Her palindrom kontrolu ayri ayri yapilir (on hesaplama yok).
// Zaman Karmasikligi: O(n * 2^n) - en kotu durumda tum bolunmeler denenir.
// Alan Karmasikligi: O(n) - ozyineleme yigini ve gecici liste icin.

using System;
using System.Collections.Generic;

public class Solution
{
    public IList<IList<string>> Partition(string metin)
    {
        IList<IList<string>> tumBolunmeler = new List<IList<string>>();
        List<string> geciciBolunme = new List<string>();

        GeriIzlemeYap(metin, 0, geciciBolunme, tumBolunmeler);

        return tumBolunmeler;
    }

    private void GeriIzlemeYap(string metin, int baslangicIndeksi, List<string> geciciBolunme, IList<IList<string>> tumBolunmeler)
    {
        if (baslangicIndeksi == metin.Length)
        {
            tumBolunmeler.Add(new List<string>(geciciBolunme));
            return;
        }

        for (int bitisIndeksi = baslangicIndeksi; bitisIndeksi < metin.Length; bitisIndeksi++)
        {
            if (PalindromMu(metin, baslangicIndeksi, bitisIndeksi))
            {
                string parca = metin.Substring(baslangicIndeksi, bitisIndeksi - baslangicIndeksi + 1);
                geciciBolunme.Add(parca);

                GeriIzlemeYap(metin, bitisIndeksi + 1, geciciBolunme, tumBolunmeler);

                geciciBolunme.RemoveAt(geciciBolunme.Count - 1);
            }
        }
    }

    private bool PalindromMu(string metin, int sol, int sag)
    {
        while (sol < sag)
        {
            if (metin[sol] != metin[sag])
            {
                return false;
            }

            sol++;
            sag--;
        }

        return true;
    }
}
