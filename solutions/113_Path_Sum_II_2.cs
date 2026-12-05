// 113 - Path Sum II - Medium
// Task: Return all root-to-leaf paths whose values sum to a target.
// Official link: https://leetcode.com/problems/path-sum-ii/
// Difficulty: Medium
// Question number: 113
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

using System.Collections.Generic;

public class TreeNode
{
    public int deger;
    public TreeNode sol;
    public TreeNode sag;

    public TreeNode(int deger = 0, TreeNode sol = null, TreeNode sag = null)
    {
        this.deger = deger;
        this.sol = sol;
        this.sag = sag;
    }
}

// Yaklasim: Yigin (stack) tabanli yinelemeli derinlik oncelikli arama.
// Her yigin elemaninda dugum, o dugume kadarki yol ve o ana kadar biriken toplam tutulur.
// Ozyineleme kullanilmadan, ayni sonuc dogrudan bir dongu ile elde edilir.
// Zaman Karmasikligi: O(n^2) - her yaprakta yolun kopyalanmasi nedeniyle.
// Alan Karmasikligi: O(n) - yigin ve yol saklama alani.
public class Solution
{
    private class YiginOgesi
    {
        public TreeNode dugum;
        public List<int> yol;
        public int toplam;
    }

    public IList<IList<int>> PathSum(TreeNode kok, int hedef)
    {
        var sonuc = new List<IList<int>>();

        if (kok == null)
        {
            return sonuc;
        }

        var yigin = new Stack<YiginOgesi>();
        yigin.Push(new YiginOgesi { dugum = kok, yol = new List<int> { kok.deger }, toplam = kok.deger });

        while (yigin.Count > 0)
        {
            var suankiOge = yigin.Pop();
            var dugum = suankiOge.dugum;

            bool yapraktir = dugum.sol == null && dugum.sag == null;

            if (yapraktir && suankiOge.toplam == hedef)
            {
                sonuc.Add(new List<int>(suankiOge.yol));
            }

            if (dugum.sag != null)
            {
                var yeniYol = new List<int>(suankiOge.yol) { dugum.sag.deger };
                yigin.Push(new YiginOgesi { dugum = dugum.sag, yol = yeniYol, toplam = suankiOge.toplam + dugum.sag.deger });
            }

            if (dugum.sol != null)
            {
                var yeniYol = new List<int>(suankiOge.yol) { dugum.sol.deger };
                yigin.Push(new YiginOgesi { dugum = dugum.sol, yol = yeniYol, toplam = suankiOge.toplam + dugum.sol.deger });
            }
        }

        return sonuc;
    }
}
