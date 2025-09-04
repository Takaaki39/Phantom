
namespace Core
{
    public static class PathResolver
    {
        private static readonly string CharacterBasePath = "Character";

        public static string CharacterPath(string objName) => $"{CharacterBasePath}/{objName}";

    }
}