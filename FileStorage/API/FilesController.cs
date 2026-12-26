using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FileStorage.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class FilesController : ControllerBase
    {
        private readonly IWebHostEnvironment _whe;
        public FilesController(IWebHostEnvironment whe)
        {
            _whe = whe;
        }

        [HttpGet("home")]
        public IActionResult Home()
        {
            return Ok();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetFolder(int folderId)
        {



            return Ok();
        }
    }
}
