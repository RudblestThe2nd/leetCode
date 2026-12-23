// 132 - Palindrome Partitioning II - Hard
// Task: Find the minimum number of cuts needed to split a string into palindrome substrings.
// Official link: https://leetcode.com/problems/palindrome-partitioning-ii/
// Difficulty: Hard
// Question number: 132
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

// Yaklasim: Iki asamali dinamik programlama. Once O(n^2) tablo ile hangi
// araliklarin palindrom oldugunu hesaplariz, sonra tek boyutlu bir dp
// dizisiyle "0'dan i'ye kadar en az kac kesim gerekir" sorusunu asagidan
// yukariya (bottom-up) cozeriz.
// Zaman Karmasikligi: O(n^2) - palindrom tablosu ve dp dizisi hesaplamasi.
// Alan Karmasikligi: O(n^2) - palindrom tablosu icin.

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

        int[] enAzKesimSayisi = new int[uzunluk];

        for (int indeks = 0; indeks < uzunluk; indeks++)
        {
            if (palindromTablosu[0, indeks])
            {
                enAzKesimSayisi[indeks] = 0;
                continue;
            }

            enAzKesimSayisi[indeks] = indeks;

            for (int onceki = 0; onceki < indeks; onceki++)
            {
                if (palindromTablosu[onceki + 1, indeks])
                {
                    enAzKesimSayisi[indeks] = Math.Min(enAzKesimSayisi[indeks], enAzKesimSayisi[onceki] + 1);
                }
            }
        }

        return enAzKesimSayisi[uzunluk - 1];
    }
}
