using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class CartWriteRepository(AldinAldinDbContext context) : WriteRepository<Cart>(context), ICartWriteRepository { }
