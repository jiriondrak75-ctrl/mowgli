# Projektový prompt pro Claude Code

Vytvoř kompletní ASP.NET Core solution podle níže popsané architektury.
Používej C# 12, .NET 8, EF Core 8, MS SQL Server.

---

## Struktura solution

```
MyApp.sln
├── src/
│   ├── MyApp.Web/            # Veřejný web (Razor Pages)
│   ├── MyApp.Api/            # REST API pro mobilní aplikaci (Flutter)
│   ├── MyApp.Admin/          # Administrace (Razor Pages)
│   ├── MyApp.Core/           # Domain modely, rozhraní, DTO
│   └── MyApp.Infrastructure/ # EF Core, repozitáře, služby
└── tests/
    └── MyApp.Tests/
```

---

## MyApp.Core

### Entity

```csharp
// User.cs
public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = null!;
    public string DisplayName { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public string Role { get; set; } = "ApiUser"; // ApiUser | Admin
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }
    public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
    public ICollection<Article> Articles { get; set; } = [];
}

// RefreshToken.cs
public class RefreshToken
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string TokenHash { get; set; } = null!; // SHA-256, nikdy plaintext
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }
    public bool IsRevoked => RevokedAt != null;
    public User User { get; set; } = null!;
}

// Article.cs
public class Article
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Annotation { get; set; } = null!;
    public string ContentHtml { get; set; } = null!;
    public string Slug { get; set; } = null!;
    public bool IsPublished { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PublishedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int AuthorId { get; set; }
    public User Author { get; set; } = null!;
}
```

### DTOs

```
Core/DTOs/
├── Auth/
│   ├── RegisterRequest.cs     # Email, Password, DisplayName
│   ├── LoginRequest.cs        # Email, Password
│   └── TokenResponse.cs       # AccessToken, RefreshToken, ExpiresIn
├── Articles/
│   ├── ArticleListItem.cs     # Id, Title, Annotation, Slug, PublishedAt, AuthorName
│   └── ArticleDetail.cs       # vše včetně ContentHtml
└── Users/
    └── UserListItem.cs        # Id, Email, DisplayName, Role, IsActive, CreatedAt
```

### Rozhraní

```
Core/Interfaces/
├── IAuthService.cs
├── IArticleService.cs
├── IUserService.cs
└── IClaudeProxyService.cs
```

---

## MyApp.Infrastructure

### AppDbContext

```csharp
public class AppDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Article> Articles => Set<Article>();
}
```

EF Core konfigurace:
- `Users.Email` má unique index
- `Users.Role` má default value `"ApiUser"`
- `Articles.Slug` má unique index
- `RefreshTokens` kaskádní delete při smazání uživatele

### SlugHelper

```csharp
public static class SlugHelper
{
    public static string Generate(string title)
    {
        // převod diakritiky, lowercase, nahrazení mezer pomlčkou
        // "Moje první aktualita" → "moje-prvni-aktualita"
    }
}
```

### AuthService

Implementuj `IAuthService` s metodami:
- `RegisterAsync(RegisterRequest)` – hashování hesla BCrypt, uložení, vydání tokenů
- `LoginAsync(LoginRequest)` – ověření hesla, aktualizace LastLoginAt, vydání tokenů
- `RefreshAsync(string refreshToken)` – ověření hash v DB, rotace tokenu (starý revoke, nový vydej)
- `LogoutAsync(string refreshToken)` – revokace refresh tokenu v DB
- `IssueTokensAsync(User)` – generování JWT (platnost 15 min) + refresh tokenu (platnost 30 dní)

JWT payload claims: `sub` (userId), `email`, `role`, `name`.
Refresh token: generovat jako `Convert.ToBase64String(RandomNumberGenerator.GetBytes(64))`,
ukládat pouze SHA-256 hash.

### ClaudeProxyService

Implementuj `IClaudeProxyService` s metodou:
- `SendMessageAsync(string userMessage, List<MessageHistory> history)`

Claude API klíč načítej z konfigurace (`Claude:ApiKey`), nikdy z requestu.
Endpoint: `https://api.anthropic.com/v1/messages`
Model: `claude-opus-4-5` (konfigurovatelný)
Hlavičky: `x-api-key`, `anthropic-version: 2023-06-01`

---

## MyApp.Api

ASP.NET Core Web API, port 5001.

