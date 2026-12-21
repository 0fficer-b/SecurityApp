using SecurityApp.Models;

namespace SecurityApp.Services;

/// <summary>
/// Заполняет отдел данными для демонстрации: на них видны все правила программы.
/// </summary>
public static class TestData
{
    public static void Fill(SecurityDepartment department)
    {
        ArgumentNullException.ThrowIfNull(department);

        // Клиенты
        var ivanov = new Client(1, "Иванов Иван Иванович", "ул. Ленина, д. 5, кв. 12", "+7 900 111-22-33",
            new Passport("4510", "123456", new DateTime(2015, 4, 20), "ОВД района Северный"));
        var petrova = new Client(2, "Петрова Анна Сергеевна", "ул. Мира, д. 1, кв. 3", "+7 900 444-55-66",
            new Passport("4512", "654321", new DateTime(2018, 9, 3), "ОВД района Центральный"));
        var smirnov = new Client(3, "Смирнов Олег Петрович", "ул. Садовая, д. 10, кв. 7", "+7 900 777-88-99",
            new Passport("4507", "111222", new DateTime(2012, 1, 15), "ОВД района Южный"));
        department.Clients.Add(ivanov);
        department.Clients.Add(petrova);
        department.Clients.Add(smirnov);

        // Квартиры
        var lenina12 = new Apartment(1, "ул. Ленина, д. 5, кв. 12", 9, true, HouseType.Panel, 3,
            DoorType.Metal, BalconyType.Separate, "2 комнаты, 59,4 кв. м: гостиная 18 и спальня 14,4 (окна во двор), кухня 9,6, " +
            "прихожая, совмещённый санузел; балкон из спальни");
        var lenina45 = new Apartment(2, "ул. Ленина, д. 5, кв. 45", 9, true, HouseType.Panel, 8,
            DoorType.Wooden, BalconyType.Combined, "1 комната, 42 кв. м: комната 16 и кухня 10,6, прихожая, санузел; " +
            "лоджия 7,7 кв. м с выходом из комнаты и кухни");
        var mira3 = new Apartment(3, "ул. Мира, д. 1, кв. 3", 5, false, HouseType.Brick, 1,
            DoorType.Metal, BalconyType.None, "3 комнаты, 70 кв. м: гостиная 18, спальня 12, детская 10, кухня 9, " +
            "прихожая 13,5, раздельные ванная и туалет; окна на улицу");
        var sadovaya7 = new Apartment(4, "ул. Садовая, д. 10, кв. 7", 12, true, HouseType.Brick, 5,
            DoorType.Other, BalconyType.Separate, "2 комнаты, 59,5 кв. м: гостиная 16 с балконом, спальня 12, кухня 14,4, " +
            "прихожая, санузел, кладовая");
        // Картинки планов лежат в папке plans проекта
        lenina12.PlanImage = "1.png";
        lenina45.PlanImage = "2.png";
        mira3.PlanImage = "3.png";
        sadovaya7.PlanImage = "4.png";
        department.Apartments.Add(lenina12);
        department.Apartments.Add(lenina45);
        department.Apartments.Add(mira3);
        department.Apartments.Add(sadovaya7);

        // Экипажи
        var sidorov = new Crew(1, "Сидоров А. В.");
        var kuznetsov = new Crew(2, "Кузнецов Д. М.");
        department.Crews.Add(sidorov);
        department.Crews.Add(kuznetsov);

        // Договоры
        // Иванов: две квартиры одним договором, весь 2026 год
        department.Contracts.Add(new Contract(17, ivanov, new DateTime(2026, 1, 1), new DateTime(2026, 12, 31),
            1500, 80, "Ключи от квартиры хранятся у соседки из кв. 13",
            new List<ContractItem> { new ContractItem(lenina12, 900), new ContractItem(lenina45, 700) }));

        // Петрова: с 1 марта 2026 на год
        department.Contracts.Add(new Contract(18, petrova, new DateTime(2026, 3, 1), new DateTime(2027, 2, 28),
            2000, 60, "",
            new List<ContractItem> { new ContractItem(mira3, 1200) }));

        // Смирнов: договор закончился в 2025 году, поэтому выезд на Садовую сейчас невозможен
        department.Contracts.Add(new Contract(19, smirnov, new DateTime(2025, 1, 1), new DateTime(2025, 12, 31),
            1000, 50, "",
            new List<ContractItem> { new ContractItem(sadovaya7, 1100) }));

        // Выезды 
        // 1. Иванов пришёл домой и не снял квартиру с охраны вовремя
        var callout1 = new Callout(1, lenina12, new DateTime(2026, 3, 15, 19, 5, 0), sidorov);
        callout1.SetCallReason(CallReason.DisarmViolation);
        department.RegisterCallout(callout1);

        // 2. Кража по вине отдела, вора задержали
        var callout2 = new Callout(2, lenina12, new DateTime(2026, 6, 2, 3, 40, 0), kuznetsov);
        callout2.SetCallReason(CallReason.Intrusion);
        callout2.AddStolenItem(new StolenItem("Ноутбук", 70000));
        callout2.AddStolenItem(new StolenItem("Ювелирные украшения", 30000));
        callout2.SetDetention(new DetentionDocument("45", new DateTime(2026, 6, 2), "Задержан на лестничной площадке"));
        callout2.DepartmentAtFault = true;
        department.RegisterCallout(callout2);

        // 3. Ложное срабатывание: ни штрафа, ни страховки
        var callout3 = new Callout(3, mira3, new DateTime(2026, 4, 20, 14, 10, 0), sidorov);
        callout3.SetCallReason(CallReason.FalseAlarm);
        department.RegisterCallout(callout3);

        // 4. Кража, но отдел не виноват (экипаж приехал вовремя): страховки нет
        var callout4 = new Callout(4, mira3, new DateTime(2026, 9, 10, 2, 15, 0), kuznetsov);
        callout4.SetCallReason(CallReason.Intrusion);
        callout4.AddStolenItem(new StolenItem("Телевизор", 45000));
        department.RegisterCallout(callout4);

        // 5. Экипаж только выехал, причина ещё не установлена: результат можно оформить через меню
        var callout5 = new Callout(5, lenina45, new DateTime(2026, 11, 5, 22, 30, 0), sidorov);
        department.RegisterCallout(callout5);
    }
}
