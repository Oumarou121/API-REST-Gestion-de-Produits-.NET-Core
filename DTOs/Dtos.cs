using System.ComponentModel.DataAnnotations;
using ProductsApi.Models;

namespace ProductsApi.DTOs;

// ─── Product DTOs ───────────────────────────────────────────────────────────────

public class ProductCreateDto
{
    [Required(ErrorMessage = "Le nom du produit est obligatoire.")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "Le nom doit contenir entre 2 et 200 caractères.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "La description ne peut pas dépasser 1000 caractères.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le prix est obligatoire.")]
    [Range(0.01, 999999.99, ErrorMessage = "Le prix doit être compris entre 0.01 et 999999.99.")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Le stock est obligatoire.")]
    [Range(0, int.MaxValue, ErrorMessage = "Le stock ne peut pas être négatif.")]
    public int Stock { get; set; }

    [Required(ErrorMessage = "La catégorie est obligatoire.")]
    [StringLength(100, ErrorMessage = "La catégorie ne peut pas dépasser 100 caractères.")]
    public string Category { get; set; } = string.Empty;
}

public class ProductUpdateDto
{
    [StringLength(200, MinimumLength = 2)]
    public string? Name { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }

    [Range(0.01, 999999.99)]
    public decimal? Price { get; set; }

    [Range(0, int.MaxValue)]
    public int? Stock { get; set; }

    [StringLength(100)]
    public string? Category { get; set; }
}

public class ProductResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string Category { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

// ─── Order DTOs ─────────────────────────────────────────────────────────────────

public class OrderItemCreateDto
{
    [Required(ErrorMessage = "L'identifiant du produit est obligatoire.")]
    [Range(1, int.MaxValue, ErrorMessage = "L'identifiant du produit doit être supérieur à 0.")]
    public int ProductId { get; set; }

    [Required(ErrorMessage = "La quantité est obligatoire.")]
    [Range(1, 1000, ErrorMessage = "La quantité doit être comprise entre 1 et 1000.")]
    public int Quantity { get; set; }
}

public class OrderCreateDto
{
    [Required(ErrorMessage = "Le nom du client est obligatoire.")]
    [StringLength(200, MinimumLength = 2)]
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'email du client est obligatoire.")]
    [EmailAddress(ErrorMessage = "L'adresse email n'est pas valide.")]
    public string CustomerEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "La commande doit contenir au moins un article.")]
    [MinLength(1, ErrorMessage = "La commande doit contenir au moins un article.")]
    public List<OrderItemCreateDto> Items { get; set; } = new();
}

public class OrderUpdateStatusDto
{
    [Required(ErrorMessage = "Le statut est obligatoire.")]
    public OrderStatus Status { get; set; }
}

public class OrderItemResponseDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Subtotal => Quantity * UnitPrice;
}

public class OrderResponseDto
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public List<OrderItemResponseDto> Items { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

// ─── Auth DTOs ──────────────────────────────────────────────────────────────────

public class RegisterDto
{
    [Required(ErrorMessage = "Le nom d'utilisateur est obligatoire.")]
    [StringLength(50, MinimumLength = 3)]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'email est obligatoire.")]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Le mot de passe doit contenir au moins 6 caractères.")]
    public string Password { get; set; } = string.Empty;
}

public class LoginDto
{
    [Required(ErrorMessage = "L'email est obligatoire.")]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
    public string Password { get; set; } = string.Empty;
}

public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}

// ─── Pagination ─────────────────────────────────────────────────────────────────

public class PagedResult<T>
{
    public List<T> Data { get; set; } = new();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    public bool HasPrevious => Page > 1;
    public bool HasNext => Page < TotalPages;
}

// ─── API Response wrapper ───────────────────────────────────────────────────────

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public List<string>? Errors { get; set; }

    public static ApiResponse<T> Ok(T data, string message = "Succès") =>
        new() { Success = true, Message = message, Data = data };

    public static ApiResponse<T> Fail(string message, List<string>? errors = null) =>
        new() { Success = false, Message = message, Errors = errors };
}
