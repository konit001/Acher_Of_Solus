using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;
public class ItemSlot : MonoBehaviour, IPointerClickHandler
{
    public Image icon;
    public TextMeshProUGUI amountText;
    private BaseItemData currentItem;
    [HideInInspector] public GameObject Item;
    [HideInInspector] public int slotIndex;
    public Image cooldownFill;
    public TextMeshProUGUI cooldownText;
    private int shownTenths  = -1;



    public System.Action<BaseItemData> OnSelected;

    void Awake()
    {
        if (currentItem == null) Clear();
    }
    public void SetItem(BaseItemData item, int amount, bool showAmount = true)
    {
        currentItem = item;
        icon.color = Color.white;
        icon.sprite = item.itemImage;


        if (amountText == null) return;
        amountText.color = Color.black;
        amountText.text = showAmount ? amount.ToString() : "";
    }

    public void Clear()
    {
        currentItem = null;
        icon.color = new Color(1, 1, 1, 0);
        icon.sprite = null;

        if (amountText == null) return;
        amountText.color = new Color(1, 1, 1, 0);
        amountText.text = "";
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (currentItem == null) return;

        // Left click
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            OnSelected?.Invoke(currentItem);
        }

        // Right click
        if (eventData.button == PointerEventData.InputButton.Right)
        {

        }
    }

    public void SetCooldown(float time, float total)
    {
        if (cooldownFill != null)
            cooldownFill.fillAmount = total > 0f ? Mathf.Clamp01(time / total) : 0f;

        if (cooldownText == null) return;
        int Tenths = time > 0f ? Mathf.CeilToInt(time * 10f) : 0;
        if (Tenths > 10) Tenths = Mathf.CeilToInt(time) * 10;

        if (Tenths == shownTenths ) return;

        shownTenths  = Tenths;

        if (Tenths == 0) cooldownText.text = "";
        else if (Tenths < 10) cooldownText.text = (Tenths / 10f).ToString("0.0");
        else cooldownText.text = (Tenths / 10).ToString();
    }


}
