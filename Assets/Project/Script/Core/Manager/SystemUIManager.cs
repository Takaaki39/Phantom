using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.UI;

namespace Core
{
    public class SystemUIManager : MonoBehaviourSingleton<SystemUIManager>
    {
        [SerializeField]
        private Image _fadeUI;

        public void Initialize()
        {
            GameSceneManager.onBeforeCallChangeScene += (ct) =>
            {
                Blocking(true);
                return Fade(false, ct);
            };
            GameSceneManager.onAfterCallChangeScene += (ct) =>
            {
                return Fade(true, ct);
            };
            GameSceneManager.onChangedScene += () =>
            {
                Blocking(false);
            };

            _fadeUI.gameObject.SetActive(false);

        }

        public UniTask Fade(bool isIn, CancellationToken ct)
        {
            float endValue = isIn == false ? 1f : 0f;
            return _fadeUI.DOFade(endValue, 0.5f).ToUniTask(cancellationToken: ct);
        }

        public void Blocking(bool isActive)
        {
            _fadeUI.gameObject.SetActive(isActive);
        }
    }
}