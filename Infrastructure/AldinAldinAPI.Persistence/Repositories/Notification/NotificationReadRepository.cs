using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class NotificationReadRepository(AldinAldinDbContext context) : ReadRepository<Notification>(context), INotificationReadRepository { }
