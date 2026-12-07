using DryCleaning.Domain.Entities;
using DryCleaning.Domain.Enums;

namespace DryCleaning.Domain.Data;

/// <summary>Начальные данные химчистки</summary>
public sealed class DataSeeder
{
    /// <summary>Клиенты химчистки</summary>
    public IReadOnlyList<Customer> Customers { get; } =
    [
        new() { Id = 1, FullName = "Мельникова Анна Игоревна", PhoneNumber = "+79000000011" },
        new() { Id = 2, FullName = "Власов Илья Павлович", PhoneNumber = "+79000000012" },
        new() { Id = 3, FullName = "Зайцева Мария Олеговна", PhoneNumber = "+79000000013" },
        new() { Id = 4, FullName = "Абрамов Сергей Петрович", PhoneNumber = "+79000000014" },
        new() { Id = 5, FullName = "Соколов Андрей Денисович", PhoneNumber = "+79000000015" },
        new() { Id = 6, FullName = "Лебедева Ольга Викторовна", PhoneNumber = "+79000000016" },
        new() { Id = 7, FullName = "Кузнецов Михаил Александрович", PhoneNumber = "+79000000017" },
        new() { Id = 8, FullName = "Павлова Дарья Романовна", PhoneNumber = "+79000000018" },
        new() { Id = 9, FullName = "Васильев Павел Алексеевич", PhoneNumber = "+79000000019" },
        new() { Id = 10, FullName = "Фёдорова Елена Николаевна", PhoneNumber = "+79000000020" }
    ];

    /// <summary>Справочник категорий изделий</summary>
    public IReadOnlyList<ItemCategory> Categories { get; } =
    [
        CreateCategory(1, "Пальто", "Сухая чистка", 2400m),
        CreateCategory(2, "Куртки", "Аквачистка", 1800m),
        CreateCategory(3, "Костюмы", "Сухая чистка", 2100m),
        CreateCategory(4, "Платья", "Деликатная чистка", 1700m),
        CreateCategory(5, "Рубашки", "Аквачистка", 650m),
        CreateCategory(6, "Ковры", "Экстракторная чистка", 5200m),
        CreateCategory(7, "Шторы", "Аквачистка", 3000m),
        CreateCategory(8, "Пуховики", "Аквачистка", 2300m),
        CreateCategory(9, "Дублёнки", "Чистка для кожи", 5900m),
        CreateCategory(10, "Меховые изделия", "Деликатная чистка меха", 6500m)
    ];

    /// <summary>Принятые изделия</summary>
    public IReadOnlyList<Item> Items { get; }

    /// <summary>Заказы химчистки</summary>
    public IReadOnlyList<Order> Orders { get; }

