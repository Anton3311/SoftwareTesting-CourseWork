using DataModel.Entities;

namespace DataModel.Repository.Contracts
{
    public interface IDefinitionRepository : IGenericRepository<Definition, int>
    {
        public Task<Definition?> FindDefinitionForWord(Word word, Language language);
    }
}
