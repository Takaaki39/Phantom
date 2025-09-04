using Core;
using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;

public class StageButtonPresenter : MonoBehaviour
{
    [SerializeField]
    private StageSelectView _view;

    protected CancellationTokenSource _cts;
    Action onDestroy;

    public void Start()
    {
        _cts = new CancellationTokenSource();
        Initialize();
    }

    public void Initialize()
    {
        Action onClick = () =>
        {
            Debug.Log("button click");
            GameSceneManager.ChangeSceneAsync(SceneType.InGame, _cts.Token).Forget();
        };
        _view.AddButtonListener(onClick);

        onDestroy += () =>
        {
            _view.RemoveButtonListener();
        };
    }

    public void OnDestroy()
    {
        onDestroy?.Invoke();
    }
}
