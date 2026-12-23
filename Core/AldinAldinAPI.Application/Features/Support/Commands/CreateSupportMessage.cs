using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using MediatR;

namespace AldinAldinAPI.Application.Features.Support.Commands;

// ---- POST /support/messages   (UI ContactPage: name, email, topic, orderNo, message) — girişsiz de kullanılabilir
public record CreateSupportMessageCommand(string Name, string Email, string Topic, string Message, string? OrderNo) : IRequest;

public class CreateSupportMessageHandler(ISupportTicketWriteRepository write, ICurrentUserService current)
    : IRequestHandler<CreateSupportMessageCommand>
{
    public async Task Handle(CreateSupportMessageCommand r, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(r.Message) || string.IsNullOrWhiteSpace(r.Email))
            throw new BusinessException("E-posta ve mesaj zorunludur.");

        await write.AddAsync(new SupportTicket
        {
            UserId = current.UserId, FullName = r.Name.Trim(), Email = r.Email.Trim(), Subject = r.Topic,
            Message = r.Message.Trim(), OrderNo = string.IsNullOrWhiteSpace(r.OrderNo) ? null : r.OrderNo.Trim()
        }, ct);
        await write.SaveAsync(ct);
    }
}
