using SecurityApp.Data;
using SecurityApp.Models;
using SecurityApp.Services;

namespace SecurityApp.UI;

/// <summary>
/// Консольное меню. Только спрашивает и показывает:
/// все правила и проверки живут в моделях, хранилищах и сервисах.
/// </summary>
public class ConsoleMenu
{
    private readonly SecurityDepartment _department;

    public ConsoleMenu(SecurityDepartment department)
    {
        ArgumentNullException.ThrowIfNull(department);
        _department = department;
    }

    public void Run()
    {
        while (true)
        {
            int choice = ChooseMenuItem("Отдел вневедомственной охраны",
                "Клиенты", "Квартиры", "Договоры", "Экипажи", "Выезды", "Расчёты");
            switch (choice)
            {
                case 0: Console.WriteLine("До свидания!"); return;
                case 1: ClientsMenu(); break;
                case 2: ApartmentsMenu(); break;
                case 3: ContractsMenu(); break;
                case 4: CrewsMenu(); break;
                case 5: CalloutsMenu(); break;
                case 6: PaymentsMenu(); break;
            }
        }
    }

    // Подменю

    private void ClientsMenu()
    {
        while (true)
        {
            int choice = ChooseMenuItem("Клиенты", "Список клиентов", "Найти по ФИО", "Добавить клиента");
            if (choice == 0) return;
            try
            {
                switch (choice)
                {
                    case 1: PrintClients(_department.Clients.GetAll()); break;
                    case 2: FindClients(); break;
                    case 3: AddClient(); break;
                }
            }
            catch (ArgumentException e) { ShowError(e.Message); }
            catch (InvalidOperationException e) { ShowError(e.Message); }
        }
    }

    private void ApartmentsMenu()
    {
        while (true)
        {
            int choice = ChooseMenuItem("Квартиры", "Список квартир", "Найти по адресу", "Добавить квартиру");
            if (choice == 0) return;
            try
            {
                switch (choice)
                {
                    case 1: PrintApartments(_department.Apartments.GetAll()); break;
                    case 2: FindApartments(); break;
                    case 3: AddApartment(); break;
                }
            }
            catch (ArgumentException e) { ShowError(e.Message); }
            catch (InvalidOperationException e) { ShowError(e.Message); }
        }
    }

    private void ContractsMenu()
    {
        while (true)
        {
            int choice = ChooseMenuItem("Договоры", "Список договоров", "Договоры клиента",
                "Действующий договор квартиры на дату", "Заключить договор");
            if (choice == 0) return;
            try
            {
                switch (choice)
                {
                    case 1: PrintContracts(_department.Contracts.GetAll()); break;
                    case 2: ShowClientContracts(); break;
                    case 3: ShowActiveContract(); break;
                    case 4: AddContract(); break;
                }
            }
            catch (ArgumentException e) { ShowError(e.Message); }
            catch (InvalidOperationException e) { ShowError(e.Message); }
        }
    }

    private void CrewsMenu()
    {
        while (true)
        {
            int choice = ChooseMenuItem("Экипажи", "Список экипажей", "Добавить экипаж");
            if (choice == 0) return;
            try
            {
                switch (choice)
                {
                    case 1: PrintCrews(); break;
                    case 2: AddCrew(); break;
                }
            }
            catch (ArgumentException e) { ShowError(e.Message); }
            catch (InvalidOperationException e) { ShowError(e.Message); }
        }
    }

    private void CalloutsMenu()
    {
        while (true)
        {
            int choice = ChooseMenuItem("Выезды", "Список выездов", "Выезды по квартире", "Выезды за период",
                "Зарегистрировать выезд", "Оформить результат выезда");
            if (choice == 0) return;
            try
            {
                switch (choice)
                {
                    case 1: PrintCallouts(_department.Callouts.GetAll()); break;
                    case 2: ShowCalloutsByApartment(); break;
                    case 3: ShowCalloutsByPeriod(); break;
                    case 4: RegisterCallout(); break;
                    case 5: CompleteCallout(); break;
                }
            }
            catch (ArgumentException e) { ShowError(e.Message); }
            catch (InvalidOperationException e) { ShowError(e.Message); }
        }
    }

