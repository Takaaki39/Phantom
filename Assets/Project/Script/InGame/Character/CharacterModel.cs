using Api;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Battle
{
    public class CharacterModel
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public int HP { get; private set; }
        public int MaxHP { get; private set; }
        public int MP { get; private set; }
        public int MaxMP { get; private set; }
        public int Attack { get; private set; }
        public int Defense { get; private set; }
        public int Agirity { get; private set; }
        public int Jump { get; private set; }


        public CharacterModel(CharacterDto data)
        {
            Id = data.Id;
            Name = data.Name;
            HP = data.HP;
            MaxHP = data.HP;
            MP = data.MP;
            MaxMP = data.MP;
            Attack = data.Attack;
            Defense = data.Defense;
            Agirity = data.Agirity;
            Jump = data.Jump;
        }
    }
}