namespace ERP.Application.Interfaces;
public interface IFileStorageService
{
    Task<string> SaveAsync(
        string filePath,
        Stream content,
        string contentType,
        CancellationToken cancellationToken = default);
    Task<(Stream Content, string ContentType)?> GetAsync(
        string filePath,
        CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string filePath, CancellationToken cancellationToken = default);
}
