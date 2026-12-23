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

// ---- GET /products/{id}/reviews/eligibility  (alıcı bu ürüne yorum yazabilir mi; yazamıyorsa neden)
public record ReviewEligibilityDto(bool CanReview, string? Reason);

public record GetReviewEligibilityQuery(Guid ProductId) : IRequest<ReviewEligibilityDto>;

public class GetReviewEligibilityHandler(
    IReviewReadRepository reviewRead, IOrderItemReadRepository orderItemRead, ICurrentUserService current)
    : IRequestHandler<GetReviewEligibilityQuery, ReviewEligibilityDto>
{
    public async Task<ReviewEligibilityDto> Handle(GetReviewEligibilityQuery r, CancellationToken ct)
    {
        var userId = current.RequiredUserId;
        if (await reviewRead.AnyAsync(x => x.ProductId == r.ProductId && x.UserId == userId, ct))
            return new(false, "Bu ürünü zaten değerlendirdiniz.");

        var delivered = await orderItemRead.GetSingleAsync(i => i.ProductId == r.ProductId
            && i.Order.UserId == userId && i.Shipment.Status == OrderStatus.Delivered, false, ct);
        return delivered is null
            ? new(false, "Ürünü teslim aldıktan sonra değerlendirebilirsiniz.")
            : new(true, null);
    }
}
