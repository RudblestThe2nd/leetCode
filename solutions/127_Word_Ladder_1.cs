// 127 - Word Ladder - Hard
// Task: Find the length of the shortest valid word transformation sequence.
// Official link: https://leetcode.com/problems/word-ladder/
// Difficulty: Hard
// Question number: 127
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

// Yaklasim: Standart tek yonlu genislik oncelikli arama (BFS). Kuyruk
// kullanarak katman katman ilerleriz, her katman bir donusum adimini temsil
// eder, hedef kelimeye ulasildiginda o katmanin numarasi donderilir.
// Zaman Karmasikligi: O(N * L^2) - N kelime sayisi, L kelime uzunlugu.
// Alan Karmasikligi: O(N * L) - sozluk, kuyruk ve ziyaret kumesi icin.

using System;
using System.Collections.Generic;

public class Solution
{
    public int LadderLength(string baslangicKelime, string hedefKelime, IList<string> kelimeListesi)
    {
        HashSet<string> kelimeKumesi = new HashSet<string>(kelimeListesi);
        if (!kelimeKumesi.Contains(hedefKelime))
        {
            return 0;
        }

        Queue<string> kuyruk = new Queue<string>();
        HashSet<string> ziyaretEdilenler = new HashSet<string>();

        kuyruk.Enqueue(baslangicKelime);
        ziyaretEdilenler.Add(baslangicKelime);

        int adimSayisi = 1;

        while (kuyruk.Count > 0)
        {
            int mevcutKatmanBoyutu = kuyruk.Count;

            for (int sayac = 0; sayac < mevcutKatmanBoyutu; sayac++)
            {
                string kelime = kuyruk.Dequeue();

                if (kelime == hedefKelime)
                {
                    return adimSayisi;
                }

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

                        if (kelimeKumesi.Contains(komsuKelime) && !ziyaretEdilenler.Contains(komsuKelime))
                        {
                            ziyaretEdilenler.Add(komsuKelime);
                            kuyruk.Enqueue(komsuKelime);
                        }
                    }

                    harfDizisi[indeks] = eskiHarf;
                }
            }

            adimSayisi++;
        }

        return 0;
    }
}
