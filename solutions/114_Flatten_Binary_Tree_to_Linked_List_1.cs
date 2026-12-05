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

// Yaklasim: Ozyinelemeli, sondan basa (sag alt agac -> sol alt agac -> kok) ziyaret.
// Onceki ziyaret edilen dugum bir sinif alaninda tutulur, her adimda kokun sagina baglanir ve sol bosaltilir.
// Zaman Karmasikligi: O(n) - her dugum bir defa ziyaret edilir.
// Alan Karmasikligi: O(n) - ozyineleme cagri yigini (en kotu durumda dengesiz agacta).
public class Solution
{
    private TreeNode oncekiDugum = null;

    public void Flatten(TreeNode kok)
    {
        if (kok == null)
        {
            return;
        }

        Flatten(kok.sag);
        Flatten(kok.sol);

        kok.sag = oncekiDugum;
        kok.sol = null;

        oncekiDugum = kok;
    }
}
