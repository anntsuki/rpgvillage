using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemToolTip : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI typeText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private Text valueText;
    [SerializeField] private GameObject bottomPart;
    
    
    public void SetupTooltip(ItemDetail_SO itemDetails, SlotType slotType)
    {
        nameText.text = itemDetails.locKeyName;
        typeText.text = GetItemCategoryLabel(itemDetails);
        descriptionText.text = itemDetails.locKeyDesc;
        
        if (itemDetails.category is ItemCategory.Seed or ItemCategory.Misc || itemDetails.category == ItemCategory.Furniture)
        {
            bottomPart.SetActive(true);
            
            var price = itemDetails.buyPrice;

            if (slotType == SlotType.Bag)
                price = (int)(price * itemDetails.sellPriceBase);
            
            valueText.text = price.ToString();
        }
        else
        {
            bottomPart.SetActive(false);
        }
        LayoutRebuilder.ForceRebuildLayoutImmediate(GetComponent<RectTransform>());
    }
        private string GetItemCategoryLabel(ItemDetail_SO def)
        {
        if (def == null) return "无";

        string label = def.category switch
        {
            ItemCategory.Seed       => "种子",
            ItemCategory.Produce    => "作物/产物",
            ItemCategory.Resource   => "资源",
            ItemCategory.Consumable => "消耗品",
            ItemCategory.Placeable  => "可放置",
            ItemCategory.Furniture  => "家具",
            ItemCategory.Tool       => "工具",
            ItemCategory.Blueprint  => "图纸",
            ItemCategory.Fish       => "鱼类",
            ItemCategory.Bait       => "鱼饵",
            ItemCategory.Apparel    => "装备",
            ItemCategory.Quest      => "任务物品",
            _                       => "其他",
        };

        if (def is Tool_SO tool)
            label += $"（{GetToolKindLabel(tool.kind)}）";

        return label;
        }

        private string GetToolKindLabel(ToolKind kind) => kind switch
        {
        ToolKind.Axe         => "斧头",
        ToolKind.Pickaxe     => "镐",
        ToolKind.Hoe         => "锄头",
        ToolKind.WateringCan => "浇水壶",
        ToolKind.Scythe      => "镰刀",
        ToolKind.FishingRod  => "鱼竿",
        ToolKind.Weapon      => "武器",
        ToolKind.MilkPail    => "挤奶器",
        ToolKind.Shears      => "剪刀",
        _                    => "工具",
        };

}
