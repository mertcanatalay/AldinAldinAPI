namespace AldinAldinAPI.Application.Common;

// Yüklenen dosyalar veritabanında "/api/files/products/2026/12/x.jpg" gibi API'ye göreli URL olarak tutulur.
public static class FileUrls
{
    public const string Prefix = "/api/files/";

    public static string ToUrl(string storagePath) => Prefix + storagePath.TrimStart('/');

    /// <summary>URL bizim depomuza aitse depo yolunu döner (ör. eski görseli silmek için)</summary>
    public static string? ToStoragePath(string? url) =>
        url is not null && url.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase) ? url[Prefix.Length..] : null;
}
