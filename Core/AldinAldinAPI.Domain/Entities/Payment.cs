using AldinAldinAPI.Domain.Entities.Common;
using AldinAldinAPI.Domain.Enums;

namespace AldinAldinAPI.Domain.Entities;

public class Payment : BaseEntity
{
    public Guid OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public string? Provider { get; set; }          // iyzico, stripe...
    public string? TransactionId { get; set; }
    public string? CardLast4 { get; set; }
    public int Installment { get; set; } = 1;
    public DateTime? PaidAt { get; set; }
}
