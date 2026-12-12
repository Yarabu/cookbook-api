# Cookbook API (Кулінарна книга)

Web API для кулінарної книги: рецепти, теги, фото рецептів.

## Стек

- .NET 10, ASP.NET Core Web API
- EF Core 10 + PostgreSQL (Npgsql), snake_case naming
- MediatR 12, FluentValidation, LanguageExt (`Option`, `Either`)
- Swagger (Swashbuckle)
- xUnit, FluentAssertions, WebApplicationFactory, Testcontainers

## Архітектура (Clean Architecture)

| Шар | Що містить | Залежить від |
|---|---|---|
| `Domain` | сутності, typed id, value object | — |
| `Application` | команди, обробники, валідатори, інтерфейси, помилки | Domain |
| `Infrastructure` | EF Core, конфігурації, репозиторії, міграції, сервіси | Application, Domain |
| `Api` | контролери, DTO, фабрики помилок, фільтри | Application, Infrastructure |

## Відповідність ролей

| Роль | Сутність | Таблиця | Опис |
|---|---|---|---|
| Main | `Recipe` | `recipes` | рецепт |
| Group | `Tag` | `tags` | тег, що об'єднує рецепти |
| Link | `RecipeTag` | `recipe_tags` | зв'язок рецепт ↔ тег, складений ключ `(recipe_id, tag_id)` |
| Attachment | `RecipeImage` | `recipe_images` | фото рецепта |
| Attributes | `RecipeAttributes` | колонка `recipes.attributes` (jsonb) | час приготування, порції, калорії |

### Поведінка при видаленні

| Зв'язок | Поведінка |
|---|---|
| Link → Main (`recipe_tags` → `recipes`) | **Cascade** |
| Link → Group (`recipe_tags` → `tags`) | **Restrict** |
| Attachment → Main (`recipe_images` → `recipes`) | **Cascade** |

## Ендпоїнти

| Метод | Адреса | Опис |
|---|---|---|
| GET | `/tags` | усі теги |
| GET | `/tags/{id}` | тег за id |
| POST | `/tags` | створити тег |
| GET | `/recipes` | усі рецепти разом з тегами |
| GET | `/recipes/{id}` | рецепт за id |
| POST | `/recipes` | створити рецепт (перевірка тегів + сповіщення) |
| PUT | `/recipes/{id}` | оновити рецепт і синхронізувати теги (в одній транзакції) |
| DELETE | `/recipes/{id}` | видалити рецепт |
| POST | `/recipes/{id}/images` | завантажити фото (multipart/form-data) |

### Коди відповідей

| Код | Коли |
|---|---|
| 400 | будь-яка помилка валідації (формат `ValidationProblemDetails`) |
| 404 | рецепт/тег не знайдено; або теги не знайдено (у відповіді список `missingTagIds`) |
| 409 | назва рецепта або тегу вже зайнята |
| 500 | неочікувана помилка |

## Налаштування

Налаштування читаються у строго типізований клас `ApplicationSettings` з `appsettings.json`:

| Секція | Поле | Значення за замовчуванням |
|---|---|---|
| `ConnectionStrings` | `DefaultConnection` | локальна БД на порту 5433 |
| `FileStorage` | `RootPath` | `uploads` |

### Сервіси за інтерфейсами

| Інтерфейс | Реалізація | Що робить |
|---|---|---|
| `IEmailSendingService` | `EmailSendingService` | заглушка: пише сповіщення в лог |
| `IFileStorage` | `LocalFileStorage` | зберігає файли в папку `uploads` |
| `ITransactionManager` | `TransactionManager` | транзакції EF Core |

## Запуск

Потрібно: **.NET 10 SDK** і **Docker Desktop**.

1. Запустити PostgreSQL у Docker:

   ```bash
   docker run --name cookbook-postgres -e POSTGRES_PASSWORD=postgres -p 5433:5432 -d postgres
   ```

   Наступного разу достатньо `docker start cookbook-postgres`.

2. Запустити Api:

   ```bash
   dotnet run --project src/Api
   ```

   Міграції застосовуються автоматично під час запуску.

3. Відкрити Swagger: `http://localhost:<порт>/swagger`
   (порт видно в консолі або в `src/Api/Properties/launchSettings.json`).

### Нова міграція (за потреби)

```bash
dotnet ef migrations add <Name> --project src/Infrastructure --startup-project src/Api --output-dir Persistence/Migrations
```

## Тести

Інтеграційні тести в `tests/Api.Tests.Integration`.

```bash
dotnet test
```

Docker має бути запущений: Testcontainers сам створює тимчасовий контейнер
з PostgreSQL для тестів і видаляє його після.

| Проєкт | Що містить |
|---|---|
| `Tests.Common` | `IntegrationTestWebFactory`, `BaseIntegrationTest`, in-memory двійник сповіщень `InMemoryEmailSendingService` |
| `Tests.Data` | тестові теги й рецепти |
| `Api.Tests.Integration` | `TagsControllerTests`, `RecipesControllerTests` |
