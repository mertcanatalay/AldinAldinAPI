namespace AldinAldinAPI.Application.Abstractions.Storage;

// Fotoğrafların saklandığı yer (şu an SFTP). Yollar depoya göreli: "products/2026/12/<guid>.jpg"
public interface IFileStorage
{
    Task UploadAsync(string path, Stream content, CancellationToken ct = default);

    /// <returns>Dosya yoksa null</returns>
    Task<Stream?> OpenReadAsync(string path, CancellationToken ct = default);

    Task DeleteAsync(string path, CancellationToken ct = default);
}
