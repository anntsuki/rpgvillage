using System;
using MFarm.Inventory;
using UnityEngine;

namespace Inventory.Item
{
    [RequireComponent(typeof(Collider2D))]
    public class DroppedItem: MonoBehaviour
    {
        public ItemDetail_SO item;
        public int amount = 1;
        public Quality Quality = Quality.Normal;

        private SpriteRenderer _sr;
        private Collider2D _col;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            _col = GetComponent<Collider2D>();
            if (_col)
            {
                _col.isTrigger = true;
            }
        }

        public void Init(ItemDetail_SO def, int amount, Quality q)
        {
            item = def;
            this.amount = Mathf.Max(1, amount);
            Quality = q;
            if (_sr) _sr.sprite = def.worldSprite ? def.worldSprite : def.icon;
            name = $"Dropped_{def?.locKeyName}_{this.amount}";
        }

        public void Init(int itemID, int amount, Quality quality)
        {
            var def = InventoryManager.Instance.GetItemDetails(itemID);
            Init(def, amount, quality);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                InventoryManager.Instance.AddItem(item, amount);
                Destroy(gameObject);
            }
        }
    }
}