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
                return NotFound();
            }

            return Ok(_mapper.Map<WordOutputDto>(word));
        }
 
        [HttpPost("{gender?}/{partOfSpeech}")]
        public async Task<ActionResult> CreateWord(WordGender? gender, PartOfSpeech partOfSpeech)
        {
            Word word = new Word { Gender = gender, PartOfSpeech = partOfSpeech };
            await _wordRepository.AddAsync(word);
            return Created();
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteWord(int id)
        {
            Word? word = await _wordRepository.FindAsync(id);
            if (word == null)
            {
                return NotFound();
            }

            await _wordRepository.DeleteAsync(word);

            return Ok();
        }

        [HttpPatch("{id:int}/{wordGender?}/{partOfSpeech}")]
        public async Task<ActionResult> UpdateWord(int id, WordGender? wordGender, PartOfSpeech partOfSpeech)
        {
            Word? word = await _wordRepository.FindAsync(id);
            if (word == null)
            {
                return NotFound();
            }

            word.Gender = wordGender;
            word.PartOfSpeech = partOfSpeech;

            await _wordRepository.UpdateAsync(word);
            return Ok();
        }
    }
}
