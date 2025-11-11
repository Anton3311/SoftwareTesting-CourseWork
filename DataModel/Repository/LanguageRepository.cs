using DataModel.Entities;
using DataModel.Repository.Contracts;

namespace DataModel.Repository
{
    public class LanguageRepository : GenericRepository<Language, int>, ILanguageRepository
    {
        public LanguageRepository(DataModelContext context) : base(context)
        {
        }
    }
}
