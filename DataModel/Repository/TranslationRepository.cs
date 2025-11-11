using DataModel.Entities;
using DataModel.Repository.Contracts;
using Microsoft.EntityFrameworkCore;

namespace DataModel.Repository
{
    public class TranslationRepository : GenericRepository<Translation, int>, ITranslationRepository
    {
        public TranslationRepository(DataModelContext context) : base(context)
        {
        }

        public Task<Translation?> FindTranslationByTranslatedWordAndLanguage(Language language, string word)
        {
            return _context.Set<Translation>().Include(e => e.Word).Where(e => e.Language == language && e.TranslatedWord == word).FirstOrDefaultAsync();
        }

        public Task<Translation?> FindTranslationByWordAndLanguage(Language language, Word word)
        {
            return _context.Set<Translation>().Include(e => e.Word).Where(e => e.Language == language && e.Word == word).FirstOrDefaultAsync();
        }
    }
}
