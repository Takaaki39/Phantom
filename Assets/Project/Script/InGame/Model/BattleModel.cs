using VContainer;

namespace Battle
{
    public class BattleModel
    {
        private BattleSituationModel _battleSituationModel;
        private BattleEnvironmentModel _battleEnvironmentModel;
        private BattleStateModel _battleStateModel;
        private BattlePlayingStateModel _battlePlayingStateModel;

        public BattleSituationModel BattleSituationModel => _battleSituationModel;
        public BattleStateModel BattleStateModel => _battleStateModel;
        public BattlePlayingStateModel BattlePlayingStateModel => _battlePlayingStateModel;


        [Inject]
        public BattleModel(
            BattleSituationModel battleSituationModel, 
            BattleEnvironmentModel battleEnvironmentModel, 
            BattleStateModel battleStateModel, 
            BattlePlayingStateModel battlePlayingStateModel
            )
        {
            _battleSituationModel = battleSituationModel;
            _battleEnvironmentModel = battleEnvironmentModel;
            _battleStateModel = battleStateModel;
            _battlePlayingStateModel = battlePlayingStateModel;
            //UnityEngine.Debug.Log("init BattleModel");
        }

    }
}