using UnityEngine;

public class ToolActionBehaviour : StateMachineBehaviour
{
    [Header("Overlay")]
    [Tooltip("ToolOverlay Actions 里的标签，例如 CHOP / DIG / WATER")]
    public string overlayTag = "CHOP";

    [Tooltip("进入状态后立即开始显示工具序列（配合 ToolOverlay 的自动按时间换帧）")]
    public bool startOverlayOnEnter = true;

    [Header("Hit Windows (0~1, normalized)")]
    [Tooltip("命中时间点（可多个），例如 0.45 表示 45% 处命中")]
    public float[] hitTimes = new float[] { 0.45f };

    [Tooltip("同一命中只触发一次")]
    public bool singleHitPerState = true;

    [Header("Layer Switch (optional)")]
    [Tooltip("在这些时间点把工具放到身后(=Back)；比如 Up 动作开始/挥过头顶")]
    public float[] toBackTimes;
    [Tooltip("在这些时间点把工具切回前面(=Front)")]
    public float[] toFrontTimes;

    [Header("Guard (optional)")]
    [Tooltip("若勾选：只有当当前装备种类等于 requiredKind 时才生效")]
    public bool requireToolKind = false;
    public ToolKind requiredKind = ToolKind.Axe;

    // ---- runtime ----
    bool[] _hitSent;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo st, int layerIndex)
    {
        if (hitTimes == null) hitTimes = new float[0];
        _hitSent = new bool[hitTimes.Length];

        var ctrl = animator.GetComponentInParent<PlayerToolController>();
        var ov   = animator.GetComponentInParent<ToolOverlay>();
        var ok   = true;

        if (requireToolKind && ctrl?.EquippedTool != null)
            ok = (ctrl.EquippedTool.kind == requiredKind);

        if (ok)
        {
            if (startOverlayOnEnter)
                ov?.OverlaySetAction(overlayTag);   // 开始显示覆盖（ToolOverlay建议信息：autoActionByNormalizedTime=true）
            // ctrl?.SetUsingTool(true);               // 可选：外部用 isUsingTool 控 UI/移动
        }
        else
        {
            // 不匹配则直接不做任何事（可按需隐藏）
            ov?.OverlayHide();
            // ctrl?.SetUsingTool(false);
        }
    }

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo st, int layerIndex)
    {
        float n = st.normalizedTime % 1f;
        var ctrl = animator.GetComponentInParent<PlayerToolController>();
        var ov   = animator.GetComponentInParent<ToolOverlay>();

        // 命中
        for (int i = 0; i < hitTimes.Length; i++)
        {
            if (!_hitSent[i] && n >= hitTimes[i])
            {
                ctrl?.OnToolUseHit();
                if (singleHitPerState) _hitSent[i] = true;
            }
        }

        // 切层（可选）
        if (toBackTimes != null)
            foreach (var t in toBackTimes) if (Mathf.Abs(n - t) < 0.0005f) { ov?.OverlaySetLayer(1); break; }
        if (toFrontTimes != null)
            foreach (var t in toFrontTimes) if (Mathf.Abs(n - t) < 0.0005f) { ov?.OverlaySetLayer(0); break; }
    }

    public override void OnStateExit(Animator animator, AnimatorStateInfo st, int layerIndex)
    {
        var ctrl = animator.GetComponentInParent<PlayerToolController>();
        var ov   = animator.GetComponentInParent<ToolOverlay>();
        ov?.OverlayHide();
        ctrl?.OnToolUseEnd();
    }
}
