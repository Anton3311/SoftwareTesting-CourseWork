using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataModel.Entities
{
    public class Language
    {
        public int Id { get; set; }

        public required string LanguageCode { get; set; }
    }
}
