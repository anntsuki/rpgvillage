using UnityEngine;

public enum ToolTargetMask { None=0, Tree=1, Rock=2, Soil=4, Grass=8, CropMature=16, Water=32 }

public enum Quality { Normal, Silver, Gold, Iridium } // 价钱/效果倍率用

// 所有物品都继承它
public abstract class ItemDetail_SO : ScriptableObject
{
    [Header("Identity")]
    public int id;                        // 稳定ID（存档用），改名不影响
    public string locKeyName;             // 本地化Key（UI显示时查表）
    public string locKeyDesc;

    [Header("Visuals")]
    public Sprite icon;                   // 背包图标
    public Sprite worldSprite;            // 地面掉落/小地图用（可选）
    public GameObject droppedPrefab;      // 地上掉落时的Prefab（可选）

    [Header("Economy")]
    public int buyPrice;
    public int sellPriceBase;             // 基础卖价（再乘Quality倍率/技能）
    public int maxStack = 99;
    public Quality defaultQuality = Quality.Normal; 

    [Header("Flags")]
    public ItemCategory category = ItemCategory.Misc;
    public bool tradable = true;          // 是否可交易/卖出
    public bool droppable = true;         // 是否可丢地上
    public bool questItem = false;        // 任务物品（不可丢弃/出售）

    [Header("Tags")]
    public string[] tags;                 // "vegetable","ore","gift:leah++" 等用于配方/好感/条件判断

    // 可选：便利方法
    public virtual int GetSellPrice(Quality q) => Mathf.RoundToInt(
        sellPriceBase * q switch { Quality.Silver=>1.25f, Quality.Gold=>1.5f, Quality.Iridium=>2f, _=>1f });
    
    
}