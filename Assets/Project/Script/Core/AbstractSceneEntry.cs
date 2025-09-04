using Cysharp.Threading.Tasks;
using System.Threading;

namespace Core
{
    public abstract class AbstractSceneEntry : AbstractSceneEntryBase<SceneType>
    {
        protected override UniTask InitializeCommonAsync(CancellationToken token)
        {
            base.InitializeCommonAsync(token);
            //SystemUIManager.Instance.Initialize();
            return UniTask.CompletedTask;
        }

        //protected override async UniTask InitializeIfFirstSceneAsync(CancellationToken token)
        //{
        //}
    }
}