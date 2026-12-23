using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Abstractions.Storage;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.Exceptions;
using FluentValidation;
using MediatR;

namespace AldinAldinAPI.Application.Features.Files;

public record UploadResult(string Url);

// ---- POST /files  (multipart: file + folder)
public record UploadImageCommand(Stream Content, long Length, string Folder) : IRequest<UploadResult>;

public static class ImageRules
{
    public const long MaxBytes = ImageFiles.MaxBytes;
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

        var (content, ext) = await ImageFiles.PrepareAsync(r.Content, ct);
        return new UploadResult(await storage.UploadAsync(r.Folder, ext, content, ct));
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
