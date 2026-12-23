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

namespace AldinAldinAPI.Application.Features.Returns.Queries;

// ---- GET /returns/me?orderNo=&page=&pageSize=   (orderNo: yalnızca o siparişin talepleri — sipariş detayı)
public record GetMyReturnsQuery(string? OrderNo = null, int Page = 1, int PageSize = 10) : IRequest<PagedResult<ReturnRequestDto>>;

public class GetMyReturnsHandler(IReturnRequestReadRepository read, ICurrentUserService current)
    : IRequestHandler<GetMyReturnsQuery, PagedResult<ReturnRequestDto>>
{
    public async Task<PagedResult<ReturnRequestDto>> Handle(GetMyReturnsQuery r, CancellationToken ct)
    {
        var page = Math.Max(1, r.Page);
        var size = Math.Clamp(r.PageSize, 1, 50);
        var q = read.GetWhere(x => x.UserId == current.RequiredUserId, false);
        if (!string.IsNullOrWhiteSpace(r.OrderNo)) q = q.Where(x => x.OrderItem.Order.OrderNo == r.OrderNo.Trim());

        var total = await q.CountAsync(ct);
        var list = await q.WithDetails().OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Id)
            .Skip((page - 1) * size).Take(size).ToListAsync(ct);
        return new PagedResult<ReturnRequestDto>(list.Select(x => x.ToDto()).ToList(), total, page, size);
    }
}
