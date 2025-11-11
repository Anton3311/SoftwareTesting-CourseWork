namespace DataModel.Entities
{
    public class Word
    {
        public int Id { get; set; }
        public WordGender? Gender { get; set; }
        public PartOfSpeech PartOfSpeech { get; set; }
    }
}
