using VContainer;
using VContainer.Unity;
using UnityEngine;
using Api;

namespace Battle
{
    public class InGameLifetimeScope : LifetimeScope
    {
        [SerializeField]
        private BattleSceneEntry _sceneEntry;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<BattleSituationModel>(Lifetime.Singleton);
            builder.Register<BattleEnvironmentModel>(Lifetime.Singleton);
            builder.Register<BattleModel>(Lifetime.Singleton);
            builder.Register<BattleStateModel>(Lifetime.Singleton);
            builder.Register<GameMaster>(Lifetime.Singleton);
            builder.Register<BattleState>(Lifetime.Singleton);
            builder.Register<BattlePlayingState>(Lifetime.Singleton);
            builder.Register<BattlePlayingStateModel>(Lifetime.Singleton);
            builder.Register<PlayerCharacter>(Lifetime.Singleton);

            //builder.RegisterComponent<BattleSceneEntry>(_sceneEntry);
            //builder.RegisterComponentInHierarchy<BattleSceneEntry>();
            //builder.RegisterInstance(_sceneEntry);
            builder.RegisterEntryPoint<BattleSceneEntry>();
        }
    }
}