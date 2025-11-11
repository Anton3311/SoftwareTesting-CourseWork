using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DataModel.Entities
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum PartOfSpeech
    {
        Noun,
        Verb,
        Adverb,
        Adjective,
        Pronoun,
        Preposition,
        Conjunction,
        Interjection,
    }
}
