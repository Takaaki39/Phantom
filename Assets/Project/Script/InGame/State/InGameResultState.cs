using System.Collections;
using System.Collections.Generic;
using Core;
using System;
using Cysharp.Threading.Tasks;

namespace Battle
{
    public class InGameResultState : IStateMachineBase<BattleStateType>
    {
        private Action<BattleStateType> onFinish = null;

        public void Initialize(BattleModel battleModel)
        {
            WaitUI().Forget();
        }

        private async UniTask WaitUI()
        {
            UIRefarence.Instance.ResultUI.SetActive(true);
            await UniTask.Delay(1000);
            UIRefarence.Instance.ResultUI.SetActive(false);

            BattleStateType nextState = BattleStateType.Terminate;
            onFinish?.Invoke(nextState);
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