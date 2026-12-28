// 137 - Single Number II - Medium
// Task: Find the element that appears once when every other element appears three times.
// Official link: https://leetcode.com/problems/single-number-ii/
// Difficulty: Medium
// Question number: 137
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

// Yaklasim: Bit sayma (her bit pozisyonunda 1 sayisi mod 3).
// Her bit pozisyonu icin tum sayilardaki o bitin kac kez 1 oldugunu sayariz.
// Uc kere tekrarlanan sayilarda bu sayi 3'e bolunebilir kalir, kalan bit
// tek kalan sayinin o bitidir.
// Zaman Karmasikligi: O(32 * n) yani O(n) - her bit icin diziyi tarariz.
// Alan Karmasikligi: O(1) - sabit sayida degisken kullanilir.
public class Solution
{
    public int SingleNumber(int[] sayilar)
    {
        int sonuc = 0;

        for (int bitIndeksi = 0; bitIndeksi < 32; bitIndeksi++)
        {
            int birSayisi = 0;

            foreach (int sayi in sayilar)
            {
                if (((sayi >> bitIndeksi) & 1) == 1)
                {
                    birSayisi++;
                }
            }

            if (birSayisi % 3 != 0)
            {
                sonuc |= (1 << bitIndeksi);
            }
        }

        return sonuc;
    }
}
