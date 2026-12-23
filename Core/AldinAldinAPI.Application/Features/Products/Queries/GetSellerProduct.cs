using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Products.Queries;

// ---- GET /seller/products/{id}  (ürün düzenleme formu: satıcının kendi teklifiyle)
public record GetSellerProductQuery(Guid Id) : IRequest<ProductDto>;

public class GetSellerProductHandler(IProductReadRepository read, IStoreReadRepository storeRead, ICurrentUserService current)
    : IRequestHandler<GetSellerProductQuery, ProductDto>
{
    public async Task<ProductDto> Handle(GetSellerProductQuery r, CancellationToken ct)
    {
        var store = await storeRead.GetByOwnerAsync(current.RequiredUserId, ct: ct);
        var product = await read.GetWhere(p => p.Id == r.Id, false).WithDetails().FirstOrDefaultAsync(ct)
                      ?? throw new NotFoundException("Ürün bulunamadı.");
        var listing = product.Listings.FirstOrDefault(l => l.StoreId == store.Id)
                      ?? throw new NotFoundException("Bu ürün için mağazanızda bir teklif bulunamadı.");
        return product.ToDto(listing, store.Id);
    }
}
