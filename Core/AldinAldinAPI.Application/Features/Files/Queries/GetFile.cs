using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Abstractions.Storage;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.Exceptions;
using FluentValidation;
using MediatR;

namespace AldinAldinAPI.Application.Features.Files.Queries;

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
