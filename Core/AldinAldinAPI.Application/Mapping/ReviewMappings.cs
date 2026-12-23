using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Domain.Entities.Identity;

namespace AldinAldinAPI.Application.Mapping;

public static partial class Mappings
{
    // Include: User
    public static ReviewDto ToDto(this Review r) =>
        new(r.Id, AuthorName(r.User), r.Rating, r.Comment, r.CreatedAt, r.SellerReply);

    // Include: User, Product.Images
    public static ProductReviewDto ToProductReviewDto(this Review r) => new(
        r.Id, r.ProductId, r.Product.Name, r.Product.MainImage(), AuthorName(r.User), r.Rating, r.Comment,
        r.CreatedAt, r.SellerReply);

    // "Zeynep K." şeklinde kısaltılmış isim
    private static string AuthorName(User u) =>
        string.IsNullOrEmpty(u.LastName) ? u.FirstName : $"{u.FirstName} {u.LastName[0]}.";
}
