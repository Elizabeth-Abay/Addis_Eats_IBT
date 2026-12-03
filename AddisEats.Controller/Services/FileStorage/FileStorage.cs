namespace AddisEats.Service;

public sealed class LocalFileStorage : IFileStorage
{
    private readonly string _basePath;

    public LocalFileStorage(IWebHostEnvironment env, IConfiguration config)
    {
        // Stored outside wwwroot (ContentRootPath/App_Data/Uploads) and ignored by git
        var configuredPath = config["FileStorage:RootPath"] ?? "App_Data/Uploads";
        _basePath = Path.GetFullPath(Path.Combine(env.ContentRootPath, configuredPath));
        Directory.CreateDirectory(_basePath);
    }

    public async Task<StoredFileResult> SaveAsync(
        Stream content,
        string originalFileName,
        string contentType,
        string categoryFolder,
        CancellationToken ct = default)
    {
        var folderPath = GetSafeFolderPath(categoryFolder);
        Directory.CreateDirectory(folderPath);

        var extension = Path.GetExtension(originalFileName).ToLowerInvariant();
        var storedFileName = $"{Guid.NewGuid():N}{extension}";
        var fullPath = GetSafeFilePath(folderPath, storedFileName);

        content.Position = 0;

        await using var fileStream = new FileStream(
            fullPath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 81920,
            useAsync: true);

        await content.CopyToAsync(fileStream, ct);

        return new StoredFileResult(
            StoredFileName: storedFileName,
            OriginalFileName: Path.GetFileName(originalFileName),
            ContentType: contentType,
            SizeBytes: fileStream.Length);
    }

    public Task<(Stream Content, string ContentType)?> OpenReadAsync(
        string storedFileName,
        string categoryFolder,
        string contentType,
        CancellationToken ct = default)
    {
        var folderPath = GetSafeFolderPath(categoryFolder);
        var fullPath = GetSafeFilePath(folderPath, storedFileName);

        if (!File.Exists(fullPath))
            return Task.FromResult<(Stream, string)?>(null);

        Stream stream = new FileStream(
            fullPath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize: 81920,
            useAsync: true);

        return Task.FromResult<(Stream, string)?>((stream, contentType));
    }

    public Task DeleteIfExistsAsync(
        string? storedFileName,
        string categoryFolder,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(storedFileName))
            return Task.CompletedTask;

        var folderPath = GetSafeFolderPath(categoryFolder);
        var fullPath = GetSafeFilePath(folderPath, storedFileName);

        if (File.Exists(fullPath))
            File.Delete(fullPath);

        return Task.CompletedTask;
    }

    private string GetSafeFolderPath(string categoryFolder)
    {
        var combined = Path.GetFullPath(Path.Combine(_basePath, categoryFolder));
        if (!combined.StartsWith(_basePath, StringComparison.OrdinalIgnoreCase))
            throw new UnauthorizedAccessException("Invalid storage category path.");
        return combined;
    }

    private static string GetSafeFilePath(string folderPath, string fileName)
    {
        var safeName = Path.GetFileName(fileName);
        var combined = Path.GetFullPath(Path.Combine(folderPath, safeName));
        if (!combined.StartsWith(folderPath, StringComparison.OrdinalIgnoreCase))
            throw new UnauthorizedAccessException("Invalid file path.");
        return combined;
    }
}