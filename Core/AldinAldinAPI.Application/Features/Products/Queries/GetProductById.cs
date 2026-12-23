using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Products.Queries;

// ---- GET /products/{id}
public record GetProductByIdQuery(Guid Id) : IRequest<ProductDto>;

public class GetProductByIdHandler(IProductReadRepository read) : IRequestHandler<GetProductByIdQuery, ProductDto>
{
    public async Task<ProductDto> Handle(GetProductByIdQuery r, CancellationToken ct)
    {
        var product = await read.GetWhere(p => p.Id == r.Id, false).WithDetails().FirstOrDefaultAsync(ct)
                      ?? throw new NotFoundException("Ürün bulunamadı.");
        return product.ToDto();
    }
}
