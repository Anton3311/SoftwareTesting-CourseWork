using DataModel.Entities;
using DataModel.Repository.Contracts;
using System.Globalization;

namespace DataModel.Services
{
    public class LanguageService
    {
        private ILanguageRepository _languageRepository;

        public LanguageService(ILanguageRepository languageRepository)
        {
            _languageRepository = languageRepository;
        }

        public async Task<Language> CreateLanguage(string langCode)
        {
            try
            {
                CultureInfo.GetCultureInfo(langCode);
            }
            catch (CultureNotFoundException e)
            {
                throw new ArgumentException("Invalid language code", nameof(langCode));
            }

            Language language = new Language { LanguageCode = langCode };
            await _languageRepository.AddAsync(language);
            return language;
        }
    }
}
