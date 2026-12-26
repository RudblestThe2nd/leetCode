// 134 - Gas Station - Medium
// Task: Find a gas station index from which the full circular route can be completed, or return -1.
// Official link: https://leetcode.com/problems/gas-station/
// Difficulty: Medium
// Question number: 134
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

// Yaklasim: Kaba kuvvet (Brute Force) - her baslangic noktasini dene.
// Her aday baslangic icin tam bir tur simule edilir; benzin deposu
// hicbir zaman eksiye dusmezse o baslangic gecerlidir.
// Zaman Karmasikligi: O(n^2) - her baslangic icin tam tur taranir.
// Alan Karmasikligi: O(1) - sabit sayida degisken kullanilir.
public class Solution
{
    public int CanCompleteCircuit(int[] gaz, int[] maliyet)
    {
        int uzunluk = gaz.Length;

        for (int baslangic = 0; baslangic < uzunluk; baslangic++)
        {
            int depo = 0;
            bool basarili = true;

            for (int sayac = 0; sayac < uzunluk; sayac++)
            {
                int guncelIndeks = (baslangic + sayac) % uzunluk;
                depo += gaz[guncelIndeks] - maliyet[guncelIndeks];

                if (depo < 0)
                {
                    basarili = false;
                    break;
                }
            }

            if (basarili)
            {
                return baslangic;
            }
        }

        return -1;
    }
}
