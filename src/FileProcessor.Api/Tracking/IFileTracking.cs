using FileProcessor.Api.Models;

namespace FileProcessor.Api.Tracking
{
    public interface IFileTracking
    {
        void Add(FileRecord record);

        IEnumerable<FileRecord> GetAll();
    }
}
