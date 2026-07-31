using FileProcessor.Api.Models;

namespace FileProcessor.Api.Services
{
    public interface IFileProcessor
    {
        Task<UploadResponse> ProcessAsync(IFormFile file);
    }
}
