using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModel.Entities
{
    public class Translation
    {
        public int Id { get; set; }

        public int WordId { get; set; }
        public required Word Word { get; set; }

        public int LanguageId { get; set; }
        public required Language Language { get; set; }

        public required string TranslatedWord { get; set; }
    }
}
