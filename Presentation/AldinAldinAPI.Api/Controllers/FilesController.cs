using AldinAldinAPI.Application.Features.Files.Commands;
using AldinAldinAPI.Application.Features.Files.Queries;
using AldinAldinAPI.Application.Features.Files;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AldinAldinAPI.Api.Controllers;

[ApiController]
[Route("api/files")]
public class FilesController(IMediator mediator) : ControllerBase
{
    /// <summary>Fotoğraf yükler (JPG/PNG/WEBP, en fazla 5 MB). folder: products | stores</summary>
    [Authorize]
    [HttpPost]
    [RequestSizeLimit(ImageRules.MaxBytes + 64 * 1024)]
    public async Task<UploadResult> Upload(IFormFile file, [FromForm] string folder, CancellationToken ct)
    {
        await using var stream = file.OpenReadStream();
        return await mediator.Send(new UploadImageCommand(stream, file.Length, folder), ct);
    }

    /// <summary>SFTP'deki fotoğrafı döner (herkese açık; dosya adları tahmin edilemez GUID)</summary>
    [HttpGet("{**path}")]
    [ResponseCache(Duration = 31536000, Location = ResponseCacheLocation.Any)]   // dosyalar değişmez, yeni yükleme = yeni ad
    public async Task<IActionResult> Get(string path, CancellationToken ct)
    {
        var file = await mediator.Send(new GetFileQuery(path), ct);
        return File(file.Content, file.ContentType);
    }
}
