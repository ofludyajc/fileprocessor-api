using FileProcessor.Api.Models;
using Microsoft.VisualBasic.FileIO;

namespace FileProcessor.Api.Services
{
    public class CsvFileProcessor : IFileProcessor
    {
        public async Task<UploadResponse> ProcessAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty.");

            var values = new List<double>();

            using var stream = file.OpenReadStream();
            using var parser = new TextFieldParser(stream);

            parser.SetDelimiters(",");
            parser.HasFieldsEnclosedInQuotes = true;

            // Skip header
            if (!parser.EndOfData)
                parser.ReadFields();

            while (!parser.EndOfData)
            {
                var fields = parser.ReadFields();

                if (fields == null || fields.Length == 0)
                    continue;

                // Reads the LAST column as the numeric value
                if (double.TryParse(fields[^1], out var number))
                {
                    values.Add(number);
                }
            }

            return new UploadResponse
            {
                FileName = file.FileName,
                RowsProcessed = values.Count,
                Average = values.Count == 0 ? 0 : values.Average(),
                ProcessedAt = DateTime.UtcNow
            };
        }
    }
}
