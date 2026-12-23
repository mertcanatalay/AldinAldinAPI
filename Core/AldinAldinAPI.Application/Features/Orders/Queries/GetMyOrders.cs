using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace AldinAldinAPI.Application.Features.Orders.Queries;

// ---- GET /orders/me?status=&page=&pageSize=
// status: sipariş durumu metni ya da "Devam Eden" (Hazırlanıyor + Kargoda). Counts: durum sayıları + "Devam Eden" + "Tümü"
public record GetMyOrdersQuery(string? Status = null, int Page = 1, int PageSize = 10) : IRequest<PagedResult<OrderDto>>;

public class GetMyOrdersHandler(IOrderReadRepository read, ICurrentUserService current)
    : IRequestHandler<GetMyOrdersQuery, PagedResult<OrderDto>>
{
    public const string Active = "Devam Eden";

    public async Task<PagedResult<OrderDto>> Handle(GetMyOrdersQuery r, CancellationToken ct)
    {
        var page = Math.Max(1, r.Page);
        var size = Math.Clamp(r.PageSize, 1, 50);
        var mine = read.GetWhere(o => o.UserId == current.RequiredUserId, false);

        var byStatus = await mine.GroupBy(o => o.Status).Select(g => new { g.Key, Count = g.Count() }).ToListAsync(ct);
        var counts = byStatus.ToDictionary(x => x.Key.ToText(), x => x.Count);
        counts[Active] = byStatus.Where(x => x.Key is OrderStatus.Preparing or OrderStatus.Shipped).Sum(x => x.Count);
        counts["Tümü"] = byStatus.Sum(x => x.Count);

        var q = r.Status switch
        {
            null or "" or "Tümü" => mine,
            Active => mine.Where(o => o.Status == OrderStatus.Preparing || o.Status == OrderStatus.Shipped),
            _ => ByStatus(mine, EnumText.ToOrderStatus(r.Status)),
        };
        var total = await q.CountAsync(ct);
        var list = await q.WithDetails().OrderByDescending(o => o.CreatedAt).ThenBy(o => o.Id)
            .Skip((page - 1) * size).Take(size).ToListAsync(ct);
        return new PagedResult<OrderDto>(list.Select(o => o.ToDto()).ToList(), total, page, size, counts);
    }

    private static IQueryable<Order> ByStatus(IQueryable<Order> q, OrderStatus status) => q.Where(o => o.Status == status);
}
