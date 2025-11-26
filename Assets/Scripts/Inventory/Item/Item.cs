using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MFarm.Inventory
{
    public class Item : MonoBehaviour
    {
        public int itemID;
        
        private SpriteRenderer spriteRenderer;

        private BoxCollider2D coll;
        
        public ItemDetail_SO itemDetails;

        private void Awake()
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            coll = GetComponent<BoxCollider2D>();
        }

        private void Start()
        {
            if(itemID != 0)
            {
                Init(itemID);
            }
        }

        public void Init(int ID)
        {
            itemID = ID;
            
            itemDetails = ScriptableObject.CreateInstance<ItemDetail_SO>();

            if (itemDetails != null)
            {
                spriteRenderer.sprite = itemDetails.worldSprite != null ? itemDetails.worldSprite : itemDetails.icon;
                
                // 修改碰撞体尺寸
                Vector2 newSize = new Vector2(spriteRenderer.sprite.bounds.size.x, spriteRenderer.sprite.bounds.size.y);
                
                coll.size = newSize;
                coll.offset = new Vector2(0, newSize.y / 2);
            }
        }
    }
}
