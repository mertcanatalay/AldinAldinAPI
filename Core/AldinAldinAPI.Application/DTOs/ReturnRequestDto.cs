namespace AldinAldinAPI.Application.DTOs;

public record ReturnRequestDto(
    Guid Id, string OrderNo, Guid ProductId, string ProductName, string Image, string CustomerName,
    string Reason, string? Note, decimal Amount, string Status, DateTime CreatedAt);
