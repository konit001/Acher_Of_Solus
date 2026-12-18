using UnityEngine;
using NaughtyAttributes;
using System.Collections.Generic;

[System.Serializable]
public class SkillStage
{
    public int requiredLevel = 1;
    public float damageMultiplier = 1f;
    public float cooldown = 5f;
}

[System.Serializable]
public struct Wave
{
    public GameObject projectilePrefab;
    public float speed;
    public float lifeTime;
    public int count;
    public LayerMask targetLayers;
}

[System.Serializable]
public struct Area
{
    public float radius;
    public float duration;
    public float tickInterval;
}


[CreateAssetMenu(fileName = "SkillData", menuName = "SkillData/Skill")]
public class SkillData : ScriptableObject
{
    [Header("Info")]
    public string skillName;
    [TextArea] public string description;
    public Sprite icon;

    [Header("Skill Basics")]
    public SkillType skillType;
    public ElementType elementType;
    public float baseDamage = 1f;

    [ShowIf("skillType", SkillType.Wave)]
    public Wave wave;

    [ShowIf("skillType", SkillType.Area)]
    public Area area;

    [Header("Stages")]
    public List<SkillStage> stages = new List<SkillStage>();
    public SkillStage GetStage(int weaponLevel)
    {
        SkillStage result = null;

        foreach (SkillStage stage in stages)
        {
            if (stage.requiredLevel <= weaponLevel) result = stage;
        }

        return result;
    }


    [Header("FX")]
    public AnimationClip castAnim;
    public GameObject castEffectPrefab;
    public GameObject hitEffectPrefab;
    public AudioClip castSfx;
    public AudioClip hitSfx;
}
