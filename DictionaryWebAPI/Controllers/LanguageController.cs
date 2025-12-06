using AutoMapper;
using DataModel.Entities;
using DataModel.Repository.Contracts;
using DataModel.Services;
using Dtos.Language;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DictionaryWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LanguageController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly ILanguageRepository _languageRepo;
        private LanguageService _languageService;

        public LanguageController(IMapper mapper, ILanguageRepository languageRepo)
        {
            _mapper = mapper;
            _languageRepo = languageRepo;

            _languageService = new(_languageRepo);
        }

        [HttpPost("{languageCode}")]
        public async Task<ActionResult> CreateLanguage(string languageCode)
        {
            try
            {
                await _languageService.CreateLanguage(languageCode);
                return Created();
            }
            catch (ArgumentException e)
            {
                return BadRequest(new ErrorResponse(e.Message));
            }
        }

        [HttpGet]
        public Task<List<LanguageOutputDto>> GetAllLanguages()
        {
            return _mapper.ProjectTo<LanguageOutputDto>(_languageRepo.GetAll()).ToListAsync();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult> GetLanguageById(int id)
        {
            Language? language = await _languageRepo.FindAsync(id);
            if (language == null)
            {
                return NotFound(new ErrorResponse("Language not found"));
            }

            return Ok(_mapper.Map<LanguageOutputDto>(language));
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteLanguage(int id)
        {
            Language? language = await _languageRepo.FindAsync(id);
            if (language == null)
            {
                return NotFound(new ErrorResponse("Language not found"));
            }

            await _languageRepo.DeleteAsync(language);
            return Ok();
        }

        [HttpDelete]
        public async Task<ActionResult> DeleteAllLanguages()
        {
            await _languageRepo.DeleteAllAsync();
            return Ok();
        }

        [HttpPatch("{id:int}/{newCode}")]
        public async Task<ActionResult> UpdateLanguage(int id, string newCode)
        {
            Language? language = await _languageRepo.FindAsync(id);
            if (language == null)
            {
                return NotFound(new ErrorResponse("Language not found"));
            }

            language.LanguageCode = newCode;
            await _languageRepo.UpdateAsync(language);
            return Ok();
        }
    }
}
