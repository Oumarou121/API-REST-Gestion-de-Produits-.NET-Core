# Products & Orders API — ASP.NET Core 8

API REST complète développée avec **ASP.NET Core 8**, **Entity Framework Core** et **SQL Server** pour la gestion de produits et de commandes. Sécurisée par **JWT**, documentée avec **Swagger / OpenAPI**.

---

## 🏗️ Architecture

```
ProductsApi/
├── Controllers/        # Couche présentation — endpoints HTTP
│   ├── AuthController.cs
│   ├── ProductsController.cs
│   └── OrdersController.cs
├── Services/           # Couche métier — logique applicative
│   ├── IProductService.cs / ProductService.cs
│   ├── IOrderService.cs / OrderService.cs
│   └── IAuthService.cs / AuthService.cs
├── Repositories/       # Couche accès données — requêtes EF Core
│   ├── IProductRepository.cs / ProductRepository.cs
│   └── IOrderRepository.cs / OrderRepository.cs
├── Models/             # Entités de base de données
│   ├── Product.cs
│   ├── Order.cs
│   ├── OrderItem.cs
│   └── User.cs
├── DTOs/               # Objets de transfert de données + validation
│   └── Dtos.cs
├── Data/               # DbContext + configuration EF Core
│   └── AppDbContext.cs
├── Middleware/         # Gestion globale des exceptions
│   └── ExceptionMiddleware.cs
├── Program.cs          # Point d'entrée + configuration DI
└── appsettings.json    # Configuration (DB, JWT)
```

---

## ⚙️ Prérequis

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)
- MySQL (via MySQL Workbench ou XAMPP)
- (optionnel) [Postman](https://www.postman.com/)

---

## 🚀 Démarrage rapide

### 1. Cloner et configurer

```bash
git clone https://github.com/Oumarou121/ProductsApi
cd ProductsApi
```

Modifier la chaîne de connexion dans `appsettings.json` :

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Port=3306;Database=ProductsDb;User=root;Password=VOTRE_MOT_DE_PASSE;"
}
```

### 2. Appliquer les migrations

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 3. Lancer l'API

```bash
dotnet run
```

L'API démarre sur `https://localhost:5001` — Swagger disponible à la racine `/`.

---

## 🔐 Authentification

L'API utilise **JWT Bearer Token**. Flux d'authentification :

```
POST /api/auth/register   →  Créer un compte
POST /api/auth/login      →  Obtenir un token JWT
```

Inclure le token dans les requêtes protégées :
```
Authorization: Bearer <votre_token>
```

### Rôles
| Rôle  | Accès |
|-------|-------|
| `User`  | Lecture des produits, création de commandes, consultation de ses commandes |
| `Admin` | Accès complet (CRUD produits, gestion toutes commandes) |

---

## 📋 Endpoints

### Auth
| Méthode | Route | Description | Auth |
|---------|-------|-------------|------|
| POST | `/api/auth/register` | Inscription | Public |
| POST | `/api/auth/login` | Connexion | Public |

### Products
| Méthode | Route | Description | Auth |
|---------|-------|-------------|------|
| GET | `/api/products` | Liste paginée + filtres | Public |
| GET | `/api/products/{id}` | Détail produit | Public |
| GET | `/api/products/categories` | Liste des catégories | Public |
| POST | `/api/products` | Créer un produit | Admin |
| PATCH | `/api/products/{id}` | Mise à jour partielle | Admin |
| DELETE | `/api/products/{id}` | Supprimer | Admin |

### Orders
| Méthode | Route | Description | Auth |
|---------|-------|-------------|------|
| GET | `/api/orders` | Liste paginée des commandes | Admin |
| GET | `/api/orders/{id}` | Détail commande | User/Admin |
| POST | `/api/orders` | Créer une commande | User/Admin |
| PATCH | `/api/orders/{id}/status` | Mettre à jour le statut | Admin |
| DELETE | `/api/orders/{id}` | Supprimer | Admin |

---

## 📦 Paramètres de pagination et filtres

```
GET /api/products?page=1&pageSize=10&category=Informatique&search=laptop
GET /api/orders?page=1&pageSize=10&status=Pending
```

### Réponse paginée
```json
{
  "success": true,
  "message": "Succès",
  "data": {
    "data": [...],
    "page": 1,
    "pageSize": 10,
    "totalCount": 42,
    "totalPages": 5,
    "hasPrevious": false,
    "hasNext": true
  }
}
```

---

## 📊 Statuts de commande

| Statut | Description |
|--------|-------------|
| `Pending` | En attente de confirmation |
| `Confirmed` | Confirmée |
| `Shipped` | Expédiée |
| `Delivered` | Livrée |
| `Cancelled` | Annulée |

---

## 🗄️ Données de test (Seed)

5 produits sont insérés automatiquement au démarrage :

| Produit | Prix | Catégorie |
|---------|------|-----------|
| Laptop Pro X1 | 1299.99 € | Informatique |
| Souris sans fil | 39.99 € | Périphériques |
| Clavier mécanique | 89.99 € | Périphériques |
| Écran 27" 4K | 649.99 € | Écrans |
| Casque audio | 199.99 € | Audio |

---

## 🛠️ Technologies

| Technologie | Version | Usage |
|-------------|---------|-------|
| ASP.NET Core | 8.0 | Framework web |
| Entity Framework Core | 8.0 | ORM |
| SQL Server | — | Base de données |
| BCrypt.Net | 4.0 | Hachage des mots de passe |
| JWT Bearer | 8.0 | Authentification |
| Swagger / OpenAPI | 6.5 | Documentation |

---

## 👤 Auteur

**Oumarou Mamodou** — [GitHub](https://github.com/Oumarou121) · [LinkedIn](https://www.linkedin.com/in/oumarou121/)
