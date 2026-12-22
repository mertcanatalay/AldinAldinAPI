using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class OrderItemWriteRepository(AldinAldinDbContext context) : WriteRepository<OrderItem>(context), IOrderItemWriteRepository { }
