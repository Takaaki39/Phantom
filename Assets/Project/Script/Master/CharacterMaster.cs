using System.Collections.Generic;
using System.Linq;

namespace Api
{
    public class CharacterMaster
    {
        private Dictionary<int, CharacterDto> _characterMap = new();
        private List<CharacterDto> _charaList = new();

        public CharacterDto Get(int id)
        {
            if(_characterMap.TryGetValue(id, out CharacterDto character))
            {
                UnityEngine.Debug.LogError($"Not Found CharacterMaster {id}");
            }
            return character;
        }

        public List<CharacterDto> GetAll()
        {
            return _charaList;
        }

        public void SetData(List<CharacterDto> list)
        {
            _charaList = list;
            _characterMap = list.ToDictionary(item => item.Id);
        }
    }
}