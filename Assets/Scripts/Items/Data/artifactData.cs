using UnityEngine;

[CreateAssetMenu(fileName = "artifactData", menuName = "ItemData/artifactData")]
public class artifactData : BaseItemData
{
    [Header("Basic Info")]
    public ArtifactType _ArtifactType;
    [TextArea(1 , 5)] public string _ArtifactDescription;

    [Header("Status")]
    public float _maxHealth;
    public float _baseAttack;
    public float _ElementalBonus;
    public int _CritRate; 
    public int _CritDamage;
    public float _Defend;
    public int _Luck;
    public int level;

    [Space(20)]
    public ItemLevelData levelData;
}
