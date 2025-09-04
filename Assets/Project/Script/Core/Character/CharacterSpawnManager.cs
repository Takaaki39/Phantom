using Core;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Battle
{
    public enum SpawnType
    {
        Player,
        Enemy,
        Item,
    }

    public class CharacterSpawnManager : MonoBehaviourSingleton<CharacterSpawnManager>
    {
        [SerializeField] List<CharacterSpawn> _spawns = new List<CharacterSpawn>();

        public CharacterSpawn GetPlayerSpawn()
        {
            return _spawns.Where(spawn => spawn.SpawnType == SpawnType.Player).First();
        }

#if UNITY_EDITOR
        public void EditorCollectionSpawnObject(string serchTag)
        {
            _spawns.Clear();
            var gameObjects = GameObject.FindGameObjectsWithTag(serchTag);

            //受け取ったコレクションのそれぞれの名前を出力
            foreach (var item in gameObjects)
            {
                var component = item.GetComponent<CharacterSpawn>();
                if (component)
                {
                    if (_spawns.Contains(component) == false)
                    {
                        _spawns.Add(component);
                        Debug.Log($"{item.name} - {item.hideFlags}");
                    }
                }
            }
        }
#endif
    }
}