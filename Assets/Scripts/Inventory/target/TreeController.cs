using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// 季节枚举，可以按你自己游戏的来改
/// </summary>

/// <summary>
/// 一个季节下的一组贴图：
/// - idle：正常状态
/// - hitFrames：砍树动作帧（不需要 Animator，用脚本播）
/// </summary>
[Serializable]
public class SeasonAnimSprites
{
    public Sprite idle;
    public Sprite[] hitFrames;
}

/// <summary>
/// 一棵树的一个“生长阶段”的所有配置：
/// - 这一阶段在四季下的贴图/动作
/// - 这一阶段的 HP、掉落
/// </summary>
[Serializable]
public class TreeStageData
{
    [Header("这一阶段的四季贴图 + 动作")]
    public SeasonAnimSprites spring;
    public SeasonAnimSprites summer;
    public SeasonAnimSprites fall;
    public SeasonAnimSprites winter;

    [Header("这一阶段数值")]
    public int maxHp = 3;
    public Vector2Int dropCount = new Vector2Int(1, 1);
}

/// <summary>
/// 树专用脚本：
/// - 管理：生长阶段 + 季节
/// - 根据当前阶段 + 季节，切 idle sprite
/// - 播放对应季节/阶段的砍树动画（hitFrames）
/// - 配合 GeneralToolTarget：每阶段不同 HP / 掉落
/// </summary>
public class TreeController : MonoBehaviour
{
    [Header("基础引用")]
    public SpriteRenderer spriteRenderer;
    public GeneralToolTarget toolTarget;   // 你之前的被工具攻击脚本
    public Transform graphicRoot;          // 用来抖动或做位移动画的节点（一般填 Sprite 节点）
    public SpriteRenderer treeUpSprite;
    public SpriteRenderer treeDownSprite;

    [Header("阶段配置")]
    [Tooltip("按顺序填：小树 → 中树 → 大树 等")]
    public TreeStageData[] stages;

    [Header("当前状态")]
    public Season currentSeason = Season.Summer;
    [Tooltip("当前生长阶段索引（0..stages.Length-1）")]
    public int currentStageIndex = 0;

    [Header("自动生长（可选）")]
    public bool useTimerGrowth = false;
    public float secondsPerStage = 10f;
    private float _growthTimer = 0f;

    [Header("砍树动作播放设置")]
    [Tooltip("每一帧砍树动作持续时间")]
    public float hitFrameDuration = 0.06f;

    [Tooltip("砍树时是否叠加一点抖动")]
    public bool shakeOnHit = true;
    public float hitShakeDuration = 0.08f;
    public float hitShakeStrength = 0.06f;

    private Coroutine _hitCo;
    private Coroutine _shakeCo;
    
    private SortingGroup selfGroup;

