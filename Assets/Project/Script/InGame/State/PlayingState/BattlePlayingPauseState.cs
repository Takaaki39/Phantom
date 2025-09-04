using Battle;
using Core;
using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattlePlayingPauseState : IStateMachineBase<BattlePlayingStateType>
{
    private Action<BattlePlayingStateType> onFinish = null;

    public void Initialize(BattleModel battleModel)
    {
        wait().Forget();
    }

    private async UniTask wait()
    {
        Debug.Log("Start Pause");
        await UniTask.Delay(5000);
        Debug.Log("End Pause");
    }

    public void Tick() { }

    public void SetFinishEvent(Action<BattlePlayingStateType> onFinishEvent)
    {
        onFinish = onFinishEvent;
    }
    public void CallFinishEvent(BattlePlayingStateType nextState)
    {
        onFinish?.Invoke(nextState);
    }
}