    /// <summary>Создаёт набор связанных данных</summary>
    public DataSeeder()
    {
        Items =
        [
            CreateItem(1, "Пальто прямого кроя", "Шерсть", categoryId: 1),
            CreateItem(2, "Куртка демисезонная", "Полиэстер", categoryId: 2),
            CreateItem(3, "Сорочка офисная", "Хлопок", categoryId: 5),
            CreateItem(4, "Пальто шерстяное", "Кашемир", categoryId: 1),
            CreateItem(5, "Костюм классический", "Шерсть", categoryId: 3),
            CreateItem(6, "Ветровка", "Нейлон", categoryId: 2),
            CreateItem(7, "Костюм деловой", "Шерсть", categoryId: 3),
            CreateItem(8, "Платье вечернее", "Шёлк", categoryId: 4),
            CreateItem(9, "Дублёнка короткая", "Овчина", categoryId: 9),
            CreateItem(10, "Пальто зимнее", "Драп", categoryId: 1),
            CreateItem(11, "Пальто двубортное", "Шерсть", categoryId: 1),
            CreateItem(12, "Куртка стёганая", "Полиэстер", categoryId: 2),
            CreateItem(13, "Костюм льняной", "Лён", categoryId: 3),
            CreateItem(14, "Рубашка белая", "Хлопок", categoryId: 5),
            CreateItem(15, "Платье коктейльное", "Вискоза", categoryId: 4),
            CreateItem(16, "Рубашка повседневная", "Лён", categoryId: 5),
            CreateItem(17, "Пуховик детский", "Полиамид", categoryId: 8),
            CreateItem(18, "Шторы в гостиную", "Полиэстер", categoryId: 7),
            CreateItem(19, "Шторы бархатные", "Хлопок", categoryId: 7),
            CreateItem(20, "Ковёр для гостиной", "Шерсть", categoryId: 6),
            CreateItem(21, "Ковёр с длинным ворсом", "Шерсть", categoryId: 6),
            CreateItem(22, "Платье трикотажное", "Вискоза", categoryId: 4),
            CreateItem(23, "Шуба короткая", "Мех норки", categoryId: 10),
            CreateItem(24, "Жилет меховой", "Мех лисы", categoryId: 10),
            CreateItem(25, "Ковёр прикроватный", "Шерсть", categoryId: 6),
            CreateItem(26, "Куртка спортивная", "Полиэстер", categoryId: 2),
            CreateItem(27, "Костюм школьный", "Хлопок", categoryId: 3),
            CreateItem(28, "Пуховик удлинённый", "Полиэстер", categoryId: 8)
        ];

        Orders =
        [
            CreateOrder(1, customerId: 1, itemId: 1, new(2026, 11, 24), 5, OrderStatus.InProgress),
            CreateOrder(2, customerId: 2, itemId: 2, new(2026, 11, 1), 4, OrderStatus.Completed),
            CreateOrder(3, customerId: 1, itemId: 3, new(2026, 11, 7), 2, OrderStatus.Completed),
            CreateOrder(4, customerId: 3, itemId: 4, new(2026, 11, 12), 3, OrderStatus.Completed),
            CreateOrder(5, customerId: 4, itemId: 5, new(2026, 11, 5), 4, OrderStatus.Completed),
            CreateOrder(6, customerId: 1, itemId: 6, new(2026, 11, 16), 4, OrderStatus.Completed),
            CreateOrder(7, customerId: 2, itemId: 7, new(2026, 11, 13), 5, OrderStatus.Completed),
            CreateOrder(8, customerId: 3, itemId: 8, new(2026, 11, 28), 4, OrderStatus.InProgress),
            CreateOrder(9, customerId: 1, itemId: 9, new(2026, 11, 30), 9, OrderStatus.Received),
            CreateOrder(10, customerId: 2, itemId: 10, new(2026, 11, 20), 5, OrderStatus.Completed),
            CreateOrder(11, customerId: 4, itemId: 11, new(2026, 11, 27), 6, OrderStatus.InProgress),
            CreateOrder(12, customerId: 5, itemId: 12, new(2026, 11, 17), 5, OrderStatus.Completed),
            CreateOrder(13, customerId: 5, itemId: 13, new(2026, 11, 30), 6, OrderStatus.Received),
            CreateOrder(14, customerId: 6, itemId: 14, new(2026, 11, 19), 2, OrderStatus.Completed),
            CreateOrder(15, customerId: 7, itemId: 15, new(2026, 11, 21), 4, OrderStatus.Completed),
            CreateOrder(16, customerId: 8, itemId: 16, new(2026, 10, 10), 3, OrderStatus.Completed),
            CreateOrder(17, customerId: 9, itemId: 17, new(2026, 9, 10), 7, OrderStatus.Completed),
            CreateOrder(18, customerId: 10, itemId: 18, new(2026, 6, 5), 7, OrderStatus.Completed),
            CreateOrder(19, customerId: 1, itemId: 19, new(2026, 2, 12), 14, OrderStatus.Completed),
            CreateOrder(20, customerId: 4, itemId: 20, new(2026, 1, 21), 14, OrderStatus.Completed),
            CreateOrder(21, customerId: 6, itemId: 21, new(2025, 11, 30), 9, OrderStatus.Completed),
            CreateOrder(22, customerId: 1, itemId: 22, new(2025, 11, 29), 5, OrderStatus.Completed),
            CreateOrder(23, customerId: 6, itemId: 23, new(2025, 11, 12), 10, OrderStatus.Completed),
            CreateOrder(24, customerId: 6, itemId: 24, new(2025, 9, 14), 10, OrderStatus.Completed),
            CreateOrder(25, customerId: 4, itemId: 25, new(2026, 3, 10), 14, OrderStatus.Completed),
            CreateOrder(26, customerId: 3, itemId: 26, new(2026, 12, 1), 3, OrderStatus.Received),
            CreateOrder(27, customerId: 2, itemId: 27, new(2026, 10, 31), 5, OrderStatus.Completed),
            CreateOrder(28, customerId: 6, itemId: 28, new(2026, 11, 29), 8, OrderStatus.Received)
        ];
    }

    private static ItemCategory CreateCategory(int id, string name, string recommendedCleaningMethod, decimal cleaningPrice) =>
        new()
        {
            Id = id,
            Name = name,
            RecommendedCleaningMethod = recommendedCleaningMethod,
            CleaningPrice = cleaningPrice
        };

    private Item CreateItem(int id, string name, string material, int categoryId) =>
        new()
        {
            Id = id,
            Name = name,
            Material = material,
            Category = Categories.Single(category => category.Id == categoryId)
        };

    private Order CreateOrder(int id, int customerId, int itemId, DateOnly receivedOn, int processingDays, OrderStatus status) =>
        new()
        {
            Id = id,
            Customer = Customers.Single(customer => customer.Id == customerId),
            Item = Items.Single(item => item.Id == itemId),
            ReceivedOn = receivedOn,
            ProcessingDays = processingDays,
            Status = status
        };
}
