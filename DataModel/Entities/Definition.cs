namespace DataModel.Entities
{
    public class Definition
    {
        public int Id { get; set; }

        public int WordId { get; set; }
        public required Word Word { get; set; }

        public int LanguageId { get; set; }
        public required Language Language { get; set; }

        public required string DefinitionText { get; set; }
    }
}
