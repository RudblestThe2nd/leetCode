// 138 - Copy List with Random Pointer - Medium
// Task: Deep-copy a linked list where each node has next and random pointers.
// Official link: https://leetcode.com/problems/copy-list-with-random-pointer/
// Difficulty: Medium
// Question number: 138
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

using System.Collections.Generic;

// Standart LeetCode Node tanimi (alan adlari Turkce yapildi).
public class Node
{
    public int deger;
    public Node sonraki;
    public Node rastgeleGosterge;

    public Node(int _deger)
    {
        deger = _deger;
        sonraki = null;
        rastgeleGosterge = null;
    }
}

// Yaklasim: Harita (Dictionary) kullanarak iki gecisli kopyalama.
// Ilk gecişte her orijinal dugum icin bos bir kopya olusturup haritaya kaydederiz.
// Ikinci gecişte, harita uzerinden her kopyanin sonraki ve rastgeleGosterge
// baglantilarini orijinaldeki karsiliklarina gore ayarlariz.
// Zaman Karmasikligi: O(n) - liste iki kez taranir.
// Alan Karmasikligi: O(n) - orijinal->kopya haritasi icin.
public class Solution
{
    public Node CopyRandomList(Node bas)
    {
        if (bas == null)
        {
            return null;
        }

        var harita = new Dictionary<Node, Node>();
        var gecici = bas;

        while (gecici != null)
        {
            harita[gecici] = new Node(gecici.deger);
            gecici = gecici.sonraki;
        }

        gecici = bas;

        while (gecici != null)
        {
            harita[gecici].sonraki = gecici.sonraki != null ? harita[gecici.sonraki] : null;
            harita[gecici].rastgeleGosterge = gecici.rastgeleGosterge != null ? harita[gecici.rastgeleGosterge] : null;
            gecici = gecici.sonraki;
        }

        return harita[bas];
    }
}
