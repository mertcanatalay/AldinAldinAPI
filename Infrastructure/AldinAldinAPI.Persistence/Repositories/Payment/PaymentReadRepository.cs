using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class PaymentReadRepository(AldinAldinDbContext context) : ReadRepository<Payment>(context), IPaymentReadRepository { }
