using DataModel.Repository.Contracts;
using DataModel.Entities;
using Moq;
using DataModel.Services;
using DataModel.Services.Exceptions;

namespace WebAPITests
{
    public class TranslationServiceTests
    {
        private Mock<ILanguageRepository> _languageRepository = new();
        private Mock<IWordRepository> _wordRepository = new();
        private Mock<ITranslationRepository> _translationRepository = new();

        private TranslationService _translationService;

        private void SetupDefaultTranslationService()
        {
            Language languageA = new Language { Id = 0, LanguageCode = "a" };
            Language languageB = new Language { Id = 1, LanguageCode = "b" };
            Language languageC = new Language { Id = 2, LanguageCode = "c" };

            _languageRepository.Setup(r => r.FindAsync(0)).ReturnsAsync(languageA);
            _languageRepository.Setup(r => r.FindAsync(1)).ReturnsAsync(languageB);
            _languageRepository.Setup(r => r.FindAsync(2)).ReturnsAsync(languageC);

            Word word = new Word { Id = 0, PartOfSpeech = PartOfSpeech.Noun };
            Word word2 = new Word { Id = 1, PartOfSpeech = PartOfSpeech.Noun };

            Translation translationA = new Translation { Id = 0, Language = languageA, TranslatedWord = "a", Word = word, };
            Translation translationB = new Translation { Id = 1, Language = languageB, TranslatedWord = "b", Word = word, };
            Translation translationC = new Translation { Id = 2, Language = languageC, TranslatedWord = "c", Word = word2, };

            _wordRepository.Setup(r => r.FindAsync(0)).ReturnsAsync(word);

            _translationRepository.Setup(r => r.FindAsync(0)).ReturnsAsync(translationA);
            _translationRepository.Setup(r => r.FindAsync(1)).ReturnsAsync(translationB);

            _translationRepository.Setup(r => r.FindTranslationByTranslatedWordAndLanguage(languageA, "a")).ReturnsAsync(translationA);
            _translationRepository.Setup(r => r.FindTranslationByTranslatedWordAndLanguage(languageB, "b")).ReturnsAsync(translationB);
            _translationRepository.Setup(r => r.FindTranslationByTranslatedWordAndLanguage(languageC, "c")).ReturnsAsync(translationC);

            _translationRepository.Setup(r => r.FindTranslationByWordAndLanguage(languageA, word)).ReturnsAsync(translationA);
            _translationRepository.Setup(r => r.FindTranslationByWordAndLanguage(languageB, word)).ReturnsAsync(translationB);
            _translationRepository.Setup(r => r.FindTranslationByWordAndLanguage(languageC, word2)).ReturnsAsync(translationC);

            _translationService = new(_languageRepository.Object, _wordRepository.Object, _translationRepository.Object);
        }

        [Fact]
        public async Task TestTranslationOfKnownWord()
        {
            // Arrange

            SetupDefaultTranslationService();

            Language languageA = (await _languageRepository.Object.FindAsync(0))!;
            Language languageB = (await _languageRepository.Object.FindAsync(1))!;

            Translation translationB = (await _translationRepository.Object.FindAsync(1))!;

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

            Language languageA = (await _languageRepository.Object.FindAsync(0))!;
            Language languageB = (await _languageRepository.Object.FindAsync(1))!;

            Translation translationB = (await _translationRepository.Object.FindAsync(1))!;
            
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

            Language languageA = (await _languageRepository.Object.FindAsync(0))!;
            Language languageB = (await _languageRepository.Object.FindAsync(1))!;
            Language languageC = (await _languageRepository.Object.FindAsync(2))!;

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

            Language languageA = (await _languageRepository.Object.FindAsync(0))!;
            Language languageB = (await _languageRepository.Object.FindAsync(1))!;

            string wordToTranslate = "a";

            // Act

            Translation translation = await _translationService.TranslateWord(languageA, languageB, wordToTranslate);
            Translation finalTranslation = await _translationService.TranslateWord(languageB, languageA, translation.TranslatedWord);

            // Assert

            Assert.Equal(wordToTranslate, finalTranslation.TranslatedWord);
        }

