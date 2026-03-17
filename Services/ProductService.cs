using ProductsApi.DTOs;
using ProductsApi.Models;
using ProductsApi.Repositories;

namespace ProductsApi.Services;

// ─── Interface ──────────────────────────────────────────────────────────────────

public interface IProductService
{
    Task<PagedResult<ProductResponseDto>> GetAllAsync(int page, int pageSize, string? category, string? search);
    Task<ProductResponseDto?> GetByIdAsync(int id);
    Task<ProductResponseDto> CreateAsync(ProductCreateDto dto);
    Task<ProductResponseDto?> UpdateAsync(int id, ProductUpdateDto dto);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<string>> GetCategoriesAsync();
}

// ─── Implementation ─────────────────────────────────────────────────────────────

public class ProductService : IProductService
{
    private readonly IProductRepository _repo;

    public ProductService(IProductRepository repo)
    {
        _repo = repo;
    }

    public async Task<PagedResult<ProductResponseDto>> GetAllAsync(
        int page, int pageSize, string? category, string? search)
    {
        var result = await _repo.GetAllAsync(page, pageSize, category, search);
        return new PagedResult<ProductResponseDto>
        {
            Data       = result.Data.Select(MapToDto).ToList(),
            Page       = result.Page,
            PageSize   = result.PageSize,
            TotalCount = result.TotalCount
        };
    }

    public async Task<ProductResponseDto?> GetByIdAsync(int id)
    {
        var product = await _repo.GetByIdAsync(id);
        return product is null ? null : MapToDto(product);
    }

    public async Task<ProductResponseDto> CreateAsync(ProductCreateDto dto)
    {
        var product = new Product
        {
            Name        = dto.Name.Trim(),
            Description = dto.Description.Trim(),
            Price       = dto.Price,
            Stock       = dto.Stock,
            Category    = dto.Category.Trim(),
            CreatedAt   = DateTime.UtcNow
        };

        var created = await _repo.CreateAsync(product);
        return MapToDto(created);
    }

    public async Task<ProductResponseDto?> UpdateAsync(int id, ProductUpdateDto dto)
    {
        var updated = await _repo.UpdateAsync(id, dto);
        return updated is null ? null : MapToDto(updated);
    }

    public async Task<bool> DeleteAsync(int id) =>
        await _repo.DeleteAsync(id);

    public async Task<IEnumerable<string>> GetCategoriesAsync() =>
        await _repo.GetCategoriesAsync();

    // ── Mapper ─────────────────────────────────────────────
    private static ProductResponseDto MapToDto(Product p) => new()
    {
        Id          = p.Id,
        Name        = p.Name,
        Description = p.Description,
        Price       = p.Price,
        Stock       = p.Stock,
        Category    = p.Category,
        CreatedAt   = p.CreatedAt,
        UpdatedAt   = p.UpdatedAt
    };
}
