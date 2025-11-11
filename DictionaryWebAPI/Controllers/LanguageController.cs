using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DictionaryWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LanguageController : ControllerBase
    {
        [HttpPut("{languageCode}")]
        public ActionResult CreateLanguage(string languageCode)
        {
            return Ok();
        }
    }
}
