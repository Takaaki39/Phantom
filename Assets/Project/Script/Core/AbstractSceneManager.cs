using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;
using Core.Utility;

namespace Core
{
    public class AbstractSceneManager<TSceneType> where TSceneType : struct, Enum
    {
        private const float MaxLoadProgress = 0.9f;

        /// <summary>
        /// ロード進捗
        /// </summary>
        public static Action<float> onLoadProgress;

        /// <summary>
        /// 次のシーンロードが成功して切り替える手前で呼ばれるコールバック
        /// </summary>
        public static Action onBeforeChangeScene;

        public static Func<TSceneType, TSceneType, UniTask> onLoadStart;

        public static Func<TSceneType, TSceneType, UniTask> onLoadComplete;

        protected static object _transferParam;

        public static bool IsInitialized { get; private set; }

        /// <summary>
        /// 現在シーン
        /// </summary>
        public static TSceneType CurrentScene { get; private set; }

        /// <summary>
        /// 前のシーン
        /// </summary>
        public static TSceneType PrevScene { get; private set; }

        /// <summary>
        /// 初回シーンフラグ
        /// </summary>
        public static bool IsFirstScene => PrevScene.Equals(default(TSceneType));

        /// <summary>
        /// サブクラスで必ず[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]で呼んでください。
        /// </summary>
        protected static void RuntimeInitializeOnloadSubsystemRegistration()
        {
            onLoadProgress = null;
            onLoadStart = null;
            onLoadComplete = null;
            IsInitialized = false;
            CurrentScene = default;
            PrevScene = default;
            _transferParam = null;
            onBeforeChangeScene = null;
        }

        /// <summary>
        /// RuntimeInitializerから呼ばれます
        /// RuntimeInitializeOnLoadBeforeSceneLoadのタイミングで呼ばれる必要がある
        /// </summary>
        public static void RuntimeInitializeOnLoadBeforeSceneLoad()
        {
            IsInitialized = true;
            // 初期状態でロードされているシーンをセット
            CurrentScene = Scene2ActiveScene(SceneManager.GetSceneAt(0));
        }

        static TSceneType Scene2ActiveScene(UnityEngine.SceneManagement.Scene scene)
        {
            EnumUtility.TryParse<TSceneType>(scene.name, true, out var type);
            return type;
        }

        /// <summary>
        /// 遷移時のデータを取得する
        /// 一度取得すると削除されます
        /// </summary>
        public static T GetParam<T>() where T : class
        {
            var param = _transferParam as T;
            _transferParam = null;
            return param;
        }

        /// <summary>
        /// シーンをロードする
        /// </summary>
        public static async UniTask LoadSceneAsync(
            TSceneType nextSceneType,
            object param = null,
            CancellationToken ct = default
        )
        {
            //Debug.Log(LogHelper.Scene($"{CurrentScene} => {nextSceneType}"));
            _transferParam = null;
            if (onLoadStart != null)
            {
                await onLoadStart.Invoke(CurrentScene, nextSceneType);
            }
            var asyncOp = SceneManager.LoadSceneAsync(nextSceneType.ToString(), LoadSceneMode.Single);
            asyncOp.allowSceneActivation = false;
            while (
                asyncOp.isDone == false
                && Math.Abs(asyncOp.progress - MaxLoadProgress) > 0.1f)
            {
                onLoadProgress?.Invoke(asyncOp.progress);
                await UniTask.DelayFrame(1, cancellationToken: ct);
            }

            onBeforeChangeScene?.Invoke();

            // シーン切り替え
            asyncOp.allowSceneActivation = true;

            // Update SceneType
            PrevScene = CurrentScene;
            CurrentScene = nextSceneType;

            _transferParam = param;
            if (onLoadComplete != null)
            {
                await onLoadComplete.Invoke(PrevScene, CurrentScene);
            }
        }
    }
}