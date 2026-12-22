using AldinAldinAPI.Application.Repositories;
using FluentValidation;

namespace AldinAldinAPI.Application.Common;

// İl / ilçe adlarının veritabanındaki listeden seçildiğini doğrular
public static class LocationRules
{
    public static IRuleBuilderOptions<T, string?> ExistingCity<T>(this IRuleBuilder<T, string?> rule, ICityReadRepository cities) =>
        rule.MustAsync(async (city, ct) => string.IsNullOrWhiteSpace(city) || await cities.AnyAsync(c => c.Name == city.Trim(), ct))
            .WithMessage("Listeden geçerli bir il seçin.");

    /// <param name="city">İlçenin ait olması gereken il</param>
    public static IRuleBuilderOptions<T, string?> ExistingDistrict<T>(
        this IRuleBuilder<T, string?> rule, Func<T, string?> city, IDistrictReadRepository districts) =>
        rule.MustAsync(async (model, district, ct) =>
            {
                if (string.IsNullOrWhiteSpace(district)) return true;
                var cityName = city(model)?.Trim();
                return await districts.AnyAsync(d => d.Name == district.Trim() && d.City.Name == cityName, ct);
            })
            .WithMessage("Seçilen ilçe bu ile ait değil.");
}
