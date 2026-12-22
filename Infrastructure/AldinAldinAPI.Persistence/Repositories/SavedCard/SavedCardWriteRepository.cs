using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class SavedCardWriteRepository(AldinAldinDbContext context) : WriteRepository<SavedCard>(context), ISavedCardWriteRepository { }
