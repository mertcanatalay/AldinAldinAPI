using AldinAldinAPI.Application.Exceptions;

namespace AldinAldinAPI.Application.Common;

/// Yüklenen fotoğrafın türünü uzantıya / Content-Type'a güvenmeden ilk byte'larından belirler
public static class ImageFiles
{
    public const long MaxBytes = 5 * 1024 * 1024;   // 5 MB

    /// <returns>Baştan okunabilir içerik ve uzantı (.jpg/.png/.webp); desteklenmeyen türde BusinessException</returns>
    public static async Task<(Stream Content, string Extension)> PrepareAsync(Stream source, CancellationToken ct)
    {
        var header = new byte[12];
        var read = await source.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false, ct);
        var ext = Detect(header.AsSpan(0, read))
                  ?? throw new BusinessException("Sadece JPG, PNG veya WEBP fotoğraf yükleyebilirsiniz.");

        if (source.CanSeek)
        {
            source.Position = 0;
            return (source, ext);
        }
        var ms = new MemoryStream();
        ms.Write(header, 0, read);
        await source.CopyToAsync(ms, ct);
        ms.Position = 0;
        return (ms, ext);
    }

    private static string? Detect(ReadOnlySpan<byte> h) =>
        h.Length >= 3 && h[0] == 0xFF && h[1] == 0xD8 && h[2] == 0xFF ? ".jpg"
        : h.Length >= 8 && h[..8].SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }) ? ".png"
        : h.Length >= 12 && h[..4].SequenceEqual("RIFF"u8) && h[8..12].SequenceEqual("WEBP"u8) ? ".webp"
        : null;
}
