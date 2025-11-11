using DataModel.Repository.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace DataModel.Repository
{
    public static class RepositoryServiceCollectionExtension
    {
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            return services
                .AddTransient(typeof(IGenericRepository<,>), typeof(GenericRepository<,>))
                .AddTransient<ILanguageRepository, LanguageRepository>()
                .AddTransient<IWordRepository, WordRepository>()
                .AddTransient<IDefinitionRepository, DefinitionRepository>()
                .AddTransient<ITranslationRepository, TranslationRepository>();
        }
    }
}
