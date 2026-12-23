using AldinAldinAPI.Application.Abstractions.Storage;
using AldinAldinAPI.Application.Exceptions;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using CloudinaryClient = CloudinaryDotNet.Cloudinary;

namespace AldinAldinAPI.Infrastructure.Services.Storage;

/// "Storage:Provider": "Cloudinary" iken kullanılır. Görseller Cloudinary CDN'inden sunulur; veritabanında
/// https://res.cloudinary.com/{cloud}/image/upload/f_auto,q_auto/v{version}/{root}/{folder}/{id}.{ext} tutulur.
/// f_auto,q_auto: tarayıcıya göre WebP/AVIF ve otomatik kalite (ücretsiz kotada bant genişliği tasarrufu).
public class CloudinaryFileStorage(IOptions<CloudinaryOptions> options, ILogger<CloudinaryFileStorage> logger) : IFileStorage
{
    private const string Delivery = "f_auto,q_auto";
    private readonly CloudinaryOptions _o = options.Value;
    private readonly Lazy<CloudinaryClient> _client = new(() =>
    {
        var o = options.Value;
        return new CloudinaryClient(new Account(o.CloudName, o.ApiKey, o.ApiSecret)) { Api = { Secure = true } };
    });

    private string UploadBase => $"https://res.cloudinary.com/{_o.CloudName}/image/upload/";

    public async Task<string> UploadAsync(string folder, string extension, Stream content, CancellationToken ct = default)
    {
        EnsureConfigured();
        var publicId = $"{_o.RootFolder}/{folder}/{Guid.CreateVersion7():N}";
        var upload = new ImageUploadParams
        {
            File = new FileDescription(publicId.Split('/')[^1] + extension, content),
            PublicId = publicId,
            Overwrite = false,
            // orijinali saklamak yerine makul boyuta indir: kota dostu
            Transformation = new Transformation().Width(_o.MaxDimension).Height(_o.MaxDimension).Crop("limit"),
        };

        var result = await _client.Value.UploadAsync(upload, ct);
        if (result.Error is not null || string.IsNullOrEmpty(result.PublicId))
        {
            logger.LogError("Cloudinary yükleme hatası: {Error}", result.Error?.Message);
            throw new ServiceUnavailableException("Fotoğraf yüklenemedi, lütfen tekrar deneyin.");
        }
        return $"{UploadBase}{Delivery}/v{result.Version}/{result.PublicId}.{result.Format}";
    }

    public bool IsOwnUrl(string? url, string? folder = null) =>
        _o.CloudName.Length > 0 && url is not null
        && url.StartsWith(UploadBase, StringComparison.OrdinalIgnoreCase)
        && url.Contains($"/{_o.RootFolder}/{(folder is null ? "" : folder + "/")}", StringComparison.Ordinal);

    public async Task DeleteAsync(string url, CancellationToken ct = default)
    {
        if (!IsOwnUrl(url) || !_o.IsConfigured) return;
        // .../v123/aldinaldin/products/<id>.webp  ->  public id: aldinaldin/products/<id>
        var start = url.IndexOf($"/{_o.RootFolder}/", StringComparison.Ordinal) + 1;
        var end = url.LastIndexOf('.');
        var publicId = end > start ? url[start..end] : url[start..];
        try
        {
            var result = await _client.Value.DestroyAsync(new DeletionParams(publicId) { ResourceType = ResourceType.Image });
            if (result.Error is not null) logger.LogWarning("Cloudinary görseli silinemedi: {PublicId} {Error}", publicId, result.Error.Message);
        }
        catch (Exception ex)
        {
            // silinemeyen görsel ana işlemi (ürün/logo güncelleme) bozmasın
            logger.LogWarning(ex, "Cloudinary görseli silinemedi: {PublicId}", publicId);
        }
    }

    private void EnsureConfigured()
    {
        if (_o.IsConfigured) return;
        logger.LogError("Cloudinary ayarları eksik: Cloudinary:CloudName / ApiKey / ApiSecret");
        throw new ServiceUnavailableException("Fotoğraf yükleme servisi yapılandırılmamış.");
    }
}
