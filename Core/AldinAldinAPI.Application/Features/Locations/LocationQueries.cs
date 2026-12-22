using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Locations;

// ---- GET /locations/cities  (plaka sırasıyla 81 il)
public record GetCitiesQuery : IRequest<List<CityDto>>;

public class GetCitiesHandler(ICityReadRepository read) : IRequestHandler<GetCitiesQuery, List<CityDto>>
{
    public Task<List<CityDto>> Handle(GetCitiesQuery r, CancellationToken ct) =>
        read.GetAll(false).OrderBy(c => c.PlateCode)
            .Select(c => new CityDto(c.Id, c.PlateCode, c.Name)).ToListAsync(ct);
}

// ---- GET /locations/cities/{plateCode}/districts
public record GetDistrictsQuery(int PlateCode) : IRequest<List<DistrictDto>>;

public class GetDistrictsHandler(IDistrictReadRepository read) : IRequestHandler<GetDistrictsQuery, List<DistrictDto>>
{
    public async Task<List<DistrictDto>> Handle(GetDistrictsQuery r, CancellationToken ct)
    {
        var list = await read.GetWhere(d => d.City.PlateCode == r.PlateCode, false)
            .Select(d => new DistrictDto(d.Id, d.Name)).ToListAsync(ct);
        // Türkçe alfabetik sıralama (Ç, Ş, Ü... doğru yerde)
        var tr = System.Globalization.CultureInfo.GetCultureInfo("tr-TR").CompareInfo;
        list.Sort((a, b) => tr.Compare(a.Name, b.Name));
        return list;
    }
}
