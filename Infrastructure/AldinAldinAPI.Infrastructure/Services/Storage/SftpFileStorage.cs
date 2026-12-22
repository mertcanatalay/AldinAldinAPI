using AldinAldinAPI.Application.Abstractions.Storage;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Renci.SshNet;
using Renci.SshNet.Common;

namespace AldinAldinAPI.Infrastructure.Services.Storage;

// SftpClient thread-safe değil: her işlem kendi bağlantısını açar (fotoğraf trafiği için yeterli).
public class SftpFileStorage(IOptions<SftpOptions> options, ILogger<SftpFileStorage> logger) : IFileStorage
{
    private readonly SftpOptions _o = options.Value;

    public async Task UploadAsync(string path, Stream content, CancellationToken ct = default)
    {
        using var client = await ConnectAsync(ct);
        var full = FullPath(path);
        await EnsureDirectoryAsync(client, full[..full.LastIndexOf('/')], ct);
        await client.UploadFileAsync(content, full, ct);
    }

    public async Task<Stream?> OpenReadAsync(string path, CancellationToken ct = default)
    {
        using var client = await ConnectAsync(ct);
        var full = FullPath(path);
        if (!await client.ExistsAsync(full, ct)) return null;

        // Bağlantı kapanmadan önce belleğe al (fotoğraflar küçük, en fazla birkaç MB)
        var buffer = new MemoryStream();
        await client.DownloadFileAsync(full, buffer, ct);
        buffer.Position = 0;
        return buffer;
    }

    public async Task DeleteAsync(string path, CancellationToken ct = default)
    {
        try
        {
            using var client = await ConnectAsync(ct);
            var full = FullPath(path);
            if (await client.ExistsAsync(full, ct)) await client.DeleteFileAsync(full, ct);
        }
        catch (Exception ex) when (ex is SshException or IOException)
        {
            // Silinemeyen dosya ana işlemi bozmasın; sadece logla
            logger.LogWarning(ex, "SFTP dosyası silinemedi: {Path}", path);
        }
    }

    private async Task<SftpClient> ConnectAsync(CancellationToken ct)
    {
        var client = new SftpClient(_o.Host, _o.Port, _o.Username, _o.Password)
        {
            OperationTimeout = TimeSpan.FromSeconds(_o.TimeoutSeconds)
        };
        client.ConnectionInfo.Timeout = TimeSpan.FromSeconds(_o.TimeoutSeconds);
        await client.ConnectAsync(ct);
        return client;
    }

    private static async Task EnsureDirectoryAsync(SftpClient client, string directory, CancellationToken ct)
    {
        var current = "";
        foreach (var part in directory.Split('/', StringSplitOptions.RemoveEmptyEntries))
        {
            current += "/" + part;
            if (!await client.ExistsAsync(current, ct)) await client.CreateDirectoryAsync(current, ct);
        }
    }

    // Yol dışına çıkmayı (../) engeller
    private string FullPath(string path)
    {
        var clean = path.Replace('\\', '/').Trim('/');
        if (clean.Length == 0 || clean.Split('/').Any(p => p is "" or "." or ".."))
            throw new ArgumentException("Geçersiz dosya yolu.", nameof(path));
        return _o.RootPath.TrimEnd('/') + "/" + clean;
    }
}