    private void PaymentsMenu()
    {
        while (true)
        {
            int choice = ChooseMenuItem("Расчёты", "Штраф и страховка по выезду", "Отчёт за период",
                "Абонентская плата клиента");
            if (choice == 0) return;
            try
            {
                switch (choice)
                {
                    case 1: ShowCalloutPayments(); break;
                    case 2: ShowPeriodReport(); break;
                    case 3: ShowClientMonthlyFee(); break;
                }
            }
            catch (ArgumentException e) { ShowError(e.Message); }
            catch (InvalidOperationException e) { ShowError(e.Message); }
        }
    }

    // Клиенты

    private void FindClients()
    {
        string text = ConsoleInput.ReadString("Часть ФИО: ");
        PrintClients(_department.Clients.FindByName(text));
    }

    private void AddClient()
    {
        string fullName = ConsoleInput.ReadString("ФИО: ");
        string address = ConsoleInput.ReadString("Адрес: ");
        string phone = ConsoleInput.ReadString("Телефон: ");
        Console.WriteLine("Паспорт:");
        string series = ConsoleInput.ReadString("  серия: ");
        string number = ConsoleInput.ReadString("  номер: ");
        DateTime issueDate = ConsoleInput.ReadDate("  дата выдачи (дд.мм.гггг): ");
        string issuedBy = ConsoleInput.ReadString("  кем выдан: ");

        var passport = new Passport(series, number, issueDate, issuedBy);
        var client = new Client(NextId(_department.Clients), fullName, address, phone, passport);
        _department.Clients.Add(client);
        ShowSuccess($"Клиент добавлен, Id {client.Id}");
    }

    // Квартиры

    private void FindApartments()
    {
        string text = ConsoleInput.ReadString("Часть адреса: ");
        PrintApartments(_department.Apartments.FindByAddress(text));
    }

    private void AddApartment()
    {
        string address = ConsoleInput.ReadString("Адрес: ");
        int houseFloors = ConsoleInput.ReadInt("Этажей в доме: ", 1, 200);
        int floor = ConsoleInput.ReadInt("Этаж квартиры: ", 1, houseFloors);
        HouseType houseType = ConsoleInput.ReadEnum<HouseType>("Тип дома:", ToText);
        DoorType doorType = ConsoleInput.ReadEnum<DoorType>("Тип двери:", ToText);
        BalconyType balconyType = ConsoleInput.ReadEnum<BalconyType>("Балкон:", ToText);
        bool hasCodeLock = ConsoleInput.ReadYesNo("Есть кодовый замок в подъезде?");
        string planDescription = ConsoleInput.ReadString("Описание плана (комнаты, площади, расположение): ");

        var apartment = new Apartment(NextId(_department.Apartments), address, houseFloors, hasCodeLock,
            houseType, floor, doorType, balconyType, planDescription);
        _department.Apartments.Add(apartment);
        ShowSuccess($"Квартира добавлена, Id {apartment.Id}");
    }

    // Договоры

    private void ShowClientContracts()
    {
        PrintClients(_department.Clients.GetAll());
        Client client = ChooseById(_department.Clients, "клиента");
        PrintContracts(_department.Contracts.GetByClient(client));
    }

    private void ShowActiveContract()
    {
        PrintApartments(_department.Apartments.GetAll());
        Apartment apartment = ChooseById(_department.Apartments, "квартиры");
        DateTime date = ConsoleInput.ReadDate("Дата (дд.мм.гггг): ");

        Contract? contract = _department.Contracts.FindActive(apartment, date);
        if (contract == null)
        {
            Console.WriteLine($"На {date:dd.MM.yyyy} квартира не под охраной.");
            return;
        }
        PrintContract(contract);
    }

    private void AddContract()
    {
        PrintClients(_department.Clients.GetAll());
        Client client = ChooseById(_department.Clients, "клиента");
        DateTime startDate = ConsoleInput.ReadDate("Начало действия (дд.мм.гггг): ");
        DateTime endDate = ConsoleInput.ReadDate("Конец действия (дд.мм.гггг): ");
        decimal fine = ConsoleInput.ReadDecimal("Штраф за нарушение правил отключения, руб.: ");
        decimal insuranceRate = ConsoleInput.ReadDecimal("Ставка страхования, %: ");
        string additionalTerms = ConsoleInput.ReadOptionalString("Дополнительные условия (можно пусто): ");

        // Квартиры договора: добавляем по одной, пока не введут 0
        var items = new List<ContractItem>();
        PrintApartments(_department.Apartments.GetAll());
        while (true)
        {
            int id = ConsoleInput.ReadInt("Id квартиры (0 - закончить): ", 0, int.MaxValue);
            if (id == 0) break;

            Apartment? apartment = _department.Apartments.GetById(id);
            if (apartment == null)
            {
                Console.WriteLine("  Такой квартиры нет.");
                continue;
            }
            decimal monthlyFee = ConsoleInput.ReadDecimal("  Абонентская плата в месяц, руб.: ");
            items.Add(new ContractItem(apartment, monthlyFee));
        }

        // Все проверки (даты, ставка, повторы квартир, пересечение с другими договорами)
        // делают конструктор Contract и ContractRepository.Add
        var contract = new Contract(NextId(_department.Contracts), client, startDate, endDate,
            fine, insuranceRate, additionalTerms, items);
        _department.Contracts.Add(contract);
        ShowSuccess($"Договор {contract.Id} заключён");
    }

