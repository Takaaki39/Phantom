using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VContainer;

namespace Battle
{
    public enum BattlePlayingStateType
    {
        None,
        Play,
        Pause,
        Terminate,
    }

    public class BattlePlayingState
    {
        private BattleModel _battleModel;
        private BattlePlayingStateModel _battlePlayingStateModel;

        [Inject]
        public BattlePlayingState(BattleModel battleModel, BattlePlayingStateModel battlePlayingStateModel)
        {
            _battleModel = battleModel;
            _battlePlayingStateModel = battlePlayingStateModel;
        }

        public void Initialize()
        {
            _battlePlayingStateModel.SetFinishEvent(ChangeState);
            ChangeState(BattlePlayingStateType.None);
            //UnityEngine.Debug.Log("State Initialize");
        }

        public void ChangeState(BattlePlayingStateType nextState)
        {
            _battlePlayingStateModel.ChangeState(nextState);
            var machine = _battlePlayingStateModel.CurrentMachine;
            machine.Initialize(_battleModel);
            UnityEngine.Debug.Log($"{_battlePlayingStateModel.PreviousState} -> {_battlePlayingStateModel.CurrentState}");
        }

        public void Tick()
        {
            var machine = _battlePlayingStateModel.CurrentMachine;
            machine.Tick();
        }
    }
}