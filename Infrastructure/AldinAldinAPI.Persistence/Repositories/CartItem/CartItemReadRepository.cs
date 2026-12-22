using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class CartItemReadRepository(AldinAldinDbContext context) : ReadRepository<CartItem>(context), ICartItemReadRepository { }
