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

namespace AldinAldinAPI.Application.Features.Reviews.Commands;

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
