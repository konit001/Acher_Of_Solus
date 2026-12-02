using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MaterialSlot : MonoBehaviour
{
    [Header("infomation")]
    public Image icon;
    public Image fill;
    public TextMeshProUGUI amountText;

    [Header("Colors")]
    public Color enoughColor = Color.white;
    public Color notEnoughColor = Color.red;

    public void SetIcon(Sprite sprite)
    {
        if (icon == null) return;
        icon.sprite = sprite;
        icon.color = sprite != null ? Color.white : new Color(1, 1, 1, 0);

        if (fill == null) return;
        fill.sprite = sprite;
    }

    public void SetFill(float t01)
    {
        if (fill == null || fill.type != Image.Type.Filled) return;
        fill.fillAmount = Mathf.Clamp01(t01);
    }
    
    public void SetAmount(int have, int need)
    {
        if (amountText == null) return;

        amountText.text = have + "/" + need;
        amountText.color = have >= need ? enoughColor : notEnoughColor;
    }

    public void Show() => gameObject.SetActive(true);
    public void Hide() => gameObject.SetActive(false);

}
