using UnityEngine;
using System.Collections.Generic;
using NaughtyAttributes;
using System.Linq;
using TMPro;
using UnityEngine.UI;

public class PassiveManager : MonoBehaviour
{
    [ReadOnly] public LevelSystem levelSystem;
    [ReadOnly] public List<PassiveNode> LockNode = new List<PassiveNode>();
    [ReadOnly] public List<PassiveNode> UnlockNode = new List<PassiveNode>();
    public playerStatus playerStats;
    HashSet<PassiveNodeData> unlocked = new HashSet<PassiveNodeData>();
    PassiveNodeData activeMain;


    [Header("UI")]
    public TextMeshProUGUI PassivePointText;

    [Header("Page")]
    public List<PassiveNodeData> mainNodes;
    public List<GameObject> pages;
    int viewIndex;

    [Header("Line")]
    public Color lineLockedColor = Color.gray;
    public Color lineUnlockedColor = Color.white;
    public float lineThickness = 6f;
    List<PassiveLine> lines = new List<PassiveLine>();

    void Awake()
    {
        foreach (GameObject page in pages)
        {
            page.SetActive(true);
        }
    }

    void Start()
    {
        levelSystem = FindFirstObjectByType<LevelSystem>();
        PassiveNode[] nodes = FindObjectsByType<PassiveNode>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        LockNode = nodes.Where(p => p.NodeState == PassiveNodeStatus.Locked).ToList();
        UnlockNode = nodes.Where(p => p.NodeState == PassiveNodeStatus.Unlocked).ToList();
        RebuildUnlocked();
        CreateLines();
        ReBonus();
    }

    void RebuildUnlocked()
    {
        unlocked = new HashSet<PassiveNodeData>(UnlockNode.Where(n => n.nodePassive != null).Select(n => n.nodePassive));

        if (mainNodes.Count > 0 && unlocked.Contains(mainNodes[viewIndex])) activeMain = mainNodes[viewIndex];
        else if (activeMain == null) activeMain = unlocked.FirstOrDefault(n => n.nodeType == NodeType.Main);
    }
    void Update()
    {
        TextUpdate();

        foreach (PassiveLine line in lines)
    {
        RectTransform rect = (RectTransform)line.transform;
        rect.sizeDelta = new Vector2(rect.sizeDelta.x, lineThickness);
    }
    }

    void TextUpdate()
    {
        PassivePointText.text = "Points: " + levelSystem.skillPoints;
    }

    // Update List of LockNode and UnlockNode when a node is unlocked
    public void UpdateNodeLists(PassiveNode updatedNode)
    {
        if (updatedNode.NodeState == PassiveNodeStatus.Locked)
        {
            LockNode.Add(updatedNode);
            UnlockNode.Remove(updatedNode);
        }
        else
        {
            LockNode.Remove(updatedNode);
            UnlockNode.Add(updatedNode);
        }
        RebuildUnlocked();
        ReBonus();
    }

    // Active Main Node
    public void ActivateMainNode(PassiveNodeData mainNode)
    {
        if (mainNode.nodeType != NodeType.Main) return;
        if (activeMain == mainNode || !unlocked.Contains(mainNode)) return;
        activeMain = mainNode;
        ReBonus();
    }

    // Re Bonus
    public void ReBonus()
    {
        playerStats.CleanBonus();
        foreach (var node in unlocked)
        {
            if (IsActive(node))
            {
                playerStats.AddBonus(node.status, node.value);
            }
        }
        RefreshAllNodes();
    }

    // Active Node
    bool IsActive(PassiveNodeData node)
    {
        switch (node.nodeType)
        {
            case NodeType.Normal: return activeMain != null && activeMain.normalNodes.Contains(node);
            case NodeType.Main: return node == activeMain;
            case NodeType.Sub: return activeMain != null && activeMain.subNodes.Contains(node);
        }
        return false;
    }
    public bool IsUnlocked(PassiveNodeData n) => unlocked.Contains(n);
    public bool IsNodeActive(PassiveNodeData n) => unlocked.Contains(n) && IsActive(n);

    public void ChangePage(int direction)
    {
        if (mainNodes.Count == 0) return;

        viewIndex = (viewIndex + direction + mainNodes.Count) % mainNodes.Count;
        RebuildUnlocked();
        ReBonus();
    }

    [Button("Clean All Bonus")]
    public void CleanAllBonus()
    {
        playerStats.CleanBonus();
    }

    void RefreshAllNodes()
    {
        foreach (PassiveNode n in LockNode.Concat(UnlockNode))
        {
            n.UpdateImage();
        }

        for (int i = 0; i < pages.Count; i++)
        {
            pages[i].SetActive(i == viewIndex);
        }

        foreach (PassiveLine line in lines)
        {
            bool bothActive = IsNodeActive(line.from.nodePassive) && IsNodeActive(line.to.nodePassive);
            line.UpdateColor(bothActive ? lineUnlockedColor : lineLockedColor);
        }
    }

    void CreateLines()
    {
        PassiveNode[] nodes = FindObjectsByType<PassiveNode>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (PassiveNode node in nodes)
        {
            if (node.nodePassive == null) continue;

            GameObject page = pages.FirstOrDefault(p => node.transform.IsChildOf(p.transform));
            if (page == null) continue;

            foreach (PassiveNodeData requirement in node.nodePassive.requirements)
            {
                PassiveNode from = nodes.FirstOrDefault(n => n.nodePassive == requirement && n.transform.IsChildOf(page.transform));
                if (from == null) continue;

                GameObject lineObject = new GameObject("Line", typeof(RectTransform), typeof(Image));
                lineObject.transform.SetParent(page.transform, false);
                lineObject.transform.SetAsFirstSibling();
                lineObject.GetComponent<Image>().raycastTarget = false;

                PassiveLine line = lineObject.AddComponent<PassiveLine>();
                line.thickness = lineThickness;
                line.Setup(from, node);
                lines.Add(line);
            }
        }
    }

}