    // Экипажи

    private void AddCrew()
    {
        string commanderName = ConsoleInput.ReadString("ФИО командира экипажа: ");
        var crew = new Crew(NextId(_department.Crews), commanderName);
        _department.Crews.Add(crew);
        ShowSuccess($"Экипаж добавлен, Id {crew.Id}");
    }

    // Выезды

    private void ShowCalloutsByApartment()
    {
        PrintApartments(_department.Apartments.GetAll());
        Apartment apartment = ChooseById(_department.Apartments, "квартиры");
        PrintCallouts(_department.Callouts.GetByApartment(apartment));
    }

    private void ShowCalloutsByPeriod()
    {
        DateTime from = ConsoleInput.ReadDate("С (дд.мм.гггг): ");
        DateTime to = ConsoleInput.ReadDate("По (дд.мм.гггг): ");
        PrintCallouts(_department.Callouts.GetByPeriod(from, to));
    }

    private void RegisterCallout()
    {
        PrintApartments(_department.Apartments.GetAll());
        Apartment apartment = ChooseById(_department.Apartments, "квартиры");
        PrintCrews();
        Crew crew = ChooseById(_department.Crews, "экипажа");
        DateTime calledAt = ConsoleInput.ReadDateTimeOrNow("Дата и время вызова (дд.мм.гггг чч:мм, пусто - сейчас): ");

        var callout = new Callout(NextId(_department.Callouts), apartment, calledAt, crew);
        _department.RegisterCallout(callout);
        ShowSuccess($"Выезд зарегистрирован, Id {callout.Id}. Результат оформите после прибытия экипажа.");
    }

    private void CompleteCallout()
    {
        PrintCallouts(_department.Callouts.GetAll());
        Callout callout = ChooseById(_department.Callouts, "выезда");
        if (callout.Reason != null)
        {
            ShowError("Результат этого выезда уже оформлен.");
            return;
        }

        CallReason reason = ConsoleInput.ReadEnum<CallReason>("Причина вызова:", ToText);
        callout.SetCallReason(reason);

        if (reason == CallReason.Intrusion)
        {
            Console.WriteLine("Похищенные вещи (пустое название - закончить):");
            while (true)
            {
                string name = ConsoleInput.ReadOptionalString("  Название: ");
                if (name.Length == 0) break;
                decimal value = ConsoleInput.ReadDecimal("  Оценочная стоимость, руб.: ");
                try
                {
                    callout.AddStolenItem(new StolenItem(name, value));
                }
                catch (ArgumentException e)
                {
                    // Неправильную вещь пропускаем, остальные уже введённые не теряем
                    ShowError(e.Message);
                }
            }

            if (ConsoleInput.ReadYesNo("Нарушитель задержан?"))
            {
                string number = ConsoleInput.ReadString("  Номер протокола: ");
                DateTime date = ConsoleInput.ReadDate("  Дата протокола (дд.мм.гггг): ");
                string description = ConsoleInput.ReadOptionalString("  Описание (можно пусто): ");
                callout.SetDetention(new DetentionDocument(number, date, description));
            }

            if (callout.HasTheft())
            {
                callout.DepartmentAtFault = ConsoleInput.ReadYesNo("Кража произошла по вине отдела?");
            }
        }

        ShowSuccess("Результат выезда оформлен");
        PrintCallout(callout);
    }

    // Расчёты

    private void ShowCalloutPayments()
    {
        PrintCallouts(_department.Callouts.GetAll());
        Callout callout = ChooseById(_department.Callouts, "выезда");
        if (callout.Reason == null)
        {
            Console.WriteLine("Причина вызова ещё не установлена, считать рано.");
            return;
        }

        decimal fine = _department.Payments.CalculateFine(callout);
        decimal insurance = _department.Payments.CalculateInsurance(callout);
        Console.WriteLine($"Штраф клиенту:          {fine:N2} руб.");
        Console.WriteLine($"Страховая выплата:      {insurance:N2} руб.");
    }

