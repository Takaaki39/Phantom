using System.Collections;
using System.Collections.Generic;
using Core;
using System;
using Cysharp.Threading.Tasks;

namespace Battle
{
    public class InGameStartState : IStateMachineBase<BattleStateType>
    {
        private Action<BattleStateType> onFinish = null;

        public void Initialize(BattleModel battleModel)
        {
            WaitStartUI().Forget();
        }

        private async UniTask WaitStartUI()
        {
            UIRefarence.Instance.StartUI.SetActive(true);
            await UniTask.Delay(1000);
            UIRefarence.Instance.StartUI.SetActive(false);

            BattleStateType nextState = BattleStateType.Play;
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