### Controllery

#### AuthController – `/api/auth`

```
POST /api/auth/register    # RegisterRequest → TokenResponse (bez [Authorize])
POST /api/auth/login       # LoginRequest → TokenResponse (bez [Authorize])
POST /api/auth/refresh     # { refreshToken } → TokenResponse (bez [Authorize])
POST /api/auth/logout      # { refreshToken } → 204 (bez [Authorize])
```

Validace registrace:
- Email formát
- Heslo minimálně 8 znaků, musí obsahovat číslo a velké písmeno
- DisplayName 2–50 znaků
- Email nesmí být duplicitní → vrátit 409 Conflict

#### ArticlesController – `/api/articles`

```
GET /api/articles?page=1&pageSize=10    # seznam publikovaných článků (bez [Authorize])
GET /api/articles/{slug}               # detail článku (bez [Authorize])
```

Response seznam: `ArticleListItem` (bez ContentHtml – optimalizace).
Response detail: `ArticleDetail` (včetně ContentHtml).

#### ClaudeController – `/api/claude`

```
POST /api/claude/chat    # [Authorize] – proxy volání do Claude API
```

Request body:
```json
{
  "message": "text od uživatele",
  "history": [
    { "role": "user", "content": "..." },
    { "role": "assistant", "content": "..." }
  ]
}
```

Vrací odpověď z Claude API. Uživatel nikdy neuvidí ani neposílá API klíč.

### Program.cs konfigurace (API)

- JWT Bearer autentizace
- CORS pro Flutter (konfigurovatelné origins)
- Swagger/OpenAPI
- Registrace services z Infrastructure
- `appsettings.json` sekce:

```json
{
  "ConnectionStrings": {
    "Default": "Server=...;Database=MyApp;..."
  },
  "Jwt": {
    "Key": "ZMĚNIT-minimálně-32-znaků-dlouhý-klíč",
    "Issuer": "MyApp.Api",
    "Audience": "MyApp.Clients"
  },
  "Claude": {
    "ApiKey": "sk-ant-...",
    "Model": "claude-opus-4-5"
  }
}
```

---

## MyApp.Admin

ASP.NET Core Razor Pages, port 5002.
Všechny stránky chráněné Cookie autentizací (`[Authorize]`).
Admin se přihlašuje emailem a heslem (stejní uživatelé s rolí `Admin` z DB).

### Design administrace

Použij **Bootstrap 5** (CDN). Jednoduchý, funkční layout:
- Levý sidebar s navigací (šířka 220px)
- Horní navbar s názvem aplikace a jménem přihlášeného uživatele + logout
- Hlavní obsah s `container-fluid`
- Barvy: neutrální, Bootstrap výchozí – žádný custom design, web dostane vlastní design později

Layout soubor `_AdminLayout.cshtml` sdílený pro všechny admin stránky.

### Stránky – Uživatelé `/admin/users`

```
Pages/Users/
├── Index.cshtml       # tabulka uživatelů
├── Create.cshtml      # přidání nového uživatele
└── Edit.cshtml        # editace uživatele
```

**Index** – tabulka se sloupci: Email, Jméno, Role, Stav (badge Aktivní/Zakázán), Registrován.
Akce v řádku: Editovat, Zakázat/Aktivovat (AJAX POST bez přenačtení stránky), Reset hesla.
Stránkování (10 per page), vyhledávání podle emailu/jména.

**Create** – formulář: Email, Jméno, Role (select: ApiUser/Admin), Heslo, Potvrdit heslo.

**Edit** – formulář: Jméno, Role, IsActive toggle.
Reset hesla = vygeneruje náhodné dočasné heslo a zobrazí ho adminovi (uživatel si pak změní sám – funkcionalita změny hesla přijde později).

### Stránky – Články `/admin/articles`

```
Pages/Articles/
├── Index.cshtml       # přehled článků
├── Create.cshtml      # nový článek
├── Edit.cshtml        # editace článku
└── Preview.cshtml     # náhled před publikací
```

**Index** – tabulka: Název, Autor, Stav (Koncept/Publikováno), Vytvořeno, Publikováno.
Akce: Editovat, Publikovat/Skrýt (přímé tlačítko v řádku), Smazat (confirm dialog).

