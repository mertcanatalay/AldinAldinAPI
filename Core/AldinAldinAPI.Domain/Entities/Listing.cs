using AldinAldinAPI.Domain.Entities.Common;
using AldinAldinAPI.Domain.Enums;

namespace AldinAldinAPI.Domain.Entities;

/// <summary>
/// Satıcı teklifi: bir mağazanın bir katalog ürününü kendi fiyatı, stoğu ve kargo koşullarıyla satması.
/// Bir mağaza aynı ürün için en fazla bir teklif açabilir. Sepet ve sipariş kalemleri teklife bağlanır.
/// </summary>
public class Listing : BaseEntity
{
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public Guid StoreId { get; set; }
    public Store Store { get; set; } = null!;

    /// Satıcının kendi stok kodu (mağaza içinde benzersiz)
    public string Sku { get; set; } = null!;
    public decimal Price { get; set; }
    public decimal? OldPrice { get; set; }
    public int Stock { get; set; }
    public int CriticalStockLevel { get; set; } = 10;
    public ProductStatus Status { get; set; } = ProductStatus.Draft;
    public bool FreeShipping { get; set; }
    public bool ShipsToday { get; set; }
}
