using System;
using System.Collections;
using UnityEngine;

public class PlayerToolController : MonoBehaviour
{
    [Header("Target Query")]
    [Tooltip("可被工具命中的层")]
    public LayerMask targetLayers;
    [Tooltip("工具生效的查询半径（这里只用来调试，可选）")]
    public float queryRadius = 1.5f;

    [Header("Input")]
    [Tooltip("使用工具按键")]
    public KeyCode useKey = KeyCode.Mouse0;
    [Tooltip("勾选后由动画命中帧触发 UseAt；不勾选则按下立刻生效")]
    public bool useAnimationEvents = true;

    [Header("Animation & Visuals")]
    [SerializeField] private Animator[] _animators;       // Player 下所有 Animator
    [SerializeField] private ToolOverlay overlay;          // 可选：工具叠加（推荐接）
    [SerializeField] private Player player;                // 可选：用于 FaceToward

    public Tool_SO EquippedTool { get; private set; }
    public bool IsActionBusy { get; private set; }

    private readonly Collider2D[] _hits = new Collider2D[16];
    private Camera _mainCam;
    private bool _inputDisabled;

    // 动作期间缓存一次点击的世界坐标与朝向
    private Vector3 _pendingUseWorldPos;
    private Vector2 _pendingFaceDir;

    // 本次挥砍是否已经命中过一次
    private bool _hasHitThisUse;

    private void Awake()
    {
        if (_animators == null || _animators.Length == 0)
            _animators = GetComponentsInChildren<Animator>();
        if (!player) player = GetComponent<Player>();
        _mainCam = Camera.main;
    }

    private void OnEnable()
    {
        EventHandler.ItemSelectedEvent += OnItemSelected;
        EventHandler.BeforeSceneUnloadEvent += OnBeforeSceneUnload;
        EventHandler.AfterSceneLoadEvent += OnAfterSceneLoad;
    }

    private void OnDisable()
    {
        EventHandler.ItemSelectedEvent -= OnItemSelected;
        EventHandler.BeforeSceneUnloadEvent -= OnBeforeSceneUnload;
        EventHandler.AfterSceneLoadEvent -= OnAfterSceneLoad;
    }

    private void OnBeforeSceneUnload() => _inputDisabled = true;
    private void OnAfterSceneLoad()     => _inputDisabled = false;

    private void Update()
    {
        if (_inputDisabled) return;
        if (EquippedTool == null) return;
        if (IsActionBusy) return;

        if (Input.GetKeyDown(useKey))
        {
            var wp = GetMouseWorldPos();
            var face = (Vector2)(wp - transform.position);
            var faceDir = face.sqrMagnitude > 0.0001f ? face.normalized : Vector2.down;

            // 让角色先面向目标（即使原地站着）
            // if (player) player.FaceToward(wp);

            if (useAnimationEvents)
            {
                BeginUse(wp, faceDir);
            }
            else
            {
                // 简易模式：立即生效，再播动作
                UseAt(wp);
                PlayUseAnim(faceDir);
                StartCoroutine(ResetIsActNextFrame());
            }
        }
    }

    private IEnumerator ResetIsActNextFrame()
    {
        yield return null;
        foreach (var anim in _animators)
            anim.SetBool("isAct", false);
    }

    private Vector3 GetMouseWorldPos()
    {
        if (_mainCam == null) _mainCam = Camera.main;
        var mp = Input.mousePosition;
        var wp = _mainCam.ScreenToWorldPoint(new Vector3(mp.x, mp.y, -_mainCam.transform.position.z));
        wp.z = 0f;
        return wp;
    }

    // 背包/物品选择回调
    private void OnItemSelected(ItemDetail_SO details, bool isSelected)
    {
        EquippedTool = isSelected ? details as Tool_SO : null;

        bool isHolding = EquippedTool != null;
        ToolKind kind  = isHolding ? EquippedTool.kind : ToolKind.Ohters;

        // 推参数给所有 Animator（统一改为 IsHolding / ToolKind）
        foreach (var anim in _animators)
        {
            anim.SetBool("isHolding", isHolding);
            anim.SetInteger("ToolKind", (int)kind);
            // 若你 Animator 里还有 IsUsingTool 等参数，这里不改，由使用流程控制
        }

        // 可视叠加：优先走 overlay（推荐）
        if (overlay)
        {
            overlay.Equip(kind);
            overlay.SetHolding(isHolding);
            if (!isHolding) overlay.OverlayHide();
        }
    }

    private void BeginUse(Vector3 worldPos, Vector2 faceDir)
    {
        IsActionBusy        = true;
        _pendingUseWorldPos = worldPos;
        _pendingFaceDir     = faceDir;
        _hasHitThisUse      = false;   // 这一轮使用开始，重置命中标记

        PlayUseAnim(faceDir);
    }

