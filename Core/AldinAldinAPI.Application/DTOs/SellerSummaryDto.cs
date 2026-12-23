namespace AldinAldinAPI.Application.DTOs;

/// Satıcı menü rozetleri ve bildirim zili
public record SellerSummaryDto(int PendingOrders, int PendingReturns, int UnansweredReviews, int UnreadNotifications);
