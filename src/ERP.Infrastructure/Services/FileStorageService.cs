using ERP.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace ERP.Infrastructure.Services;
public class FileStorageService : IFileStorageService
{
    private readonly ILogger<FileStorageService> _logger;
    private readonly string _basePath;

    public FileStorageService(ILogger<FileStorageService> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _basePath = Path.Combine(Directory.GetCurrentDirectory(), "uploads");

        if (!Directory.Exists(_basePath))
        {
            Directory.CreateDirectory(_basePath);
        }
    }
public async Task<string> SaveAsync(
        string filePath,
        Stream content,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(filePath);
        ArgumentNullException.ThrowIfNull(content);

        var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(filePath)}";
        var fullFilePath = Path.Combine(_basePath, uniqueFileName);

        await using var fileStream = new FileStream(fullFilePath, FileMode.Create);
        content.Seek(0, SeekOrigin.Begin);
        await content.CopyToAsync(fileStream, cancellationToken);

        _logger.LogInformation(
            "File saved: {FileName} -> {FilePath} (ContentType: {ContentType})",
            filePath, fullFilePath, contentType);

        return uniqueFileName;
    }
public Task<(Stream Content, string ContentType)?> GetAsync(
        string filePath,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(filePath);

        var fullFilePath = Path.Combine(_basePath, Path.GetFileName(filePath));

        if (!File.Exists(fullFilePath))
        {
            _logger.LogWarning("File not found: {FilePath}", fullFilePath);
            return Task.FromResult<(Stream Content, string ContentType)?>(null);
        }

        var stream = new FileStream(fullFilePath, FileMode.Open, FileAccess.Read);
        var contentType = GetContentType(fullFilePath);

        _logger.LogInformation("File retrieved: {FilePath}", fullFilePath);

        return Task.FromResult<(Stream Content, string ContentType)?>(
            (stream, contentType));
    }
public Task<bool> DeleteAsync(string filePath, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(filePath);

        var fullFilePath = Path.Combine(_basePath, Path.GetFileName(filePath));

        if (!File.Exists(fullFilePath))
        {
            _logger.LogWarning("File not found for deletion: {FilePath}", fullFilePath);
            return Task.FromResult(false);
        }

        File.Delete(fullFilePath);
        _logger.LogInformation("File deleted: {FilePath}", fullFilePath);

        return Task.FromResult(true);
    }
private static string GetContentType(string filePath)
    {
        var extension = Path.GetExtension(filePath).ToLowerInvariant();
        return extension switch
        {
            ".pdf" => "application/pdf",
            ".doc" => "application/msword",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            ".xls" => "application/vnd.ms-excel",
            ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".gif" => "image/gif",
            ".csv" => "text/csv",
            ".txt" => "text/plain",
            ".json" => "application/json",
            ".xml" => "application/xml",
            _ => "application/octet-stream"
        };
    }
}
