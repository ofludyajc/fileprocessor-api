using FileProcessor.Api.Services;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace FileProcessor.Api.Tests;

public class CsvFileProcessorTests
{
    private readonly CsvFileProcessor _processor = new();

    [Fact]
    public async Task ProcessAsync_ReturnsCorrectAverage()
    {
        var csv =
@"Name,Score  
John,90
Jane,80
Bob,70";

        var file = CreateFile(csv);

        var result = await _processor.ProcessAsync(file);

        Assert.Equal(80, result.Average);
        Assert.Equal(3, result.RowsProcessed);
    }

    [Fact]
    public async Task ProcessAsync_EmptyFile_ThrowsArgumentException()
    {
        var file = CreateFile("");

        await Assert.ThrowsAsync<ArgumentException>(() =>
            _processor.ProcessAsync(file));
    }

    [Fact]
    public async Task ProcessAsync_HeaderOnly_ReturnsZeroAverage()
    {
        var file = CreateFile("Name,Score");

        var result = await _processor.ProcessAsync(file);

        Assert.Equal(0, result.Average);
        Assert.Equal(0, result.RowsProcessed);
    }

    [Fact]
    public async Task ProcessAsync_InvalidNumber_IsIgnored()
    {
        var csv =
@"Name,Score
John,ABC
Jane,80";

        var file = CreateFile(csv);

        var result = await _processor.ProcessAsync(file);

        Assert.Equal(80, result.Average);
        Assert.Equal(1, result.RowsProcessed);
    }

    private static IFormFile CreateFile(string content)
    {
        var bytes = System.Text.Encoding.UTF8.GetBytes(content);

        var stream = new MemoryStream(bytes);

        return new FormFile(stream, 0, bytes.Length, "file", "sample.csv");
    }
}