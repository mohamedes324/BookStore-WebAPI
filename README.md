# BookStore Web API — Task 4

## Tech Stack
- .NET 8 Web API
- Entity Framework Core 8 + SQL Server
- ASP.NET Core Identity
- JWT Authentication
- Swagger / Swashbuckle

## Prerequisites
- .NET 8 SDK
- SQL Server (local)
- Visual Studio 2022 or VS Code

## Setup

### 1. Update the connection string
Edit `appsettings.json` and set your SQL Server instance:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\MSSQLSERVER01;Database=BookStoreApiDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### 2. Apply migrations
```
dotnet ef database update
```
The database is created and migrations are applied automatically on startup as well.

### 3. Run the application
```
dotnet run
```
Open Swagger at: `https://localhost:{port}/swagger`

## Default Admin Account
On first run, the seeder creates an admin account automatically:
- **Email:** admin@bookstore.com
- **Password:** Admin@123456

## Registering a New Admin
1. Log in with the default admin credentials via `POST /api/auth/login`
2. Directly update the `AspNetUserRoles` table in SQL Server to assign the Admin role to any user, or add an admin-promotion endpoint as needed.

## Testing the API with Swagger

1. Open `/swagger` in your browser.
2. Call `POST /api/auth/login` with the admin credentials.
3. Copy the `token` from the response.
4. Click the **Authorize** button (top right of Swagger page).
5. Enter: `Bearer {paste your token here}`
6. All authenticated endpoints are now testable.

## API Endpoints

### Auth
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | /api/auth/register | None | Register a new customer |
| POST | /api/auth/login | None | Login and get JWT token |

### Books
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | /api/books | None | List books (search, filter, paginate) |
| GET | /api/books/{id} | None | Get a book by ID |
| POST | /api/books | Admin | Create a book |
| PUT | /api/books/{id} | Admin | Update a book |
| DELETE | /api/books/{id} | Admin | Delete a book |

**Query parameters for GET /api/books:**
- `search` — keyword in title (case-insensitive)
- `categoryId` — filter by category
- `authorId` — filter by author
- `minPrice` / `maxPrice` — price range
- `page` (default 1) / `pageSize` (default 10)

### Categories
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | /api/categories | None | List all categories |
| GET | /api/categories/{id} | None | Get category by ID |
| POST | /api/categories | Admin | Create category |
| PUT | /api/categories/{id} | Admin | Update category |
| DELETE | /api/categories/{id} | Admin | Delete category |

### Authors
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | /api/authors | None | List all authors |
| GET | /api/authors/{id} | None | Get author by ID |
| POST | /api/authors | Admin | Create author |
| PUT | /api/authors/{id} | Admin | Update author |
| DELETE | /api/authors/{id} | Admin | Delete author |

### Orders
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | /api/orders | Customer / Admin | Place a new order |
| GET | /api/orders/my | Customer / Admin | View your own orders |
| GET | /api/orders | Admin only | View all orders |

## Architecture Notes
- Controllers contain no business logic — all logic is in services.
- Services are injected via interfaces (DI).
- DTOs are used for all request/response shapes — database entities are never exposed.
- Global exception middleware catches all unhandled errors and returns a clean JSON response.
- `AsNoTracking()` is used on all read-only queries.
- CORS is configured to allow `localhost:3000`, `localhost:5173`, and `localhost:4200`.
- All write operations require a valid JWT token.
- Admin-only endpoints are protected with `[Authorize(Roles = "Admin")]`.
