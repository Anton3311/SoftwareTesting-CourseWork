using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModel.Entities
{
    public class Translation
    {
        public int Id;
        public required string TranslatedWord;

        public int SourceWordId;
        public required Word SourceWord;
        
        public int DestinationWordId;
        public required Word DestinationWord;

        public int SourceLanguageId;
        public required Language SourceLanguage;

        public int DestinationLanguageId;
        public required Language DestinationLanguage;
    }
}
