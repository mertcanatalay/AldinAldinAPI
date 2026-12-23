namespace AldinAldinAPI.Application.DTOs;

public record DashboardDto(
    decimal MonthlyRevenue, decimal RevenueChange, int ActiveOrders, int PreparingOrders, int CatalogCount,
    int CriticalStockCount, decimal AverageBasket, decimal BasketChange, List<WeeklyRevenueDto> WeeklyRevenue);
