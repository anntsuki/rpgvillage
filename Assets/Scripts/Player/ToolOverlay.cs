using System;
using System.Collections.Generic;
using UnityEngine;

public class ToolOverlay : MonoBehaviour
{
    [Header("Actions Auto Mode")]
    public bool autoActionByNormalizedTime = true;
    
    [Header("Anim Source & Params")]
    public Animator stateSourceAnimator;          // 身体Animator
    public string locoTag = "CanUsingTool";               // Idle/Walk/Run 通用Tag
    public string facingIntParam = "Facing";      // 0D 1L 2R 3U（可留空）
    public string inputXParam = "InputX";         // Facing缺失时回退
    public string inputYParam = "InputY";

    [Tooltip("Idle/Walk 的判定：优先用 isMoving，其次用 Speed>阈值")]
    public string isMovingParam = "isMoving";
    public string speedParam = "Speed";
    public float runSpeedThreshold = 0.8f;        // 大于此认为Run（有runCycle时用）

    [Header("Renderers")]
    public SpriteRenderer itemFront;
    public SpriteRenderer itemBack;

    [Header("Pixel Settings")]
    public float ppu = 32;
    public Vector2 commonHoldOffsetPx;   // 新增：公共偏移

    // ====== 持械（Idle/Walk/Run）配置 ======
    public enum Facing4 { Down = 0, Left = 1, Right = 2, Up = 3 }

    [Serializable] public class HoldDir
    {
        [Header("Idle 覆盖（可选其一）")]
        public Sprite   idleStatic;     // Idle用静态手持
        public Sprite[] idleCycle;      // Idle用循环序列（与Idle身体帧对齐或用normalizedTime）

        [Header("Walk/Run 覆盖（可选其一）")]
        public Sprite   walkStatic;     // Walk用静态手持
        public Sprite[] walkCycle;      // Walk循环序列（与Walk身体帧对齐）
        public Sprite[] runCycle;       // Run循环序列（可空；无则退到walkCycle）

        [Header("通用")]
        public Vector2  offsetPx;       // 每方向固定像素偏移
        public bool     behind = false; // 默认是否在身后（Up常true）
    }

    [Serializable] public class HoldSet
    {
        public ToolKind tool;
        public HoldDir  down, left, right, up;
    }

    [Header("Hold (Idle/Walk/Run)")]
    public List<HoldSet> holdSets = new();

    // ====== 使用动作（Dig/Chop…）配置：事件驱动 ======
    [Serializable] public class ActionDir
    {
        public Sprite[] down, left, right, up;
        public Vector2  OffsetPx; 
        public bool     upBehind = true;
    }
    [Serializable] public class ActionSet
    {
        public string tag;    // 与身体状态的Tag一致：如 "DIG" / "CHOP"
        public ActionDir seq;
    }

    [Header("Actions (Dig/Chop/etc)")]
    public List<ActionSet> actionSets = new();

    // ====== 运行时 ======
    private readonly Dictionary<ToolKind, HoldSet> _holdMap = new();
    private bool _isHolding;
    private ToolKind _currentTool = ToolKind.Ohters;

    private string _curActionTag = null;
    private int    _curActionFrame = -1;
    private bool   _forceBack = false;

    private Facing4 _lastFacing = Facing4.Down;

    void Awake()
    {
        if (!stateSourceAnimator) stateSourceAnimator = GetComponentInChildren<Animator>();
        foreach (var s in holdSets) _holdMap[s.tool] = s;
        Hide();
    }

    void LateUpdate()
    {
        if (!stateSourceAnimator) { Hide(); return; }

        // 1) 使用动作优先（事件驱动）
        if (!string.IsNullOrEmpty(_curActionTag) && _curActionFrame >= 0)
        {
            DrawActionOverlay(GetFacing());
            return;
        }

        // 2) LOCO（Idle/Walk/Run）持械显示
        var st = stateSourceAnimator.GetCurrentAnimatorStateInfo(0);
        if (!st.IsTag(locoTag) || !_isHolding || _currentTool == ToolKind.Ohters)
        {
            Hide();
            return;
        }

        if (!_holdMap.TryGetValue(_currentTool, out var set)) { Hide(); return; }

        var facing = GetFacing();
        HoldDir dir = set.down;
        switch (facing)
        {
            case Facing4.Down:  dir = set.down;  break;
            case Facing4.Left:  dir = set.left;  break;
            case Facing4.Right: dir = set.right; break;
            case Facing4.Up:    dir = set.up;    break;
        }

        // —— 判定 Idle / Walk / Run ——
        bool hasIsMoving = stateSourceAnimator.HasParameterOfType(isMovingParam, AnimatorControllerParameterType.Bool);
        bool hasSpeed    = stateSourceAnimator.HasParameterOfType(speedParam,    AnimatorControllerParameterType.Float);

        bool isMoving = hasIsMoving ? stateSourceAnimator.GetBool(isMovingParam) :
                         (hasSpeed ? stateSourceAnimator.GetFloat(speedParam) > 0.01f : false);
        bool isRun    = hasSpeed    && stateSourceAnimator.GetFloat(speedParam) >= runSpeedThreshold;

        // —— 选择对应的序列或静态帧 ——
        Sprite spr = null;
        Sprite[] seq = null;

        if (!isMoving) {
            seq = dir.idleCycle;
            if (seq == null || seq.Length == 0) spr = dir.idleStatic;
        } else {
            seq = (isRun && dir.runCycle != null && dir.runCycle.Length > 0) ? dir.runCycle : dir.walkCycle;
            if (seq == null || seq.Length == 0) spr = dir.walkStatic ?? dir.idleStatic;
        }

        if (seq != null && seq.Length > 0) {
            float n = st.normalizedTime % 1f; // 与当前LOCO状态同步
            int idx = Mathf.Clamp(Mathf.FloorToInt(n * seq.Length), 0, seq.Length - 1);
            spr = seq[idx];
        }

        if (spr == null) { Hide(); return; }

        var dst = dir.behind ? itemBack : itemFront;
        (dst == itemFront ? itemBack : itemFront).enabled = false;
        dst.enabled = true;
        dst.sprite  = spr;
        // dst.transform.localPosition = Px2Units(dir.offsetPx);
        dst.transform.localPosition = Px2Units(commonHoldOffsetPx);
    }

