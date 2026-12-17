// 126 - Word Ladder II - Hard
// Task: Find all shortest transformation sequences from a start word to an end word using a dictionary.
// Official link: https://leetcode.com/problems/word-ladder-ii/
// Difficulty: Hard
// Question number: 126
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

// Yaklasim: Genislik oncelikli arama (BFS) ile katman katman ilerleyip her
// kelimenin "ebeveynlerini" (onceki katmandaki komsularini) kaydediyoruz.
// Hedefe ulasildiktan sonra ebeveyn haritasi uzerinde geriye dogru DFS ile
// tum en kisa yollari geri insa ediyoruz.
// Zaman Karmasikligi: O(N * L^2) BFS icin (N kelime sayisi, L kelime uzunlugu),
// yol geri insa etme adimi bulunan yol sayisina baglidir.
// Alan Karmasikligi: O(N * L) sozluk, ebeveyn haritasi ve katmanlar icin.

using System;
using System.Collections.Generic;

public class Solution
{
    public IList<IList<string>> FindLadders(string baslangicKelime, string hedefKelime, IList<string> kelimeListesi)
    {
        IList<IList<string>> tumYollar = new List<IList<string>>();

        HashSet<string> kelimeKumesi = new HashSet<string>(kelimeListesi);
        if (!kelimeKumesi.Contains(hedefKelime))
        {
            return tumYollar;
        }

        Dictionary<string, List<string>> ebeveynHaritasi = new Dictionary<string, List<string>>();
        HashSet<string> mevcutKatman = new HashSet<string> { baslangicKelime };
        HashSet<string> ziyaretEdilenler = new HashSet<string> { baslangicKelime };

        bool hedefBulundu = false;

        while (mevcutKatman.Count > 0 && !hedefBulundu)
        {
            HashSet<string> sonrakiKatman = new HashSet<string>();

            foreach (string kelime in mevcutKatman)
            {
                char[] harfDizisi = kelime.ToCharArray();

                for (int indeks = 0; indeks < harfDizisi.Length; indeks++)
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

                        if (!kelimeKumesi.Contains(komsuKelime) || ziyaretEdilenler.Contains(komsuKelime))
                        {
                            continue;
                        }

                        sonrakiKatman.Add(komsuKelime);

                        if (!ebeveynHaritasi.ContainsKey(komsuKelime))
                        {
                            ebeveynHaritasi[komsuKelime] = new List<string>();
                        }
                        ebeveynHaritasi[komsuKelime].Add(kelime);

                        if (komsuKelime == hedefKelime)
                        {
                            hedefBulundu = true;
                        }
                    }

                    harfDizisi[indeks] = eskiHarf;
                }
            }

            foreach (string kelime in sonrakiKatman)
            {
                ziyaretEdilenler.Add(kelime);
            }

            mevcutKatman = sonrakiKatman;
        }

        if (!hedefBulundu)
        {
            return tumYollar;
        }

        List<string> geciciYol = new List<string> { hedefKelime };
        GeriyeDoguYolBul(hedefKelime, baslangicKelime, ebeveynHaritasi, geciciYol, tumYollar);

        return tumYollar;
    }

    private void GeriyeDoguYolBul(string kelime, string baslangicKelime, Dictionary<string, List<string>> ebeveynHaritasi, List<string> geciciYol, IList<IList<string>> tumYollar)
    {
        if (kelime == baslangicKelime)
        {
            List<string> tamamlanmisYol = new List<string>(geciciYol);
            tamamlanmisYol.Reverse();
            tumYollar.Add(tamamlanmisYol);
            return;
        }

        if (!ebeveynHaritasi.ContainsKey(kelime))
        {
            return;
        }

        foreach (string ebeveyn in ebeveynHaritasi[kelime])
        {
            geciciYol.Add(ebeveyn);
            GeriyeDoguYolBul(ebeveyn, baslangicKelime, ebeveynHaritasi, geciciYol, tumYollar);
            geciciYol.RemoveAt(geciciYol.Count - 1);
        }
    }
}
