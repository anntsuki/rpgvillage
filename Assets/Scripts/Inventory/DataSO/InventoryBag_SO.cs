using System.Collections;
using System.Collections.Generic;
using Inventory.Item;
using UnityEngine;

[CreateAssetMenu(fileName = "InventoryBag_SO", menuName = "Inventory/InventoryBag_SO")]
public class InventoryBag_SO : ScriptableObject
{
    public List<ItemStack> itemList;
}
