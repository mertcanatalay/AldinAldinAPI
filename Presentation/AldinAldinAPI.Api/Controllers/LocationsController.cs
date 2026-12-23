using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Features.Locations.Queries;
using AldinAldinAPI.Application.Features.Locations;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AldinAldinAPI.Api.Controllers;

[ApiController]
[Route("api/locations")]
public class LocationsController(IMediator mediator) : ControllerBase
{
    [HttpGet("cities")]
    [ResponseCache(Duration = 86400)]
    public Task<List<CityDto>> GetCities() => mediator.Send(new GetCitiesQuery());

    [HttpGet("cities/{plateCode:int}/districts")]
    [ResponseCache(Duration = 86400)]
    public Task<List<DistrictDto>> GetDistricts(int plateCode) => mediator.Send(new GetDistrictsQuery(plateCode));
}
