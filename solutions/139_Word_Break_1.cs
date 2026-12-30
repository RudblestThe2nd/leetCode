// 139 - Word Break - Medium
// Task: Determine whether a string can be segmented into dictionary words.
// Official link: https://leetcode.com/problems/word-break/
// Difficulty: Medium
// Question number: 139
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

using System.Collections.Generic;

// Yaklasim: Dinamik Programlama (DP) - asagidan yukariya (bottom-up).
// dpDizisi[i], metnin ilk i karakterinin sozlukteki kelimelerle bolunebildigini
// gosterir. Her indeks icin, daha once bolunebilir olan bir noktadan itibaren
// kalan parcanin sozlukte olup olmadigina bakariz.
// Zaman Karmasikligi: O(n^2) - her indeks icin onceki tum indeksler kontrol edilir.
// Alan Karmasikligi: O(n + m) - dp dizisi ve kelime kumesi icin (m: sozluk boyutu).
public class Solution
{
    public bool WordBreak(string metin, IList<string> sozluk)
    {
        var kelimeKumesi = new HashSet<string>(sozluk);
        int uzunluk = metin.Length;
        bool[] dpDizisi = new bool[uzunluk + 1];
        dpDizisi[0] = true;

        for (int sonIndeks = 1; sonIndeks <= uzunluk; sonIndeks++)
        {
            for (int baslangicIndeks = 0; baslangicIndeks < sonIndeks; baslangicIndeks++)
            {
                if (dpDizisi[baslangicIndeks])
                {
                    string parca = metin.Substring(baslangicIndeks, sonIndeks - baslangicIndeks);

                    if (kelimeKumesi.Contains(parca))
                    {
                        dpDizisi[sonIndeks] = true;
                        break;
                    }
                }
            }
        }

        return dpDizisi[uzunluk];
    }
}
