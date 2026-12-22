using AldinAldinAPI.Domain.Entities.Common;
using AldinAldinAPI.Domain.Entities.Identity;
using AldinAldinAPI.Domain.Enums;

namespace AldinAldinAPI.Domain.Entities;

// İletişim sayfası mesajları
public class SupportTicket : BaseEntity
{
    public Guid? UserId { get; set; }
    public User? User { get; set; }
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Subject { get; set; } = null!;
    public string Message { get; set; } = null!;
    public string? OrderNo { get; set; }
    public SupportTicketStatus Status { get; set; } = SupportTicketStatus.Open;
    public string? Reply { get; set; }
}
