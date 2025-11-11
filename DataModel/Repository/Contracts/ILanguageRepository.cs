using DataModel.Entities;

namespace DataModel.Repository.Contracts
{
    public interface ILanguageRepository : IGenericRepository<Language, int>
    {
        Task<Language?> FindByCodeAsync(string code);
    }
}
