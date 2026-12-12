## Лабораторная №3

Предметная область: **Химчистка**.

### Архитектура и новые компоненты

Хранение данных переведено с коллекций в памяти на реляционную СУБД **PostgreSQL** с использованием **Entity Framework Core** и совместным запуском через **.NET Aspire**:

* **`DryCleaning.Infrastructure`** — добавлены контекст базы данных `DryCleaningDbContext`, конфигурации таблиц (`IEntityTypeConfiguration<T>`), миграции EF Core (`Migrations/`), инициализатор начальных данных на основе `DataSeeder` (`DbInitializer`) и реализации репозиториев для PostgreSQL (`PostgreSql...Repository`) с сохранением старой реализации `InMemory`.
* **`DryCleaning.ServiceDefaults`** — общие настройки телеметрии (OpenTelemetry), проверок работоспособности (Health Checks) и обнаружения сервисов.
* **`DryCleaning.AppHost`** — проект **.NET Aspire**, отвечающий за автоматический запуск контейнера **PostgreSQL** в Docker и веб-сервера `DryCleaning.Api`.

### Запуск проекта через .NET Aspire

Для запуска требуется установленный **.NET SDK 10** и запущенный **Docker Desktop**.

```bash
dotnet run --project src/DryCleaning.AppHost
```

После запуска откроется панель управления **Aspire Dashboard**, откуда доступны логи сервисов и веб-интерфейс **Swagger UI** (`/swagger`).