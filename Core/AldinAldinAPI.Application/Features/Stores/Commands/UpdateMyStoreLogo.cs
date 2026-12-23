using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Abstractions.Storage;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Stores.Commands;

// ---- PUT /seller/store/logo   (önce POST /files ile yüklenir, dönen url buraya verilir; null = logoyu kaldır)
public record UpdateMyStoreLogoCommand(string? LogoUrl) : IRequest<SellerStoreDto>;

public class UpdateMyStoreLogoHandler(
    IStoreReadRepository read, IStoreWriteRepository write, IListingReadRepository listingRead,
    ICurrentUserService current, IFileStorage storage) : IRequestHandler<UpdateMyStoreLogoCommand, SellerStoreDto>
{
    public async Task<SellerStoreDto> Handle(UpdateMyStoreLogoCommand r, CancellationToken ct)
    {
        var store = await read.GetByOwnerAsync(current.RequiredUserId, tracking: true, ct: ct);
        var oldUrl = store.LogoUrl;
        store.LogoUrl = string.IsNullOrWhiteSpace(r.LogoUrl) ? null : r.LogoUrl.Trim();
        await write.SaveAsync(ct);

        // eski logo kaydedildikten sonra depodan silinir (başka depoya / hazır görsele aitse dokunulmaz)
        if (oldUrl is not null && oldUrl != store.LogoUrl && storage.IsOwnUrl(oldUrl))
            await storage.DeleteAsync(oldUrl, ct);

        var count = await listingRead.GetWhere(p => p.StoreId == store.Id, false).CountAsync(ct);
        return store.ToOwnerDto(count);
    }
}
