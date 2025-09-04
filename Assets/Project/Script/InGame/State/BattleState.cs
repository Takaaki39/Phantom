using System.Collections;
using System.Collections.Generic;
using VContainer;
using VContainer.Unity;
using Core;
using System.Diagnostics;

namespace Battle
{
    public enum BattleStateType
    {
        None = 0,
        Preparation,    // €”õ
        Start,          // ŠJŽn
        Play,
        Pause,
        Result,
        Terminate,      // I—¹
    }

    public class BattleState
    {
        private BattleModel _battleModel;
        private BattleStateModel _stateModel;
        private BattlePlayingState _playingState;

        [Inject]
        private BattleState(BattleModel battleModel, BattleStateModel stateModel, BattlePlayingState playingState)
        {
            _battleModel = battleModel;
            _stateModel = stateModel;
            _playingState = playingState;
            //UnityEngine.Debug.Log("init BattleState");
        }

        public void Initialize()
        {
            _playingState.Initialize();
            _stateModel.SetFinishEvent(ChangeState);
            ChangeState(BattleStateType.Preparation);
            //UnityEngine.Debug.Log("State Initialize");
        }

        public void ChangeState(BattleStateType nextState)
        {
            _stateModel.ChangeState(nextState);
            var machine = _stateModel.CurrentMachine;
            machine.Initialize(_battleModel);
            UnityEngine.Debug.Log($"{_stateModel.PreviousState} -> {_stateModel.CurrentState}");
        }

        public void Tick()
        {
            var machine = _stateModel.CurrentMachine;
            machine.Tick();
        }
    }
}