using System.Collections;
using System.Collections.Generic;
using Core;
using System;
using Cysharp.Threading.Tasks;
using TMPro;

namespace Battle
{
    public class InGamePlayState : IStateMachineBase<BattleStateType>
    {
        private Action<BattleStateType> onFinish = null;
        private BattleStateModel _stateModel;
        private BattlePlayingStateModel _battlePlayingStateModel;

        public void Initialize(BattleModel battleModel)
        {
            _stateModel = battleModel.BattleStateModel;
            _battlePlayingStateModel = battleModel.BattlePlayingStateModel;
            _battlePlayingStateModel.CurrentMachine.CallFinishEvent(BattlePlayingStateType.Play);

            Action<BattlePlayingStateType> onChangePlayingState = (nextPlayingState) =>
            {
                switch(nextPlayingState)
                {
                    case BattlePlayingStateType.Terminate:
                        BattleStateType nextState = BattleStateType.Result;
                        onFinish?.Invoke(nextState);
                        break;
                }
            };

            _battlePlayingStateModel.AddOnChangeState(onChangePlayingState);
        }

        public void Tick()
        {
            if (_battlePlayingStateModel.CurrentState == BattlePlayingStateType.Play)
            {
                _stateModel.Playing();
            }
        }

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