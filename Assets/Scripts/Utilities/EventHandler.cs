using System;
using System.Collections;
using System.Collections.Generic;
using Inventory.Item;
using UnityEngine;
using UnityEngine.UI;

public static class EventHandler
{
    public static event Action<InventoryLocation, List<ItemStack>> UpdateInventoryUI;
    
    public static void CallUpdateInventoryUI(InventoryLocation location, List<ItemStack> list)
    {
        UpdateInventoryUI?.Invoke(location, list);
    }

    public static event Action<int, Vector3> InstantiateItemInScene;

    public static void CallInstantiateItemInScene(int ID, Vector3 pos)
    {
        InstantiateItemInScene?.Invoke(ID, pos);
    }

    public static event Action<ItemDetail_SO, bool> ItemSelectedEvent;

    public static void CallItemSelectedEvent(ItemDetail_SO details, bool isSelected)
    {
        ItemSelectedEvent?.Invoke(details, isSelected);
    }

    public static event Action<int, int> GameMinuteEvent;

    public static void CallGameMinuteEvent(int minute, int hour)
    {
        GameMinuteEvent?.Invoke(minute, hour);
    }

    public static event Action<int, int, int, int, Season> GameDateEvent;
    
    public static void CallGameDateEvent(int hour, int day, int month, int year, Season season)
    {
        GameDateEvent?.Invoke(hour, day, month, year, season);
    }

    public static event Action<string, Vector3> TransitionEvent;

    public static void CallTransitionEvent(string sceneName, Vector3 pos)
    {
        TransitionEvent?.Invoke(sceneName, pos);
    }

    public static event Action BeforeSceneUnloadEvent;

    public static void CallBeforeSceneLoadEvent()
    {
        BeforeSceneUnloadEvent?.Invoke();
    }
    
    public static event Action AfterSceneLoadEvent;

    public static void CallAfterSceneLoadEvent()
    {
        AfterSceneLoadEvent?.Invoke();
    }

    public static event Action<Vector3> MoveToPosition;

    public static void CallMoveToPosition(Vector3 pos)
    {
        MoveToPosition?.Invoke(pos);
    }
}
