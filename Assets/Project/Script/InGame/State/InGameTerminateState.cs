using System.Collections;
using System.Collections.Generic;
using Core;
using System;
using Cysharp.Threading.Tasks;
using System.Threading;

namespace Battle
{
    public class InGameTerminateState : IStateMachineBase<BattleStateType>
    {
        private Action<BattleStateType> onFinish = null;

        public void Initialize(BattleModel battleModel)
        {
            wait().Forget();
        }

        private async UniTask wait()
        {
            CancellationTokenSource cts = new CancellationTokenSource();
            await GameSceneManager.ChangeSceneAsync(SceneType.SelectStage, cts.Token);

        }

        public void Tick(){}

        public void SetFinishEvent(Action<BattleStateType> onFinishEvent)
        {
            onFinish = onFinishEvent;
        }
        public void CallFinishEvent(BattleStateType nextState)
        {
            onFinish?.Invoke(nextState);
        }
    }
}