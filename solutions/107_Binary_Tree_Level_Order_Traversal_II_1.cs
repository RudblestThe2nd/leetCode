// 107 - Binary Tree Level Order Traversal II - Medium
// Task: Return the bottom-up level-order traversal of a binary tree.
// Official link: https://leetcode.com/problems/binary-tree-level-order-traversal-ii/
// Difficulty: Medium
// Question number: 107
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

// Yaklasim 1: Iteratif BFS + sonucu basa ekleyerek ters siralama
// Normal seviye seviye BFS yapip, her seviye listesini sonuc listesinin
// basina ekleyerek asagidan yukariya siralamayi elde ediyoruz.
// Zaman Karmasikligi: O(n) - her dugume bir kez ugranir
// Alan Karmasikligi: O(n) - kuyruk ve sonuc listesi icin

public class Solution
{
    public IList<IList<int>> LevelOrderBottom(TreeNode kok)
    {
        LinkedList<IList<int>> sonuc = new LinkedList<IList<int>>();

        if (kok == null)
        {
            return new List<IList<int>>(sonuc);
        }

        Queue<TreeNode> kuyruk = new Queue<TreeNode>();
        kuyruk.Enqueue(kok);

        while (kuyruk.Count > 0)
        {
            int seviyeBoyutu = kuyruk.Count;
            List<int> seviyeDegerleri = new List<int>();

            for (int i = 0; i < seviyeBoyutu; i++)
            {
                TreeNode dugum = kuyruk.Dequeue();
                seviyeDegerleri.Add(dugum.deger);

                if (dugum.sol != null)
                {
                    kuyruk.Enqueue(dugum.sol);
                }

                if (dugum.sag != null)
                {
                    kuyruk.Enqueue(dugum.sag);
                }
            }

            sonuc.AddFirst(seviyeDegerleri);
        }

        return new List<IList<int>>(sonuc);
    }
}
