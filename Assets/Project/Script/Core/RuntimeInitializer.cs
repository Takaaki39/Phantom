using UnityEngine;

namespace Core
{
    public static class RuntimeInitializer
    {
        /// <summary>
        /// シーンロード前の初期化処理
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void RuntimeInitializeLoadBeforeSceneLoad()
        {
            Debug.Log($"==== {typeof(RuntimeInitializer)}.{nameof(RuntimeInitializeLoadBeforeSceneLoad)} ====");
            // 起動シーンの書き込み
            //AbstractSceneManager<ActiveSceneType>.RuntimeInitializeOnLoadBeforeSceneLoad();
        }
    }
}