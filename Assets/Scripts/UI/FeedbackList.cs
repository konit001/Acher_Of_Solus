using UnityEngine;
using System.Collections.Generic;

public class FeedbackList : MonoBehaviour
{
    [SerializeField] private GameObject prefab;
    [SerializeField] private float holdTime = 2f;
    [SerializeField] private float fadeTime = 0.5f;

    private readonly List<FeedbackSlot> slots = new List<FeedbackSlot>();

    void Awake()
    {
        slots.AddRange(GetComponentsInChildren<FeedbackSlot>(true));
        foreach (var slot in slots) slot.Hide();
    }

    public void Show(BaseItemData item)
    {
        if (item == null) return;
        if (item.itemType == ItemType.Coin) return;

        FeedbackSlot slot = FindSlot(item) ?? FreeSlot() ?? CreateSlot();
        if (slot == null) return;

        slot.gameObject.SetActive(true);
        slot.Show(item, holdTime, fadeTime);
    }

    private FeedbackSlot FindSlot(BaseItemData item)
    {
        foreach (var slot in slots)
            if (slot.gameObject.activeSelf && slot.Item == item) return slot;

        return null;
    }

    private FeedbackSlot FreeSlot()
    {
        foreach (var slot in slots)
            if (!slot.gameObject.activeSelf) return slot;

        return null;
    }

    private FeedbackSlot CreateSlot()
    {
        if (prefab == null) return null;

        var slot = Instantiate(prefab, transform, false).GetComponent<FeedbackSlot>();
        slots.Add(slot);
        return slot;
    }
}
