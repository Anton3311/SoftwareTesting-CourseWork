using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TranslationEntity = DataModel.Entities.Translation;

namespace Dtos.Translation
{
    public class TranslationProfile : Profile
    {
        public TranslationProfile()
        {
            CreateMap<TranslationEntity, TranslationOutputDto>();
        }
    }
}
