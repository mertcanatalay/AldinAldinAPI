namespace AldinAldinAPI.Application.DTOs;

public record ProductReviewDto(
    Guid Id, Guid ProductId, string ProductName, string Image, string Author, int Rating, string Comment,
    DateTime Date, string? Reply);
