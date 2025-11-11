using DataModel.Entities;
using DataModel.Repository.Contracts;
using Microsoft.EntityFrameworkCore;

namespace DataModel.Repository
{
    public class LanguageRepository : GenericRepository<Language, int>, ILanguageRepository
    {
        public LanguageRepository(DataModelContext context) : base(context)
        {
        }

        public Task<Language?> FindByCodeAsync(string code)
        {
            return _context.Set<Language>().Where(l => l.LanguageCode == code).FirstOrDefaultAsync();
        }
    }
}
