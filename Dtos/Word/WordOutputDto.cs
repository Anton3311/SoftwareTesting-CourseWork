using DataModel.Entities;

namespace Dtos.Word
{
    public class WordOutputDto
    {
        public int Id { get; set; }
        public WordGender? Gender { get; set; }
        public PartOfSpeech PartOfSpeech { get; set; }
    }
}
