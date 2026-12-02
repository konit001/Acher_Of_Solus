using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillSlot : MonoBehaviour
{
    public Image icon;
    public TextMeshProUGUI nameText;
    public Image cooldownFill;
    public TextMeshProUGUI cooldownText;
    private int shownSeconds = -1;

    public void Set(SkillData skill, bool unlocked)
    {
        bool hasSkill = skill != null;

        bool showIcon = hasSkill && unlocked;

        icon.sprite = showIcon ? skill.icon : null;
        icon.color = showIcon ? Color.white : new Color(1, 1, 1, 0);

        if (nameText != null) nameText.text = showIcon ? skill.skillName : "";

        SetCooldown(0f, 0f);
    }

    public void SetCooldown(float time, float total)
    {
        if (cooldownFill != null) 
        cooldownFill.fillAmount = total > 0f ? Mathf.Clamp01(time / total) : 0f;

        if (cooldownText == null) return;
        int seconds = time > 0f ? Mathf.CeilToInt(time) : 0;
        
        if (seconds == shownSeconds) return;

        shownSeconds = seconds;
        cooldownText.text = seconds > 0 ? seconds.ToString() : "";
    }
}