using DataModel.Entities;
using DataModel.Repository.Contracts;
using DataModel.Services;
using Moq;

namespace WebAPITests
{
    public class LanguageServiceTests
    {
        private Mock<ILanguageRepository> _languageRepository = new();

        [Fact]
        public void TestLanguageCreationSucceedsWithValidLangCode()
        {
            // Arrange

            LanguageService languageService = new(_languageRepository.Object);

            // Act

            Language language = languageService.CreateLanguage("en");

            // Assert

            Assert.Equal("en", language.LanguageCode);
        }

        [Fact]
        public void TestLanguageCreationFailsWithInvalidLangCode()
        {
            // Arrange

            LanguageService languageService = new(_languageRepository.Object);

            // Act

            Func<Language> action = () => languageService.CreateLanguage("invalid language code");

            // Assert

            Assert.Throws<InvalidDataException>(action);
        }
    }
}
