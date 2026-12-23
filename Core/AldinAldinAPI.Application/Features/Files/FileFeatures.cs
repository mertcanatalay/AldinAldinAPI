using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Abstractions.Storage;
using AldinAldinAPI.Application.Exceptions;
using FluentValidation;
using MediatR;

namespace AldinAldinAPI.Application.Features.Files;

public record UploadResult(string Url);

// ---- POST /files  (multipart: file + folder)
public record UploadImageCommand(Stream Content, long Length, string Folder) : IRequest<UploadResult>;

public static class ImageRules
{
    public const long MaxBytes = 5 * 1024 * 1024;   // 5 MB
    public static readonly string[] Folders = ["products", "stores"];
}

public class UploadImageValidator : AbstractValidator<UploadImageCommand>
{
    public UploadImageValidator()
    {
        RuleFor(x => x.Length).GreaterThan(0).WithMessage("Dosya boş.")
            .LessThanOrEqualTo(ImageRules.MaxBytes).WithMessage("Fotoğraf en fazla 5 MB olabilir.");
        RuleFor(x => x.Folder).Must(f => ImageRules.Folders.Contains(f)).WithMessage("Geçersiz klasör.");
    }
}

public class UploadImageHandler(IFileStorage storage, ICurrentUserService current) : IRequestHandler<UploadImageCommand, UploadResult>
{
    public async Task<UploadResult> Handle(UploadImageCommand r, CancellationToken ct)
    {
        _ = current.RequiredUserId;

        // Uzantıya / Content-Type'a güvenme: dosyanın ilk byte'larından türü belirle
        var header = new byte[12];
        var read = await r.Content.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false, ct);
        var ext = DetectImage(header.AsSpan(0, read))
                  ?? throw new BusinessException("Sadece JPG, PNG veya WEBP fotoğraf yükleyebilirsiniz.");

        var content = r.Content.CanSeek ? r.Content : await CopyAsync(r.Content, header, read, ct);
        if (content.CanSeek) content.Position = 0;

        return new UploadResult(await storage.UploadAsync(r.Folder, ext, content, ct));
    }

    private static string? DetectImage(ReadOnlySpan<byte> h) =>
        h.Length >= 3 && h[0] == 0xFF && h[1] == 0xD8 && h[2] == 0xFF ? ".jpg"
        : h.Length >= 8 && h[..8].SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }) ? ".png"
        : h.Length >= 12 && h[..4].SequenceEqual("RIFF"u8) && h[8..12].SequenceEqual("WEBP"u8) ? ".webp"
        : null;

    private static async Task<Stream> CopyAsync(Stream source, byte[] header, int read, CancellationToken ct)
    {
        var ms = new MemoryStream();
        ms.Write(header, 0, read);
        await source.CopyToAsync(ms, ct);
        return ms;
    }
}

// ---- GET /files/{**path}
public record GetFileQuery(string Path) : IRequest<FileResult>;
public record FileResult(Stream Content, string ContentType);

// Yalnızca dosyaları API'den sunan depolarda (SFTP) çalışır; Cloudinary görselleri kendi adresinden gelir
public class GetFileHandler(IFileStorage storage) : IRequestHandler<GetFileQuery, FileResult>
{
    public async Task<FileResult> Handle(GetFileQuery r, CancellationToken ct)
    {
        var contentType = Path.GetExtension(r.Path).ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".webp" => "image/webp",
            _ => throw new NotFoundException("Dosya bulunamadı.")
        };
        if (storage is not IReadableFileStorage readable) throw new NotFoundException("Dosya bulunamadı.");
        Stream? stream;
        try { stream = await readable.OpenReadAsync(r.Path, ct); }
        catch (ArgumentException) { stream = null; }   // geçersiz yol
        return stream is null ? throw new NotFoundException("Dosya bulunamadı.") : new FileResult(stream, contentType);
    }
}
