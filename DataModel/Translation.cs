using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModel
{
    public class Translation
    {
        public int Id;
        public required Word SourceWord;
        public required Word DestinationWord;
        public required Language SourceLanguage;
        public required Language DestinationLanguage;
    }
}
