using Core;
using UnityEngine;
using UnityEngine.PlayerLoop;

namespace Battle
{
    public class BattleCameraManager : MonoBehaviourSingleton<BattleCameraManager>
    {
        [SerializeField]
        private Camera _camera;

        public void SetCameraPosition(Transform target)
        {
            var position = _camera.transform.localPosition;
            position.x = target.position.x;
            _camera.transform.position = position;
        }
    }
}