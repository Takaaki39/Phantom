
using Core;
using System;
using System.Collections.Generic;
using UnityEngine;
using VContainer;

namespace Battle
{
    public class BattleStateModel
    {
        public float PlayTime { get; private set; }
        public int FrameCount {  get; private set; }
        public BattleStateType PreviousState { get; private set; }
        public BattleStateType CurrentState { get; private set; }
        public Dictionary<BattleStateType, IStateMachineBase<BattleStateType>> Machines { get; private set; } = new Dictionary<BattleStateType, IStateMachineBase<BattleStateType>>()
        {
            {BattleStateType.Preparation, new InGamePreparationState() },
            {BattleStateType.Start, new InGameStartState() },
            {BattleStateType.Play, new InGamePlayState() },
            {BattleStateType.Pause, new InGamePauseState() },
            {BattleStateType.Result, new InGameResultState() },
            {BattleStateType.Terminate, new InGameTerminateState() },
        };
        public IStateMachineBase<BattleStateType> CurrentMachine => Machines[CurrentState];

        private Action<int> onUpdateFrame;
        private Action<BattleStateType> onChangedCurrentBattleStateType;

        [Inject]
        public BattleStateModel()
        {
            PlayTime = 0.0f;
            FrameCount = 0;
            PreviousState = BattleStateType.None;
            CurrentState = BattleStateType.None;
            Debug.Log("init BattleStateModel");
        }

        public void ChangeState(BattleStateType state)
        {
            PreviousState = CurrentState;
            CurrentState = state;
            onChangedCurrentBattleStateType?.Invoke(CurrentState);
        }

        public void SetFinishEvent(Action<BattleStateType> onFinishEvent)
        {
            foreach(var machine in  Machines.Values)
            {
                machine.SetFinishEvent(onFinishEvent);
            }
        }

        public void Playing()
        {
            PlayTime += Time.deltaTime;
            onUpdateFrame?.Invoke(FrameCount++);
        }

        public void AddUpdateFrame(Action<int> onEvent)
        {
            onUpdateFrame += onEvent;
        }

        public void RemoveUpdateFrame(Action<int> onEvent)
        {
            onUpdateFrame -= onEvent;
        }

        public void AddChangedCurrentBattleStateType(Action<BattleStateType> onEvent)
        {
            onChangedCurrentBattleStateType += onEvent;
        }

        public void RemoveChangedCurrentBattleStateType(Action<BattleStateType> onEvent)
        {
            onChangedCurrentBattleStateType -= onEvent;
        }

    }
}