using System;
using Inventory.Item;
using UnityEngine;

namespace MFarm.Inventory
{
    public class InventoryManager : Singleton<InventoryManager>
    {
        [Header("物品数据")]
        public itemDataList_SO itemDataList_SO;
        [Header("背包数据")]
        public InventoryBag_SO PlayerBag;

        private void Start()
        {
            EventHandler.CallUpdateInventoryUI(InventoryLocation.Player, PlayerBag.itemList);
        }

        /// <summary>
        /// 通过ID返回物品信息
        /// </summary>
        /// <param name="ID">item ID</param>
        /// <returns></returns>
        public ItemDetail_SO GetItemDetails(int ID)
        {
            return itemDataList_SO.itemDetailsList.Find(i => i.id == ID);
        }

        /// <summary>
        /// 添加物品到player背包里
        /// </summary>
        /// <param name="item"></param>
        /// <param name="toDestroy">是否要销毁物品</param>
        public void AddItem(ItemDetail_SO item, int amount)
        {
            // 需要判断情况
            var index = GetItemIndexInBag(item.id);
            AddItemAtIndex(item.id, index, amount);
            
            // 更新ui
            EventHandler.CallUpdateInventoryUI(InventoryLocation.Player, PlayerBag.itemList);
        }

        /// <summary>
        /// 检查背包是否有空位
        /// </summary>
        /// <returns></returns>
        private bool CheckBagCapacity()
        {
            for (int i = 0; i < PlayerBag.itemList.Count; i++)
            {
                if (PlayerBag.itemList[i].ItemDetailso.id == 0)
                    return true;
            }
            return false;
        }
        
        /// <summary>
        /// 通过物品ID找到背包已有物品的位置，直接加到里面
        /// </summary>
        /// <param name="ID">物品的ID</param>
        /// <returns>-1表示背包没有这个物品</returns>
        private int GetItemIndexInBag(int ID)
        {
            for (int i = 0; i < PlayerBag.itemList.Count; i++)
            {
                if (PlayerBag.itemList[i].ItemDetailso.id == ID)
                    return i;
            }
            return -1;
        }
        
        /// <summary>
        /// 在指定背包序号位置添加物品
        /// </summary>
        /// <param name="ID">物品ID</param>
        /// <param name="index">序号</param>
        /// <param name="amount">数量</param>
        private void AddItemAtIndex(int ID, int index, int amount)
        {
            if (index == -1 && CheckBagCapacity())        // 背包里没有这个物品,同时背包有空位
            {
                var item = new ItemStack();
                item.ItemDetailso.id = ID;
                item.amount = amount;
                for (int i = 0; i < PlayerBag.itemList.Count; i++)
                {
                    if (PlayerBag.itemList[i].ItemDetailso.id == 0)
                    {
                        PlayerBag.itemList[i] = item;
                        break;
                    }
                }
            }
            else        // 背包里有这个物品
            {
                int currentAmount = PlayerBag.itemList[index].amount + amount;
                var item = new ItemStack();
                item.ItemDetailso.id = ID;
                item.amount = amount;
                PlayerBag.itemList[index] = item;
            }
        }

        /// <summary>
        /// 拖拽交换物品
        /// </summary>
        /// <param name="fromIndex">最开始拖拽的对象</param>
        /// <param name="targetIndex">最后到达位置的对象</param>
        public void SwapItem(int fromIndex, int targetIndex)
        {
            ItemStack currentItem = PlayerBag.itemList[fromIndex];
            ItemStack targetItem = PlayerBag.itemList[targetIndex];

            if (targetItem.ItemDetailso.id != 0)
            {
                PlayerBag.itemList[fromIndex] = targetItem;
                PlayerBag.itemList[targetIndex] = currentItem;
            }
            else
            {
                PlayerBag.itemList[targetIndex] = currentItem;
                PlayerBag.itemList[fromIndex] = new ItemStack();
            }
            EventHandler.CallUpdateInventoryUI(InventoryLocation.Player, PlayerBag.itemList);
        }
    }
}