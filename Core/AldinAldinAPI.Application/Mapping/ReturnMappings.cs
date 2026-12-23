using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Domain.Entities;

namespace AldinAldinAPI.Application.Mapping;

public static partial class Mappings
{
    // Include: OrderItem.Order, User
    public static ReturnRequestDto ToDto(this ReturnRequest r) => new(
        r.Id, r.OrderItem.Order.OrderNo, r.OrderItem.ProductId, r.OrderItem.ProductName, r.OrderItem.ImageUrl,
        $"{r.User.FirstName} {r.User.LastName}", r.Reason.ToText(), r.Note, r.Amount, r.Status.ToText(), r.CreatedAt);
}
