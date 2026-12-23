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

namespace AldinAldinAPI.Application.Features.Reviews.Queries;

// ---- GET /seller/reviews?filter=(Yanıt Bekleyen|Düşük Puanlı)&page=&pageSize=
public record GetSellerReviewsPageQuery(string? Filter, int Page = 1, int PageSize = SellerPaging.DefaultPageSize)
    : IRequest<PagedResult<ProductReviewDto>>;

public class GetSellerReviewsPageHandler(IReviewReadRepository read, IStoreReadRepository storeRead, ICurrentUserService current)
    : IRequestHandler<GetSellerReviewsPageQuery, PagedResult<ProductReviewDto>>
{
    public const string Unanswered = "Yanıt Bekleyen";
    public const string LowRated = "Düşük Puanlı";

    public async Task<PagedResult<ProductReviewDto>> Handle(GetSellerReviewsPageQuery r, CancellationToken ct)
    {
        var (page, size) = SellerPaging.Normalize(r.Page, r.PageSize);
        var store = await storeRead.GetByOwnerAsync(current.RequiredUserId, ct: ct);
        var all = read.GetWhere(x => true, false).OfStore(store.Id);

        var counts = new Dictionary<string, int>
        {
            [SellerPaging.All] = await all.CountAsync(ct),
            [Unanswered] = await all.CountAsync(x => x.SellerReply == null, ct),
            [LowRated] = await all.CountAsync(x => x.Rating <= 3, ct),
        };
        var average = counts[SellerPaging.All] == 0 ? 0 : await all.AverageAsync(x => (decimal)x.Rating, ct);

        var q = r.Filter switch
        {
            Unanswered => all.Where(x => x.SellerReply == null),
            LowRated => all.Where(x => x.Rating <= 3),
            _ => all,
        };
        var total = await q.CountAsync(ct);
        var list = await q.Include(x => x.User).Include(x => x.Product).ThenInclude(p => p.Images)
            .OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Id)
            .Skip((page - 1) * size).Take(size).ToListAsync(ct);

        return new PagedResult<ProductReviewDto>(list.Select(x => x.ToProductReviewDto()).ToList(), total, page, size, counts, Math.Round(average, 1));
    }
}
