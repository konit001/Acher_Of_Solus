// using UnityEngine;

// public class ItemUseDispatcher : MonoBehaviour
// {
//     [SerializeField] private InventoryManager inventoryManager;
//     [SerializeField] private EquipmentManager equipmentManager;

//     public void Dispatch(BaseItemData item)
//     {
//         if (item == null) return;

//         switch (item.itemType)
//         {
//             case ItemType.Weapon:
//                 equipmentManager.EquipWeapon(item as weaponsData);
//                 break;
//             case ItemType.Artifact:
//                 equipmentManager.EquipArtifact(item as artifactData);
//                 break;
//                         case ItemType.Coin:
//                 // coinManager.Collect(item);
//                 break;
//         }
//     }
// }
