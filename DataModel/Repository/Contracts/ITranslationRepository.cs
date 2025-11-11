using DataModel.Entities;

namespace DataModel.Repository.Contracts
{
    public interface ITranslationRepository : IGenericRepository<Translation, int>
    {
        public Task<Translation?> FindTranslation(Language sourceLanguage, Language destinationLanguage, Word word);
    }
}
