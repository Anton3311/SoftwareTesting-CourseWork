using AutoMapper;
using DataModel.Entities;
using DataModel.Repository.Contracts;
using DataModel.Services;
using Dtos.Definition;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DictionaryWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DefinitionController : ControllerBase
    {
        private IMapper _mapper;
        private IDefinitionRepository _definitionRepository;
        private IWordRepository _wordRepository;
        private ILanguageRepository _languageRepository;
        private ITranslationRepository _translationRepository;

        public DefinitionController(IDefinitionRepository definitionRepository,
            IMapper mapper,
            IWordRepository wordRepository,
            ILanguageRepository languageRepository,
            ITranslationRepository translationRepository)
        {
            _definitionRepository = definitionRepository;
            _mapper = mapper;
            _wordRepository = wordRepository;
            _languageRepository = languageRepository;
            _translationRepository = translationRepository;
        }

        [HttpGet]
        public Task<List<DefinitionOutputDto>> GetAllDefinitions()
        {
            return _mapper.ProjectTo<DefinitionOutputDto>(_definitionRepository.GetAll()).ToListAsync();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult> GetDefinitionById(int id)
        {
            Definition? definition = await _definitionRepository.FindAsync(id);
            if (definition == null)
            {
                return NotFound();
            }

            return Ok(_mapper.Map<DefinitionOutputDto>(definition));
        }

        [HttpGet("{word}/{langCode}")]
        public async Task<ActionResult> GetDefinitionForWord(string word, string langCode)
        {
            string cleanedWord = TranslationService.CleanTranslatedWord(word);

            Language? language = await _languageRepository.FindByCodeAsync(langCode);
            if (language == null)
            {
                return NotFound("Language not found");
            }

            Translation? translation = await _translationRepository.FindTranslationByTranslatedWordAndLanguage(language, cleanedWord);
            if (translation == null)
            {
                return NotFound("Word not found");
            }

            Definition? definition = await _definitionRepository.FindDefinitionForWord(translation.Word, language);
            if (definition == null)
            {
                return NotFound("Definition not found");
            }

            return Ok(_mapper.Map<DefinitionOutputDto>(definition));
        }

        [HttpPost("{wordId:int}/{langCode}/{definition}")]
        public async Task<ActionResult> CreateDefinition(int wordId, string langCode, string definition)
        {
            Language? language = await _languageRepository.FindByCodeAsync(langCode);
            if (language == null)
            {
                return BadRequest("Language not found");
            }

            Word? word = await _wordRepository.FindAsync(wordId);
            if (word == null)
            {
                return BadRequest("Word not found");
            }

            await _definitionRepository.AddAsync(new Definition { Word = word, Language = language, DefinitionText = definition });
            return Created();
        }

        [HttpPatch("{id:int}/{wordId:int}/{langCode}/{definitionText}")]
        public async Task<ActionResult> UpdateDefinition(int id, int wordId, string langCode, string definitionText)
        {
            Definition? definition = await _definitionRepository.FindAsync(id);
            if (definition == null)
            {
                return BadRequest("Definition not found");
            }

            Language? language = await _languageRepository.FindByCodeAsync(langCode);
            if (language == null)
            {
                return BadRequest("Language not found");
            }

            Word? word = await _wordRepository.FindAsync(wordId);
            if (word == null)
            {
                return BadRequest("Word not found");
            }

            definition.Word = word;
            definition.Language = language;
            definition.DefinitionText = definitionText;

            await _definitionRepository.UpdateAsync(definition);
            return Ok();
        }

        [HttpDelete]
        public async Task<ActionResult> DeleteAllDefinitions()
        {
            await _definitionRepository.DeleteAllAsync();
            return Ok();
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteDefinitionById(int id)
        {
            Definition? definition = await _definitionRepository.FindAsync(id);
            if (definition == null)
            {
                return NotFound("Definition not found");
            }

            await _definitionRepository.DeleteAsync(definition);
            return Ok();
        }
    }
}
