// 125 - Valid Palindrome - Easy
// Task: Check whether a string is a palindrome after ignoring non-alphanumeric characters and case.
// Official link: https://leetcode.com/problems/valid-palindrome/
// Difficulty: Easy
// Question number: 125
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

// Yaklasim: Once temizleme, sonra ters cevirip karsilastirma. Alfanumerik
// karakterleri kucuk harfe cevirerek yeni bir dizeye topluyoruz, ardindan bu
// dizenin tersini alip esitlik kontrolu yapiyoruz.
// Zaman Karmasikligi: O(n) - dize bir kez taranir, ters cevirme de O(n).
// Alan Karmasikligi: O(n) - temizlenmis dize ve ters kopyasi icin ek bellek.

using System;
using System.Text;

public class Solution
{
    public bool IsPalindrome(string metin)
    {
        StringBuilder temizlenmisMetin = new StringBuilder();

        foreach (char karakter in metin)
        {
            if (char.IsLetterOrDigit(karakter))
            {
                temizlenmisMetin.Append(char.ToLowerInvariant(karakter));
            }
        }

        string duzMetin = temizlenmisMetin.ToString();
        char[] tersDizi = duzMetin.ToCharArray();
        Array.Reverse(tersDizi);
        string tersMetin = new string(tersDizi);

        return string.Equals(duzMetin, tersMetin, StringComparison.Ordinal);
    }
}
