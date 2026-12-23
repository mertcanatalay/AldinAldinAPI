using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class ShipmentReadRepository(AldinAldinDbContext context) : ReadRepository<Shipment>(context), IShipmentReadRepository { }
