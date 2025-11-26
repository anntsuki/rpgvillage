// using System;
// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
//
// namespace MFarm.Inventory
// {
//     public class ItemPickUP : MonoBehaviour
//     {
//         private void OnTriggerEnter2D(Collider2D other)
//         {
//             Item item = other.GetComponent<Item>();
//
//             if (item != null)
//             {
//                 if (item.itemDetails.canPickedup)
//                 {
//                     // 拾取物品并添加到背包里
//                     InventoryManager.Instance.AddItem(item, true);
//                 }
//             }
//         }
//     }
// }
