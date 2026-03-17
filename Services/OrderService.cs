using ProductsApi.DTOs;
using ProductsApi.Models;
using ProductsApi.Repositories;

namespace ProductsApi.Services;

// ─── Interface ──────────────────────────────────────────────────────────────────

public interface IOrderService
{
    Task<PagedResult<OrderResponseDto>> GetAllAsync(int page, int pageSize, OrderStatus? status);
    Task<OrderResponseDto?> GetByIdAsync(int id);
    Task<(OrderResponseDto? Order, string? Error)> CreateAsync(OrderCreateDto dto);
    Task<OrderResponseDto?> UpdateStatusAsync(int id, OrderUpdateStatusDto dto);
    Task<bool> DeleteAsync(int id);
}

// ─── Implementation ─────────────────────────────────────────────────────────────

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepo;
    private readonly IProductRepository _productRepo;

    public OrderService(IOrderRepository orderRepo, IProductRepository productRepo)
    {
        _orderRepo   = orderRepo;
        _productRepo = productRepo;
    }

    public async Task<PagedResult<OrderResponseDto>> GetAllAsync(
        int page, int pageSize, OrderStatus? status)
    {
        var result = await _orderRepo.GetAllAsync(page, pageSize, status);
        return new PagedResult<OrderResponseDto>
        {
            Data       = result.Data.Select(MapToDto).ToList(),
            Page       = result.Page,
            PageSize   = result.PageSize,
            TotalCount = result.TotalCount
        };
    }

    public async Task<OrderResponseDto?> GetByIdAsync(int id)
    {
        var order = await _orderRepo.GetByIdAsync(id);
        return order is null ? null : MapToDto(order);
    }

    public async Task<(OrderResponseDto? Order, string? Error)> CreateAsync(OrderCreateDto dto)
    {
        var items = new List<OrderItem>();
        decimal total = 0;

        foreach (var itemDto in dto.Items)
        {
            var product = await _productRepo.GetByIdAsync(itemDto.ProductId);

            if (product is null)
                return (null, $"Produit introuvable (id={itemDto.ProductId}).");

            if (product.Stock < itemDto.Quantity)
                return (null, $"Stock insuffisant pour le produit '{product.Name}' (disponible : {product.Stock}).");

            items.Add(new OrderItem
            {
                ProductId = product.Id,
                Quantity  = itemDto.Quantity,
                UnitPrice = product.Price,
                Product   = product
            });

            total += product.Price * itemDto.Quantity;
        }

        var order = new Order
        {
            CustomerName  = dto.CustomerName.Trim(),
            CustomerEmail = dto.CustomerEmail.Trim(),
            TotalAmount   = total,
            Status        = OrderStatus.Pending,
            Items         = items,
            CreatedAt     = DateTime.UtcNow
        };

        var created = await _orderRepo.CreateAsync(order);
        return (MapToDto(created), null);
    }

    public async Task<OrderResponseDto?> UpdateStatusAsync(int id, OrderUpdateStatusDto dto)
    {
        var updated = await _orderRepo.UpdateStatusAsync(id, dto.Status);
        return updated is null ? null : MapToDto(updated);
    }

    public async Task<bool> DeleteAsync(int id) =>
        await _orderRepo.DeleteAsync(id);

    // ── Mapper ─────────────────────────────────────────────
    private static OrderResponseDto MapToDto(Order o) => new()
    {
        Id            = o.Id,
        CustomerName  = o.CustomerName,
        CustomerEmail = o.CustomerEmail,
        Status        = o.Status.ToString(),
        TotalAmount   = o.TotalAmount,
        CreatedAt     = o.CreatedAt,
        UpdatedAt     = o.UpdatedAt,
        Items         = o.Items.Select(i => new OrderItemResponseDto
        {
            Id          = i.Id,
            ProductId   = i.ProductId,
            ProductName = i.Product?.Name ?? "",
            Quantity    = i.Quantity,
            UnitPrice   = i.UnitPrice
        }).ToList()
    };
}
