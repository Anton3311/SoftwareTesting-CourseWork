using Dtos.Language;

namespace Dtos.Definition
{
    public class DefinitionOutputDto
    {
        public int Id;
        public int WordId;
        public required LanguageOutputDto Language;
        public required string DefinitionText;
    }
}
