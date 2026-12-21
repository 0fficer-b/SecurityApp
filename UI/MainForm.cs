using SecurityApp.Models;
using SecurityApp.Services;

namespace SecurityApp.UI;

/// <summary>
/// Главное окно: таблицы с данными отдела. Само ничего не проверяет и не считает,
/// все правила живут в моделях, хранилищах и сервисах.
/// </summary>
public partial class MainForm : Form
{
    private readonly SecurityDepartment _department;
    private readonly string _dataPath;

    public MainForm(SecurityDepartment department, string dataPath)
    {
        InitializeComponent();   // создаёт кнопки и таблицы (файл MainForm.Designer.cs)
        _department = department;
        _dataPath = dataPath;
        ShowAll();
    }

    // Кнопки "Добавить": открыть окно и, если в нём нажали OK, сохранить данные

    private void addClientButton_Click(object sender, EventArgs e) => OpenDialog(new ClientForm(_department));

    private void addApartmentButton_Click(object sender, EventArgs e) => OpenDialog(new ApartmentForm(_department));

    private void addContractButton_Click(object sender, EventArgs e) => OpenDialog(new ContractForm(_department));

    private void addCrewButton_Click(object sender, EventArgs e) => OpenDialog(new CrewForm(_department));

    private void addCalloutButton_Click(object sender, EventArgs e) => OpenDialog(new CalloutForm(_department));

    private void completeCalloutButton_Click(object sender, EventArgs e)
    {
        if (calloutsGrid.CurrentRow == null) return;

        // В первом столбце таблицы лежит номер выезда
        int id = (int)calloutsGrid.CurrentRow.Cells[0].Value!;
        Callout callout = _department.Callouts.GetById(id)!;
        if (callout.Reason != null)
        {
            UiHelper.ShowError("Результат этого выезда уже оформлен");
            return;
        }
        OpenDialog(new CalloutResultForm(callout));
    }

    private void planButton_Click(object sender, EventArgs e)
    {
        if (apartmentsGrid.CurrentRow == null) return;

        int id = (int)apartmentsGrid.CurrentRow.Cells[0].Value!;
        using (var form = new PlanForm(_department.Apartments.GetById(id)!))
        {
            form.ShowDialog(this);
        }
        SaveData();   // в окне плана могли выбрать новую картинку
    }

    private void OpenDialog(Form dialog)
    {
        using (dialog)
        {
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
        }

        ShowAll();
        SaveData();
    }

    private void SaveData()
    {
        try
        {
            DataStorage.Save(_department, _dataPath);
        }
        catch (Exception ex)
        {
            UiHelper.ShowError("Не удалось сохранить данные в файл: " + ex.Message);
        }
    }

    // Поиск и период

    private void clientSearchBox_TextChanged(object sender, EventArgs e) => ShowClients();

    private void apartmentSearchBox_TextChanged(object sender, EventArgs e) => ShowApartments();

    private void showAllButton_Click(object sender, EventArgs e) => ShowCallouts(_department.Callouts.GetAll());

    private void showPeriodButton_Click(object sender, EventArgs e)
    {
        try
        {
            ShowCallouts(_department.Callouts.GetByPeriod(periodFromPicker.Value, periodToPicker.Value));
        }
        catch (ArgumentException ex)
        {
            UiHelper.ShowError(ex.Message);
        }
    }

    // Заполнение таблиц: очистить и добавить строки заново

    private void ShowAll()
    {
        ShowClients();
        ShowApartments();
        ShowContracts();
        ShowCrews();
        ShowCallouts(_department.Callouts.GetAll());
    }

    private void ShowClients()
    {
        clientsGrid.Rows.Clear();
        foreach (var c in _department.Clients.FindByName(clientSearchBox.Text))
        {
            clientsGrid.Rows.Add(c.Id, c.FullName, c.Address, c.Phone,
                $"{c.Passport.Series} {c.Passport.Number}, выдан {c.Passport.IssueDate:dd.MM.yyyy}, {c.Passport.IssuedBy}");
        }
    }

    private void ShowApartments()
    {
        apartmentsGrid.Rows.Clear();
        foreach (var a in _department.Apartments.FindByAddress(apartmentSearchBox.Text))
        {
            Contract? contract = _department.Contracts.FindActive(a, DateTime.Today);
            apartmentsGrid.Rows.Add(a.Id, a.Address, $"{a.Floor} из {a.HouseFloors}",
                UiHelper.ToText(a.HouseType), UiHelper.ToText(a.DoorType), UiHelper.ToText(a.BalconyType),
                a.HasCodeLock ? "есть" : "нет", a.PlanDescription,
                contract == null ? "нет" : $"договор {contract.Id}");
        }
    }

    private void ShowContracts()
    {
        contractsGrid.Rows.Clear();
        foreach (var c in _department.Contracts.GetAll())
        {
            var items = new List<string>();
            foreach (var item in c.Items) items.Add($"{item.Apartment.Address}: {item.MonthlyFee:N2}");

            contractsGrid.Rows.Add(c.Id, c.Client.FullName, $"{c.StartDate:dd.MM.yyyy} - {c.EndDate:dd.MM.yyyy}",
                c.Fine.ToString("N2"), c.InsuranceRate, string.Join("\n", items), c.GetMonthlyTotal().ToString("N2"), c.AdditionalTerms);
        }
    }

    private void ShowCrews()
    {
        crewsGrid.Rows.Clear();
        foreach (var crew in _department.Crews.GetAll()) crewsGrid.Rows.Add(crew.Id, crew.CommanderName);
    }

    private void ShowCallouts(IReadOnlyList<Callout> callouts)
    {
        calloutsGrid.Rows.Clear();
        decimal totalFine = 0;
        decimal totalInsurance = 0;

        foreach (var c in callouts)
        {
            decimal fine = _department.Payments.CalculateFine(c);
            decimal insurance = _department.Payments.CalculateInsurance(c);
            totalFine += fine;
            totalInsurance += insurance;

            var stolen = new List<string>();
            foreach (var item in c.StolenItems) stolen.Add($"{item.Name}: {item.EstimatedValue:N2}");

            calloutsGrid.Rows.Add(c.Id, c.CalledAt.ToString("dd.MM.yyyy HH:mm"), c.Apartment.Address,
                $"{c.Crew.Id}, {c.Crew.CommanderName}", UiHelper.ToText(c.Reason), string.Join("\n", stolen),
                c.DepartmentAtFault ? "да" : "", c.Detention == null ? "" : $"№ {c.Detention.Number}",
                fine.ToString("N2"), insurance.ToString("N2"));
        }

        totalsLabel.Text = $"Выездов: {callouts.Count}     Штрафы: {totalFine:N2} руб.     Страховые выплаты: {totalInsurance:N2} руб.";
    }
}
