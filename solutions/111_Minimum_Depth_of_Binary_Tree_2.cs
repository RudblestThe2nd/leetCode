// 111 - Minimum Depth of Binary Tree - Easy
// Task: Return the minimum depth from the root to any leaf in a binary tree.
// Official link: https://leetcode.com/problems/minimum-depth-of-binary-tree/
// Difficulty: Easy
// Question number: 111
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

// Yaklasim 2: Iteratif BFS - ilk yaprak bulundugunda erken cikis
// Kuyruk ile seviye seviye ilerleyip, karsilasilan ilk yaprak dugumde
// aninda o seviyenin derinligini donduruyoruz. BFS min derinlik icin
// recursive DFS'e gore genelde daha hizli erken cikis saglar.
// Zaman Karmasikligi: O(n) - en kotu durumda tum dugumler gezilir
// Alan Karmasikligi: O(n) - en genis seviyedeki dugumler icin kuyruk

public class Solution
{
    public int MinDepth(TreeNode kok)
    {
        if (kok == null)
        {
            return 0;
        }

        Queue<TreeNode> kuyruk = new Queue<TreeNode>();
        kuyruk.Enqueue(kok);

        int derinlik = 1;

        while (kuyruk.Count > 0)
        {
            int seviyeBoyutu = kuyruk.Count;

            for (int i = 0; i < seviyeBoyutu; i++)
            {
                TreeNode dugum = kuyruk.Dequeue();

                if (dugum.sol == null && dugum.sag == null)
                {
                    return derinlik;
                }

                if (dugum.sol != null)
                {
                    kuyruk.Enqueue(dugum.sol);
                }

                if (dugum.sag != null)
                {
                    kuyruk.Enqueue(dugum.sag);
                }
            }

            derinlik++;
        }

        return derinlik;
    }
}
