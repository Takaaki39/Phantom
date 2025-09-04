using Core;
using UnityEngine;

namespace Battle
{
    public class UIRefarence : MonoBehaviourSingleton<UIRefarence>
    {
        [SerializeField] private GameObject _startUI;
        [SerializeField] private GameObject _resultUI;

        public GameObject StartUI => _startUI;
        public GameObject ResultUI => _resultUI;

        public void Initialize()
        {
            _startUI.gameObject.SetActive(false);
            _resultUI.gameObject.SetActive(false);
        }
    }
}