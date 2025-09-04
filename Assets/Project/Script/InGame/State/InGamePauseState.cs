using System.Collections;
using System.Collections.Generic;
using Core;
using System;
using Cysharp.Threading.Tasks;

namespace Battle
{
    public class InGamePauseState : IStateMachineBase<BattleStateType>
    {
        private Action<BattleStateType> onFinish = null;

        public void Initialize(BattleModel battleModel)
        {
            wait().Forget();
        }

        private async UniTask wait()
        {
            await UniTask.Delay(1000);

            //InGameStateType nextState = InGameStateType.Play;
            //onFinish?.Invoke(nextState);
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