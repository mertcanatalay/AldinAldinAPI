using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Locations.Queries;

// ---- GET /locations/cities  (plaka sırasıyla 81 il)
public record GetCitiesQuery : IRequest<List<CityDto>>;

public class GetCitiesHandler(ICityReadRepository read) : IRequestHandler<GetCitiesQuery, List<CityDto>>
{
    public Task<List<CityDto>> Handle(GetCitiesQuery r, CancellationToken ct) =>
        read.GetAll(false).OrderBy(c => c.PlateCode)
            .Select(c => new CityDto(c.Id, c.PlateCode, c.Name)).ToListAsync(ct);
}
