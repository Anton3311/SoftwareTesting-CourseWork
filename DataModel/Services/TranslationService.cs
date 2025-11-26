using DataModel.Entities;
using DataModel.Repository.Contracts;
using DataModel.Services.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModel.Services
{
    public class TranslationService
    {
        private readonly ILanguageRepository _languageRepository;
        private readonly IWordRepository _wordRepository;
        private readonly ITranslationRepository _translationRepository;

        public TranslationService(ILanguageRepository languageRepository,
            IWordRepository wordRepository,
            ITranslationRepository translationRepository)
        {
            _languageRepository = languageRepository;
            _wordRepository = wordRepository;
            _translationRepository = translationRepository;
        }

        public static string CleanTranslatedWord(string word)
        {
            return word.Trim().ToLower();
        }

        public static bool VerifyTranslatedWordFormat(string word)
        {
            foreach (char c in word)
            {
                if (!char.IsLetter(c) && c != '-' && c != '\'')
                {
                    return false;
                }
            }

            return true;
        }

        public async Task<Translation> CreateTranslation(Language language, Word word, string translatedWord)
        {
            string cleanedTranslatedWord = CleanTranslatedWord(translatedWord);
            if (cleanedTranslatedWord.Length == 0)
            {
                throw new ArgumentException("Translated word turned out to be an empty string after removing whitespace", nameof(translatedWord));
            }

            if (!VerifyTranslatedWordFormat(cleanedTranslatedWord))
            {
                throw new ArgumentException("Translated word doesn't match the format. Only letters, - and ' are allowed.", nameof(translatedWord));
            }

            Translation? existingTranslation = await _translationRepository.FindTranslationByWordAndLanguage(language, word);
            if (existingTranslation != null)
            {
                throw new EntityAlreadyExistsException("Translation already exists");
            }

            Translation translation = new Translation
            {
                Language = language,
                Word = word,
                TranslatedWord = translatedWord,
            };

            await _translationRepository.AddAsync(translation);
            return translation;
        }

        public async Task<Translation> TranslateWord(Language sourceLanguage, Language destinationLanguage, string word)
        {
            string cleanedWord = CleanTranslatedWord(word);
            Translation? translation = await _translationRepository.FindTranslationByTranslatedWordAndLanguage(sourceLanguage, cleanedWord);
            if (translation == null)
            {
                throw new EntityNotFoundException("Word not found");
            }

            Translation? finalTranslation = await _translationRepository.FindTranslationByWordAndLanguage(destinationLanguage, translation.Word);
            if (finalTranslation == null)
            {
                throw new EntityNotFoundException("Translation not found");
            }

            return finalTranslation;
        }

        public async Task UpdateTranslation(Translation translation, string translatedWord)
        {
            string cleanedTranslatedWord = CleanTranslatedWord(translatedWord);
            translation.TranslatedWord = cleanedTranslatedWord;
            
            await _translationRepository.UpdateAsync(translation);
        }
    }
}
