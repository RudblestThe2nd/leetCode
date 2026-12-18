// 126 - Word Ladder II - Hard
// Task: Find all shortest transformation sequences from a start word to an end word using a dictionary.
// Official link: https://leetcode.com/problems/word-ladder-ii/
// Difficulty: Hard
// Question number: 126
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

// Yaklasim: Once BFS ile her kelimenin baslangica olan mesafesini hesapliyoruz,
// sonra baslangictan ileriye dogru backtracking (geri izleme) ile DFS yapip
// sadece mesafesi bir fazla olan komsulara ilerleyerek tum en kisa yollari
// topluyoruz. Bu, ileri yonlu arama ile budama (pruning) kombinasyonudur.
// Zaman Karmasikligi: O(N * L^2) BFS icin, DFS adimi bulunan yol sayisi ve
// kelime uzunluguna baglidir.
// Alan Karmasikligi: O(N * L) mesafe haritasi ve sozluk icin.

using System;
using System.Collections.Generic;

public class Solution
{
    public IList<IList<string>> FindLadders(string baslangicKelime, string hedefKelime, IList<string> kelimeListesi)
    {
        IList<IList<string>> tumYollar = new List<IList<string>>();

        HashSet<string> kelimeKumesi = new HashSet<string>(kelimeListesi);
        kelimeKumesi.Add(baslangicKelime);

        if (!kelimeKumesi.Contains(hedefKelime))
        {
            return tumYollar;
        }

        Dictionary<string, int> mesafeHaritasi = new Dictionary<string, int>();
        mesafeHaritasi[baslangicKelime] = 0;

        Queue<string> kuyruk = new Queue<string>();
        kuyruk.Enqueue(baslangicKelime);

        while (kuyruk.Count > 0)
        {
            string kelime = kuyruk.Dequeue();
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

                    if (kelimeKumesi.Contains(komsuKelime) && !mesafeHaritasi.ContainsKey(komsuKelime))
                    {
                        mesafeHaritasi[komsuKelime] = mesafeHaritasi[kelime] + 1;
                        kuyruk.Enqueue(komsuKelime);
                    }
                }

                harfDizisi[indeks] = eskiHarf;
            }
        }

        if (!mesafeHaritasi.ContainsKey(hedefKelime))
        {
            return tumYollar;
        }

        List<string> geciciYol = new List<string> { baslangicKelime };
        IleriyeDoguYolBul(baslangicKelime, hedefKelime, mesafeHaritasi, geciciYol, tumYollar);

        return tumYollar;
    }

    private void IleriyeDoguYolBul(string kelime, string hedefKelime, Dictionary<string, int> mesafeHaritasi, List<string> geciciYol, IList<IList<string>> tumYollar)
    {
        if (kelime == hedefKelime)
        {
            tumYollar.Add(new List<string>(geciciYol));
            return;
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

                if (mesafeHaritasi.ContainsKey(komsuKelime) && mesafeHaritasi[komsuKelime] == mesafeHaritasi[kelime] + 1)
                {
                    geciciYol.Add(komsuKelime);
                    IleriyeDoguYolBul(komsuKelime, hedefKelime, mesafeHaritasi, geciciYol, tumYollar);
                    geciciYol.RemoveAt(geciciYol.Count - 1);
                }
            }

            harfDizisi[indeks] = eskiHarf;
        }
    }
}