    // ====== 外部接口（供控制器 & 动画事件） ======
    public void Equip(ToolKind tool)           { _currentTool = tool; }
    public void SetHolding(bool hold)          { _isHolding = hold; if (!hold) Hide(); }
    public void OverlaySetAction(string tag)   { _curActionTag = tag; _curActionFrame = 0; _forceBack = false; }
    public void OverlaySetFrame(int frameIndex){ _curActionFrame = frameIndex; }
    public void OverlaySetLayer(int backOrFront){ _forceBack = (backOrFront == 1); }
    public void OverlayHide()                  { _curActionTag = null; _curActionFrame = -1; _forceBack = false; Hide(); }

    // ====== 使用动作绘制 ======
    private void DrawActionOverlay(Facing4 facing)
    {
        var act = actionSets.Find(a => a.tag == _curActionTag);
        if (act == null || act.seq == null) { Hide(); return; }

        Sprite[] arr = null;  bool back = false;
        switch (facing)
        {
            case Facing4.Down:  arr = act.seq.down;  back = false; break;
            case Facing4.Left:  arr = act.seq.left;  back = false; break;
            case Facing4.Right: arr = act.seq.right; back = false; break;
            case Facing4.Up:    arr = act.seq.up; back = act.seq.upBehind; break;
        }
        if (arr == null || arr.Length == 0) { Hide(); return; }

        int idx;
        if (autoActionByNormalizedTime)
        {
            var st = stateSourceAnimator.GetCurrentAnimatorStateInfo(0);
            float n = st.normalizedTime % 1f;                  // 0..1
            idx = Mathf.Clamp(Mathf.FloorToInt(n * arr.Length), 0, arr.Length - 1);
        }
        else
        {
            // 老逻辑：用动画事件 OverlaySetFrame(i) 指定
            idx = Mathf.Clamp(_curActionFrame, 0, arr.Length - 1);
        }
        var dst = (_forceBack || back) ? itemBack : itemFront;
        (dst == itemFront ? itemBack : itemFront).enabled = false;

        dst.enabled = true;
        dst.sprite  = arr[idx];
        dst.transform.localPosition = Px2Units(commonHoldOffsetPx);
    }

    // ====== 工具方法 ======
    private void Hide(){ if (itemFront) itemFront.enabled = false; if (itemBack) itemBack.enabled = false; }
    private Vector3 Px2Units(Vector2 px) => new Vector3(px.x/ppu, px.y/ppu, 0f);

    private Facing4 GetFacing()
    {
        if (!string.IsNullOrEmpty(facingIntParam) && stateSourceAnimator.HasParameterOfType(facingIntParam, AnimatorControllerParameterType.Int))
        {
            int f = Mathf.Clamp(stateSourceAnimator.GetInteger(facingIntParam), 0, 3);
            _lastFacing = (Facing4)f; return _lastFacing;
        }

        float x = stateSourceAnimator.HasParameterOfType(inputXParam, AnimatorControllerParameterType.Float)
            ? stateSourceAnimator.GetFloat(inputXParam) : 0f;
        float y = stateSourceAnimator.HasParameterOfType(inputYParam, AnimatorControllerParameterType.Float)
            ? stateSourceAnimator.GetFloat(inputYParam) : 0f;

        if (Mathf.Abs(x) > 0.01f || Mathf.Abs(y) > 0.01f) {
            if (Mathf.Abs(x) > Mathf.Abs(y)) _lastFacing = x >= 0 ? Facing4.Right : Facing4.Left;
            else _lastFacing = y >= 0 ? Facing4.Up : Facing4.Down;
        }
        return _lastFacing;
    }
}

// Animator参数存在性检测
public static class AnimatorParamUtil
{
    public static bool HasParameterOfType(this Animator self, string name, AnimatorControllerParameterType type)
    {
        if (self == null || string.IsNullOrEmpty(name)) return false;
        foreach (var p in self.parameters) if (p.type == type && p.name == name) return true;
        return false;
    }
}
