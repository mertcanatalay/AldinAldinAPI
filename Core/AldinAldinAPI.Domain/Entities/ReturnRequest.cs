using AldinAldinAPI.Domain.Entities.Common;
using AldinAldinAPI.Domain.Entities.Identity;
using AldinAldinAPI.Domain.Enums;

namespace AldinAldinAPI.Domain.Entities;

public class ReturnRequest : BaseEntity
{
    public Guid OrderItemId { get; set; }
    public OrderItem OrderItem { get; set; } = null!;
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public ReturnReason Reason { get; set; }
    public string? Note { get; set; }
    public int Quantity { get; set; } = 1;
    public decimal Amount { get; set; }
    public ReturnStatus Status { get; set; } = ReturnStatus.Requested;
    public string? SellerNote { get; set; }
    public DateTime? ResolvedAt { get; set; }
}
