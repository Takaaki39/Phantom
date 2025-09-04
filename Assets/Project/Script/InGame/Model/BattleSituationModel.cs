using Api;
using System;
using System.Collections.Generic;
using VContainer;

namespace Battle
{
    public class BattleSituationModel
    {

        public float GameSpeed { get; private set; }
        public bool IsPlayerInputEnable {  get; private set; }
        public int PlayerCharacterId { get; private set; }

        public List<CharacterModel> CharacterModels { get; private set; } = new();

        public CharacterBase PlayerCharacter { get; private set; }
        public List<CharacterBase> EnemyList { get; private set; }

        public Action<bool> OnChangeInputEnable;
        public Action<float> OnChangeGameSpeed;

        [Inject]
        public BattleSituationModel(GameMaster gameMaster)
        {
            PlayerCharacterId = 1;
            GameSpeed = 1.0f;
            IsPlayerInputEnable = false;
            var charaList = gameMaster.CharacterMaster.GetAll();
            foreach (CharacterDto chara in charaList)
            {
                if (chara.Id == PlayerCharacterId)
                {
                    CharacterModels.Add(new CharacterModel(chara));
                }
            }
            //UnityEngine.Debug.Log("init BattleSituationModel");
        }

        public void SetPlayerCharacter(CharacterBase player)
        {
            PlayerCharacter = player;
        }

        public void SetEnemyCharacter(List<CharacterBase> enemyList)
        {
            EnemyList = enemyList;
        }

        public void ChangeInputEnable(bool enable)
        {
            IsPlayerInputEnable = enable;
            OnChangeInputEnable?.Invoke(IsPlayerInputEnable);
        }

        public void AddOnChangeInputEnable(Action<bool> onChangeInputEnable)
        {
            OnChangeInputEnable += onChangeInputEnable;
        }

        public void RemoveOnChangeInputEnable(Action<bool> onChangeInputEnable)
        {
            OnChangeInputEnable -= onChangeInputEnable;
        }

        public void ChangeGameSpeed(float speed)
        {
            GameSpeed = speed;
            OnChangeGameSpeed?.Invoke(GameSpeed);
        }

        public void AddOnChangeGameSpeed(Action<float> onChangeGameSpeed)
        {
            OnChangeGameSpeed += onChangeGameSpeed;
        }

        public void RemoveOnChangeGameSpeed(Action<float> onChangeGameSpeed)
        {
            OnChangeGameSpeed -= onChangeGameSpeed;
        }
    }
}