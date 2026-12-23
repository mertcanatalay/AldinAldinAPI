using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Cards.Commands;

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
