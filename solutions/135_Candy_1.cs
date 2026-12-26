// 135 - Candy - Hard
// Task: Distribute candies to children according to ratings using the minimum total candies.
// Official link: https://leetcode.com/problems/candy/
// Difficulty: Hard
// Question number: 135
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

// Yaklasim: Iki gecisli acgozlu (Greedy) algoritma.
// Once soldan saga giderek her cocugun solundaki komsusundan yuksek
// puani varsa bir fazla seker verilmesini saglariz. Sonra sagdan sola
// giderek aynisini sag komsuya gore uygular ve iki sonucun maksimumunu aliriz.
// Zaman Karmasikligi: O(n) - dizi iki kez taranir.
// Alan Karmasikligi: O(n) - seker dizisi icin.
public class Solution
{
    public int Candy(int[] puanlar)
    {
        int uzunluk = puanlar.Length;
        int[] sekerler = new int[uzunluk];

        for (int indeks = 0; indeks < uzunluk; indeks++)
        {
            sekerler[indeks] = 1;
        }

        for (int indeks = 1; indeks < uzunluk; indeks++)
        {
            if (puanlar[indeks] > puanlar[indeks - 1])
            {
                sekerler[indeks] = sekerler[indeks - 1] + 1;
            }
        }

        for (int indeks = uzunluk - 2; indeks >= 0; indeks--)
        {
            if (puanlar[indeks] > puanlar[indeks + 1])
            {
                sekerler[indeks] = System.Math.Max(sekerler[indeks], sekerler[indeks + 1] + 1);
            }
        }

        int toplam = 0;

        for (int indeks = 0; indeks < uzunluk; indeks++)
        {
            toplam += sekerler[indeks];
        }

        return toplam;
    }
}
