using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class SavedCardReadRepository(AldinAldinDbContext context) : ReadRepository<SavedCard>(context), ISavedCardReadRepository { }
