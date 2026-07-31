using FileProcessor.Api.Models;

namespace FileProcessor.Api.Tracking
{
    public class InMemoryFileTracker : IFileTracking
    {
        private readonly List<FileRecord> _records = new();

        public void Add(FileRecord record)
        {
            _records.Add(record);
        }

        public IEnumerable<FileRecord> GetAll()
        {
            return _records;
        }
    }
}
