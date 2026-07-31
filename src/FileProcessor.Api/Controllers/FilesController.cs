using FileProcessor.Api.Models;
using FileProcessor.Api.Services;
using FileProcessor.Api.Tracking;
using Microsoft.AspNetCore.Mvc;

namespace FileProcessor.Api.Controllers
{
    [ApiController]
    [Route("api/files")]
    public class FilesController : ControllerBase
    {
        private readonly IFileProcessor _fileProcessor;
        private readonly IFileTracking _tracker;

        public FilesController(IFileProcessor fileProcessor, IFileTracking tracker)
        {
            _fileProcessor = fileProcessor;
            _tracker = tracker;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null)
                return BadRequest("No file uploaded.");

            var result = await _fileProcessor.ProcessAsync(file);

            _tracker.Add(new FileRecord
            {
                FileName = result.FileName,
                Average = result.Average,
                RowsProcessed = result.RowsProcessed,
                ProcessedAt = result.ProcessedAt
            });

            return Ok(result);
        }

        [HttpGet("report")]
        public IActionResult Report()
        {
            return Ok(_tracker.GetAll());
        }
    }
}
