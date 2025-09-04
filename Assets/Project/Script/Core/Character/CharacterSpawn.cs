using Core;
using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Battle
{
    public class CharacterSpawn : MonoBehaviour
    {
        [SerializeField] private SpawnType _spawnType;
        public SpawnType SpawnType => _spawnType;

        public async UniTask<CharacterBase> Create(BattleSituationModel situationModel, BattleStateModel stateModel, CharacterModel characterModel)
        {
            var path = PathResolver.CharacterPath(characterModel.Name);
            var request = ResourceLoader.Load<CharacterBase>(path);
            await request;
            var prefab = request.asset as CharacterBase;
            if (prefab != null)
            {
                var chara = Instantiate(prefab, this.transform);
                chara.Initialize(situationModel, stateModel, characterModel);
                return chara;
            }
            return null;
        }

    }
}