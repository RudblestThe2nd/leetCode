// 134 - Gas Station - Medium
// Task: Find a gas station index from which the full circular route can be completed, or return -1.
// Official link: https://leetcode.com/problems/gas-station/
// Difficulty: Medium
// Question number: 134
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

// Yaklasim: Acgozlu (Greedy) tek gecis algoritmasi.
// Toplam benzin toplam maliyetten kucukse cozum yoktur (-1 donulur).
// Aksi halde, biriken benzin (toplamGecici) eksiye dusen her noktada
// baslangic adayini bir sonraki indekse tasiriz; bu adayin gecerli
// oldugu ispatlanabilir cunku toplam benzin >= toplam maliyet.
// Zaman Karmasikligi: O(n) - dizi bir kez taranir.
// Alan Karmasikligi: O(1) - sabit sayida degisken kullanilir.
public class Solution
{
    public int CanCompleteCircuit(int[] gaz, int[] maliyet)
    {
        int uzunluk = gaz.Length;
        int toplamGecici = 0;
        int toplamBenzin = 0;
        int baslangicAdayi = 0;

        for (int indeks = 0; indeks < uzunluk; indeks++)
        {
            int fark = gaz[indeks] - maliyet[indeks];
            toplamBenzin += fark;
            toplamGecici += fark;

            if (toplamGecici < 0)
            {
                baslangicAdayi = indeks + 1;
                toplamGecici = 0;
            }
        }

        if (toplamBenzin < 0)
        {
            return -1;
        }

        return baslangicAdayi;
    }
}
