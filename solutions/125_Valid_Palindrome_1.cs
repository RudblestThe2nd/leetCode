// 125 - Valid Palindrome - Easy
// Task: Check whether a string is a palindrome after ignoring non-alphanumeric characters and case.
// Official link: https://leetcode.com/problems/valid-palindrome/
// Difficulty: Easy
// Question number: 125
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

// Yaklasim: Iki isaretci (two pointer). Sol ve sag ucdan basliyoruz,
// alfanumerik olmayan karakterleri atlayarak buyuk/kucuk harf farkini
// gormeden karsilastirma yapiyoruz.
// Zaman Karmasikligi: O(n) - dize bir kez taranir.
// Alan Karmasikligi: O(1) - sadece isaretciler kullanilir, ek dize olusturulmaz.

using System;

public class Solution
{
    public bool IsPalindrome(string metin)
    {
        int sol = 0;
        int sag = metin.Length - 1;

        while (sol < sag)
        {
            while (sol < sag && !char.IsLetterOrDigit(metin[sol]))
            {
                sol++;
            }

            while (sol < sag && !char.IsLetterOrDigit(metin[sag]))
            {
                sag--;
            }

            char solKarakter = char.ToLowerInvariant(metin[sol]);
            char sagKarakter = char.ToLowerInvariant(metin[sag]);

            if (solKarakter != sagKarakter)
            {
                return false;
            }

            sol++;
            sag--;
        }

        return true;
    }
}
