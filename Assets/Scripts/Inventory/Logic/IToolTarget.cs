using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Random = UnityEngine.Random;

public interface IToolTarget
{
    bool CanApply(ToolKind kind, Vector3 worldPos);
    bool Apply(ToolKind kind, int power, Vector3 worldPos, GameObject user);
}

public interface IInteractable
{
    string Prompt { get; set; }
    void Interact(GameObject user);
}

