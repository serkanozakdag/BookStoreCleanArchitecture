using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

namespace BookStore.Presentation.Controllers
{
    [ApiController]
    [Route("api/files")]
    public class FilesController : ControllerBase
    {
        [HttpPost("upload")]
        public async Task<IActionResult> UpLoadAsync(IFormFile file)
        {
            if (!ModelState.IsValid)
                return BadRequest();
            
            var folder = Path.Combine(Directory.GetCurrentDirectory(),"Media");
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);
            var path = Path.Combine(folder, file.FileName);

            using (var strem = new FileStream(path,FileMode.Create))
            {
                await file.CopyToAsync(strem);
            }

            return Ok(new 
            {
                file= file.FileName, 
                path= path , 
                size = file.Length
            });
        }

        [HttpGet("download")]
        public async Task<IActionResult> DownloadAsync([FromQuery] string fileName)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Media", fileName);

            var provider = new FileExtensionContentTypeProvider();
            if (!provider.TryGetContentType(fileName, out var contentType))
            {
                contentType = "application/octet-stream";
            }

            var bytes = await System.IO.File.ReadAllBytesAsync(filePath);
            return File(bytes, contentType, Path.GetFileName(filePath));
        }
    }
}
