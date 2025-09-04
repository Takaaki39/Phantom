using UnityEngine;

namespace Core
{
    public class GameSystemManager : MonoBehaviourSingleton<GameSystemManager>
    {
        private static bool _isCreateInstance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        protected static void RuntimeInitializeOnloadSubsystemRegistration()
        {
            _isCreateInstance = false;
        }

        public static void CreateInstanceIfNeed()
        {
            if (_isCreateInstance)
            {
                return;
            }
            _isCreateInstance = true;
            var instance = Instantiate(Resources.Load<GameSystemManager>("Core/GameSystem"));
            instance.Initialize();
            Debug.Log("GameSystem Created.");
        }

        public void Initialize()
        {
            DontDestroyOnLoad(gameObject);
            SystemUIManager.Instance.Initialize();
        }

    }
}