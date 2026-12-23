using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Addresses.Queries;

// ---- GET /addresses
public record GetMyAddressesQuery : IRequest<List<AddressDto>>;

public class GetMyAddressesHandler(IAddressReadRepository read, ICurrentUserService current)
    : IRequestHandler<GetMyAddressesQuery, List<AddressDto>>
{
    public async Task<List<AddressDto>> Handle(GetMyAddressesQuery r, CancellationToken ct)
    {
        var list = await read.GetWhere(a => a.UserId == current.RequiredUserId, false)
            .OrderByDescending(a => a.IsDefault).ThenBy(a => a.CreatedAt).ToListAsync(ct);
        return list.Select(a => a.ToDto()).ToList();
    }
}
