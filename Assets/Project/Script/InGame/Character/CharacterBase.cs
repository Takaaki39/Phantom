using System.Threading;
using UnityEngine;

namespace Battle
{
    public abstract class CharacterBase : MonoBehaviour
    {
        [SerializeField]
        protected CharacterAnimationBase _characterAnimationBase;

        protected CancellationTokenSource _cancellationTokenSource;

        public abstract void Initialize(BattleSituationModel situationModel, BattleStateModel stateModel, CharacterModel characterModel);

    }
}