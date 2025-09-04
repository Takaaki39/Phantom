using Core;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VContainer;

namespace Battle
{
    public class BattlePlayingStateModel
    {
        public BattlePlayingStateType PreviousState { get; private set; }
        public BattlePlayingStateType CurrentState { get; private set; }
        public Dictionary<BattlePlayingStateType, IStateMachineBase<BattlePlayingStateType>> Machines { get; private set; } = new()
        {
            {BattlePlayingStateType.None, new BattlePlayingTerminateState()},
            {BattlePlayingStateType.Play, new BattlePlayingPlayState()},
            {BattlePlayingStateType.Pause, new BattlePlayingPauseState()},
            {BattlePlayingStateType.Terminate, new BattlePlayingTerminateState()},
        };

        public IStateMachineBase<BattlePlayingStateType> CurrentMachine => Machines[CurrentState];

        private Action<BattlePlayingStateType> onChangeState;
        private Action onTerminate;

        [Inject]
        public BattlePlayingStateModel()
        {
            PreviousState = BattlePlayingStateType.None;
            CurrentState = BattlePlayingStateType.None;
            Debug.Log("init BattlePlayingStateModel");
        }

        public void ChangeState(BattlePlayingStateType state)
        {
            CurrentState = state;
            onChangeState?.Invoke(CurrentState);
        }

        public void AddOnChangeState(Action<BattlePlayingStateType> onEvent)
        {
            onChangeState = null;
            onChangeState += onEvent;
        }

        public void AddOnTerminate(Action onEvent)
        {
            onTerminate += onEvent;
        }

        public void RemoveOnTerminate(Action onEvent)
        {
            onTerminate -= onEvent;
        }

        public void SetFinishEvent(Action<BattlePlayingStateType> onFinishEvent)
        {
            foreach (var machine in Machines.Values)
            {
                machine.SetFinishEvent(onFinishEvent);
            }
        }

    }
}