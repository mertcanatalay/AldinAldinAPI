using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Features.Catalog;
using AldinAldinAPI.Application.Features.Notifications;
using AldinAldinAPI.Application.Features.Orders;
using AldinAldinAPI.Application.Features.Products;
using AldinAldinAPI.Application.Features.Returns;
using AldinAldinAPI.Application.Features.Reviews;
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

    [HttpGet("products")]
    public Task<List<ProductDto>> Products() => mediator.Send(new GetSellerProductsQuery());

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
    [HttpGet("orders")]
    public Task<List<OrderDto>> Orders() => mediator.Send(new GetSellerOrdersQuery());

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
    public Task<List<ReturnRequestDto>> Returns() => mediator.Send(new GetSellerReturnsQuery());

    [HttpPatch("returns/{id:guid}")]
    public async Task<IActionResult> UpdateReturnStatus(Guid id, UpdateReturnStatusCommand command)
    {
        await mediator.Send(command with { Id = id });
        return NoContent();
    }

    // ---- yorumlar
    [HttpGet("reviews")]
    public Task<List<ProductReviewDto>> Reviews() => mediator.Send(new GetSellerReviewsQuery());

    [HttpPost("reviews/{id:guid}/reply")]
    public async Task<IActionResult> Reply(Guid id, ReplyReviewCommand command)
    {
        await mediator.Send(command with { ReviewId = id });
        return NoContent();
    }

    // ---- bildirimler
    [HttpGet("notifications")]
    public Task<List<NotificationDto>> Notifications() => mediator.Send(new GetMyNotificationsQuery());

    [HttpPost("notifications/read-all")]
    public async Task<IActionResult> ReadAll()
    {
        await mediator.Send(new MarkAllNotificationsReadCommand());
        return NoContent();
    }
}
