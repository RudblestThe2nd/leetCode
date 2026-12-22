// 130 - Surrounded Regions - Medium
// Task: Capture all surrounded regions on a board by flipping enclosed O cells to X.
// Official link: https://leetcode.com/problems/surrounded-regions/
// Difficulty: Medium
// Question number: 130
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

// Yaklasim: Iteratif genislik oncelikli arama (BFS) kendi kuyrugumuzla.
// Kenardaki 'O' hucrelerini kuyruga ekleyip, ozyineleme kullanmadan katman
// katman kom­su hucrelere yayilarak kenara baglilari isaretleriz.
// Zaman Karmasikligi: O(m * n) - her hucre en fazla bir kez kuyruga girer.
// Alan Karmasikligi: O(m * n) - en kotu durumda kuyrukta tum hucreler olabilir.

using System;
using System.Collections.Generic;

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

        Queue<(int satir, int sutun)> kuyruk = new Queue<(int satir, int sutun)>();

        for (int satir = 0; satir < satirSayisi; satir++)
        {
            for (int sutun = 0; sutun < sutunSayisi; sutun++)
            {
                bool kenarHucresi = satir == 0 || satir == satirSayisi - 1 || sutun == 0 || sutun == sutunSayisi - 1;

                if (kenarHucresi && tahta[satir][sutun] == 'O')
                {
                    tahta[satir][sutun] = '#';
                    kuyruk.Enqueue((satir, sutun));
                }
            }
        }

        int[] satirYonleri = { 1, -1, 0, 0 };
        int[] sutunYonleri = { 0, 0, 1, -1 };

        while (kuyruk.Count > 0)
        {
            (int satir, int sutun) = kuyruk.Dequeue();

            for (int yonIndeks = 0; yonIndeks < 4; yonIndeks++)
            {
                int yeniSatir = satir + satirYonleri[yonIndeks];
                int yeniSutun = sutun + sutunYonleri[yonIndeks];

                if (yeniSatir < 0 || yeniSatir >= satirSayisi || yeniSutun < 0 || yeniSutun >= sutunSayisi)
                {
                    continue;
                }

                if (tahta[yeniSatir][yeniSutun] == 'O')
                {
                    tahta[yeniSatir][yeniSutun] = '#';
                    kuyruk.Enqueue((yeniSatir, yeniSutun));
                }
            }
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
}
