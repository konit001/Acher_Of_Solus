using UnityEngine;
public class weaponsData : BaseItemData
{
    [Header("Weapon Info")]
    public WeaponsType weaponType;
    public ElementType elementType;

    [Header("Status")]
    public float ElementalBonus;
    [Range(0f, 100f)] public float CritRate;
    public float CritDamage;
    [Range(0f, 100f)] public float Luck;
    public int level;

    [Space(20)]
    public ItemLevelData levelData;

    [Header("Skill")]
    public SkillData skill;

    [Header("SFX")]
    public AudioClip attackSfx;
}
