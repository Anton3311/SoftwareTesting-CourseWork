using Dtos.Language;
using Dtos.Word;

namespace Dtos.Translation
{
    public class TranslationOutputDto
    {
        public int Id { get; set; }

        public required WordOutputDto Word { get; set; }
        public required LanguageOutputDto Language { get; set; }
        public required string TranslatedWord { get; set; }
    }
}
