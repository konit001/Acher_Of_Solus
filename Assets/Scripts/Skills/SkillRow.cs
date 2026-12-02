using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillRow : MonoBehaviour
{
    public Image icon;
    public TextMeshProUGUI levelText;
    public GameObject lockedMark;

    public void Set(SkillStage stage, bool unlocked, Sprite skillIcon)
    {
        icon.sprite = skillIcon;
        icon.color = skillIcon != null ? Color.white : new Color(1, 1, 1, 0);

        levelText.text = "Lv " + stage.requiredLevel;
        lockedMark.SetActive(!unlocked);
    }

    public void Show() => gameObject.SetActive(true);
    public void Hide() => gameObject.SetActive(false);
}
