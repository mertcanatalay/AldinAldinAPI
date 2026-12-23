namespace AldinAldinAPI.Infrastructure.Services.Storage;

public class CloudinaryOptions
{
    public const string SectionName = "Cloudinary";

    public string CloudName { get; set; } = "";
    public string ApiKey { get; set; } = "";
    /// Gizli: appsettings'e değil user-secrets / ortam değişkenine yazılır
    public string ApiSecret { get; set; } = "";
    /// Tüm görseller bu klasörün altına yüklenir: aldinaldin/products, aldinaldin/stores
    public string RootFolder { get; set; } = "aldinaldin";
    /// Yüklemede uzun kenar bu boyuta indirilir (ücretsiz kotada depolama tasarrufu)
    public int MaxDimension { get; set; } = 1600;

    public bool IsConfigured => CloudName.Length > 0 && ApiKey.Length > 0 && ApiSecret.Length > 0;
}
