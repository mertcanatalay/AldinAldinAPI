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
