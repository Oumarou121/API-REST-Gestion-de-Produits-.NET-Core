using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductsApi.DTOs;
using ProductsApi.Services;

namespace ProductsApi.Controllers;

/// <summary>
/// Gestion des produits — CRUD complet avec pagination, filtrage et recherche.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;

    public ProductsController(IProductService service)
    {
        _service = service;
    }

    // ── GET /api/products ──────────────────────────────────
    /// <summary>Récupère la liste paginée des produits.</summary>
    /// <param name="page">Numéro de page (défaut : 1)</param>
    /// <param name="pageSize">Nombre d'éléments par page (défaut : 10, max : 50)</param>
    /// <param name="category">Filtrer par catégorie</param>
    /// <param name="search">Recherche par nom ou description</param>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ProductResponseDto>>), 200)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? category = null,
        [FromQuery] string? search = null)
    {
        if (page < 1)    page = 1;
        if (pageSize < 1 || pageSize > 50) pageSize = 10;

        var result = await _service.GetAllAsync(page, pageSize, category, search);
        return Ok(ApiResponse<PagedResult<ProductResponseDto>>.Ok(result));
    }

    // ── GET /api/products/{id} ─────────────────────────────
    /// <summary>Récupère un produit par son identifiant.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<ProductResponseDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _service.GetByIdAsync(id);
        if (product is null)
            return NotFound(ApiResponse<object>.Fail($"Produit introuvable (id={id})."));

        return Ok(ApiResponse<ProductResponseDto>.Ok(product));
    }

    // ── GET /api/products/categories ──────────────────────
    /// <summary>Récupère la liste des catégories disponibles.</summary>
    [HttpGet("categories")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<string>>), 200)]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await _service.GetCategoriesAsync();
        return Ok(ApiResponse<IEnumerable<string>>.Ok(categories));
    }

    // ── POST /api/products ─────────────────────────────────
    /// <summary>Crée un nouveau produit. [Admin uniquement]</summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<ProductResponseDto>), 201)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> Create([FromBody] ProductCreateDto dto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            return BadRequest(ApiResponse<object>.Fail("Données invalides.", errors));
        }

        var product = await _service.CreateAsync(dto);
        return CreatedAtAction(
            nameof(GetById),
            new { id = product.Id },
            ApiResponse<ProductResponseDto>.Ok(product, "Produit créé avec succès."));
    }

    // ── PATCH /api/products/{id} ───────────────────────────
    /// <summary>Met à jour partiellement un produit. [Admin uniquement]</summary>
    [HttpPatch("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<ProductResponseDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> Update(int id, [FromBody] ProductUpdateDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);
        if (updated is null)
            return NotFound(ApiResponse<object>.Fail($"Produit introuvable (id={id})."));

        return Ok(ApiResponse<ProductResponseDto>.Ok(updated, "Produit mis à jour."));
    }

    // ── DELETE /api/products/{id} ──────────────────────────
    /// <summary>Supprime un produit. [Admin uniquement]</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(204)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted)
            return NotFound(ApiResponse<object>.Fail($"Produit introuvable (id={id})."));

        return NoContent();
    }
}
