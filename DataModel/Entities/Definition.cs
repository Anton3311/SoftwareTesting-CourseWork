namespace DataModel.Entities
{
    public class Definition
    {
        public int Id;
        public required Word Word;
        public required Language Language;
        public required string DefinitionText;
    }
}
