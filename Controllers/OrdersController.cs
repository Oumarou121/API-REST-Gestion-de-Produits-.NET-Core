using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductsApi.DTOs;
using ProductsApi.Models;
using ProductsApi.Services;

namespace ProductsApi.Controllers;

/// <summary>
/// Gestion des commandes — création, consultation et mise à jour du statut.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _service;

    public OrdersController(IOrderService service)
    {
        _service = service;
    }

    // ── GET /api/orders ────────────────────────────────────
    /// <summary>Récupère la liste paginée des commandes. [Admin uniquement]</summary>
    [HttpGet]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<OrderResponseDto>>), 200)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] OrderStatus? status = null)
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 50) pageSize = 10;

        var result = await _service.GetAllAsync(page, pageSize, status);
        return Ok(ApiResponse<PagedResult<OrderResponseDto>>.Ok(result));
    }

    // ── GET /api/orders/{id} ───────────────────────────────
    /// <summary>Récupère une commande par son identifiant.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<OrderResponseDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    public async Task<IActionResult> GetById(int id)
    {
        var order = await _service.GetByIdAsync(id);
        if (order is null)
            return NotFound(ApiResponse<object>.Fail($"Commande introuvable (id={id})."));

        return Ok(ApiResponse<OrderResponseDto>.Ok(order));
    }

    // ── POST /api/orders ───────────────────────────────────
    /// <summary>Crée une nouvelle commande.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<OrderResponseDto>), 201)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    public async Task<IActionResult> Create([FromBody] OrderCreateDto dto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            return BadRequest(ApiResponse<object>.Fail("Données invalides.", errors));
        }

        var (order, error) = await _service.CreateAsync(dto);

        if (error is not null)
            return BadRequest(ApiResponse<object>.Fail(error));

        return CreatedAtAction(
            nameof(GetById),
            new { id = order!.Id },
            ApiResponse<OrderResponseDto>.Ok(order, "Commande créée avec succès."));
    }

    // ── PATCH /api/orders/{id}/status ──────────────────────
    /// <summary>Met à jour le statut d'une commande. [Admin uniquement]</summary>
    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<OrderResponseDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] OrderUpdateStatusDto dto)
    {
        var updated = await _service.UpdateStatusAsync(id, dto);
        if (updated is null)
            return NotFound(ApiResponse<object>.Fail($"Commande introuvable (id={id})."));

        return Ok(ApiResponse<OrderResponseDto>.Ok(updated, "Statut de la commande mis à jour."));
    }

    // ── DELETE /api/orders/{id} ────────────────────────────
    /// <summary>Supprime une commande. [Admin uniquement]</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(204)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted)
            return NotFound(ApiResponse<object>.Fail($"Commande introuvable (id={id})."));

        return NoContent();
    }
}
