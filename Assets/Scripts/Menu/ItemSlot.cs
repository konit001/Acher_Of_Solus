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

}