    void Awake()
    {
        selfGroup = GetComponent<SortingGroup>();
        if (!toolTarget) toolTarget = GetComponent<GeneralToolTarget>();

        if (!spriteRenderer)
        {
            if (toolTarget && toolTarget.spriteRenderer)
                spriteRenderer = toolTarget.spriteRenderer;
            else
                spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        if (!graphicRoot)
            graphicRoot = spriteRenderer ? spriteRenderer.transform : transform;

        // 初始化一次当前阶段
        ApplyStage(currentStageIndex, resetHp: true);
    }

    void Update()
    {
        if (!useTimerGrowth) return;
        if (stages == null || stages.Length == 0) return;
        if (currentStageIndex >= stages.Length - 1) return; // 已是最后阶段

        _growthTimer += Time.deltaTime;
        if (_growthTimer >= secondsPerStage)
        {
            _growthTimer = 0f;
            GrowOneStage();
        }
    }

    #region 生长 & 季节

    /// <summary>
    /// 外部“新的一天”可以调这个
    /// </summary>
    public void OnNewDay()
    {
        GrowOneStage();
    }

    /// <summary>
    /// 生长到下一阶段
    /// </summary>
    public void GrowOneStage()
    {
        if (stages == null || stages.Length == 0) return;
        if (currentStageIndex >= stages.Length - 1) return;

        ApplyStage(currentStageIndex + 1, resetHp: true);
    }

    /// <summary>
    /// 外部季节系统调用
    /// </summary>
    public void SetSeason(Season season)
    {
        if (currentSeason == season) return;
        currentSeason = season;
        UpdateIdleSprite();
    }

    /// <summary>
    /// 应用某个生长阶段：设置 HP、掉落、idle sprite
    /// </summary>
    void ApplyStage(int stageIndex, bool resetHp)
    {
        if (stages == null || stages.Length == 0) return;

        currentStageIndex = Mathf.Clamp(stageIndex, 0, stages.Length - 1);
        var data = stages[currentStageIndex];

        // 配 GeneralToolTarget 的 HP / 掉落
        if (toolTarget != null)
        {
            // 建议你在 GeneralToolTarget 里加一个 ResetHp(int) 方法，
            // 这里优先调用；如果你没有，也可以直接设置 maxHp，然后在那边 Awake 里用 maxHp。
            try
            {
                toolTarget.ResetHp(data.maxHp);
            }
            catch (Exception)
            {
                // 如果你没加 ResetHp，这里不会崩，只是不会同步 hp，
                // 那你可以自己在 GeneralToolTarget 里加一下。
            }

            toolTarget.dropCount = data.dropCount;
        }

        UpdateIdleSprite();
    }

    #endregion

    #region Idle / Hit 动画

    /// <summary>
    /// 根据当前季节 + 当前阶段，显示 idle sprite
    /// </summary>
    void UpdateIdleSprite()
    {
        if (!spriteRenderer) return;
        if (stages == null || stages.Length == 0) return;

        var data = stages[currentStageIndex];
        var anim = GetSeasonAnim(data, currentSeason);

        if (anim != null && anim.idle != null)
        {
            spriteRenderer.sprite = anim.idle;
        }
    }

    /// <summary>
    /// GeneralToolTarget 的 onHit 事件里调用这个
    /// </summary>
    public void OnHit()
    {
        if (stages == null || stages.Length == 0) return;

        // 开启整棵树的动画 Sprite，关掉上下两张静态树
        if (spriteRenderer)  spriteRenderer.enabled  = true;
        if (treeUpSprite)    treeUpSprite.enabled    = false;
        if (treeDownSprite)  treeDownSprite.enabled  = false;

        var data = stages[currentStageIndex];
        var anim = GetSeasonAnim(data, currentSeason);

        // 播放砍树动画
        if (anim != null && anim.hitFrames != null && anim.hitFrames.Length > 0)
        {
            if (_hitCo != null) StopCoroutine(_hitCo);
            _hitCo = StartCoroutine(PlayHitAnim(anim));
        }
        else
        {
            // 没配动作：直接恢复静态树
            if (spriteRenderer) spriteRenderer.enabled = false;
            if (treeUpSprite)   treeUpSprite.enabled   = true;
            if (treeDownSprite) treeDownSprite.enabled = true;

            UpdateIdleSprite();
        }

        // 抖动保持你原来的逻辑
        if (shakeOnHit && graphicRoot != null)
        {
            if (_shakeCo != null) StopCoroutine(_shakeCo);
            _shakeCo = StartCoroutine(HitShakeCoroutine());
        }
    }

    /// <summary>
    ///（可选）GeneralToolTarget 的 onBreak 里调用
    /// 这里只做视觉上的事情，不销毁自己（销毁在 GeneralToolTarget 里做）
    /// </summary>
    public void OnBreak()
    {
        // 如果你想在砍倒前有一小段特殊动画，可以在这里扩展；
        // 目前先不做，避免和 GeneralToolTarget.Instantiate/Destroy 冲突。
    }

    SeasonAnimSprites GetSeasonAnim(TreeStageData data, Season season)
    {
        switch (season)
        {
            case Season.Spring: return data.spring ?? data.summer;
            case Season.Summer: return data.summer ?? data.spring;
            case Season.Autumn:   return data.fall   ?? data.summer;
            case Season.Winter: return data.winter ?? data.fall;
            default:            return data.summer ?? data.spring;
        }
    }

    IEnumerator PlayHitAnim(SeasonAnimSprites anim)
    {
        if (!spriteRenderer) yield break;

        // 确保动画 sprite 是开启的
        spriteRenderer.enabled = true;

        // 播放 hitFrames
        for (int i = 0; i < anim.hitFrames.Length; i++)
        {
            if (anim.hitFrames[i] != null)
                spriteRenderer.sprite = anim.hitFrames[i];

            yield return new WaitForSeconds(hitFrameDuration);
        }

        // 播完回到 idle（给下次用），但先关掉动画 SpriteRenderer
        if (anim.idle != null)
            spriteRenderer.sprite = anim.idle;

        // 关掉整棵树的动画贴图
        spriteRenderer.enabled = false;

        // 把上下两张静态树重新打开，让静态树接管显示
        if (treeDownSprite) treeDownSprite.enabled = true;
        if (treeUpSprite)   treeUpSprite.enabled   = true;
    }


    IEnumerator HitShakeCoroutine()
    {
        if (graphicRoot == null) yield break;

        Vector3 origin = graphicRoot.localPosition;
        float t = 0f;

        while (t < hitShakeDuration)
        {
            t += Time.deltaTime;
            float progress = t / hitShakeDuration;
            float strength = hitShakeStrength * (1f - progress);

            Vector2 offset = UnityEngine.Random.insideUnitCircle * strength;
            graphicRoot.localPosition = origin + (Vector3)offset;

            yield return null;
        }

        graphicRoot.localPosition = origin;
    }

    #endregion
}
