using Dtos.Language;
using Dtos.Word;

namespace Dtos.Definition
{
    public class DefinitionOutputDto
    {
        public int Id { get; set; }
        public required WordOutputDto Word { get; set; }
        public required LanguageOutputDto Language { get; set; }
        public required string DefinitionText { get; set; }
    }
}
