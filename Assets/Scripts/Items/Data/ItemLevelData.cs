using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class MaterialCost
{
    public materialData material;
    public int amount = 1;
}

[System.Serializable]
public class UpgradeStep
{
    public List<MaterialCost> materials = new List<MaterialCost>();
    public int coinCost;
    public float statBonusPercent = 10f;
}

[CreateAssetMenu(fileName = "ItemLevelData", menuName = "ItemData/Level/LevelData")]
public class ItemLevelData : ScriptableObject
{
    public int maxLevel = 10;
    public List<UpgradeStep> steps = new List<UpgradeStep>();
    public UpgradeStep GetStep(int currentLevel)
    {
        if (steps.Count == 0) return null;

        int index = Mathf.Clamp(currentLevel, 0, steps.Count - 1);
        return steps[index];
    }

    public float GetTotalBonusPercent(int level)
    {
        float total = 0f;

        for (int i = 0; i < level; i++)
        {
            UpgradeStep step = GetStep(i);
            if (step != null) total += step.statBonusPercent;
        }

        return total;
    }
}
