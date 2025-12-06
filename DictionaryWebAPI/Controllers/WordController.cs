using AutoMapper;
using DataModel.Entities;
using DataModel.Repository.Contracts;
using Dtos.Word;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DictionaryWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WordController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IWordRepository _wordRepository;

        public WordController(IMapper mapper, IWordRepository wordRepository)
        {
            _mapper = mapper;
            _wordRepository = wordRepository;
        }

        [HttpGet]
        public Task<List<WordOutputDto>> GetAllWords()
        {
            return _mapper.ProjectTo<WordOutputDto>(_wordRepository.GetAll()).ToListAsync();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult> GetWordById(int id)
        {
            Word? word = await _wordRepository.FindAsync(id);
            if (word == null)
            {
                return NotFound(new ErrorResponse("Word not found"));
            }

            return Ok(_mapper.Map<WordOutputDto>(word));
        }
 
        [HttpPost("{partOfSpeech}")]
        public async Task<ActionResult> CreateWord(PartOfSpeech partOfSpeech)
        {
            Word word = new Word { PartOfSpeech = partOfSpeech };
            await _wordRepository.AddAsync(word);
            return Created();
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteWord(int id)
        {
            Word? word = await _wordRepository.FindAsync(id);
            if (word == null)
            {
                return NotFound(new ErrorResponse("Word not found"));
            }

            await _wordRepository.DeleteAsync(word);

            return Ok();
        }

        [HttpDelete]
        public async Task<ActionResult> DeleteAllWords()
        {
            await _wordRepository.DeleteAllAsync();
            return Ok();
        }

        [HttpPatch("{id:int}/{partOfSpeech}")]
        public async Task<ActionResult> UpdateWord(int id, PartOfSpeech partOfSpeech)
        {
            Word? word = await _wordRepository.FindAsync(id);
            if (word == null)
            {
                return NotFound(new ErrorResponse("Word not found"));
            }

            word.PartOfSpeech = partOfSpeech;

            await _wordRepository.UpdateAsync(word);
            return Ok();
        }
    }
}
