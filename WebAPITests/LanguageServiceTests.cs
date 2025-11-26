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
        public async Task TestLanguageCreationSucceedsWithValidLangCode()
        {
            // Arrange

            LanguageService languageService = new(_languageRepository.Object);

            // Act

            Language language = await languageService.CreateLanguage("en");

            // Assert

            Assert.Equal("en", language.LanguageCode);
        }

        [Fact]
        public async Task TestLanguageCreationFailsWithInvalidLangCode()
        {
            // Arrange

            LanguageService languageService = new(_languageRepository.Object);

            // Act

            Func<Task<Language>> action = async () => await languageService.CreateLanguage("invalid language code");

            // Assert

            await Assert.ThrowsAsync<ArgumentException>(action);
        }
    }
}
