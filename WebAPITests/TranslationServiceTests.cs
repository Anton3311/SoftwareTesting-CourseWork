using DataModel.Repository.Contracts;
using DataModel.Entities;
using Moq;
using DataModel.Services;
using DataModel.Services.Exceptions;

namespace WebAPITests
{
    public class TranslationServiceTests
    {
        private ILanguageRepository _languageRepository;
        private IWordRepository _wordRepository;
        private ITranslationRepository _translationRepository;

        private TranslationService _translationService;

        private void SetupDefaultTranslationService()
        {
            Mock<ILanguageRepository> languageRepository = new();
            Mock<IWordRepository> wordRepository = new();
            Mock<ITranslationRepository> translationRepository = new();

            Language languageA = new Language { Id = 0, LanguageCode = "a" };
            Language languageB = new Language { Id = 1, LanguageCode = "b" };
            Language languageC = new Language { Id = 2, LanguageCode = "c" };

            languageRepository.Setup(r => r.FindAsync(0)).ReturnsAsync(languageA);
            languageRepository.Setup(r => r.FindAsync(1)).ReturnsAsync(languageB);
            languageRepository.Setup(r => r.FindAsync(2)).ReturnsAsync(languageC);

            Word word = new Word { Id = 0, PartOfSpeech = PartOfSpeech.Noun };
            Word word2 = new Word { Id = 1, PartOfSpeech = PartOfSpeech.Noun };

            Translation translationA = new Translation { Id = 0, Language = languageA, TranslatedWord = "a", Word = word, };
            Translation translationB = new Translation { Id = 1, Language = languageB, TranslatedWord = "b", Word = word, };
            Translation translationC = new Translation { Id = 2, Language = languageC, TranslatedWord = "c", Word = word2, };

            wordRepository.Setup(r => r.FindAsync(0)).ReturnsAsync(word);

            translationRepository.Setup(r => r.FindAsync(0)).ReturnsAsync(translationA);
            translationRepository.Setup(r => r.FindAsync(1)).ReturnsAsync(translationB);

            translationRepository.Setup(r => r.FindTranslationByTranslatedWordAndLanguage(languageA, "a")).ReturnsAsync(translationA);
            translationRepository.Setup(r => r.FindTranslationByTranslatedWordAndLanguage(languageB, "b")).ReturnsAsync(translationB);
            translationRepository.Setup(r => r.FindTranslationByTranslatedWordAndLanguage(languageC, "c")).ReturnsAsync(translationC);

            translationRepository.Setup(r => r.FindTranslationByWordAndLanguage(languageA, word)).ReturnsAsync(translationA);
            translationRepository.Setup(r => r.FindTranslationByWordAndLanguage(languageB, word)).ReturnsAsync(translationB);
            translationRepository.Setup(r => r.FindTranslationByWordAndLanguage(languageC, word2)).ReturnsAsync(translationC);

            _languageRepository = languageRepository.Object;
            _wordRepository = wordRepository.Object;
            _translationRepository = translationRepository.Object;

            _translationService = new(languageRepository.Object, wordRepository.Object, translationRepository.Object);
        }

        [Fact]
        public async Task TestTranslationOfKnownWord()
        {
            // Arrange

            SetupDefaultTranslationService();

            Language languageA = (await _languageRepository.FindAsync(0))!;
            Language languageB = (await _languageRepository.FindAsync(1))!;

            Translation translationB = (await _translationRepository.FindAsync(1))!;

            // Act

            Translation translationResult = await _translationService.TranslateWord(languageA, languageB, "a");

            // Assert

            Assert.Equal(translationB, translationResult);
        }

        /// <summary>
        /// Tests that when trying to translate an unknown word an EntityNotFoundException is thrown.
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task TestTranslationOfUnknownWord()
        {
            // Arrange

            SetupDefaultTranslationService();

            Language languageA = (await _languageRepository.FindAsync(0))!;
            Language languageB = (await _languageRepository.FindAsync(1))!;

            Translation translationB = (await _translationRepository.FindAsync(1))!;
            
            // Act

            Func<Task> action = async () => await _translationService.TranslateWord(languageA, languageB, "c");

            // Assert

            await Assert.ThrowsAsync<EntityNotFoundException>(action);
        }

        /// <summary>
        /// Tests that when there is no translation a for given word and language, the service throws `EntityNotFoundException`
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task TestTranslationOfUntranslatedWord()
        {
            // Arrange

            SetupDefaultTranslationService();

            Language languageA = (await _languageRepository.FindAsync(0))!;
            Language languageB = (await _languageRepository.FindAsync(1))!;
            Language languageC = (await _languageRepository.FindAsync(2))!;

            // Act

            Func<Task> action = async () => await _translationService.TranslateWord(languageC, languageB, "c");

            // Assert

            await Assert.ThrowsAsync<EntityNotFoundException>(action);
        }

        /// <summary>
        /// Tests that the translation to a different language and then back to the original doesn't change the word.
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task TestBackAndForthTranslation()
        {
            SetupDefaultTranslationService();

            Language languageA = (await _languageRepository.FindAsync(0))!;
            Language languageB = (await _languageRepository.FindAsync(1))!;

            string wordToTranslate = "a";

            // Act

            Translation translation = await _translationService.TranslateWord(languageA, languageB, wordToTranslate);
            Translation finalTranslation = await _translationService.TranslateWord(languageB, languageA, translation.TranslatedWord);

            // Assert

            Assert.Equal(wordToTranslate, finalTranslation.TranslatedWord);
        }
    }
}