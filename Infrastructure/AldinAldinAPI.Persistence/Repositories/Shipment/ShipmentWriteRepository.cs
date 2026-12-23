using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class ShipmentWriteRepository(AldinAldinDbContext context) : WriteRepository<Shipment>(context), IShipmentWriteRepository { }
