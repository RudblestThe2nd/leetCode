// 127 - Word Ladder - Hard
// Task: Find the length of the shortest valid word transformation sequence.
// Official link: https://leetcode.com/problems/word-ladder/
// Difficulty: Hard
// Question number: 127
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

// Yaklasim: Cift yonlu genislik oncelikli arama (bidirectional BFS). Ayni
// anda baslangictan ve hedeften birer kume ile ilerleyip, her adimda daha
// kucuk olan kumeyi genisletiriz. Iki taraf kesistiginde arama biter, bu
// yontem tek yonlu BFS'e gore genelde cok daha az dugum gezer.
// Zaman Karmasikligi: O(N * L^2) - N kelime sayisi, L kelime uzunlugu,
// pratikte tek yonlu BFS'ten daha hizlidir.
// Alan Karmasikligi: O(N * L) - sozluk ve iki taraftaki kumeler icin.

using System;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
    public int LadderLength(string baslangicKelime, string hedefKelime, IList<string> kelimeListesi)
    {
        HashSet<string> kelimeKumesi = new HashSet<string>(kelimeListesi);
        if (!kelimeKumesi.Contains(hedefKelime))
        {
            return 0;
        }

        HashSet<string> onTaraf = new HashSet<string> { baslangicKelime };
        HashSet<string> arkaTaraf = new HashSet<string> { hedefKelime };
        HashSet<string> ziyaretEdilenler = new HashSet<string> { baslangicKelime, hedefKelime };

        int adimSayisi = 1;
        int kelimeUzunlugu = baslangicKelime.Length;

        while (onTaraf.Count > 0 && arkaTaraf.Count > 0)
        {
            if (onTaraf.Count > arkaTaraf.Count)
            {
                HashSet<string> gecici = onTaraf;
                onTaraf = arkaTaraf;
                arkaTaraf = gecici;
            }

            HashSet<string> sonrakiTaraf = new HashSet<string>();

            foreach (string kelime in onTaraf)
            {
                char[] harfDizisi = kelime.ToCharArray();

                for (int indeks = 0; indeks < kelimeUzunlugu; indeks++)
                {
                    char eskiHarf = harfDizisi[indeks];

                    for (char yeniHarf = 'a'; yeniHarf <= 'z'; yeniHarf++)
                    {
                        if (yeniHarf == eskiHarf)
                        {
                            continue;
                        }

                        harfDizisi[indeks] = yeniHarf;
                        string komsuKelime = new string(harfDizisi);

                        if (arkaTaraf.Contains(komsuKelime))
                        {
                            return adimSayisi + 1;
                        }

                        if (kelimeKumesi.Contains(komsuKelime) && !ziyaretEdilenler.Contains(komsuKelime))
                        {
                            ziyaretEdilenler.Add(komsuKelime);
                            sonrakiTaraf.Add(komsuKelime);
                        }
                    }

                    harfDizisi[indeks] = eskiHarf;
                }
            }

            onTaraf = sonrakiTaraf;
            adimSayisi++;
        }

        return 0;
    }
}
