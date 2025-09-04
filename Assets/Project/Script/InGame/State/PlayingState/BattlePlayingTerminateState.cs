using Battle;
using Core;
using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattlePlayingTerminateState : IStateMachineBase<BattlePlayingStateType>
{
    private Action<BattlePlayingStateType> onFinish = null;

    public void Initialize(BattleModel battleModel)
    {
        var battlePlayingStateModel = battleModel.BattlePlayingStateModel;

        //battlePlayingStateModel.AddOnChangeState(onFinish);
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
