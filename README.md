## Лабораторная №3

Предметная область: **Химчистка**.

### Архитектура и новые компоненты

Проект переведён на реляционную СУБД **PostgreSQL** с использованием **Entity Framework Core** и оркестрацией через **.NET Aspire**:

* **`DryCleaning.Infrastructure`** — добавлены `DryCleaningDbContext`, конфигурации сущностей (`IEntityTypeConfiguration<T>`), миграции EF Core (`Migrations/`) и реализации репозиториев для PostgreSQL (`PostgreSql...Repository`) с сохранением старой реализации `InMemory`.
* **`DryCleaning.ServiceDefaults`** — общие настройки телеметрии (OpenTelemetry), проверок работоспособности (Health Checks) и отказоустойчивости HTTP-клиентов.
* **`DryCleaning.AppHost`** — оркестратор **.NET Aspire**, автоматически запускающий контейнер **PostgreSQL**, веб-сервер `DryCleaning.Api` и фоновый сервис генерации данных.
* **`DryCleaning.DataGenerator`** — сервис автоматического наполнения базы данных реалистичными тестовыми записями на русском языке с помощью библиотеки **Bogus** через REST API.

### Запуск проекта через .NET Aspire

Для запуска требуется установленный **.NET SDK 10** и запущенный **Docker Desktop**.

```bash
dotnet run --project src/DryCleaning.AppHost
```

После запуска откроется панель управления **Aspire Dashboard**, откуда доступны логи всех сервисов и веб-интерфейс **Swagger UI** (`/swagger`).