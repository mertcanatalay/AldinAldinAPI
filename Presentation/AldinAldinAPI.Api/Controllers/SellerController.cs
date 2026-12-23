using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Features.Catalog.Queries;
using AldinAldinAPI.Application.Features.Catalog;
using AldinAldinAPI.Application.Features.Notifications.Commands;
using AldinAldinAPI.Application.Features.Notifications.Queries;
using AldinAldinAPI.Application.Features.Notifications;
using AldinAldinAPI.Application.Features.Orders.Commands;
using AldinAldinAPI.Application.Features.Orders.Queries;
using AldinAldinAPI.Application.Features.Orders;
using AldinAldinAPI.Application.Features.Products.Commands;
using AldinAldinAPI.Application.Features.Products.Queries;
using AldinAldinAPI.Application.Features.Products;
using AldinAldinAPI.Application.Features.Returns.Commands;
using AldinAldinAPI.Application.Features.Returns.Queries;
using AldinAldinAPI.Application.Features.Returns;
using AldinAldinAPI.Application.Features.Reviews.Commands;
using AldinAldinAPI.Application.Features.Reviews.Queries;
using AldinAldinAPI.Application.Features.Reviews;
using AldinAldinAPI.Application.Features.Seller.Queries;
using AldinAldinAPI.Application.Features.Seller;
using AldinAldinAPI.Application.Features.Stores.Commands;
using AldinAldinAPI.Application.Features.Stores.Queries;
using AldinAldinAPI.Application.Features.Stores;
using AldinAldinAPI.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AldinAldinAPI.Api.Controllers;

// Satıcı paneli (UI: /seller sayfaları)
[ApiController]
[Authorize(Roles = Roles.Seller)]
[Route("api/seller")]
public class SellerController(IMediator mediator) : ControllerBase
{
    [HttpGet("dashboard")]
    public Task<DashboardDto> Dashboard() => mediator.Send(new GetDashboardQuery());

    [HttpGet("store")]
    public Task<SellerStoreDto> GetStore() => mediator.Send(new GetMyStoreQuery());

    [HttpPut("store")]
    public Task<SellerStoreDto> UpdateStore(UpdateMyStoreCommand command) => mediator.Send(command);

    [HttpPut("store/logo")]
    public Task<SellerStoreDto> UpdateStoreLogo(UpdateMyStoreLogoCommand command) => mediator.Send(command);

    [HttpGet("categories")]
    public async Task<IActionResult> Categories(CancellationToken ct) => Ok(await mediator.Send(new GetSellerCategoriesQuery(), ct));

    /// Menü rozetleri ve bildirim zili: bekleyen sipariş / iade, yanıtsız yorum, okunmamış bildirim sayıları
    [HttpGet("summary")]
    public Task<SellerSummaryDto> Summary() => mediator.Send(new GetSellerSummaryQuery());

    /// Sayfalı; sort=stock: en az stoklu önce. counts: kategori sayıları
    [HttpGet("products")]
    public Task<PagedResult<ProductDto>> Products([FromQuery] string? category, [FromQuery] string? search, [FromQuery] string? sort,
        [FromQuery] int page = 1, [FromQuery] int pageSize = SellerPaging.DefaultPageSize) =>
        mediator.Send(new GetSellerProductsPageQuery(category, search, sort, page, pageSize));

    /// Ürün düzenleme formu: ürün + satıcının kendi teklifi (canEditCatalog: katalog bilgilerini düzenleyebilir mi)
    [HttpGet("products/{id:guid}")]
    public Task<ProductDto> Product(Guid id) => mediator.Send(new GetSellerProductQuery(id));

    /// Ürün Ekle: katalogda barkod / ad / marka ile ara (ürün varsa yeni ürün açmak yerine teklif verilir)
    [HttpGet("catalog")]
    public Task<List<CatalogMatchDto>> SearchCatalog([FromQuery] string q) => mediator.Send(new SearchCatalogQuery(q));

    /// Katalogdaki mevcut bir ürünü kendi fiyat ve stoğunla satmaya başla
    [HttpPost("listings")]
    public Task<ProductDto> CreateListing(CreateListingCommand command) => mediator.Send(command);

    // ---- siparişler
    /// Sayfalı; status: satıcının paket durumu. counts: durum sayıları
    [HttpGet("orders")]
    public Task<PagedResult<OrderDto>> Orders([FromQuery] string? status, [FromQuery] string? search,
        [FromQuery] int page = 1, [FromQuery] int pageSize = SellerPaging.DefaultPageSize) =>
        mediator.Send(new GetSellerOrdersPageQuery(status, search, page, pageSize));

    // siparişte satıcının ürünü yoksa 404 döner; yanıtta sadece satıcının kalemleri bulunur
    [HttpGet("orders/{orderNo}")]
    public Task<OrderDto> Order(string orderNo) => mediator.Send(new GetOrderByNoQuery(orderNo));

    [HttpPatch("orders/{orderNo}")]
    public async Task<IActionResult> UpdateOrderStatus(string orderNo, UpdateOrderStatusCommand command)
    {
        await mediator.Send(command with { OrderNo = orderNo });
        return NoContent();
    }

    // ---- iadeler
    [HttpGet("returns")]
    public Task<PagedResult<ReturnRequestDto>> Returns([FromQuery] string? status, [FromQuery] string? search,
        [FromQuery] int page = 1, [FromQuery] int pageSize = SellerPaging.DefaultPageSize) =>
        mediator.Send(new GetSellerReturnsPageQuery(status, search, page, pageSize));

    [HttpPatch("returns/{id:guid}")]
    public async Task<IActionResult> UpdateReturnStatus(Guid id, UpdateReturnStatusCommand command)
    {
        await mediator.Send(command with { Id = id });
        return NoContent();
    }

    // ---- yorumlar
    /// filter: Yanıt Bekleyen | Düşük Puanlı. average: tüm yorumların ortalaması
    [HttpGet("reviews")]
    public Task<PagedResult<ProductReviewDto>> Reviews([FromQuery] string? filter,
        [FromQuery] int page = 1, [FromQuery] int pageSize = SellerPaging.DefaultPageSize) =>
        mediator.Send(new GetSellerReviewsPageQuery(filter, page, pageSize));

    [HttpPost("reviews/{id:guid}/reply")]
    public async Task<IActionResult> Reply(Guid id, ReplyReviewCommand command)
    {
        await mediator.Send(command with { ReviewId = id });
        return NoContent();
    }

    // ---- bildirimler
    [HttpGet("notifications")]
    public Task<PagedResult<NotificationDto>> Notifications([FromQuery] bool unread = false,
        [FromQuery] int page = 1, [FromQuery] int pageSize = SellerPaging.DefaultPageSize) =>
        mediator.Send(new GetSellerNotificationsPageQuery(unread, page, pageSize));

    [HttpPost("notifications/read-all")]
    public async Task<IActionResult> ReadAll()
    {
        await mediator.Send(new MarkAllNotificationsReadCommand());
        return NoContent();
    }
}
