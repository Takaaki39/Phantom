
namespace Api
{
    public class CharacterDto
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        public int HP {  get; private set; }
        public int MP {  get; private set; }
        public int Defense {  get; private set; }
        public int Attack { get; private set;}
        public int Agirity {  get; private set; }
        public int Jump {  get; private set; }

        public CharacterDto(int id, string name, string description, int hP, int mP, int defense, int attack, int agirity, int jump)
        {
            Id = id;
            Name = name;
            Description = description;
            HP = hP;
            MP = mP;
            Defense = defense;
            Attack = attack;
            Agirity = agirity;
            Jump = jump;
        }
    }
}