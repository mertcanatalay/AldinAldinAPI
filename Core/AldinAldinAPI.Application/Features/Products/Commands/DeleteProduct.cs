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

// ---- DELETE /products/{id}  (satıcı bu ürünü satmayı bırakır: teklifi silinir, soft delete)
// Katalog ürünü başka satıcılar satmaya devam ediyorsa kalır; katalog sahipliği en eski teklif sahibine geçer.
// Ürünü satan kimse kalmadıysa katalog ürünü de silinir.
public record DeleteProductCommand(Guid Id) : IRequest;

public class DeleteProductHandler(
    IProductReadRepository read, IProductWriteRepository write, IStoreReadRepository storeRead, ICurrentUserService current)
    : IRequestHandler<DeleteProductCommand>
{
    public async Task Handle(DeleteProductCommand r, CancellationToken ct)
    {
        var store = await storeRead.GetByOwnerAsync(current.RequiredUserId, ct: ct);
        var product = await read.GetWhere(p => p.Id == r.Id).Include(p => p.Listings).FirstOrDefaultAsync(ct)
                      ?? throw new NotFoundException("Ürün bulunamadı.");
        var listing = product.Listings.FirstOrDefault(l => l.StoreId == store.Id)
                      ?? throw new ForbiddenException("Bu ürün sizin mağazanızda satılmıyor.");

        listing.Status = ProductStatus.Archived;
        listing.IsDeleted = true;

        var others = product.Listings.Where(l => l.Id != listing.Id).OrderBy(l => l.CreatedAt).ToList();
        if (others.Count == 0) write.Remove(product);
        else if (product.OwnerStoreId == store.Id) product.OwnerStoreId = others[0].StoreId;

        await write.SaveAsync(ct);
    }
}
