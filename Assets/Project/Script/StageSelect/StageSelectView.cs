using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StageSelectView : MonoBehaviour
{
    [SerializeField]
    private List<Button> _buttonList;

    public void AddButtonListener(Action onPushed)
    {
        foreach(var button in _buttonList)
        {
            button.onClick.AddListener(() => onPushed());
        }
    }

    public void RemoveButtonListener()
    {
        foreach(var button in _buttonList)
        {
            button.onClick.RemoveAllListeners();
        }
    }
}