    private void ShowPeriodReport()
    {
        DateTime from = ConsoleInput.ReadDate("С (дд.мм.гггг): ");
        DateTime to = ConsoleInput.ReadDate("По (дд.мм.гггг): ");
        List<Callout> callouts = _department.Callouts.GetByPeriod(from, to);
        if (callouts.Count == 0)
        {
            Console.WriteLine("За этот период выездов не было.");
            return;
        }

        decimal totalFines = 0;
        decimal totalInsurance = 0;
        Console.WriteLine($"Выезды с {from:dd.MM.yyyy} по {to:dd.MM.yyyy}:");
        foreach (var callout in callouts)
        {
            if (callout.Reason == null)
            {
                Console.WriteLine($"  {callout.Id}. {callout.CalledAt:dd.MM.yyyy HH:mm}, {callout.Apartment.Address}: результат не оформлен");
                continue;
            }
            decimal fine = _department.Payments.CalculateFine(callout);
            decimal insurance = _department.Payments.CalculateInsurance(callout);
            totalFines += fine;
            totalInsurance += insurance;
            Console.WriteLine($"  {callout.Id}. {callout.CalledAt:dd.MM.yyyy HH:mm}, {callout.Apartment.Address}, " +
                $"{ToText(callout.Reason)}: штраф {fine:N2}, страховка {insurance:N2}");
        }
        Console.WriteLine($"Всего выездов: {callouts.Count}");
        Console.WriteLine($"Штрафов к получению: {totalFines:N2} руб.");
        Console.WriteLine($"Страховых выплат:    {totalInsurance:N2} руб.");
    }

    private void ShowClientMonthlyFee()
    {
        PrintClients(_department.Clients.GetAll());
        Client client = ChooseById(_department.Clients, "клиента");
        DateTime today = DateTime.Today;

        decimal total = 0;
        foreach (var contract in _department.Contracts.GetByClient(client))
        {
            if (contract.IsActiveOn(today)) total += contract.GetMonthlyTotal();
        }
        Console.WriteLine($"{client.FullName}: абонентская плата на {today:dd.MM.yyyy} - {total:N2} руб. в месяц");
    }

    // Вывод на экран

    private static void PrintClients(IReadOnlyList<Client> clients)
    {
        if (clients.Count == 0)
        {
            Console.WriteLine("Клиенты не найдены.");
            return;
        }
        foreach (var c in clients)
        {
            Console.WriteLine($"  {c.Id}. {c.FullName}, {c.Address}, тел. {c.Phone}, " +
                $"паспорт {c.Passport.Series} {c.Passport.Number}");
        }
    }

    private static void PrintApartments(IReadOnlyList<Apartment> apartments)
    {
        if (apartments.Count == 0)
        {
            Console.WriteLine("Квартиры не найдены.");
            return;
        }
        foreach (var a in apartments)
        {
            Console.WriteLine($"  {a.Id}. {a.Address}: этаж {a.Floor} из {a.HouseFloors}, дом {ToText(a.HouseType)}, " +
                $"дверь {ToText(a.DoorType)}, балкон {ToText(a.BalconyType)}, " +
                $"кодовый замок: {(a.HasCodeLock ? "да" : "нет")}");
            Console.WriteLine($"     план: {a.PlanDescription}");
        }
    }

    private static void PrintContracts(IReadOnlyList<Contract> contracts)
    {
        if (contracts.Count == 0)
        {
            Console.WriteLine("Договоры не найдены.");
            return;
        }
        foreach (var contract in contracts) PrintContract(contract);
    }

    private static void PrintContract(Contract c)
    {
        string state = c.IsActiveOn(DateTime.Today) ? "действует" : "не действует";
        Console.WriteLine($"  Договор {c.Id} ({state}): {c.Client.FullName}, " +
            $"с {c.StartDate:dd.MM.yyyy} по {c.EndDate:dd.MM.yyyy}");
        Console.WriteLine($"     штраф {c.Fine:N2} руб., страхование {c.InsuranceRate}%");
        if (c.AdditionalTerms.Length > 0) Console.WriteLine($"     доп. условия: {c.AdditionalTerms}");
        foreach (var item in c.Items)
        {
            Console.WriteLine($"     - {item.Apartment.Address}: {item.MonthlyFee:N2} руб./мес.");
        }
        Console.WriteLine($"     итого в месяц: {c.GetMonthlyTotal():N2} руб.");
    }

