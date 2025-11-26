using UnityEngine;

public enum  ToolKind { Axe, Pickaxe, Hoe, WateringCan, Scythe, FishingRod, Weapon, MilkPail, Shears ,Ohters}

public class Tool_SO : ItemDetail_SO
{
    public ToolKind kind;
    public ToolTargetMask targets;   // 能作用于哪些目标
    public int staminaCost = 2;
    public int powerLevel = 1;       // 升级后作用范围/效率
    public Vector2Int area = new(1,1); // 作用范围（锄地 1x3 等）
    public AnimationClip useAnim;
    public AudioClip useSfx;
    private void OnValidate()
    {
        maxStack = 1;      // 工具永远不叠加
    }
}