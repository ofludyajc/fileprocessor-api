namespace FileProcessor.Api.Models
{
    public class UploadResponse
    {
        public string FileName { get; set; } = string.Empty;

        public int RowsProcessed { get; set; }

        public double Average { get; set; }

        public DateTime ProcessedAt { get; set; }
    }
}
