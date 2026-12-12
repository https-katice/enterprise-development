using System.Net.Http.Json;
using Bogus;
using DryCleaning.Contracts.Dtos.Categories;
using DryCleaning.Contracts.Dtos.Customers;
using DryCleaning.Contracts.Dtos.Items;
using DryCleaning.Contracts.Dtos.Orders;
using DryCleaning.Domain.Enums;

namespace DryCleaning.DataGenerator;

/// <summary>Фоновый сервис генерации тестовых данных химчистки через Bogus</summary>
/// <param name="httpClientFactory">Фабрика HTTP-клиентов</param>
/// <param name="configuration">Конфигурация приложения</param>
/// <param name="logger">Логгер</param>
public sealed class GeneratorWorker(
    IHttpClientFactory httpClientFactory,
    IConfiguration configuration,
    ILogger<GeneratorWorker> logger) : BackgroundService
{
    private static readonly string[] _categoryNames =
    [
        "Пальто и плащи",
        "Деловые костюмы",
        "Вечерние платья",
        "Пуховики и куртки",
        "Изделия из кожи и замши",
        "Меховые изделия",
        "Свитера и трикотаж",
        "Рубашки и блузки"
    ];

    private static readonly string[] _cleaningMethods =
    [
        "Деликатная сухая химчистка",
        "Аквачистка с кондиционированием",
        "Биочистка бальзамами",
        "Паровая обработка и отпаривание",
        "Специализированная чистка с водоотталкивающей пропиткой"
    ];

    private static readonly string[] _itemNames =
    [
        "Пальто кашемировое",
        "Костюм-двойка шерстяной",
        "Пуховик зимний",
        "Платье шёлковое",
        "Куртка кожаная",
        "Свитер мериносовый",
        "Рубашка хлопковая",
        "Брюки классические",
        "Пиджак твидовый",
        "Шуба норковая"
    ];

    private static readonly string[] _materials =
    [
        "Шерсть",
        "Кашемир",
        "Хлопок",
        "Шёлк",
        "Натуральная кожа",
        "Полиэстер",
        "Лён",
        "Замша"
    ];

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var client = httpClientFactory.CreateClient("drycleaning-api");

        var categories = await client.GetFromJsonAsync<List<CategoryDto>>("/api/categories", stoppingToken);
        var customers = await client.GetFromJsonAsync<List<CustomerDto>>("/api/customers", stoppingToken);
        var items = await client.GetFromJsonAsync<List<ItemDto>>("/api/items", stoppingToken);
        var orders = await client.GetFromJsonAsync<List<OrderDto>>("/api/orders", stoppingToken);

        if (categories is null || customers is null || items is null || orders is null)
        {
            throw new InvalidOperationException("Не удалось получить данные из API.");
        }

        if (categories.Count > 0 || customers.Count > 0 || items.Count > 0 || orders.Count > 0)
        {
            logger.LogWarning(
                "В базе уже есть данные. Генерация пропущена. Категории: {Categories}, клиенты: {Customers}, изделия: {Items}, заказы: {Orders}.",
                categories.Count,
                customers.Count,
                items.Count,
                orders.Count);
            return;
        }

        logger.LogInformation("Запуск генерации тестовых данных через Bogus...");
        var faker = new Faker("ru");

        var createdCategories = new List<CategoryDto>();
        foreach (var categoryName in _categoryNames)
        {
            var request = new CategoryCreateUpdateRequest
            {
                Name = categoryName,
                RecommendedCleaningMethod = faker.PickRandom(_cleaningMethods),
                CleaningPrice = Math.Round(faker.Random.Decimal(600m, 6500m), 2)
            };

            var response = await client.PostAsJsonAsync("/api/categories", request, stoppingToken);
            response.EnsureSuccessStatusCode();

            var created = await response.Content.ReadFromJsonAsync<CategoryDto>(stoppingToken)
                ?? throw new InvalidOperationException("Сервер вернул пустой ответ при создании категории.");
            createdCategories.Add(created);
        }

        var createdCustomers = new List<CustomerDto>();
        for (var i = 0; i < 15; i++)
        {
            var request = new CustomerCreateUpdateRequest
            {
                FullName = faker.Name.FullName(),
                PhoneNumber = faker.Phone.PhoneNumber("+7 (9##) ###-##-##")
            };

            var response = await client.PostAsJsonAsync("/api/customers", request, stoppingToken);
            response.EnsureSuccessStatusCode();

            var created = await response.Content.ReadFromJsonAsync<CustomerDto>(stoppingToken)
                ?? throw new InvalidOperationException("Сервер вернул пустой ответ при создании клиента.");
            createdCustomers.Add(created);
        }

        var createdItems = new List<ItemDto>();
        for (var i = 0; i < 25; i++)
        {
            var category = faker.PickRandom(createdCategories);
            var request = new ItemCreateUpdateRequest
            {
                Name = faker.PickRandom(_itemNames),
                CategoryId = category.Id,
                Material = faker.PickRandom(_materials)
            };

            var response = await client.PostAsJsonAsync("/api/items", request, stoppingToken);
            response.EnsureSuccessStatusCode();

            var created = await response.Content.ReadFromJsonAsync<ItemDto>(stoppingToken)
                ?? throw new InvalidOperationException("Сервер вернул пустой ответ при создании изделия.");
            createdItems.Add(created);
        }

        var referenceDateValue = configuration["Generator:ReferenceDate"];
        var referenceDate = DateOnly.TryParse(referenceDateValue, out var parsedDate)
            ? parsedDate
            : DateOnly.FromDateTime(DateTime.UtcNow);

        var statuses = Enum.GetValues<OrderStatus>();

        for (var i = 0; i < 35; i++)
        {
            var customer = faker.PickRandom(createdCustomers);
            var item = faker.PickRandom(createdItems);
            var daysAgo = faker.Random.Int(1, 330);
            var status = i < statuses.Length ? statuses[i] : faker.PickRandom(statuses);

            var request = new OrderCreateUpdateRequest
            {
                CustomerId = customer.Id,
                ItemId = item.Id,
                ReceivedOn = referenceDate.AddDays(-daysAgo),
                ProcessingDays = faker.Random.Int(1, 14),
                Status = status
            };

            var response = await client.PostAsJsonAsync("/api/orders", request, stoppingToken);
            response.EnsureSuccessStatusCode();
        }

        logger.LogInformation(
            "Генерация успешно завершена: создано {Categories} категорий, {Customers} клиентов, {Items} изделий и 35 заказов.",
            createdCategories.Count,
            createdCustomers.Count,
            createdItems.Count);
    }
}