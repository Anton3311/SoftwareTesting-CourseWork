using DataModel.Entities;
using DataModel.Repository.Contracts;

namespace DataModel.Services
{
    public class LanguageService
    {
        private ILanguageRepository _languageRepository;

        public LanguageService(ILanguageRepository languageRepository)
        {
            _languageRepository = languageRepository;
        }

        public Language CreateLanguage(string langCode)
        {
            throw new NotImplementedException();
        }
    }
}
