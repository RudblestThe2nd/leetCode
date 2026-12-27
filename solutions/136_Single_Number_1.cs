// 136 - Single Number - Easy
// Task: Find the element that appears once when every other element appears twice.
// Official link: https://leetcode.com/problems/single-number/
// Difficulty: Easy
// Question number: 136
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

// Yaklasim: Bit manipulasyonu (XOR).
// Bir sayinin kendisiyle XOR islemi sifir verir ve XOR islemi sirasiz/birlesimlidir,
// bu yuzden tum elemanlari XOR'larsak cift olanlar birbirini yok eder ve
// sadece tek kalan sayi geriye kalir.
// Zaman Karmasikligi: O(n) - dizi bir kez taranir.
// Alan Karmasikligi: O(1) - sadece bir sonuc degiskeni kullanilir.
public class Solution
{
    public int SingleNumber(int[] sayilar)
    {
        int sonuc = 0;

        foreach (int sayi in sayilar)
        {
            sonuc ^= sayi;
        }

        return sonuc;
    }
}
