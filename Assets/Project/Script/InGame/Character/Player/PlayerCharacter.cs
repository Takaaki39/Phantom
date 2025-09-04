using Cysharp.Threading.Tasks;
using UnityEngine;
using System.Threading;
using System;

namespace Battle
{
    public enum CharacterStateType
    {
        Idle,
        Run,
        JumpUp,
        JumpDown,
        Dead,
    }

    public class PlayerCharacter : CharacterBase, IPlayerCharacter
    {
        [SerializeField]
        private Rigidbody2D _rigidbody2D;

        [SerializeField]
        private LayerMask _groundLayer;

        private CharacterStateType _currentState;
        private CharacterModel _characterModel;
        private bool _isGround;

        private Action onGoal;
        private Action onPause;
        private Action onDestroy;

        public void AddOnGoal(Action onEvent)
        {
            onGoal += onEvent;
        }

        public void RemoveOnGoal(Action onEvent)
        {
            onGoal -= onEvent;
        }

        public void AddOnPause(Action onEvent)
        {
            onPause += onEvent;
        }

        public void RemoveOnPause(Action onEvent)
        {
            onPause -= onEvent;
        }

        private void FixedUpdate()
        {
            _isGround = false;

            Vector2 groundPos = new Vector2(transform.position.x, transform.position.y);
            Vector2 groundArea = new Vector2(0.5f, 0.5f);

            DebugDrawSquare(groundPos, groundArea);

            _isGround = Physics2D.OverlapArea(
                groundPos + groundArea,
                groundPos - groundArea,
                _groundLayer);
        }

        private void DebugDrawSquare(Vector2 position, Vector2 area)
        {
            var rightUp = position + area;
            var rightDown = position + new Vector2(area.x, -area.y);
            var leftUp = position + new Vector2(-area.x, area.y);
            var leftDown = position + new Vector2(-area.x, -area.y);
            Debug.DrawLine(rightUp, rightDown, Color.red);
            Debug.DrawLine(rightUp, leftUp, Color.red);
            Debug.DrawLine(leftDown, leftUp, Color.red);
            Debug.DrawLine(leftDown, rightDown, Color.red);
        }


        public override void Initialize(BattleSituationModel situationModel, BattleStateModel stateModel, CharacterModel characterModel)
        {
            _cancellationTokenSource = new CancellationTokenSource();
            _characterModel = characterModel;

            Action<BattleStateType> changeState = (state) => 
            {
                switch(state)
                {
                    case BattleStateType.Play:
                        ChangeState(CharacterStateType.Run);
                        break;
                    case BattleStateType.Result:
                        ChangeState(CharacterStateType.Idle);
                        break;
                    default:
                        ChangeState(CharacterStateType.Idle);
                        break;
                }
            };

            stateModel.AddChangedCurrentBattleStateType(changeState);
            stateModel.AddUpdateFrame(UpdateState);
            InputDispacher.Instance.AddOnMouseDown(Jump);

            onDestroy += () =>
            {
                stateModel.RemoveChangedCurrentBattleStateType(changeState);
                stateModel.RemoveUpdateFrame(UpdateState);
            };

            ChangeState(CharacterStateType.Idle);
            Debug.Log("Created Player");
        }

        private void ChangeState(CharacterStateType state)
        {
            _currentState = state;
            EntryState();
        }

        private void EntryState()
        {
            switch (_currentState)
            {
                case CharacterStateType.Idle:
                    _characterAnimationBase.ChangeAnimation(CharacterAnimationType.Idle);
                    break;
                case CharacterStateType.Run:
                    _characterAnimationBase.ChangeAnimation(CharacterAnimationType.Run);
                    break;
                case CharacterStateType.JumpUp:
                    _characterAnimationBase.ChangeAnimation(CharacterAnimationType.JumpUp);
                    break;
                case CharacterStateType.JumpDown:
                    _characterAnimationBase.ChangeAnimation(CharacterAnimationType.JumpDown);
                    break;
                case CharacterStateType.Dead:
                    break;
            }
        }

        private void UpdateState(int frame)
        {
            switch (_currentState)
            {
                case CharacterStateType.Idle:
                    break;
                case CharacterStateType.Run:
                    Run(frame);
                    break;
                case CharacterStateType.JumpUp:
                case CharacterStateType.JumpDown:
                    Run(frame);
                    break;
                case CharacterStateType.Dead:
                    break;
            }
            BattleCameraManager.Instance.SetCameraPosition(transform);
        }

        public void Run(int frame)
        {
            var speed = Vector2.right * _characterModel.Agirity;
            _rigidbody2D.AddForce(speed, ForceMode2D.Force);

            float velocityX = _rigidbody2D.velocity.x;
            float velocityY = _rigidbody2D.velocity.y;

            if(velocityX > 5.0f)
            {
                _rigidbody2D.velocity = new Vector2(5.0f, velocityY);
            }
            else if(velocityX < -5.0f)
            {
                _rigidbody2D.velocity = new Vector2(-5.0f, velocityY);
            }

        }

        public void Jump()
        {
            if (_currentState == CharacterStateType.JumpUp || _currentState == CharacterStateType.JumpDown)
            {
                return;
            }
            JumpAsync().Forget();
        }

        private async UniTask JumpAsync()
        {
            ChangeState(CharacterStateType.JumpUp);
            var jump = Vector2.up * _characterModel.Jump;
            _rigidbody2D.AddForce(jump);

            await UniTask.WaitUntil(() => _rigidbody2D.velocity.y < 0.0f);

            ChangeState(CharacterStateType.JumpDown);
            await UniTask.WaitUntil(() => _isGround);

            ChangeState(CharacterStateType.Run);
            Debug.Log("jump");
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            var goal = collision.GetComponent<GoalController>();
            if (goal == null)
            {
                return;
            }

            onGoal?.Invoke();
            ChangeState(CharacterStateType.Idle);
            Debug.Log($"trigger : {collision.gameObject.transform.parent.name}");
        }

        public void OnDestroy()
        {
            onDestroy?.Invoke();
        }
    }
}