using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class NotificationWriteRepository(AldinAldinDbContext context) : WriteRepository<Notification>(context), INotificationWriteRepository { }
