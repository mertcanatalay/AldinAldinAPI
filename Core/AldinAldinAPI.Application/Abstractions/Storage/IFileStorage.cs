namespace AldinAldinAPI.Application.Abstractions.Storage;

/// Fotoğrafların saklandığı yer. Hangisinin kullanılacağı "Storage:Provider" ayarıyla seçilir (bkz. StorageProviders).
/// Veritabanında her zaman görselin tarayıcıda açılacak URL'i tutulur.
public interface IFileStorage
{
    /// <param name="folder">"products" | "stores"</param>
    /// <param name="extension">".jpg" | ".png" | ".webp" (içerikten tespit edilmiş)</param>
    /// <returns>Görselin URL'i</returns>
    Task<string> UploadAsync(string folder, string extension, Stream content, CancellationToken ct = default);

    /// URL bu depoya (ve verilirse o klasöre) yüklenmiş bir görsel mi
    bool IsOwnUrl(string? url, string? folder = null);

    /// Bu depoya ait değilse hiçbir şey yapmaz; silme hatası ana işlemi bozmaz (loglanır)
    Task DeleteAsync(string url, CancellationToken ct = default);
}

/// Dosyaları API üzerinden sunan depolar (SFTP: GET /api/files/{path}). Cloudinary kendi CDN'inden sunar.
public interface IReadableFileStorage
{
    /// <returns>Dosya yoksa null</returns>
    Task<Stream?> OpenReadAsync(string path, CancellationToken ct = default);
}

public static class StorageProviders
{
    public const string ConfigKey = "Storage:Provider";
    public const string Sftp = "Sftp";
    public const string Cloudinary = "Cloudinary";

    public static bool Is(string? configured, string provider) =>
        string.Equals(configured ?? Cloudinary, provider, StringComparison.OrdinalIgnoreCase);
}
