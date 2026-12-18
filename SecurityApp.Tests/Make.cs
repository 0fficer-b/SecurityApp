using SecurityApp.Models;

namespace SecurityApp.Tests;

/// <summary>
/// Быстрое создание правильных объектов для тестов
/// В каждом тесте меняется только то, что проверяется, остальное берётся отсюда
/// </summary>
internal static class Make
{
    public static Passport Passport() =>
        new Passport("4510", "123456", new DateTime(2015, 4, 20), "ОВД района Северный");

    public static Client Client(int id = 1, string fullName = "Иванов Иван Иванович") =>
        new Client(id, fullName, "ул. Ленина, д. 5, кв. 12", "+7 900 111-22-33", Passport());

    public static Apartment Apartment(int id = 1, string address = "ул. Ленина, д. 5, кв. 12") =>
        new Apartment(id, address, 9, true, HouseType.Panel, 3, DoorType.Metal, BalconyType.Separate,
            "2 комнаты, кухня, санузел");

    public static Crew Crew(int id = 1) => new Crew(id, "Сидоров А. В.");

    /// <summary>Договор на одну или несколько квартир, плата за каждую 1000.</summary>
    public static Contract Contract(int id, Client client, DateTime start, DateTime end, params Apartment[] apartments)
    {
        var items = new List<ContractItem>();
        foreach (var apartment in apartments) items.Add(new ContractItem(apartment, 1000));
        return new Contract(id, client, start, end, 1500, 80, "", items);
    }

    /// <summary>Договор Иванова на весь 2026 год: штраф 1500, страхование 80 %.</summary>
    public static Contract Contract2026(int id = 17, params Apartment[] apartments) =>
        Contract(id, Client(), Date(1, 1), Date(12, 31), apartments.Length > 0 ? apartments : new[] { Apartment() });

    public static Callout Callout(int id = 1, Apartment? apartment = null, DateTime? calledAt = null, Crew? crew = null) =>
        new Callout(id, apartment ?? Apartment(), calledAt ?? Date(6, 2, 3, 40), crew ?? Crew());

    public static DateTime Date(int month, int day, int hour = 0, int minute = 0, int year = 2026) =>
        new DateTime(year, month, day, hour, minute, 0);
}
