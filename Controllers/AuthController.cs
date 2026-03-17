using Microsoft.AspNetCore.Mvc;
using ProductsApi.DTOs;
using ProductsApi.Services;

namespace ProductsApi.Controllers;

/// <summary>
/// Authentification — inscription et connexion avec génération de token JWT.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _service;

    public AuthController(IAuthService service)
    {
        _service = service;
    }

    // ── POST /api/auth/register ────────────────────────────
    /// <summary>Crée un nouveau compte utilisateur.</summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), 201)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            return BadRequest(ApiResponse<object>.Fail("Données invalides.", errors));
        }

        var (response, error) = await _service.RegisterAsync(dto);

        if (error is not null)
            return BadRequest(ApiResponse<object>.Fail(error));

        return StatusCode(201, ApiResponse<AuthResponseDto>.Ok(
            response!, "Compte créé avec succès."));
    }

    // ── POST /api/auth/login ───────────────────────────────
    /// <summary>Authentifie un utilisateur et retourne un token JWT.</summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            return BadRequest(ApiResponse<object>.Fail("Données invalides.", errors));
        }

        var (response, error) = await _service.LoginAsync(dto);

        if (error is not null)
            return Unauthorized(ApiResponse<object>.Fail(error));

        return Ok(ApiResponse<AuthResponseDto>.Ok(response!, "Connexion réussie."));
    }
}
