using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class TrackingEventReadRepository(AldinAldinDbContext context) : ReadRepository<TrackingEvent>(context), ITrackingEventReadRepository { }
