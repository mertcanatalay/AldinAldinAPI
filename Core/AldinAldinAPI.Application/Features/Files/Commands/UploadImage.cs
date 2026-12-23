using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Abstractions.Storage;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.Exceptions;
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

public class UploadImageHandler(IFileStorage storage, ICurrentUserService current) : IRequestHandler<UploadImageCommand, UploadResult>
{
    public async Task<UploadResult> Handle(UploadImageCommand r, CancellationToken ct)
    {
        _ = current.RequiredUserId;

        var (content, ext) = await ImageFiles.PrepareAsync(r.Content, ct);
        return new UploadResult(await storage.UploadAsync(r.Folder, ext, content, ct));
    }
}
