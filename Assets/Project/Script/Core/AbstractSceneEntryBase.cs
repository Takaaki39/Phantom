using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

namespace Core
{
    public abstract class AbstractSceneEntryBase<TSceneType> : MonoBehaviour where TSceneType : struct, Enum
    {
        protected CancellationTokenSource _cts;

        private void Awake()
        {
            _cts = new CancellationTokenSource();
            InitializeAsync(_cts.Token).Forget();
        }

        private async UniTask InitializeAsync(CancellationToken token)
        {
            // 共通初期化処理
            await InitializeCommonAsync(token);

            if(GameSceneManager.IsFirstScene)
            {
                // 最初のシーンだった場合の初期化処理
                await InitializeIfFirstSceneAsync(token);
            }

            // 各シーンの初期化処理
            await OnInitializeAsync(token);

            // 各シーンの処理開始
            await StartSceneAsync(token);

            OnCompleteStartScene();
        }

        /// <summary>
        /// サブクラスで実装する最初のシーンだった場合の初期化処理
        /// </summary>
        protected virtual UniTask InitializeIfFirstSceneAsync(CancellationToken token)
        {
            return UniTask.CompletedTask;
        }

        /// <summary>
        /// サブクラスで実装する共通初期化処理
        /// </summary>
        protected virtual UniTask InitializeCommonAsync(CancellationToken token)
        {
            return UniTask.CompletedTask;
        }

        /// <summary>
        /// サブクラスで初期化処理実装してください
        /// </summary>
        protected virtual UniTask OnInitializeAsync(CancellationToken token)
        {
            return UniTask.CompletedTask;
        }

        /// <summary>
        /// サブクラスで実装する各シーン初期化後の処理開始
        /// </summary>
        protected virtual UniTask StartSceneAsync(CancellationToken token)
        {
            return UniTask.CompletedTask;
        }

        /// <summary>
        /// サブクラスで実装するStartScene終了後処理
        /// </summary>
        protected virtual void OnCompleteStartScene(){}
    }
}