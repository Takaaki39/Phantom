using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Battle
{
    public enum CharacterAnimationType
    {
        Idle,
        Run,
        JumpUp,
        JumpDown,
        Dead,
    }

    public class CharacterAnimationBase : MonoBehaviour
    {
        [SerializeField]
        private Animator _animator;

        private CharacterAnimationType _currentAnimationType;

        public void ChangeAnimation(CharacterAnimationType type)
        {
            _currentAnimationType = type;
            _animator.Play(type.ToString());
        }

    }
}