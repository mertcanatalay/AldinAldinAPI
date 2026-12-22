using AldinAldinAPI.Application.Repositories;
using FluentValidation;

namespace AldinAldinAPI.Application.Common;

/// Mağaza türü = bir ana kategori adı (ya da tüm kategoriler için "Çoklu Kategori").
/// Satıcı yalnızca mağaza türünün alt kategorilerine ürün ekleyebilir.
public static class CategoryRules
{
    public const string MultiCategory = "Çoklu Kategori";

    public static bool AllowsCategory(string? storeType, string rootCategory) =>
        string.IsNullOrWhiteSpace(storeType) || storeType == MultiCategory || storeType == rootCategory;

    public static IRuleBuilderOptions<T, string?> ValidStoreType<T>(this IRuleBuilder<T, string?> rule, ICategoryReadRepository categories) =>
        rule.MustAsync(async (type, ct) => string.IsNullOrWhiteSpace(type) || type.Trim() == MultiCategory
                                           || await categories.AnyAsync(c => c.ParentId == null && c.Name == type.Trim(), ct))
            .WithMessage("Listeden geçerli bir mağaza türü seçin.");
}