    private void PlayUseAnim(Vector2 faceDir)
    {
        // 只取4方向的单位向量，防止过程中抖动切片
        Vector2 cardinal = Mathf.Abs(faceDir.x) > Mathf.Abs(faceDir.y)
            ? new Vector2(Mathf.Sign(faceDir.x), 0)
            : new Vector2(0, Mathf.Sign(faceDir.y));

        // 按当前装备选择要切到的动作树（你的 Animator 里状态名要对应）
        string stateName = null;
        switch (EquippedTool.kind)
        {
            case ToolKind.Axe:          stateName = "Chop";         break; // 砍树
            case ToolKind.Hoe:          stateName = "Dig";          break; // 挖坑
            case ToolKind.WateringCan:  stateName = "Water";        break;
            case ToolKind.FishingRod:   stateName = "FishingBegin"; break;
            // 其他工具按需添加
        }
        if (string.IsNullOrEmpty(stateName)) return;

        foreach (var anim in _animators)
        {
            anim.SetFloat("InputX", cardinal.x);
            anim.SetFloat("InputY", cardinal.y);
            anim.SetBool("isUsingTool", true);
            anim.CrossFadeInFixedTime(stateName, 0.05f, 0, 0f);
        }
    }

    // === 动画命中帧调用（加在身体动画的命中帧上） ===
    public void OnToolUseHit()
    {
        if (EquippedTool == null) return;

        // 已经在本次使用中命中过一次，就不再处理，防止一帧多次调用
        if (_hasHitThisUse) return;
        _hasHitThisUse = true;

        UseAt(_pendingUseWorldPos);
    }

    // === 动作结束帧调用（加在身体动画最后一帧上） ===
    public void OnToolUseEnd()
    {
        foreach (var anim in _animators)
        {
            // anim.SetBool("isAct", false);
            anim.SetBool("isUsingTool", false);
        }
        overlay?.OverlayHide();
        IsActionBusy = false;
    }

    // 实际应用工具效果
    // 计算一次：在当前 worldPos 下，命中范围的中心和半径
    // 计算一次：在当前 worldPos 下，命中范围的中心和半径
    private void GetHitArea(Vector3 worldPos, out Vector3 center, out float radius)
    {
        // 用鼠标位置算方向：mouse - player
        Vector2 dir = (Vector2)(worldPos - transform.position);
        if (dir.sqrMagnitude < 0.0001f)
            dir = Vector2.down;
        else
            dir.Normalize();

        // ===== 关键修改在这里 =====
        // 作用距离：离玩家多远开始判定（你可以改这个常量来调）
        const float hitDistance = 0f;   // 比如一格 = 1 单位，看你 tile 尺寸

        // 圆心：玩家前方固定 hitDistance 的位置
        center = transform.position + (Vector3)dir * hitDistance;

        // 半径：就用你 Inspector 里的 queryRadius，当真正的“范围半径”
        radius = queryRadius;
    }


    private bool UseAt(Vector3 worldPos)
    {
        if (EquippedTool == null) return false;

        // 和 Gizmos 共用完全一样的范围
        GetHitArea(worldPos, out var center, out var radius);

        int count = Physics2D.OverlapCircleNonAlloc(center, radius, _hits, targetLayers);
        bool any = false;
        for (int i = 0; i < count; i++)
        {
            var t = _hits[i].GetComponentInParent<IToolTarget>();
            if (t != null && t.CanApply(EquippedTool.kind, center))
            {
                any |= t.Apply(EquippedTool.kind, EquippedTool.powerLevel, center, gameObject);
            }
        }
        return any;
    }


    // 在 Scene 视图里画出当前工具的命中范围（选中玩家时显示）
    private void OnDrawGizmos()
    {
        // 只在运行时画
        if (!Application.isPlaying) return;
        if (EquippedTool == null) return;

        if (_mainCam == null) _mainCam = Camera.main;
        if (_mainCam == null) return;

        // 和平时一样，拿当前鼠标的 worldPos
        var mp = Input.mousePosition;
        var wp = _mainCam.ScreenToWorldPoint(new Vector3(mp.x, mp.y, -_mainCam.transform.position.z));
        wp.z = 0f;

        // 用和 UseAt 一模一样的代码算中心和半径
        GetHitArea(wp, out var center, out var radius);

        // 从玩家画一条线到判定中心（可选）
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, center);

        // 画判定圆：现在和 UseAt 完全一致，不会有偏差
        Gizmos.color = new Color(1f, 0f, 0f, 0.5f);
        Gizmos.DrawWireSphere(center, radius);
    }

}
