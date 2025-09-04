using VContainer;

namespace Battle
{
    public class BattleEnvironmentModel
    {
        public int StateMasterId { get; private set; }

        [Inject]
        public BattleEnvironmentModel()
        {
            //UnityEngine.Debug.Log("init BattleEnvironmentModel");
        }


    }
}