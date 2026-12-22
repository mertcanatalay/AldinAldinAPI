using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class NotificationPreferenceWriteRepository(AldinAldinDbContext context) : WriteRepository<NotificationPreference>(context), INotificationPreferenceWriteRepository { }
