using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(menuName="DB/Crops/Crop")]
public class Crops_SO : ItemDetail_SO
{
    public ItemDetail_SO product;               // 收获物
    public int[] daysPerStage;            // 每阶段的天数 [1,2,2,3] 之类
    public bool regrow; public int regrowDays;
    public TileBase[] stageTiles;         // 各阶段显示/Tilemap 用
    public int minYield = 1, maxYield = 1;
}