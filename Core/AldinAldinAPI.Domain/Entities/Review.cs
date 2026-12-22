using AldinAldinAPI.Domain.Entities.Common;
using AldinAldinAPI.Domain.Entities.Identity;
using AldinAldinAPI.Domain.Enums;

namespace AldinAldinAPI.Domain.Entities;

public class Review : BaseEntity
{
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public Guid? OrderItemId { get; set; }          // doğrulanmış alıcı
    public OrderItem? OrderItem { get; set; }
    public int Rating { get; set; }                 // 1-5
    public string Comment { get; set; } = null!;
    public string? SellerReply { get; set; }
    public DateTime? RepliedAt { get; set; }
}
