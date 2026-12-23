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

namespace AldinAldinAPI.Application.Features.Reviews;

// ---- GET /products/{id}/reviews
public record GetProductReviewsQuery(Guid ProductId) : IRequest<List<ReviewDto>>;

public class GetProductReviewsHandler(IReviewReadRepository read) : IRequestHandler<GetProductReviewsQuery, List<ReviewDto>>
{
    public async Task<List<ReviewDto>> Handle(GetProductReviewsQuery r, CancellationToken ct) =>
        (await read.GetWhere(x => x.ProductId == r.ProductId, false).Include(x => x.User)
            .OrderByDescending(x => x.CreatedAt).ToListAsync(ct))
        .Select(x => x.ToDto()).ToList();
}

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

// ---- POST /products/{id}/reviews  (sadece ürünü teslim almış alıcı, ürün başına 1 yorum)
public record CreateReviewCommand(int Rating, string Comment) : IRequest<ReviewDto>
{
    public Guid ProductId { get; init; }
}

public class CreateReviewHandler(
    IReviewReadRepository reviewRead, IReviewWriteRepository reviewWrite, IProductReadRepository productRead,
    IOrderItemReadRepository orderItemRead, INotificationWriteRepository notificationWrite, ICurrentUserService current)
    : IRequestHandler<CreateReviewCommand, ReviewDto>
{
    public async Task<ReviewDto> Handle(CreateReviewCommand r, CancellationToken ct)
    {
        if (r.Rating is < 1 or > 5) throw new BusinessException("Puan 1 ile 5 arasında olmalı.");
        var userId = current.RequiredUserId;

        var product = await productRead.GetWhere(p => p.Id == r.ProductId)
                          .FirstOrDefaultAsync(ct) ?? throw new NotFoundException("Ürün bulunamadı.");

        if (await reviewRead.AnyAsync(x => x.ProductId == r.ProductId && x.UserId == userId, ct))
            throw new BusinessException("Bu ürünü zaten değerlendirdiniz.");

        // yorum, ürünü teslim aldığı satıcının sipariş kalemine bağlanır (o satıcının panelinde görünür)
        var orderItem = await orderItemRead.GetWhere(i => i.ProductId == r.ProductId
                && i.Order.UserId == userId && i.Shipment.Status == OrderStatus.Delivered, false)
            .Include(i => i.Store).OrderByDescending(i => i.CreatedAt).FirstOrDefaultAsync(ct)
            ?? throw new BusinessException("Sadece teslim aldığınız ürünleri değerlendirebilirsiniz.");

        var review = new Review
        {
            ProductId = product.Id, UserId = userId, OrderItemId = orderItem.Id,
            Rating = r.Rating, Comment = r.Comment.Trim()
        };
        await reviewWrite.AddAsync(review, ct);

        // ürün puanını güncelle (denormalize alan)
        var total = product.Rating * product.ReviewCount + r.Rating;
        product.ReviewCount++;
        product.Rating = Math.Round(total / product.ReviewCount, 1);

        await notificationWrite.AddAsync(new Notification
        {
            UserId = orderItem.Store.OwnerId, Type = NotificationType.Review,
            Title = "Yeni değerlendirme", Message = $"{product.Name} için {r.Rating} yıldızlı yeni bir yorum var.",
            Link = "/seller/reviews"
        }, ct);

        await reviewWrite.SaveAsync(ct);
        var saved = await reviewRead.GetWhere(x => x.Id == review.Id, false).Include(x => x.User).FirstAsync(ct);
        return saved.ToDto();
    }
}

/// Satıcının sorumlu olduğu yorumlar: kendi sattığı kalemlere yazılanlar
/// (sipariş kalemi olmayan eski yorumlar katalog sahibi mağazaya düşer)
internal static class SellerReviewScope
{
    public static IQueryable<Review> OfStore(this IQueryable<Review> q, Guid storeId) =>
        q.Where(x => x.OrderItem != null ? x.OrderItem.StoreId == storeId : x.Product.OwnerStoreId == storeId);
}

// ---- GET /seller/reviews
public record GetSellerReviewsQuery : IRequest<List<ProductReviewDto>>;

public class GetSellerReviewsHandler(IReviewReadRepository read, IStoreReadRepository storeRead, ICurrentUserService current)
    : IRequestHandler<GetSellerReviewsQuery, List<ProductReviewDto>>
{
    public async Task<List<ProductReviewDto>> Handle(GetSellerReviewsQuery r, CancellationToken ct)
    {
        var store = await storeRead.GetByOwnerAsync(current.RequiredUserId, ct: ct);
        var list = await read.GetWhere(x => true, false).OfStore(store.Id)
            .Include(x => x.User).Include(x => x.Product).ThenInclude(p => p.Images)
            .OrderByDescending(x => x.CreatedAt).ToListAsync(ct);
        return list.Select(x => x.ToProductReviewDto()).ToList();
    }
}

// ---- POST /seller/reviews/{id}/reply
public record ReplyReviewCommand(string Reply) : IRequest
{
    public Guid ReviewId { get; init; }
}

public class ReplyReviewHandler(
    IReviewReadRepository read, IReviewWriteRepository write, IStoreReadRepository storeRead, ICurrentUserService current)
    : IRequestHandler<ReplyReviewCommand>
{
    public async Task Handle(ReplyReviewCommand r, CancellationToken ct)
    {
        var store = await storeRead.GetByOwnerAsync(current.RequiredUserId, ct: ct);
        var review = await read.GetWhere(x => x.Id == r.ReviewId).OfStore(store.Id).FirstOrDefaultAsync(ct)
                     ?? throw new NotFoundException("Yorum bulunamadı.");

        review.SellerReply = r.Reply.Trim();
        review.RepliedAt = DateTime.UtcNow;
        await write.SaveAsync(ct);
    }
}
