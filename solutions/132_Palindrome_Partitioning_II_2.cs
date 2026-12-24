// 132 - Palindrome Partitioning II - Hard
// Task: Find the minimum number of cuts needed to split a string into palindrome substrings.
// Official link: https://leetcode.com/problems/palindrome-partitioning-ii/
// Difficulty: Hard
// Question number: 132
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

// Yaklasim: Merkezden genisleme (expand around center) ile alan optimizasyonu
// yapilmis dinamik programlama. O(n^2) palindrom tablosu tutmak yerine, her
// olasi merkezden (tek ve cift uzunluklu) disariya genisleyip, genisleme
// sirasinda dogrudan dp dizisini guncelleriz.
// Zaman Karmasikligi: O(n^2) - her merkezden en fazla n adim genisleme.
// Alan Karmasikligi: O(n) - sadece dp dizisi kullanilir, tam tablo tutulmaz.

using System;

public class Solution
{
    public int MinCut(string metin)
    {
        int uzunluk = metin.Length;
        if (uzunluk <= 1)
        {
            return 0;
        }

        int[] enAzKesimSayisi = new int[uzunluk];
        for (int indeks = 0; indeks < uzunluk; indeks++)
        {
            enAzKesimSayisi[indeks] = indeks;
        }

        for (int merkez = 0; merkez < uzunluk; merkez++)
        {
            GenisletVeGuncelle(metin, merkez, merkez, enAzKesimSayisi);

            GenisletVeGuncelle(metin, merkez, merkez + 1, enAzKesimSayisi);
        }

        return enAzKesimSayisi[uzunluk - 1];
    }

    private void GenisletVeGuncelle(string metin, int sol, int sag, int[] enAzKesimSayisi)
    {
        int uzunluk = metin.Length;

        while (sol >= 0 && sag < uzunluk && metin[sol] == metin[sag])
        {
            if (sol == 0)
            {
                enAzKesimSayisi[sag] = 0;
            }
            else
            {
                enAzKesimSayisi[sag] = Math.Min(enAzKesimSayisi[sag], enAzKesimSayisi[sol - 1] + 1);
            }

            sol--;
            sag++;
        }
    }
}
