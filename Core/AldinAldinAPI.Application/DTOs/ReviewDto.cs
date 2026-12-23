namespace AldinAldinAPI.Application.DTOs;

public record ReviewDto(Guid Id, string Author, int Rating, string Comment, DateTime Date, string? Reply);
