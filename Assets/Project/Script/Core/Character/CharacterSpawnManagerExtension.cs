using UnityEditor;
using UnityEngine;

namespace Battle
{
    [CustomEditor(typeof(CharacterSpawnManager))]//拡張するクラスを指定
    public class CharacterSpawnManagerExtension : Editor
    {
        private string _serchTag = "CharacterSpawn";

        public override void OnInspectorGUI()
        {
            //元のInspector部分を表示
            base.OnInspectorGUI();

            //targetを変換して対象を取得
            CharacterSpawnManager characterSpawnManager = target as CharacterSpawnManager;

            //PublicMethodを実行する用のボタン
            if (GUILayout.Button("Spawn Object 回収"))
            {
                characterSpawnManager.EditorCollectionSpawnObject(_serchTag);
            }

        }
    }
}