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

namespace AldinAldinAPI.Application.Features.Reviews.Queries;

// ---- GET /products/{id}/reviews?rating=&page=&pageSize=
// Counts: yıldız dağılımı ("5".."1") + "Tümü"; Average: tüm yorumların ortalaması (rating filtresinden bağımsız)
public record GetProductReviewsQuery(Guid ProductId, int? Rating = null, int Page = 1, int PageSize = 10)
    : IRequest<PagedResult<ReviewDto>>;

public class GetProductReviewsHandler(IReviewReadRepository read) : IRequestHandler<GetProductReviewsQuery, PagedResult<ReviewDto>>
{
    public const int MaxPageSize = 50;

    public async Task<PagedResult<ReviewDto>> Handle(GetProductReviewsQuery r, CancellationToken ct)
    {
        var page = Math.Max(1, r.Page);
        var size = Math.Clamp(r.PageSize, 1, MaxPageSize);
        var all = read.GetWhere(x => x.ProductId == r.ProductId, false);

        var byStar = await all.GroupBy(x => x.Rating).Select(g => new { g.Key, Count = g.Count() }).ToListAsync(ct);
        var counts = Enumerable.Range(1, 5).ToDictionary(s => s.ToString(), s => byStar.FirstOrDefault(x => x.Key == s)?.Count ?? 0);
        var totalAll = byStar.Sum(x => x.Count);
        counts["Tümü"] = totalAll;
        var average = totalAll == 0 ? 0 : Math.Round((decimal)byStar.Sum(x => x.Key * x.Count) / totalAll, 1);

        var q = r.Rating is >= 1 and <= 5 ? all.Where(x => x.Rating == r.Rating) : all;
        var total = r.Rating is >= 1 and <= 5 ? counts[r.Rating.Value.ToString()] : totalAll;
        var list = await q.Include(x => x.User).OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Id)
            .Skip((page - 1) * size).Take(size).ToListAsync(ct);

        return new PagedResult<ReviewDto>(list.Select(x => x.ToDto()).ToList(), total, page, size, counts, average);
    }
}
