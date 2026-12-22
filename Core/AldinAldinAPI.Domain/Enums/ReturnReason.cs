namespace AldinAldinAPI.Domain.Enums;

public enum ReturnReason
{
    Damaged = 1,          // Hasarlı ürün
    WrongItem = 2,        // Yanlış ürün
    NotAsExpected = 3,    // Beklentimi karşılamadı
    SizeOrColor = 4,      // Beden / renk uymadı
    Other = 5             // Diğer
}
