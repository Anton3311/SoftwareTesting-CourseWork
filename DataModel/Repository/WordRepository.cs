using DataModel.Entities;
using DataModel.Repository.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModel.Repository
{
    public class WordRepository : GenericRepository<Word, int>, IWordRepository
    {
        public WordRepository(DataModelContext context) : base(context)
        {
        }
    }
}
