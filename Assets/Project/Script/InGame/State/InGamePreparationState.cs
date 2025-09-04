using System.Collections;
using System.Collections.Generic;
using Core;
using System;
using Cysharp.Threading.Tasks;
using Unity.VisualScripting;
using Cysharp.Threading.Tasks.Linq;

namespace Battle
{
    public class InGamePreparationState : IStateMachineBase<BattleStateType>
    {
        private Action<BattleStateType> onFinish = null;

        public void Initialize(BattleModel battleModel)
        {
            var situationModel = battleModel.BattleSituationModel;
            var stateModel = battleModel.BattleStateModel;

            wait(situationModel, stateModel).Forget();
        }

        private async UniTask wait(BattleSituationModel situationModel, BattleStateModel stateModel)
        {
            await CreateCharacter(situationModel, stateModel);
            await UniTask.Delay(1000);

            BattleStateType nextState = BattleStateType.Start;
            onFinish?.Invoke(nextState);
        }

        private async UniTask CreateCharacter(BattleSituationModel situationModel, BattleStateModel stateModel)
        {
            var spawn = CharacterSpawnManager.Instance.GetPlayerSpawn();
            var characterModels = situationModel.CharacterModels;
            foreach(var characterModel in characterModels)
            {
                var player = await spawn.Create(situationModel, stateModel, characterModel);
                situationModel.SetPlayerCharacter(player);
            }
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