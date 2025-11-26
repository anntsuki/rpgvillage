using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Random = UnityEngine.Random;

[Serializable]
public class ToolRule {
    public ToolKind kind;               // 哪种工具可作用
    public int baseDamage = 1;          // 基础伤害(或工作量)
    public float cooldown = 0.15f;      // 抗抖间隔
    public UnityEvent onHit;            // 命中时事件（音效/粒子等）
    public UnityEvent onBreak;          // 破坏/完成时事件（掉落音等）
}

[RequireComponent(typeof(Collider2D))]
public class GeneralToolTarget : MonoBehaviour, IToolTarget
{
    [Header("HP / 阶段显示")]
    public int maxHp = 1;
    public SpriteRenderer spriteRenderer;     // 不填则自动找子物体
    public Sprite[] damageStages;             // 受损阶段贴图(可为空)
    public bool fullRectShake = true;         // 简易抖动反馈

    [Header("破坏后的替换")]
    public GameObject replacePrefab;          // 树桩/破碎体（其一）
    public Sprite replaceSprite;              // 或：直接换成某张图
    public bool disableColliderOnBreak = true;

    [Header("掉落")]
    public GameObject[] dropPrefabs;
    public Vector2Int dropCount = new Vector2Int(1, 1);

    [Header("规则")]
    public ToolRule[] rules;                  // 每种工具的处理规则

    int hp;
    float lastHitTime;

    void Awake() {
        if (!spriteRenderer) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        hp = Mathf.Max(1, maxHp);
        UpdateDamageVisual();
    }

    /// <summary>
    /// 提供给外部（比如树生长脚本）重置最大 HP 和当前 HP。
    /// </summary>
    public void ResetHp(int newMaxHp)
    {
        maxHp = Mathf.Max(1, newMaxHp);
        hp = Mathf.Max(1, maxHp);
        UpdateDamageVisual();
    }

    // === IToolTarget ===
    public bool CanApply(ToolKind kind, Vector3 hitPoint) {
        foreach (var r in rules) if (r != null && r.kind == kind) return true;
        return false;
    }

    public bool Apply(ToolKind kind, int power, Vector3 hitPoint, GameObject source) {
        var rule = Array.Find(rules, r => r != null && r.kind == kind);
        if (rule == null) return false;
        if (Time.time - lastHitTime < rule.cooldown) return false; // 抗抖
        lastHitTime = Time.time;

        int dmg = Mathf.Max(1, rule.baseDamage) * Mathf.Max(1, power);
        hp -= dmg;

        rule.onHit?.Invoke();
        UpdateDamageVisual();
        if (fullRectShake) StartCoroutine(Shake());

        if (hp <= 0) {
            DoBreak(rule);
        }
        return true;
    }

    void UpdateDamageVisual() {
        if (!spriteRenderer || damageStages == null || damageStages.Length == 0) return;
        float t = 1f - Mathf.Clamp01((float)hp / maxHp);
        int idx = Mathf.Clamp(Mathf.FloorToInt(t * (damageStages.Length)), 0, damageStages.Length - 1);
        spriteRenderer.sprite = damageStages[idx];
    }

    IEnumerator Shake() {
        var t = transform; var o = t.localPosition;
        for (int i = 0; i < 6; i++) {
            t.localPosition = o + (Vector3)Random.insideUnitCircle * 0.02f;
            yield return new WaitForSeconds(0.02f);
        }
        t.localPosition = o;
    }

    void DoBreak(ToolRule rule) {
        // 掉落
        if (dropPrefabs != null && dropPrefabs.Length > 0) {
            int n = Random.Range(dropCount.x, dropCount.y + 1);
            for (int i = 0; i < n; i++) {
                var p = dropPrefabs[Random.Range(0, dropPrefabs.Length)];
                Instantiate(p, transform.position + (Vector3)Random.insideUnitCircle * 0.2f, Quaternion.identity);
            }
        }
        // 替换
        if (replacePrefab) {
            Instantiate(replacePrefab, transform.position, Quaternion.identity);
            Destroy(gameObject);
        } else if (replaceSprite && spriteRenderer) {
            spriteRenderer.sprite = replaceSprite;
            if (disableColliderOnBreak) {
                var col = GetComponent<Collider2D>();
                if (col) col.enabled = false;
            }
            // 视需要保留在场景里当树桩
        } else {
            Destroy(gameObject);
        }

        rule.onBreak?.Invoke();
    }
}
