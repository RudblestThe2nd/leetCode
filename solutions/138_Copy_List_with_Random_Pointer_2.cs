// 138 - Copy List with Random Pointer - Medium
// Task: Deep-copy a linked list where each node has next and random pointers.
// Official link: https://leetcode.com/problems/copy-list-with-random-pointer/
// Difficulty: Medium
// Question number: 138
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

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

// Yaklasim: Ekstra alan kullanmadan (O(1) alan) ic ice dugum yerlestirme teknigi.
// Her orijinal dugumun hemen ardina kopyasini eklenir, boylece her kopyanin
// rastgeleGosterge'si orijinalin rastgeleGosterge'sinin bir sonrakine esitlenebilir.
// Sonra kopyalar orijinal listeden ayrilarak yeni liste elde edilir.
// Zaman Karmasikligi: O(n) - liste uc kez taranir (sabit katsayi).
// Alan Karmasikligi: O(1) - harici veri yapisi kullanilmaz (kopya dugumlar haric).
public class Solution
{
    public Node CopyRandomList(Node bas)
    {
        if (bas == null)
        {
            return null;
        }

        var gecici = bas;

        while (gecici != null)
        {
            var kopyaDugum = new Node(gecici.deger);
            kopyaDugum.sonraki = gecici.sonraki;
            gecici.sonraki = kopyaDugum;
            gecici = kopyaDugum.sonraki;
        }

        gecici = bas;

        while (gecici != null)
        {
            if (gecici.rastgeleGosterge != null)
            {
                gecici.sonraki.rastgeleGosterge = gecici.rastgeleGosterge.sonraki;
            }

            gecici = gecici.sonraki.sonraki;
        }

        var eskiGecici = bas;
        var yeniBas = bas.sonraki;
        var yeniGecici = yeniBas;

        while (eskiGecici != null)
        {
            eskiGecici.sonraki = eskiGecici.sonraki.sonraki;

            if (yeniGecici.sonraki != null)
            {
                yeniGecici.sonraki = yeniGecici.sonraki.sonraki;
            }

            eskiGecici = eskiGecici.sonraki;
            yeniGecici = yeniGecici.sonraki;
        }

        return yeniBas;
    }
}
