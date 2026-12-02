using System.Collections.Generic;
using UnityEngine;
using NaughtyAttributes;

[CreateAssetMenu(menuName = "Passive/PassiveNodeData")]
public class PassiveNodeData : ScriptableObject
{
    public int nodeId;
    public string nodeName;
    [TextArea] public string description;
    public Sprite icon;
    public NodeType nodeType;
    public StatusType status;
    public int value;
    public int cost;
    public List<PassiveNodeData> requirements;

    [ShowIf("IsMainNode")]
    public List<PassiveNodeData> subNodes;
    [ShowIf("IsMainNode")]
    public List<PassiveNodeData> normalNodes;

    bool IsMainNode => nodeType == NodeType.Main;
    bool IsSubNode => nodeType == NodeType.Sub;
    bool IsNormalNode => nodeType == NodeType.Normal;


}