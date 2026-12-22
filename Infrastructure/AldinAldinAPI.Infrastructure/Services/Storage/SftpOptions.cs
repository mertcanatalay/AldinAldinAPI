namespace AldinAldinAPI.Infrastructure.Services.Storage;

public class SftpOptions
{
    public const string SectionName = "Sftp";

    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 22;
    public string Username { get; set; } = null!;
    public string Password { get; set; } = null!;
    /// <summary>Kullanıcının yazabildiği kök klasör (container: /home/foto_user/upload -> chroot'ta "/upload")</summary>
    public string RootPath { get; set; } = "/upload";
    public int TimeoutSeconds { get; set; } = 10;
}
