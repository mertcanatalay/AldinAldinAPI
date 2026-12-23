using AldinAldinAPI.Application.Abstractions.Token;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Constants;
using AldinAldinAPI.Domain.Entities.Identity;
using AldinAldinAPI.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace AldinAldinAPI.Application.Features.Auth.Commands;

public record RegisterCommand(
    string FirstName, string LastName, string Email, string Phone, string Password, string? Password2,
    string Role = "buyer",
    // satıcı alanları (UI kayıt formundaki name'ler)
    string? StoreName = null, string? StoreDescription = null, string? StoreType = null, string? Website = null,
    string? CompanyType = null, string? CompanyTitle = null, string? TaxOffice = null, string? TaxNo = null,
    string? Mersis = null, string? CompanyAddress = null, string? City = null, string? District = null,
    string? PostalCode = null, string? Iban = null, string? AccountHolder = null)
    : IRequest<AuthResponse>;

public class RegisterHandler(
    UserManager<User> userManager, ITokenHandler tokenHandler,
    IStoreWriteRepository storeWrite, INotificationPreferenceWriteRepository prefWrite)
    : IRequestHandler<RegisterCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(RegisterCommand r, CancellationToken ct)
    {
        if (r.Password2 is not null && r.Password != r.Password2)
            throw new BusinessException("Şifreler eşleşmiyor.");

        var isSeller = string.Equals(r.Role, "seller", StringComparison.OrdinalIgnoreCase);
        if (isSeller && (string.IsNullOrWhiteSpace(r.StoreName) || string.IsNullOrWhiteSpace(r.City)))
            throw new BusinessException("Satıcı kaydı için mağaza adı ve il zorunludur.");

        var user = new User
        {
            FirstName = r.FirstName.Trim(), LastName = r.LastName.Trim(),
            Email = r.Email.Trim(), UserName = r.Email.Trim(), PhoneNumber = r.Phone
        };

        AuthHelper.EnsureSucceeded(await userManager.CreateAsync(user, r.Password));
        AuthHelper.EnsureSucceeded(await userManager.AddToRoleAsync(user, isSeller ? Roles.Seller : Roles.Buyer));

        await prefWrite.AddAsync(new NotificationPreference { UserId = user.Id }, ct);
        if (isSeller)
        {
            await storeWrite.AddAsync(new Store
            {
                OwnerId = user.Id, Name = r.StoreName!.Trim(), Slug = Slug.Unique(r.StoreName),
                Description = Clean(r.StoreDescription), StoreType = Clean(r.StoreType), Website = Clean(r.Website),
                City = r.City!.Trim(),
                CompanyType = Clean(r.CompanyType), CompanyTitle = Clean(r.CompanyTitle), TaxOffice = Clean(r.TaxOffice),
                TaxNumber = Clean(r.TaxNo), MersisNo = Clean(r.Mersis), CompanyAddress = Clean(r.CompanyAddress),
                CompanyDistrict = Clean(r.District), CompanyPostalCode = Clean(r.PostalCode),
                Iban = string.IsNullOrWhiteSpace(r.Iban) ? null : r.Iban.Replace(" ", "").ToUpperInvariant(),
                AccountHolder = Clean(r.AccountHolder)
            }, ct);
        }
        await storeWrite.SaveAsync(ct);

        return await AuthHelper.IssueTokenAsync(userManager, tokenHandler, user);
    }

    private static string? Clean(string? v) => string.IsNullOrWhiteSpace(v) ? null : v.Trim();
}
