using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DryCleaning.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "customers",
                columns: new[] { "id", "full_name", "phone_number" },
                values: new object[,]
                {
                    { 1, "Мельникова Анна Игоревна", "+79000000011" },
                    { 2, "Власов Илья Павлович", "+79000000012" },
                    { 3, "Зайцева Мария Олеговна", "+79000000013" },
                    { 4, "Абрамов Сергей Петрович", "+79000000014" },
                    { 5, "Соколов Андрей Денисович", "+79000000015" },
                    { 6, "Лебедева Ольга Викторовна", "+79000000016" },
                    { 7, "Кузнецов Михаил Александрович", "+79000000017" },
                    { 8, "Павлова Дарья Романовна", "+79000000018" },
                    { 9, "Васильев Павел Алексеевич", "+79000000019" },
                    { 10, "Фёдорова Елена Николаевна", "+79000000020" }
                });

            migrationBuilder.InsertData(
                table: "items",
                columns: new[] { "id", "material", "name", "category_id" },
                values: new object[,]
                {
                    { 1, "Шерсть", "Пальто прямого кроя", 1 },
                    { 2, "Полиэстер", "Куртка демисезонная", 2 },
                    { 3, "Хлопок", "Сорочка офисная", 5 },
                    { 4, "Кашемир", "Пальто шерстяное", 1 },
                    { 5, "Шерсть", "Костюм классический", 3 },
                    { 6, "Нейлон", "Ветровка", 2 },
                    { 7, "Шерсть", "Костюм деловой", 3 },
                    { 8, "Шёлк", "Платье вечернее", 4 },
                    { 9, "Овчина", "Дублёнка короткая", 9 },
                    { 10, "Драп", "Пальто зимнее", 1 },
                    { 11, "Шерсть", "Пальто двубортное", 1 },
                    { 12, "Полиэстер", "Куртка стёганая", 2 },
                    { 13, "Лён", "Костюм льняной", 3 },
                    { 14, "Хлопок", "Рубашка белая", 5 },
                    { 15, "Вискоза", "Платье коктейльное", 4 },
                    { 16, "Лён", "Рубашка повседневная", 5 },
                    { 17, "Полиамид", "Пуховик детский", 8 },
                    { 18, "Полиэстер", "Шторы в гостиную", 7 },
                    { 19, "Хлопок", "Шторы бархатные", 7 },
                    { 20, "Шерсть", "Ковёр для гостиной", 6 },
                    { 21, "Шерсть", "Ковёр с длинным ворсом", 6 },
                    { 22, "Вискоза", "Платье трикотажное", 4 },
                    { 23, "Мех норки", "Шуба короткая", 10 },
                    { 24, "Мех лисы", "Жилет меховой", 10 },
                    { 25, "Шерсть", "Ковёр прикроватный", 6 },
                    { 26, "Полиэстер", "Куртка спортивная", 2 },
                    { 27, "Хлопок", "Костюм школьный", 3 },
                    { 28, "Полиэстер", "Пуховик удлинённый", 8 }
                });

            migrationBuilder.InsertData(
                table: "orders",
                columns: new[] { "id", "processing_days", "received_on", "status", "customer_id", "item_id" },
                values: new object[,]
                {
                    { 1, 5, new DateOnly(2026, 11, 24), 1, 1, 1 },
                    { 2, 4, new DateOnly(2026, 11, 1), 2, 2, 2 },
                    { 3, 2, new DateOnly(2026, 11, 7), 2, 1, 3 },
                    { 4, 3, new DateOnly(2026, 11, 12), 2, 3, 4 },
                    { 5, 4, new DateOnly(2026, 11, 5), 2, 4, 5 },
                    { 6, 4, new DateOnly(2026, 11, 16), 2, 1, 6 },
                    { 7, 5, new DateOnly(2026, 11, 13), 2, 2, 7 },
                    { 8, 4, new DateOnly(2026, 11, 28), 1, 3, 8 },
                    { 9, 9, new DateOnly(2026, 11, 30), 0, 1, 9 },
                    { 10, 5, new DateOnly(2026, 11, 20), 2, 2, 10 },
                    { 11, 6, new DateOnly(2026, 11, 27), 1, 4, 11 },
                    { 12, 5, new DateOnly(2026, 11, 17), 2, 5, 12 },
                    { 13, 6, new DateOnly(2026, 11, 30), 0, 5, 13 },
                    { 14, 2, new DateOnly(2026, 11, 19), 2, 6, 14 },
                    { 15, 4, new DateOnly(2026, 11, 21), 2, 7, 15 },
                    { 16, 3, new DateOnly(2026, 10, 10), 2, 8, 16 },
                    { 17, 7, new DateOnly(2026, 9, 10), 2, 9, 17 },
                    { 18, 7, new DateOnly(2026, 6, 5), 2, 10, 18 },
                    { 19, 14, new DateOnly(2026, 2, 12), 2, 1, 19 },
                    { 20, 14, new DateOnly(2026, 1, 21), 2, 4, 20 },
                    { 21, 9, new DateOnly(2025, 11, 30), 2, 6, 21 },
                    { 22, 5, new DateOnly(2025, 11, 29), 2, 1, 22 },
                    { 23, 10, new DateOnly(2025, 11, 12), 2, 6, 23 },
                    { 24, 10, new DateOnly(2025, 9, 14), 2, 6, 24 },
                    { 25, 14, new DateOnly(2026, 3, 10), 2, 4, 25 },
                    { 26, 3, new DateOnly(2026, 12, 1), 0, 3, 26 },
                    { 27, 5, new DateOnly(2026, 10, 31), 2, 2, 27 },
                    { 28, 8, new DateOnly(2026, 11, 29), 0, 6, 28 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "items",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "items",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "items",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "items",
                keyColumn: "id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "items",
                keyColumn: "id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "items",
                keyColumn: "id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "items",
                keyColumn: "id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "items",
                keyColumn: "id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "items",
                keyColumn: "id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "items",
                keyColumn: "id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "items",
                keyColumn: "id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "items",
                keyColumn: "id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "items",
                keyColumn: "id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "items",
                keyColumn: "id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "items",
                keyColumn: "id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "items",
                keyColumn: "id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "items",
                keyColumn: "id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "items",
                keyColumn: "id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "items",
                keyColumn: "id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "items",
                keyColumn: "id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "items",
                keyColumn: "id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "items",
                keyColumn: "id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "items",
                keyColumn: "id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "items",
                keyColumn: "id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "items",
                keyColumn: "id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "items",
                keyColumn: "id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "items",
                keyColumn: "id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "items",
                keyColumn: "id",
                keyValue: 28);
        }
    }
}
