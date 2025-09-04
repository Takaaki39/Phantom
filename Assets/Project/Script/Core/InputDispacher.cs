using Core;
using System;
using System.Collections.Generic;
using UnityEngine;

public class InputDispacher : MonoBehaviourSingleton<InputDispacher>
{
    private Action onMouseDown;
    private Action onDestroy;

    public void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            onMouseDown?.Invoke();
        }
    }

    public void AddOnMouseDown(Action onEvent)
    {
        onMouseDown += onEvent;
        onDestroy += () =>
        {
            onMouseDown -= onEvent;
        };
    }

    public void OnDestroy()
    {
        onDestroy?.Invoke();
    }
}
