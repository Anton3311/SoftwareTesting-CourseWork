using DataModel.Entities;
using DataModel.Repository.Contracts;
using Microsoft.EntityFrameworkCore;

namespace DataModel.Repository
{
    public class DefinitionRepository : GenericRepository<Definition, int>, IDefinitionRepository
    {
        public DefinitionRepository(DataModelContext context) : base(context)
        {
        }

        public Task<Definition?> FindDefinitionForWord(Word word, Language language)
        {
            return _context.Set<Definition>().Where(e => e.Language == language && e.Word == word).FirstOrDefaultAsync();
        }
    }
}
