using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LanguageEntity = DataModel.Entities.Language;

namespace Dtos.Language
{
    public class LanguageProfile : Profile
    {
        public LanguageProfile()
        {
            CreateMap<LanguageEntity, LanguageOutputDto>();
        }
    }
}
