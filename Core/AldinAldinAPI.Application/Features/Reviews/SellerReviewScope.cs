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

namespace AldinAldinAPI.Application.Features.Reviews;

/// Satıcının sorumlu olduğu yorumlar: kendi sattığı kalemlere yazılanlar
/// (sipariş kalemi olmayan eski yorumlar katalog sahibi mağazaya düşer)
internal static class SellerReviewScope
{
    public static IQueryable<Review> OfStore(this IQueryable<Review> q, Guid storeId) =>
        q.Where(x => x.OrderItem != null ? x.OrderItem.StoreId == storeId : x.Product.OwnerStoreId == storeId);
}
