using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class ReviewReadRepository(AldinAldinDbContext context) : ReadRepository<Review>(context), IReviewReadRepository { }
