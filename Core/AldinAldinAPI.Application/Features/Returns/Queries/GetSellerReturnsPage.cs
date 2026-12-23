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

namespace AldinAldinAPI.Application.Features.Returns;

// ---- GET /seller/returns?status=&search=&page=&pageSize=
public record GetSellerReturnsPageQuery(string? Status, string? Search, int Page = 1, int PageSize = SellerPaging.DefaultPageSize)
    : IRequest<PagedResult<ReturnRequestDto>>;

public class GetSellerReturnsPageHandler(IReturnRequestReadRepository read, IStoreReadRepository storeRead, ICurrentUserService current)
    : IRequestHandler<GetSellerReturnsPageQuery, PagedResult<ReturnRequestDto>>
{
    public async Task<PagedResult<ReturnRequestDto>> Handle(GetSellerReturnsPageQuery r, CancellationToken ct)
    {
        var (page, size) = SellerPaging.Normalize(r.Page, r.PageSize);
        var store = await storeRead.GetByOwnerAsync(current.RequiredUserId, ct: ct);
        var term = SellerPaging.Term(r.Search);

        var q = read.GetWhere(x => x.OrderItem.StoreId == store.Id, false);
        if (term is not null)
            q = q.Where(x => x.OrderItem.Order.OrderNo.ToLower().Contains(term) || x.OrderItem.ProductName.ToLower().Contains(term)
                             || (x.User.FirstName + " " + x.User.LastName).ToLower().Contains(term));

        var counts = (await q.GroupBy(x => x.Status).Select(g => new { g.Key, Count = g.Count() }).ToListAsync(ct))
            .ToDictionary(x => x.Key.ToText(), x => x.Count).WithAll();

        if (!string.IsNullOrWhiteSpace(r.Status) && r.Status != SellerPaging.All)
        {
            var status = EnumText.ToReturnStatus(r.Status);
            q = q.Where(x => x.Status == status);
        }

        var total = await q.CountAsync(ct);
        var list = await q.WithDetails().OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Id)
            .Skip((page - 1) * size).Take(size).ToListAsync(ct);
        return new PagedResult<ReturnRequestDto>(list.Select(x => x.ToDto()).ToList(), total, page, size, counts);
    }
}
