// 130 - Surrounded Regions - Medium
// Task: Capture all surrounded regions on a board by flipping enclosed O cells to X.
// Official link: https://leetcode.com/problems/surrounded-regions/
// Difficulty: Medium
// Question number: 130
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

// Yaklasim: Kenardan baslayan DFS (derinlik oncelikli arama). Tahtanin
// kenarindaki her 'O' hucresinden baslayip ona bagli tum 'O' hucrelerini
// gecici bir isaretle ('#') koruruz. Sonra kalan tum 'O' harfleri kenara
// baglanamadigi icin 'X' yapilir, isaretli hucreler tekrar 'O' olur.
// Zaman Karmasikligi: O(m * n) - her hucre en fazla bir kez ziyaret edilir.
// Alan Karmasikligi: O(m * n) - en kotu durumda ozyineleme yigini derinligi.

using System;

public class Solution
{
    public void Solve(char[][] tahta)
    {
        if (tahta == null || tahta.Length == 0)
        {
            return;
        }

        int satirSayisi = tahta.Length;
        int sutunSayisi = tahta[0].Length;

        for (int satir = 0; satir < satirSayisi; satir++)
        {
            KorumaDfs(tahta, satir, 0, satirSayisi, sutunSayisi);
            KorumaDfs(tahta, satir, sutunSayisi - 1, satirSayisi, sutunSayisi);
        }

        for (int sutun = 0; sutun < sutunSayisi; sutun++)
        {
            KorumaDfs(tahta, 0, sutun, satirSayisi, sutunSayisi);
            KorumaDfs(tahta, satirSayisi - 1, sutun, satirSayisi, sutunSayisi);
        }

        for (int satir = 0; satir < satirSayisi; satir++)
        {
            for (int sutun = 0; sutun < sutunSayisi; sutun++)
            {
                if (tahta[satir][sutun] == 'O')
                {
                    tahta[satir][sutun] = 'X';
                }
                else if (tahta[satir][sutun] == '#')
                {
                    tahta[satir][sutun] = 'O';
                }
            }
        }
    }

    private void KorumaDfs(char[][] tahta, int satir, int sutun, int satirSayisi, int sutunSayisi)
    {
        if (satir < 0 || satir >= satirSayisi || sutun < 0 || sutun >= sutunSayisi)
        {
            return;
        }

        if (tahta[satir][sutun] != 'O')
        {
            return;
        }

        tahta[satir][sutun] = '#';

        KorumaDfs(tahta, satir + 1, sutun, satirSayisi, sutunSayisi);
        KorumaDfs(tahta, satir - 1, sutun, satirSayisi, sutunSayisi);
        KorumaDfs(tahta, satir, sutun + 1, satirSayisi, sutunSayisi);
        KorumaDfs(tahta, satir, sutun - 1, satirSayisi, sutunSayisi);
    }
}
