using System;
using System.Collections.Generic;
using UnityEngine;

public enum Facing { Down, Left, Right, Up }

[Serializable]
public class SyncClip {
    public string action;              // "Idle","Walk","Hoe","Water"...
    public Facing facing;
    public float fps = 10f;
    public Sprite[] body;              // 农夫帧（顺序一致）
    public Sprite[] item;              // 道具帧（可为空=不带道具）
    public Vector2[] itemOffset;       // 像素偏移（可留空=0）
    public bool[] itemInFront;         // 该帧道具是否在前（可留空=默认前）
}

public class FarmerWithItem : MonoBehaviour {
    public SpriteRenderer bodySR;
    public SpriteRenderer itemSR;
    public float ppu = 16f;            // Pixels Per Unit

    public List<SyncClip> clips = new List<SyncClip>();
    Dictionary<(string, Facing), SyncClip> map;

    float t; int frame; SyncClip cur;

    void Awake() { BuildMap(); if (clips.Count>0) Play(clips[0].action, clips[0].facing); }

    void BuildMap() {
        map = new Dictionary<(string, Facing), SyncClip>();
        foreach (var c in clips) map[(c.action, c.facing)] = c;
    }

    public void Play(string action, Facing facing) {
        if (map == null) BuildMap();
        if (map.TryGetValue((action, facing), out var clip)) {
            cur = clip; t = 0f;
        } else {
            Debug.LogWarning($"No clip for {action} {facing}");
        }
    }

    void Update() {
        if (cur == null || cur.body == null || cur.body.Length == 0) return;

        t += Time.deltaTime;
        frame = Mathf.FloorToInt(t * (cur.fps<=0?10f:cur.fps)) % cur.body.Length;

        bodySR.sprite = cur.body[frame];

        if (cur.item != null && cur.item.Length > 0) {
            int f = Mathf.Min(frame, cur.item.Length - 1);
            itemSR.enabled = true;
            itemSR.sprite = cur.item[f];

            Vector2 px = (cur.itemOffset != null && cur.itemOffset.Length > f) ? cur.itemOffset[f] : Vector2.zero;
            itemSR.transform.localPosition = new Vector3(px.x / ppu, px.y / ppu, 0);

            bool front = (cur.itemInFront != null && cur.itemInFront.Length > f) ? cur.itemInFront[f] : true;
            itemSR.sortingOrder = front ? bodySR.sortingOrder + 1 : bodySR.sortingOrder - 1;
        } else {
            itemSR.enabled = false;
        }
    }
}
