using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Core
{
    public enum SceneType
    {
        Title,
        SelectStage,
        InGame
    };

    public class GameSceneManager// : MonoBehaviourSingleton<GameSceneManager>
    {
        public static bool IsInitialized { get; private set; }
        public static SceneType CurrentScene { get; private set; }
        public static SceneType PrevScene { get; private set; }
        public static bool IsFirstScene => PrevScene.Equals(default(SceneType));

        public static Func<CancellationToken, UniTask> onBeforeCallChangeScene;
        public static Func<CancellationToken, UniTask> onAfterCallChangeScene;
        public static Action onChangedScene;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        protected static void RuntimeInitializeOnloadSubsystemRegistration()
        {
            IsInitialized = false;
            CurrentScene = default;
            PrevScene = default;
            onBeforeCallChangeScene = null;
            onAfterCallChangeScene = null;
            onChangedScene = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void RuntimeInitializeOnLoadBeforeSceneLoad()
        {
            IsInitialized = true;
            // 初期状態でロードされているシーンをセット
            CurrentScene = Scene2ActiveScene(SceneManager.GetSceneAt(0));
        }

        static SceneType Scene2ActiveScene(UnityEngine.SceneManagement.Scene scene)
        {
            SceneType type = (SceneType)Enum.Parse(typeof(SceneType), scene.name);
            return type;
        }

        public static async UniTask ChangeSceneAsync(SceneType nextSceneType, CancellationToken token)
        {
            await onBeforeCallChangeScene.Invoke(token);
            SceneManager.LoadScene((int)nextSceneType);
            PrevScene = CurrentScene;
            CurrentScene = nextSceneType;
            await onAfterCallChangeScene.Invoke(token);
            onChangedScene?.Invoke();
        }

    }
}