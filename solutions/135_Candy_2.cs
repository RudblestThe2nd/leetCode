// 135 - Candy - Hard
// Task: Distribute candies to children according to ratings using the minimum total candies.
// Official link: https://leetcode.com/problems/candy/
// Difficulty: Hard
// Question number: 135
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

// Yaklasim: Tek gecisli, artan/azalan egim (slope) takibi ile O(1) alan kullanan cozum.
// Diziyi tek seferde tararken artan bir dizi (up), azalan bir dizi (down)
// ve bir tepe (peak) degeri takip ederek toplam sekeri hesapliyoruz.
// Zaman Karmasikligi: O(n) - dizi bir kez taranir.
// Alan Karmasikligi: O(1) - sadece sabit sayida sayac kullanilir.
public class Solution
{
    public int Candy(int[] puanlar)
    {
        int uzunluk = puanlar.Length;

        if (uzunluk <= 1)
        {
            return uzunluk;
        }

        int toplam = 1;
        int artanUzunluk = 0;
        int azalanUzunluk = 0;
        int oncekiTepe = 0;

        for (int indeks = 1; indeks < uzunluk; indeks++)
        {
            if (puanlar[indeks] > puanlar[indeks - 1])
            {
                artanUzunluk++;
                azalanUzunluk = 0;
                oncekiTepe = artanUzunluk;
                toplam += 1 + artanUzunluk;
            }
            else if (puanlar[indeks] == puanlar[indeks - 1])
            {
                artanUzunluk = 0;
                azalanUzunluk = 0;
                oncekiTepe = 0;
                toplam += 1;
            }
            else
            {
                artanUzunluk = 0;
                azalanUzunluk++;
                toplam += 1 + azalanUzunluk;

                if (azalanUzunluk >= oncekiTepe)
                {
                    toplam += 1;
                }
            }
        }

        return toplam;
    }
}
