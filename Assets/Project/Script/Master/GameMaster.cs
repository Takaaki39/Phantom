using Core;
using System.Collections.Generic;
using VContainer;

namespace Api
{
    public class GameMaster
    {
        public CharacterMaster CharacterMaster { get; private set; }

        [Inject]
        public GameMaster()
        {
            CharacterMaster = new CharacterMaster();
            CharacterMaster.SetData(new List<CharacterDto>()
            {
                new CharacterDto(1, "PlayerCharacter", "", 100, 100, 100, 100, 10, 300)
            });
            //UnityEngine.Debug.Log("init GameMaster");
        }
    }
}