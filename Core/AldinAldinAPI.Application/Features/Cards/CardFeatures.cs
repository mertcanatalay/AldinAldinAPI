using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Cards;

// ---- GET /users/me/cards
public record GetMyCardsQuery : IRequest<List<SavedCardDto>>;

public class GetMyCardsHandler(ISavedCardReadRepository read, ICurrentUserService current)
    : IRequestHandler<GetMyCardsQuery, List<SavedCardDto>>
{
    public async Task<List<SavedCardDto>> Handle(GetMyCardsQuery r, CancellationToken ct)
    {
        var cards = await read.GetWhere(c => c.UserId == current.RequiredUserId, false)
            .OrderByDescending(c => c.IsDefault).ThenByDescending(c => c.CreatedAt).ToListAsync(ct);
        return cards.Select(c => c.ToDto()).ToList();
    }
}

// ---- POST /users/me/cards
// UYARI: Kart numarası ve CVC hiçbir yerde saklanmaz, loglanmaz. Canlıda kart bilgisi doğrudan ödeme
// sağlayıcısına (iyzico, Stripe...) gönderilmeli; API'ye sadece sağlayıcının döndüğü token gelmeli.
public record AddCardCommand(string Holder, string Number, string Expiry, string Cvc) : IRequest<SavedCardDto>;

public class AddCardHandler(ISavedCardReadRepository read, ISavedCardWriteRepository write, ICurrentUserService current)
    : IRequestHandler<AddCardCommand, SavedCardDto>
{
    public async Task<SavedCardDto> Handle(AddCardCommand r, CancellationToken ct)
    {
        var digits = new string(r.Number.Where(char.IsDigit).ToArray());
        if (digits.Length is < 15 or > 19) throw new BusinessException("Kart numarası geçersiz.");

        var userId = current.RequiredUserId;
        var card = new SavedCard
        {
            UserId = userId,
            Holder = r.Holder.Trim(),
            Last4 = digits[^4..],
            Brand = DetectBrand(digits),
            Expiry = r.Expiry.Trim(),
            ProviderToken = "TODO-provider-token",       // ödeme sağlayıcısı entegre edilince doldurulacak
            IsDefault = !await read.AnyAsync(c => c.UserId == userId, ct)
        };
        await write.AddAsync(card, ct);
        await write.SaveAsync(ct);
        return card.ToDto();
    }

    private static CardBrand DetectBrand(string n) => n[0] switch
    {
        '4' => CardBrand.Visa,
        '5' or '2' => CardBrand.Mastercard,
        _ => CardBrand.Troy                              // Troy: 9792...
    };
}

// ---- DELETE /users/me/cards/{id}
public record DeleteCardCommand(Guid Id) : IRequest;

public class DeleteCardHandler(ISavedCardReadRepository read, ISavedCardWriteRepository write, ICurrentUserService current)
    : IRequestHandler<DeleteCardCommand>
{
    public async Task Handle(DeleteCardCommand r, CancellationToken ct)
    {
        var card = await read.GetSingleAsync(c => c.Id == r.Id && c.UserId == current.RequiredUserId, true, ct)
                   ?? throw new NotFoundException("Kart bulunamadı.");
        write.Remove(card);
        await write.SaveAsync(ct);
    }
}

// ---- PATCH /users/me/cards/{id}  { isDefault: true }
public record SetDefaultCardCommand(Guid Id) : IRequest;

public class SetDefaultCardHandler(ISavedCardReadRepository read, ISavedCardWriteRepository write, ICurrentUserService current)
    : IRequestHandler<SetDefaultCardCommand>
{
    public async Task Handle(SetDefaultCardCommand r, CancellationToken ct)
    {
        var cards = await read.GetWhere(c => c.UserId == current.RequiredUserId).ToListAsync(ct);
        if (cards.All(c => c.Id != r.Id)) throw new NotFoundException("Kart bulunamadı.");
        cards.ForEach(c => c.IsDefault = c.Id == r.Id);
        await write.SaveAsync(ct);
    }
}
