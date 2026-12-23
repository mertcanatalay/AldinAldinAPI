using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Abstractions.Storage;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Products.Commands;

// ---- POST /seller/listings   { productId, sku, price, oldPrice?, stock, status?, freeShipping, shipsToday }
// Katalogda zaten olan bir ürünü satıcının kendi fiyatı ve stoğuyla satmaya başlaması (yeni ürün açmadan).
public record CreateListingCommand(
    Guid ProductId, string Sku, decimal Price, decimal? OldPrice, int Stock, string? Status, bool FreeShipping, bool ShipsToday)
    : IRequest<ProductDto>;

public class CreateListingHandler(
    IProductReadRepository productRead, IProductWriteRepository productWrite, IListingReadRepository listingRead,
    IStoreReadRepository storeRead, ICurrentUserService current) : IRequestHandler<CreateListingCommand, ProductDto>
{
    public async Task<ProductDto> Handle(CreateListingCommand r, CancellationToken ct)
    {
        var store = await storeRead.GetByOwnerAsync(current.RequiredUserId, tracking: true, ct: ct);
        var product = await productRead.GetWhere(p => p.Id == r.ProductId).WithDetails().FirstOrDefaultAsync(ct)
                      ?? throw new NotFoundException("Ürün bulunamadı.");

        if (product.Listings.Any(l => l.StoreId == store.Id))
            throw new BusinessException("Bu ürünü zaten satıyorsunuz. Fiyat ve stoğu Ürünler sayfasından güncelleyebilirsiniz.");
        var parent = product.Category.Parent?.Name ?? product.Category.Name;
        if (!CategoryRules.AllowsCategory(store.StoreType, parent))
            throw new BusinessException($"Mağaza türünüz '{store.StoreType}' olduğu için '{parent}' kategorisinde satış yapamazsınız.");

        var sku = r.Sku.Trim();
        if (await listingRead.AnyAsync(l => l.StoreId == store.Id && l.Sku == sku, ct))
            throw new BusinessException($"'{sku}' stok kodu mağazanızda başka bir üründe kullanılıyor.");

        var listing = new Listing
        {
            Product = product, Store = store, Sku = sku, Price = r.Price, OldPrice = r.OldPrice, Stock = r.Stock,
            Status = EnumText.ToProductStatus(r.Status), FreeShipping = r.FreeShipping, ShipsToday = r.ShipsToday
        };
        product.Listings.Add(listing);
        await productWrite.SaveAsync(ct);
        return product.ToDto(listing, store.Id);
    }
}
