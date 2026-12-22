using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class SupportTicketReadRepository(AldinAldinDbContext context) : ReadRepository<SupportTicket>(context), ISupportTicketReadRepository { }
