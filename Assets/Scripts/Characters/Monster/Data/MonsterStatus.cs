using UnityEngine;

[CreateAssetMenu(fileName = "MonsterStatus", menuName = "Status/MonsterStatus")]
public class MonsterStatus : ScriptableObject
{
    [Header("Basic Info")]
    public string characterName;
    [TextArea(2, 4)]public string description;
    [UnityEngine.Serialization.FormerlySerializedAs("enemyType")]
    public EntityType monsterType;
    public ElementType elementType;
    public int ExpReward;
    public bool isBoss;

    [Space(10)]
    [Header("Base Stats")]
    public float maxHealth;
    public float basespeed;
    public float stamina;

    [Space(10)]
    [Header("Offensive Stats")]
    public float baseAttack;
    public float ElementalBonus;
    [Range(0f, 100f)] public float CritRate;
    public float CritDamage;
    [Tooltip("โอกาสทำให้เป้าหมายติดสถานะตามธาตุ (%)")]
    [Range(0f, 100f)] public float Luck;

    [Space(10)]
    [Header("Defensive Stats")]
    public float Defend;
    [Range(0f, 100f)] public float ResistanceDamage;
    [Range(0f, 100f)] public float ElementalResistance;
    [Range(0f, 100f)] public float CritDamageResistance;

}
