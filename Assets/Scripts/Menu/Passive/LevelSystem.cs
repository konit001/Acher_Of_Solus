using UnityEngine;
using NaughtyAttributes;

public class LevelSystem : MonoBehaviour
{
    public static LevelSystem instance;
    public playerStatus playerStatus;
    [ReadOnly] public int currentLevel = 1;
    [ReadOnly] public int currentExp = 0;
    [ReadOnly] public int expToNextLevel = 100;
    public int skillPoints = 0;
    private void Awake()
    {
        instance = this;
        currentLevel = 1;
        currentExp = 0;
        skillPoints = 0;

    }
    void Start()
    {
        updateExpToNextLevel();
        playerStatus.level = currentLevel;
        playerStatus.exp = currentExp;
        playerStatus.PassiveSkillPoints = skillPoints;
    }
    public void GetExp(int amount)
    {
        currentExp += amount;

        while (currentExp >= expToNextLevel)
        {
            currentExp -= expToNextLevel;
            LevelUp();
            updateExpToNextLevel();
        }

        playerStatus.exp = currentExp;
        Debug.Log("Gained " + amount + " EXP. Current EXP: " + currentExp + "/" + expToNextLevel);
    }

    public void LevelUp()
    {
        currentLevel++;
        playerStatus.level = currentLevel;
        skillPoints++;
        playerStatus.PassiveSkillPoints = skillPoints;
        Debug.Log("Leveled up! Current Level: " + currentLevel + ". Skill Points: " + skillPoints);
    }

    public void updateExpToNextLevel()
    {
        float exponent = currentLevel - 1;
        float calculatedExp = 100f * Mathf.Pow(1.5f, exponent);

        expToNextLevel = Mathf.RoundToInt(calculatedExp);
        Debug.Log("EXP needed for Level " + (currentLevel + 1) + " is: " + expToNextLevel);
    }

}
