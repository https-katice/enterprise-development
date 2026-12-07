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

    private static ItemCategory CreateCategory(int id, string name, string recommendedCleaningMethod, decimal cleaningPrice) =>
        new()
        {
            Id = id,
            Name = name,
            RecommendedCleaningMethod = recommendedCleaningMethod,
            CleaningPrice = cleaningPrice
        };

}
