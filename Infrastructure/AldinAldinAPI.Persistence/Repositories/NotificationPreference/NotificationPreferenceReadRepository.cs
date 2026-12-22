using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class NotificationPreferenceReadRepository(AldinAldinDbContext context) : ReadRepository<NotificationPreference>(context), INotificationPreferenceReadRepository { }
