using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "itemDataList_SO", menuName = "Inventory/ItemDataList")]
public class itemDataList_SO : ScriptableObject
{
    public List<ItemDetail_SO> itemDetailsList;
}
