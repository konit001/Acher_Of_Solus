using UnityEngine;

public class ItemPickup : MonoBehaviour, IInteractable
{
    public BaseItemData itemData;
    public int amount = 1;
    public void Setup(BaseItemData item , int amount = 1)
    {
        itemData = item;
        this.amount = amount;
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player") && (itemData.itemType == ItemType.Coin || itemData.autoCollect))
        {
            Collect();
        }
    }
    public void OnInteract(GameObject interactor)
    {
        if(itemData.itemType != ItemType.Coin && !itemData.autoCollect)
        {
            Collect();
        }
    }

    private void Collect()
    {
        if(itemData.itemType == ItemType.Coin && audioManager.Instance != null)
        {
            audioManager.Instance.PlayeSFX("Coin");
        }
        ItemHub.instance.Add(itemData , amount);
        Destroy(gameObject);
    }
}
