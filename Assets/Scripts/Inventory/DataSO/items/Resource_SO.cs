using UnityEngine;

public enum ResourceKind
{
    Wood,
    Stone,
    Ore,
    Fiber,
    Coal,
    Clay,
    Other
}

[CreateAssetMenu(menuName = "DB/Items/Resource")]
public class Resource_SO : ItemDetail_SO
{
    [Header("类型标识")]
    [Tooltip("资源类型（木材、石材、矿石等）")]
    public ResourceKind kind = ResourceKind.Other;

    [Header("采集规则（用于识别/平衡）")]
    [Tooltip("推荐/主要采集工具类型（如木材-Axe，石材-Pickaxe）")]
    public ToolKind preferredTool = ToolKind.Axe;
    [Tooltip("最低工具等级/威力（与 Tool_SO.powerLevel 对齐）")]
    public int minToolPower = 1;

    [Header("经济与定价（可选）")]
    [Tooltip("是否使用自定义的品质倍率来计算售价")]
    public bool useCustomQualityMultiplier = false;
    public float sellMultNormal = 1.0f;
    public float sellMultSilver = 1.25f;
    public float sellMultGold = 1.5f;
    public float sellMultIridium = 2.0f;

    [Header("再加工/精炼（可选）")]
    [Tooltip("是否可精炼（如矿石->锭，木材->木炭）")]
    public bool refinable = false;
    [Tooltip("精炼结果物品（如铜矿石->铜锭）")]
    public ItemDetail_SO refineResult;
    public int refineResultAmount = 1;

    [Header("音效（可选）")]
    public AudioClip pickupSfx;
    public AudioClip dropSfx;
    public AudioClip hitSfx;

    public override int GetSellPrice(Quality q)
    {
        if (!useCustomQualityMultiplier)
            return base.GetSellPrice(q);

        float mult = q switch
        {
            Quality.Silver => sellMultSilver,
            Quality.Gold => sellMultGold,
            Quality.Iridium => sellMultIridium,
            _ => sellMultNormal
        };
        return Mathf.RoundToInt(sellPriceBase * Mathf.Max(0f, mult));
    }

    private void OnValidate()
    {
        // 分类与默认值
        category = ItemCategory.Resource;
        if (maxStack < 1) maxStack = 99;
        if (defaultQuality == 0) defaultQuality = Quality.Normal;
        tradable = true;
        droppable = true;

        // 根据资源类型给一个合理的默认工具（仅作为编辑器便捷，不强制）
        if (kind == ResourceKind.Wood && preferredTool == ToolKind.Axe)
        {
            // 已是合理默认，无需处理
        }
        else if (kind == ResourceKind.Stone && preferredTool == ToolKind.Axe)
        {
            preferredTool = ToolKind.Pickaxe;
        }
    }
}
