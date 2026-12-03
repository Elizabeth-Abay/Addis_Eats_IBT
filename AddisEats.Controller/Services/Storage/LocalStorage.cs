namespace AddisEats.Service;


using System.Collections.Concurrent;
using System.Text.Json;


public sealed class LocalUploadMetadataStore : IUploadMetadataStore
{
    private readonly string _metadataFilePath;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private ConcurrentDictionary<string, StoredAssetMetadata>? _cache;

    public LocalUploadMetadataStore(IWebHostEnvironment env, IConfiguration config)
    {
        var configuredPath = config["FileStorage:RootPath"] ?? "App_Data/Uploads";
        var basePath = Path.GetFullPath(Path.Combine(env.ContentRootPath, configuredPath));
        Directory.CreateDirectory(basePath);
        _metadataFilePath = Path.Combine(basePath, "upload-metadata.json");
    }

    public async Task<StoredAssetMetadata?> GetAsync(string scope, string key, CancellationToken ct = default)
    {
        var dict = await EnsureLoadedAsync(ct);
        return dict.TryGetValue(MakeKey(scope, key), out var meta) ? meta : null;
    }

    public async Task SetAsync(string scope, string key, StoredAssetMetadata metadata, CancellationToken ct = default)
    {
        await _gate.WaitAsync(ct);
        try
        {
            var dict = await EnsureLoadedCoreAsync(ct);
            dict[MakeKey(scope, key)] = metadata;

            var json = JsonSerializer.Serialize(dict, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(_metadataFilePath, json, ct);
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task<ConcurrentDictionary<string, StoredAssetMetadata>> EnsureLoadedAsync(CancellationToken ct)
    {
        if (_cache is not null)
            return _cache;

        await _gate.WaitAsync(ct);
        try
        {
            return await EnsureLoadedCoreAsync(ct);
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task<ConcurrentDictionary<string, StoredAssetMetadata>> EnsureLoadedCoreAsync(CancellationToken ct)
    {
        if (_cache is not null)
            return _cache;

        if (File.Exists(_metadataFilePath))
        {
            var json = await File.ReadAllTextAsync(_metadataFilePath, ct);
            var loaded = JsonSerializer.Deserialize<Dictionary<string, StoredAssetMetadata>>(json);
            _cache = new ConcurrentDictionary<string, StoredAssetMetadata>(
                loaded ?? new Dictionary<string, StoredAssetMetadata>(),
                StringComparer.OrdinalIgnoreCase);
        }
        else
        {
            _cache = new ConcurrentDictionary<string, StoredAssetMetadata>(StringComparer.OrdinalIgnoreCase);
        }

        return _cache;
    }

    private static string MakeKey(string scope, string key) => $"{scope}:{key}".ToLowerInvariant();
}