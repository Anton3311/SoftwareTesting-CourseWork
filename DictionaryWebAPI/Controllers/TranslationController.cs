using AutoMapper;
using DataModel.Entities;
using DataModel.Repository.Contracts;
using Dtos.Translation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.Json;

namespace DictionaryWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TranslationController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly ITranslationRepository _translationRepository;
        private readonly IWordRepository _wordRepository;
        private readonly ILanguageRepository _languageRepository;

        public TranslationController(IMapper mapper,
            ITranslationRepository translationRepository,
            IWordRepository wordRepository,
            ILanguageRepository languageRepository)
        {
            _mapper = mapper;
            _translationRepository = translationRepository;
            _wordRepository = wordRepository;
            _languageRepository = languageRepository;
        }

        [HttpGet]
        public Task<List<TranslationOutputDto>> GetAllTranslations()
        {
            return _mapper.ProjectTo<TranslationOutputDto>(_translationRepository.GetAll()).ToListAsync();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult> GetTranslationById(int id)
        {
            Translation? translation = await _translationRepository.FindAsync(id);
            if (translation == null)
            {
                return NotFound();
            }

            return Ok(_mapper.Map<TranslationOutputDto>(translation));
        }

        private string CleanTranslatedWord(string word)
        {
            return word.Trim().ToLower();
        }

        [HttpGet("{fromLang}/{toLang}/{word}")]
        public async Task<ActionResult> TranslateWord(string fromLang, string toLang, string word)
        {
            Language? sourceLanguage = await _languageRepository.FindByCodeAsync(fromLang);
            if (sourceLanguage == null)
            {
                return NotFound("Source language not found");
            }

            Language? destinationLanguage = await _languageRepository.FindByCodeAsync(toLang);
            if (destinationLanguage == null)
            {
                return NotFound("Destination language not found");
            }

            string cleanedWord = CleanTranslatedWord(word);
            Translation? translation = await _translationRepository.FindTranslationByTranslatedWordAndLanguage(sourceLanguage, cleanedWord);
            if (translation == null)
            {
                return NotFound("Requested word not found");
            }

            Translation? finalTranslation = await _translationRepository.FindTranslationByWordAndLanguage(destinationLanguage, translation.Word);
            if (finalTranslation == null)
            {
                return NotFound("Translation not found");
            }

            return Ok(_mapper.Map<TranslationOutputDto>(finalTranslation));
        }

        [HttpPost("{langId}/{wordId}/{translatedWord}")]
        public async Task<ActionResult> CreateTranslation(int langId, int wordId, string translatedWord)
        {
            Language? language = await _languageRepository.FindAsync(langId);
            if (language == null)
            {
                return NotFound("Language not found");
            }

            Word? word = await _wordRepository.FindAsync(wordId);
            if (word == null)
            {
                return NotFound("word not found");
            }

            Translation? existingTranslation = await _translationRepository.FindTranslationByWordAndLanguage(language, word);
            if (existingTranslation != null)
            {
                return BadRequest("Already exists");
            }

            string cleanedTranslatedWord = CleanTranslatedWord(translatedWord);
            Translation translation = new Translation { Language = language, Word = word, TranslatedWord = cleanedTranslatedWord };
            await _translationRepository.AddAsync(translation);
            return Created();
        }

        [HttpPatch("{id:int}/{translatedWord}")]
        public async Task<ActionResult> CreateTranslation(int id, string translatedWord)
        {
            Translation? translation = await _translationRepository.FindAsync(id);
            if (translation == null)
            {
                return BadRequest("Already exists");
            }

            string cleanedTranslatedWord = CleanTranslatedWord(translatedWord);
            translation.TranslatedWord = cleanedTranslatedWord;
            
            await _translationRepository.UpdateAsync(translation);
            return Created();
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteTranslationById(int id)
        {
            Translation? translation = await _translationRepository.FindAsync(id);
            if (translation == null)
            {
                return NotFound();
            }

            await _translationRepository.DeleteAsync(translation);
            return Ok();
        }
    }
}
