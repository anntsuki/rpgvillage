public enum ItemCategory
{
    Tool,          // 斧头、镐、锄头、浇水壶、镰刀、钓竿、武器等
    Seed,          // 种子（引用 Crop 定义）
    Produce,       // 作物产物/畜产品（蔬菜/水果/蛋/奶）
    Resource,      // 木材、石头、矿石、纤维、煤等
    Consumable,    // 食物/药剂（体力/生命/增益）
    Placeable,     // 可放置（地板、围栏、路、栅栏柱等）
    Furniture,     // 家具/装饰（旋转、占格）
    Blueprint,     // 配方/图纸（使用后解锁）
    Fish, Bait,    // 钓鱼相关（可合并到 Produce/Consumable 也行）
    Apparel,       // 戒指/帽子/衣服（装备位）
    Quest,         // 任务物品（不可丢售）
    Misc           // 其他/占位
}

public enum SlotType
{
    Bag, Box, Shop
}

public enum InventoryLocation
{
    Player, Box
}

public enum PartType
{
    None, Carry, Hoe, Break,
}

public enum PartName
{
    Body, Hair, Arm, Tool
}

public enum Season
{
    Spring, Summer, Autumn, Winter
}