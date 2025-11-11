using DataModel.Entities;

namespace DataModel.Repository.Contracts
{
    public interface ITranslationRepository : IGenericRepository<Translation, int>
    {
        Task<Translation?> FindTranslationByTranslatedWordAndLanguage(Language language, string word);
        Task<Translation?> FindTranslationByWordAndLanguage(Language language, Word word);
    }
}
