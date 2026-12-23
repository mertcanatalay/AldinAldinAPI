using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Abstractions.Storage;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.Exceptions;
using FluentValidation;
using MediatR;

namespace AldinAldinAPI.Application.Features.Files.Commands;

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
