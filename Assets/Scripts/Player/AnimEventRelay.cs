public class AnimEventRelay : UnityEngine.MonoBehaviour {
    public PlayerToolController ctrl; public ToolOverlay overlay;
    void Awake(){
        if(!ctrl) ctrl = GetComponentInParent<PlayerToolController>();
        if(!overlay) overlay = GetComponentInParent<ToolOverlay>();
    }
    // ToolOverlay
    public void OverlaySetAction(string tag){ overlay?.OverlaySetAction(tag); }
    public void OverlaySetFrame(int i){ overlay?.OverlaySetFrame(i); }
    public void OverlaySetLayer(int b){ overlay?.OverlaySetLayer(b); } // 0=前,1=后
    public void OverlayHide(){ overlay?.OverlayHide(); }
    // 控制器
    public void OnToolUseHit(){ ctrl?.OnToolUseHit(); }
    public void OnToolUseEnd(){ ctrl?.OnToolUseEnd(); }
}