using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Features.Reviews;
using AldinAldinAPI.Application.Features.Seller;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Orders;

// ---- GET /seller/orders?status=&search=&page=&pageSize=   (durum: satıcının kendi paketinin durumu)
public record GetSellerOrdersPageQuery(string? Status, string? Search, int Page = 1, int PageSize = SellerPaging.DefaultPageSize)
    : IRequest<PagedResult<OrderDto>>;

public class GetSellerOrdersPageHandler(
    IOrderReadRepository read, IShipmentReadRepository shipmentRead, IStoreReadRepository storeRead, ICurrentUserService current)
    : IRequestHandler<GetSellerOrdersPageQuery, PagedResult<OrderDto>>
{
    public async Task<PagedResult<OrderDto>> Handle(GetSellerOrdersPageQuery r, CancellationToken ct)
    {
        var (page, size) = SellerPaging.Normalize(r.Page, r.PageSize);
        var store = await storeRead.GetByOwnerAsync(current.RequiredUserId, ct: ct);
        var term = SellerPaging.Term(r.Search);

        // her siparişte mağazanın tek paketi var: sayım ve filtre paket üzerinden
        var shipments = shipmentRead.GetWhere(s => s.StoreId == store.Id, false);
        if (term is not null)
            shipments = shipments.Where(s => s.Order.OrderNo.ToLower().Contains(term) || s.Order.ShippingFullName.ToLower().Contains(term));

        var counts = (await shipments.GroupBy(s => s.Status).Select(g => new { g.Key, Count = g.Count() }).ToListAsync(ct))
            .ToDictionary(x => x.Key.ToText(), x => x.Count).WithAll();

        if (!string.IsNullOrWhiteSpace(r.Status) && r.Status != SellerPaging.All)
        {
            var status = EnumText.ToOrderStatus(r.Status);
            shipments = shipments.Where(s => s.Status == status);
        }

        var total = await shipments.CountAsync(ct);
        var ids = await shipments.OrderByDescending(s => s.Order.CreatedAt).ThenBy(s => s.OrderId)
            .Skip((page - 1) * size).Take(size).Select(s => s.OrderId).ToListAsync(ct);
        var orders = ids.Count == 0 ? [] : await read.GetWhere(o => ids.Contains(o.Id), false).WithDetails().ToListAsync(ct);
        var byId = orders.ToDictionary(o => o.Id);

        return new PagedResult<OrderDto>(ids.Where(byId.ContainsKey).Select(id => byId[id].ToDto(store.Id)).ToList(), total, page, size, counts);
    }
}
