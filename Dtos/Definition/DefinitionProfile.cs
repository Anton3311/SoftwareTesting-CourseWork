using AutoMapper;
using DefinitionEntity = DataModel.Entities.Definition;

namespace Dtos.Definition
{
    public class DefinitionProfile : Profile
    {
        public DefinitionProfile()
        {
            CreateMap<DefinitionEntity, DefinitionOutputDto>();
        }
    }
}
