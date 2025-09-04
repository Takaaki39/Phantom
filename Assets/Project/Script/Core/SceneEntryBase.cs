using Cysharp.Threading.Tasks;
using System.Threading;
using VContainer.Unity;

namespace Core
{
    public class SceneEntryBase : IInitializable, ITickable
    {
        protected CancellationTokenSource _cancellationTokenSource;

        public virtual void Initialize()
        {
            InitializeAsync(_cancellationTokenSource.Token).Forget();
        }

        private async UniTask InitializeAsync(CancellationToken token)
        {
            if (GameSceneManager.IsFirstScene)
            {
                // 最初のシーンだった場合の初期化処理
                await InitializeIfFirstSceneAsync(token);
            }

            // 各シーンの初期化処理
            await OnInitializeAsync(token);

        }

        protected virtual UniTask InitializeIfFirstSceneAsync(CancellationToken token)
        {
            GameSystemManager.CreateInstanceIfNeed();
            return UniTask.CompletedTask;
        }

        protected virtual UniTask OnInitializeAsync(CancellationToken token)
        {
            return UniTask.CompletedTask;
        }

        public virtual void Tick() { }
    }
}