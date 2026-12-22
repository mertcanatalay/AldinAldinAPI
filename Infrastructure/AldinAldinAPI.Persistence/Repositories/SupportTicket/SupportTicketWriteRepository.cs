using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class SupportTicketWriteRepository(AldinAldinDbContext context) : WriteRepository<SupportTicket>(context), ISupportTicketWriteRepository { }
