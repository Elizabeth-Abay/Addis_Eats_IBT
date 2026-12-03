namespace AddisEats.Service;

public sealed record StoredFileResult(
    string StoredFileName,
    string OriginalFileName,
    string ContentType,
    long SizeBytes);

public interface IFileStorage
{
    Task<StoredFileResult> SaveAsync(
        Stream content,
        string originalFileName,
        string contentType,
        string categoryFolder,
        CancellationToken ct = default);

    Task<(Stream Content, string ContentType)?> OpenReadAsync(
        string storedFileName,
        string categoryFolder,
        string contentType,
        CancellationToken ct = default);

    Task DeleteIfExistsAsync(
        string? storedFileName,
        string categoryFolder,
        CancellationToken ct = default);
}