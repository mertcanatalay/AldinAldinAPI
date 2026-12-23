using AldinAldinAPI.Application.Abstractions.Cart;
using AldinAldinAPI.Application.Abstractions.Realtime;
using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Cart.Queries;

// ---- GET /cart
public record GetCartQuery : IRequest<CartDto>;

public class GetCartHandler(CartService cart) : IRequestHandler<GetCartQuery, CartDto>
{
    public Task<CartDto> Handle(GetCartQuery r, CancellationToken ct) => cart.BuildAsync(ct);
}
