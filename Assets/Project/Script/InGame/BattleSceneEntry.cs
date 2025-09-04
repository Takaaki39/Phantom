using Core;
using Cysharp.Threading.Tasks;
using System.Threading;
using VContainer;

namespace Battle
{
    public class BattleSceneEntry : SceneEntryBase
    {
        private BattleState _battleState;

        [Inject]
        public BattleSceneEntry(BattleState battleState)
        {
            _cancellationTokenSource = new CancellationTokenSource();
            _battleState = battleState;
        }

        protected override async UniTask OnInitializeAsync(CancellationToken token)
        {
            UIRefarence.Instance.Initialize();
            await UniTask.WaitUntil(() => { return _battleState != null; });
            _battleState.Initialize();
            //return UniTask.WaitForSeconds(1000);
        }

        public override void Tick()
        {
            _battleState.Tick();
        }
    }
}