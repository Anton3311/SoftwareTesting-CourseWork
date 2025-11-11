using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModel
{
    public class Definition
    {
        public int Id;
        public required Word Word;
        public required Language Language;
        public required string DefinitionText;
    }
}
