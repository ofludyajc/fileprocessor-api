namespace FileProcessor.Api.Models
{
    public class FileRecord
    {
        public string FileName { get; set; } = string.Empty;

        public DateTime ProcessedAt { get; set; }

        public int RowsProcessed { get; set; }

        public double Average { get; set; }
    }
}
