using AutoMapper;
using DataModel.Entities;
using DataModel.Repository.Contracts;
using DataModel.Services;
using DataModel.Services.Exceptions;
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

        private readonly TranslationService _translationService;

        public TranslationController(IMapper mapper,
            ITranslationRepository translationRepository,
            IWordRepository wordRepository,
            ILanguageRepository languageRepository)
        {
            _mapper = mapper;
            _translationRepository = translationRepository;
            _wordRepository = wordRepository;
            _languageRepository = languageRepository;

            _translationService = new TranslationService(_languageRepository, _wordRepository, _translationRepository);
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
                return NotFound(new ErrorResponse("Translation not found"));
            }

            return Ok(_mapper.Map<TranslationOutputDto>(translation));
        }

        [HttpGet("{fromLang}/{toLang}/{word}")]
        public async Task<ActionResult> TranslateWord(string fromLang, string toLang, string word)
        {
            Language? sourceLanguage = await _languageRepository.FindByCodeAsync(fromLang);
            if (sourceLanguage == null)
            {
                return NotFound(new ErrorResponse("Source language not found"));
            }

            Language? destinationLanguage = await _languageRepository.FindByCodeAsync(toLang);
            if (destinationLanguage == null)
            {
                return NotFound(new ErrorResponse("Destination language not found"));
            }

            try
            {
                Translation translation = await _translationService.TranslateWord(sourceLanguage, destinationLanguage, word);
                return Ok(_mapper.Map<TranslationOutputDto>(translation));
            }
            catch (EntityNotFoundException e)
            {
                return NotFound(new ErrorResponse(e.Message));
            }
        }

        [HttpPost("{langId}/{wordId}/{translatedWord}")]
        public async Task<ActionResult> CreateTranslation(int langId, int wordId, string translatedWord)
        {
            Language? language = await _languageRepository.FindAsync(langId);
            if (language == null)
            {
                return BadRequest(new ErrorResponse("Language not found"));
            }

            Word? word = await _wordRepository.FindAsync(wordId);
            if (word == null)
            {
                return BadRequest(new ErrorResponse("Word not found"));
            }

            try
            {
                await _translationService.CreateTranslation(language, word, translatedWord);
                return Created();
            }
            catch (EntityAlreadyExistsException e)
            {
                return BadRequest(new ErrorResponse(e.Message));
            }
        }

        [HttpPatch("{id:int}/{translatedWord}")]
        public async Task<ActionResult> UpdateTranslation(int id, string translatedWord)
        {
            Translation? translation = await _translationRepository.FindAsync(id);
            if (translation == null)
            {
                return NotFound(new ErrorResponse("Translation not found"));
            }

            await _translationService.UpdateTranslation(translation, translatedWord);
            return Ok();
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteTranslationById(int id)
        {
            Translation? translation = await _translationRepository.FindAsync(id);
            if (translation == null)
            {
                return NotFound(new ErrorResponse("Translation not found"));
            }

            await _translationRepository.DeleteAsync(translation);
            return Ok();
        }

        [HttpDelete]
        public async Task<ActionResult> DeleteAllTranslations()
        {
            await _translationRepository.DeleteAllAsync();
            return Ok();
        }
    }
}
