namespace AddisEats.Service;


using System.Collections.Concurrent;
using System.Text.Json;

public sealed class StoredAssetMetadata
{
    public string StoredFileName { get; set; } = default!;
    public string DisplayFileName { get; set; } = default!;
    public string ContentType { get; set; } = default!;
    public long SizeBytes { get; set; }
}

public interface IUploadMetadataStore
{
    Task<StoredAssetMetadata?> GetAsync(string scope, string key, CancellationToken ct = default);
    Task SetAsync(string scope, string key, StoredAssetMetadata metadata, CancellationToken ct = default);
}