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

// ---- GET /orders/{orderNo}  (siparişin sahibi ya da içinde ürünü olan satıcı görebilir)
public record GetOrderByNoQuery(string OrderNo) : IRequest<OrderDto>;

public class GetOrderByNoHandler(IOrderReadRepository read, IStoreReadRepository storeRead, ICurrentUserService current)
    : IRequestHandler<GetOrderByNoQuery, OrderDto>
{
    public async Task<OrderDto> Handle(GetOrderByNoQuery r, CancellationToken ct)
    {
        var userId = current.RequiredUserId;
        var order = await read.GetWhere(o => o.OrderNo == r.OrderNo, false).WithDetails().FirstOrDefaultAsync(ct)
                    ?? throw new NotFoundException("Sipariş bulunamadı.");

        if (order.UserId == userId) return order.ToDto();

        var store = await storeRead.GetSingleAsync(s => s.OwnerId == userId, false, ct);
        if (store is not null && order.Items.Any(i => i.StoreId == store.Id)) return order.ToDto(store.Id);

        throw new NotFoundException("Sipariş bulunamadı.");    // başkasının siparişinin varlığını belli etme
    }
}