        [Fact]
        public async Task TestCreationOfAlreadyExistingTranslation()
        {
            // Arrange

            Language language = new Language { Id = 1, LanguageCode = "lang" };
            Word word = new Word { Id = 1, PartOfSpeech = PartOfSpeech.Noun };
            Translation existingTranslation = new Translation
            {
                Id = 1,
                Language = language,
                TranslatedWord = "word",
                Word = word
            };

            _languageRepository.Setup(r => r.FindAsync(1)).ReturnsAsync(language);
            _wordRepository.Setup(r => r.FindAsync(1)).ReturnsAsync(word);
            _translationRepository.Setup(r => r.FindTranslationByWordAndLanguage(language, word)).ReturnsAsync(existingTranslation);

            _translationService = new(_languageRepository.Object, _wordRepository.Object, _translationRepository.Object);

            // Act

            Func<Task> action = async () => await _translationService.CreateTranslation(language, word, "other");

            // Assert

            await Assert.ThrowsAsync<EntityAlreadyExistsException>(action);

            _translationRepository.Verify(r => r.FindTranslationByWordAndLanguage(language, word), Times.Once);
            _translationRepository.Verify(r => r.AddAsync(It.IsAny<Translation>()), Times.Never);
        }

        [Fact]
        public void TestCleaningOfTranslatedWord()
        {
            // Arrange
            string targetWord = "  Word ";

            // Act

            string cleanedWord = TranslationService.CleanTranslatedWord(targetWord);

            // Assert

            Assert.Equal("word", cleanedWord);
        }

        [Fact]
        public void TestInvalidWordFormatVerification()
        {
            // Arrange
            string targetWord = "  Word123,./<>!@#$%^&*()[]{} ";

            // Act

            bool isValid = TranslationService.VerifyTranslatedWordFormat(targetWord);

            // Assert

            Assert.False(isValid);
        }

        [Fact]
        public async Task TestTranslationCreationWithInvalidWord()
        {
            // Arrange
            string targetWord = "  Word123,./<>!@#$%^&*()[]{} ";

            Language language = new Language { Id = 1, LanguageCode = "lang" };
            Word word = new Word { Id = 1, PartOfSpeech = PartOfSpeech.Noun };

            _languageRepository.Setup(r => r.FindAsync(1)).ReturnsAsync(language);
            _wordRepository.Setup(r => r.FindAsync(1)).ReturnsAsync(word);
            _translationService = new(_languageRepository.Object, _wordRepository.Object, _translationRepository.Object);

            // Act

            Func<Task<Translation>> action = async () => await _translationService.CreateTranslation(language, word, targetWord);

            // Assert

            await Assert.ThrowsAsync<ArgumentException>(action);
        }

        [Theory]
        [InlineData("o'clock")]
        [InlineData("runner-up")]
        public void TestValidWordFormatVerification(string targetWord)
        {
            // Act

            bool isValid = TranslationService.VerifyTranslatedWordFormat(targetWord);

            // Assert

            Assert.True(isValid);
        }

        [Fact]
        public async Task TestCreationOfEmptyTranslationFails()
        {
            // Arrange

            Language language = new Language { Id = 1, LanguageCode = "lang" };
            Word word = new Word { Id = 1, PartOfSpeech = PartOfSpeech.Noun };

            _languageRepository.Setup(r => r.FindAsync(1)).ReturnsAsync(language);
            _wordRepository.Setup(r => r.FindAsync(1)).ReturnsAsync(word);

            _translationService = new(_languageRepository.Object, _wordRepository.Object, _translationRepository.Object);

            // Act

            Func<Task> action = async () => await _translationService.CreateTranslation(language, word, " ");

            // Assert

            await Assert.ThrowsAsync<ArgumentException>(action);
        }
    }
}