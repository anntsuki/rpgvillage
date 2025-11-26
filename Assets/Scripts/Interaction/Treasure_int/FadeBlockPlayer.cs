using UnityEngine;
using UnityEngine.Rendering;   // 注意要加这个命名空间，SortingGroup 在这里

/// <summary>
/// 挂在“树根 / 树桩”根节点上：
/// 这个物体必须有 SortingGroup。
/// 根据 Player 的 y 值，实时调整自己的 SortingGroup.sortingOrder。
/// 玩家脚在前面 → 树在玩家后面；玩家脚在后面 → 树挡住玩家。
/// </summary>
[RequireComponent(typeof(SortingGroup))]
public class TreeSortByPlayerGroup : MonoBehaviour
{
    [Tooltip("玩家的标签")]
    public string playerTag = "Player";

    [Tooltip("比较 y 值时给树加一点偏移（需要的话微调）")]
    public float selfYOffset   = 0f;

    [Tooltip("比较 y 值时给玩家加一点偏移（需要的话微调）")]
    public float playerYOffset = 0f;

    private SortingGroup selfGroup;
    private Transform    selfTf;

    private Transform    playerTf;
    private SortingGroup playerGroup;

    private void Awake()
    {
        selfGroup = GetComponent<SortingGroup>();
        selfTf    = transform;

        // 找到带 Player 标签的对象
        GameObject p = GameObject.FindGameObjectWithTag(playerTag);
        if (p == null)
        {
            Debug.LogWarning("[TreeSortByPlayerGroup] 没找到带 Player 标签的对象。");
            return;
        }

        playerTf    = p.transform;
        playerGroup = p.GetComponent<SortingGroup>();

        if (playerGroup == null)
        {
            Debug.LogWarning("[TreeSortByPlayerGroup] Player 上没有 SortingGroup，"
                             + "请确认 Player 根节点挂了 SortingGroup。");
            return;
        }

        // 确保树和玩家在同一个 Sorting Layer 里
        selfGroup.sortingLayerID = playerGroup.sortingLayerID;
    }

    private void LateUpdate()
    {
        if (playerTf == null || playerGroup == null || selfGroup == null)
            return;

        // 比较“脚下”的 y（需要的话可以用子物体当 pivot）
        float treeY   = selfTf.position.y   + selfYOffset;
        float playerY = playerTf.position.y + playerYOffset;

        int playerOrder = playerGroup.sortingOrder;

        if (playerY < treeY)
        {
            // 玩家在画面前方（更靠下） → 树在玩家后面
            selfGroup.sortingOrder = playerOrder - 1;
        }
        else
        {
            // 玩家在画面后方（更靠上） → 树挡在玩家前面
            selfGroup.sortingOrder = playerOrder + 1;
        }
    }
}
