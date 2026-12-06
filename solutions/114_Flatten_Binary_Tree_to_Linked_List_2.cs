// 114 - Flatten Binary Tree to Linked List - Medium
// Task: Flatten a binary tree into a linked-list-like preorder chain in place.
// Official link: https://leetcode.com/problems/flatten-binary-tree-to-linked-list/
// Difficulty: Medium
// Question number: 114
// Note: This is a concise paraphrase, not a copied full LeetCode statement.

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

// Yaklasim: Morris tarzi yer-degistirmesiz (in-place) yinelemeli yontem, ek yigin kullanilmaz.
// Her dugumde sol alt agac varsa, sol alt agacin en sagdaki dugumu bulunur ve
// suanki dugumun sag alt agaci ona baglanir; sonra sol alt agac saga tasinir.
// Zaman Karmasikligi: O(n) - her dugum sabit sayida ziyaret edilir.
// Alan Karmasikligi: O(1) - ek veri yapisi kullanilmaz.
public class Solution
{
    public void Flatten(TreeNode kok)
    {
        var suankiDugum = kok;

        while (suankiDugum != null)
        {
            if (suankiDugum.sol != null)
            {
                var enSagdaki = suankiDugum.sol;

                while (enSagdaki.sag != null)
                {
                    enSagdaki = enSagdaki.sag;
                }

                enSagdaki.sag = suankiDugum.sag;
                suankiDugum.sag = suankiDugum.sol;
                suankiDugum.sol = null;
            }

            suankiDugum = suankiDugum.sag;
        }
    }
}
