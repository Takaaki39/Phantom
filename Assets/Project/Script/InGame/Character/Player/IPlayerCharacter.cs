using Cysharp.Threading.Tasks;

namespace Battle
{
    public interface IPlayerCharacter
    {
        public void Run(int frame);
        public void Jump();
    }
}