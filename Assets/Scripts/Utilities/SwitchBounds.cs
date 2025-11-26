using System;
using Cinemachine;
using UnityEngine;

public class SwitchBounds : MonoBehaviour
{
    //TODO 切换场景后更改
    private void OnEnable()
    {
        EventHandler.AfterSceneLoadEvent += SwitchConfineShape;
    }

    private void OnDisable()
    {
        EventHandler.AfterSceneLoadEvent -= SwitchConfineShape;
    }

    private void SwitchConfineShape()
    {
        
        PolygonCollider2D confineShape = GameObject.FindGameObjectWithTag("BoundsConfiner").GetComponent<PolygonCollider2D>();

        CinemachineConfiner confiner = GetComponent<CinemachineConfiner>();
        
        confiner.m_BoundingShape2D = confineShape;
        
        // 在runtime时， 切换bounds后需要清除缓存，不然还是原来那个
        confiner.InvalidatePathCache();
    }
}
