namespace AldinAldinAPI.Redis;

public class RedisOptions
{
    public const string SectionName = "Redis";

    public string ConnectionString { get; set; } = "localhost:6379";
    /// Aynı Redis'i paylaşan uygulamalardan ayırmak için tüm anahtarların öneki
    public string KeyPrefix { get; set; } = "aldinaldin:";
    /// Sepet son değişiklikten bu kadar gün sonra silinir
    public int CartTtlDays { get; set; } = 30;
}
