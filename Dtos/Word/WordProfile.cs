using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WordEntity = DataModel.Entities.Word;

namespace Dtos.Word
{
    public class WordProfile : Profile
    {
        public WordProfile()
        {
            CreateMap<WordEntity, WordOutputDto>();
        }
    }
}
