using Battle;
using Core;
using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattlePlayingPlayState : IStateMachineBase<BattlePlayingStateType>
{
    private Action<BattlePlayingStateType> onFinish = null;

    public void Initialize(BattleModel battleModel)
    {
        WaitGoal(battleModel.BattleSituationModel).Forget();
    }

    private async UniTask WaitGoal(BattleSituationModel situationModel)
    {
        bool isGoal = false;
        bool isPause = false;
        var player = situationModel.PlayerCharacter as PlayerCharacter;
        Action onGoal = () =>
        {
            isGoal = true;
        };
        Action onPause = () =>
        {
            isPause = true;
        };

        player.AddOnGoal(onGoal);
        player.AddOnPause(onPause);
        await UniTask.WaitUntil(() => { return (isGoal || isPause); });
        player.RemoveOnGoal(onGoal);
        player.RemoveOnPause(onPause);

        BattlePlayingStateType nextState = BattlePlayingStateType.Pause;
        if(isGoal)
        {
            nextState = BattlePlayingStateType.Terminate;
        }
        onFinish?.Invoke(nextState);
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
