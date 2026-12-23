namespace AldinAldinAPI.Application.DTOs;

public record NotificationDto(Guid Id, string Type, string Title, string Message, DateTime Date, bool Read, string? Link);
