using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName="DB/Items/Seed")]
public class Ceed_SO : ItemDetail_SO
{
    [Header("Crop Link")]
    public Crops_SO crop;                  // 指向作物定义
    public Season[] seasons;              // 春夏秋冬
    public bool needsTrellis;             // 是否需要架子（占用上层）
}