    private void PrintCrews()
    {
        IReadOnlyList<Crew> crews = _department.Crews.GetAll();
        if (crews.Count == 0)
        {
            Console.WriteLine("Экипажей нет.");
            return;
        }
        foreach (var crew in crews) Console.WriteLine($"  {crew.Id}. командир {crew.CommanderName}");
    }

    private static void PrintCallouts(IReadOnlyList<Callout> callouts)
    {
        if (callouts.Count == 0)
        {
            Console.WriteLine("Выезды не найдены.");
            return;
        }
        foreach (var callout in callouts) PrintCallout(callout);
    }

    private static void PrintCallout(Callout c)
    {
        Console.WriteLine($"  Выезд {c.Id}: {c.CalledAt:dd.MM.yyyy HH:mm}, {c.Apartment.Address}, " +
            $"экипаж {c.Crew.Id} ({c.Crew.CommanderName})");
        Console.WriteLine($"     причина: {ToText(c.Reason)}");
        foreach (var item in c.StolenItems)
        {
            Console.WriteLine($"     похищено: {item.Name}, {item.EstimatedValue:N2} руб.");
        }
        if (c.HasTheft())
        {
            Console.WriteLine($"     ущерб всего: {c.GetStolenTotal():N2} руб., " +
                $"вина отдела: {(c.DepartmentAtFault ? "да" : "нет")}");
        }
        if (c.Detention != null)
        {
            Console.WriteLine($"     протокол задержания N {c.Detention.Number} от {c.Detention.Date:dd.MM.yyyy}" +
                (c.Detention.Description.Length > 0 ? $": {c.Detention.Description}" : ""));
        }
    }

    // Перевод перечислений на русский

    private static string ToText(CallReason? reason)
    {
        switch (reason)
        {
            case CallReason.FalseAlarm: return "ложное срабатывание";
            case CallReason.DisarmViolation: return "нарушение правил отключения";
            case CallReason.Intrusion: return "проникновение посторонних";
            default: return "не установлена";
        }
    }

    private static string ToText(CallReason reason) => ToText((CallReason?)reason);

    private static string ToText(HouseType type)
    {
        switch (type)
        {
            case HouseType.Brick: return "кирпичный";
            case HouseType.Panel: return "панельный";
            default: return type.ToString();
        }
    }

    private static string ToText(DoorType type)
    {
        switch (type)
        {
            case DoorType.Metal: return "металлическая";
            case DoorType.Wooden: return "деревянная";
            default: return "другая";
        }
    }

    private static string ToText(BalconyType type)
    {
        switch (type)
        {
            case BalconyType.Separate: return "отдельный";
            case BalconyType.Combined: return "совмещённый";
            default: return "нет";
        }
    }



    /// <summary>Показывает пункты меню с номерами и возвращает выбранный номер (0 - назад/выход).</summary>
    private static int ChooseMenuItem(string title, params string[] items)
    {
        Console.WriteLine();
        Console.WriteLine($"===== {title} =====");
        for (int i = 0; i < items.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {items[i]}");
        }
        Console.WriteLine("0. Назад / выход");
        return ConsoleInput.ReadInt("Выберите пункт: ", 0, items.Length);
    }

    /// <summary>Спрашивает Id и находит объект в хранилище. Если не нашёл - исключение, его поймает меню.</summary>
    private static T ChooseById<T>(Repository<T> repository, string what) where T : class, IEntity
    {
        int id = ConsoleInput.ReadInt($"Id {what}: ", 0, int.MaxValue);
        T? item = repository.GetById(id);
        if (item == null) throw new InvalidOperationException($"Нет {what} с Id {id}");
        return item;
    }

    /// <summary>Следующий свободный Id: самый большой Id в хранилище + 1.</summary>
    private static int NextId<T>(Repository<T> repository) where T : class, IEntity
    {
        int max = 0;
        foreach (var item in repository.GetAll())
        {
            if (item.Id > max) max = item.Id;
        }
        return max + 1;
    }

    private static void ShowError(string message)
    {
        Console.WriteLine($"Ошибка: {message}");
    }

    private static void ShowSuccess(string message)
    {
        Console.WriteLine($"Готово: {message}");
    }
}
