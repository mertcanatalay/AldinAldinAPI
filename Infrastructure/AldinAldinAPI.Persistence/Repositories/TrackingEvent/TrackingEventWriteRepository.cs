using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class TrackingEventWriteRepository(AldinAldinDbContext context) : WriteRepository<TrackingEvent>(context), ITrackingEventWriteRepository { }