**Create / Edit** – formulář:
- `Title` – textový input
- `Annotation` – textarea (max 500 znaků, počítadlo zbývajících znaků)
- `ContentHtml` – Quill.js editor (načíst z CDN)
- Checkbox `IsPublished`
- Tlačítka: Uložit jako koncept | Uložit a publikovat | Náhled (otevře Preview v novém tabu)

**Quill.js integrace** – toolbar: tučné, kurzíva, podtržení, nadpisy H2/H3, seznam,
odkaz, obrázek, vyčistit formátování.
Před submit zkopírovat `quill.root.innerHTML` do hidden fieldu `ContentHtml`.

**Preview** – zobrazí článek přesně jak bude vypadat na webu (použije stejnou HTML strukturu
jako Web projekt, bez admin layoutu).

### Login stránka

`/admin/login` – jednoduchý centrovaný formulář (email + heslo), bez registrace.
Po přihlášení redirect na `/admin/articles`.

---

## MyApp.Web

ASP.NET Core Razor Pages, port 5000. Veřejný web.

**Design**: zatím žádný vlastní design, jen základní Bootstrap 5 jako placeholder.
Design bude dodán později a nahradí tento placeholder.

### Stránky

```
Pages/
├── Index.cshtml              # titulní strana
└── Aktuality/
    ├── Index.cshtml           # archiv článků se stránkováním
    └── Detail.cshtml          # detail článku
```

**Index (titulní strana)**:
- Sekce "Poslední aktuality" – zobrazit posledních 5 publikovaných článků
- Každý článek jako karta: Název (odkaz na detail), Datum, Anotace, tlačítko "Číst více"
- Placeholder pro statický obsah (bude doplněn designem)

**Aktuality/Index** – seznam všech publikovaných článků, stránkování po 10,
seřazeno od nejnovějšího.

**Aktuality/Detail** – zobrazení článku:
- Název jako `<h1>`
- Datum publikace a autor
- Anotace kurzívou
- `@Html.Raw(Model.Article.ContentHtml)` pro obsah

---

## Bezpečnost – důležité požadavky

1. **Claude API klíč** – pouze v `appsettings.json` nebo environment variables na serveru,
   nikdy v odpovědi API, nikdy v JWT, nikdy logován.

2. **Hesla** – hashovat výhradně BCrypt (`BCrypt.Net.BCrypt.HashPassword`),
   nikdy MD5/SHA pro hesla.

3. **Refresh tokeny** – ukládat pouze SHA-256 hash v DB, nikdy plaintext.

4. **Admin** – cookie autentizace oddělená od API JWT autentizace.

5. **ContentHtml** – v admin editoru pochází z vlastního editoru (důvěryhodný zdroj),
   `@Html.Raw` je tedy v pořádku. Poznámka do kódu pro budoucí sanitizaci pokud
   by se zdroj změnil.

6. **appsettings.json** – nesmí obsahovat produkční secrets, přidat `.gitignore` pro
   `appsettings.Production.json`. Přidat `appsettings.Example.json` se vzorovou
   strukturou bez reálných hodnot.

---

## NuGet balíčky

### Infrastructure
```
Microsoft.EntityFrameworkCore.SqlServer
Microsoft.EntityFrameworkCore.Tools
BCrypt.Net-Next
System.IdentityModel.Tokens.Jwt
Microsoft.AspNetCore.Authentication.JwtBearer
```

### Api
```
Microsoft.AspNetCore.Authentication.JwtBearer
Swashbuckle.AspNetCore
```

### Admin + Web
```
Microsoft.EntityFrameworkCore.SqlServer
Microsoft.AspNetCore.Authentication.Cookies
```

---

## EF Core migrace

Po vytvoření DbContext a entit spustit:
```
dotnet ef migrations add InitialCreate --project MyApp.Infrastructure --startup-project MyApp.Api
dotnet ef database update --project MyApp.Infrastructure --startup-project MyApp.Api
```

Seed data – vytvořit jednoho Admin uživatele v migraci nebo v `Program.cs`:
- Email: `admin@example.com`
- Heslo: `Admin123!` (hashované BCrypt)
- Role: `Admin`

---

## Co zatím vynechat (přijde později)

- Google OAuth přihlášení
- Design veřejného webu (přijde jako samostatný task)
- Email notifikace (reset hesla emailem)
- Upload obrázků do článků
- Fulltextové vyhledávání článků
