using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using SecurityApp.Data;
using SecurityApp.Models;

namespace SecurityApp.Services;

/// <summary>
/// Сохраняет данные отдела в файл JSON и загружает их при следующем запуске.
/// </summary>
public static class DataStorage
{
    private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
    {
        WriteIndented = true,                                     // с отступами, чтобы файл можно было читать
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),    // русские буквы как есть
        Converters = { new JsonStringEnumConverter() }            // перечисления словами, а не числами
    };

    public static void Save(SecurityDepartment department, string path)
    {
        ArgumentNullException.ThrowIfNull(department);

        var data = new DepartmentData();
        data.Clients.AddRange(department.Clients.GetAll());
        data.Apartments.AddRange(department.Apartments.GetAll());
        data.Crews.AddRange(department.Crews.GetAll());

        foreach (var contract in department.Contracts.GetAll())
        {
            var contractData = new ContractData
            {
                Id = contract.Id,
                ClientId = contract.Client.Id,
                StartDate = contract.StartDate,
                EndDate = contract.EndDate,
                Fine = contract.Fine,
                InsuranceRate = contract.InsuranceRate,
                AdditionalTerms = contract.AdditionalTerms
            };
            foreach (var item in contract.Items)
            {
                contractData.Items.Add(new ContractItemData { ApartmentId = item.Apartment.Id, MonthlyFee = item.MonthlyFee });
            }
            data.Contracts.Add(contractData);
        }

        foreach (var callout in department.Callouts.GetAll())
        {
            var calloutData = new CalloutData
            {
                Id = callout.Id,
                ApartmentId = callout.Apartment.Id,
                CalledAt = callout.CalledAt,
                CrewId = callout.Crew.Id,
                Reason = callout.Reason,
                DepartmentAtFault = callout.DepartmentAtFault,
                Detention = callout.Detention
            };
            calloutData.StolenItems.AddRange(callout.StolenItems);
            data.Callouts.Add(calloutData);
        }

        File.WriteAllText(path, JsonSerializer.Serialize(data, Options));
    }

    /// <summary>
    /// Собирает отдел заново через конструкторы и методы Add,
    /// </summary>
    public static SecurityDepartment Load(string path)
    {
        var data = JsonSerializer.Deserialize<DepartmentData>(File.ReadAllText(path), Options);
        if (data == null) throw new InvalidOperationException("Файл с данными пуст");

        var department = new SecurityDepartment();
        foreach (var client in data.Clients) department.Clients.Add(client);
        foreach (var apartment in data.Apartments) department.Apartments.Add(apartment);
        foreach (var crew in data.Crews) department.Crews.Add(crew);

        foreach (var c in data.Contracts)
        {
            var items = new List<ContractItem>();
            foreach (var item in c.Items)
            {
                items.Add(new ContractItem(Find(department.Apartments, item.ApartmentId), item.MonthlyFee));
            }
            department.Contracts.Add(new Contract(c.Id, Find(department.Clients, c.ClientId), c.StartDate, c.EndDate,
                c.Fine, c.InsuranceRate, c.AdditionalTerms, items));
        }

        foreach (var c in data.Callouts)
        {
            var callout = new Callout(c.Id, Find(department.Apartments, c.ApartmentId), c.CalledAt,
                Find(department.Crews, c.CrewId));
            if (c.Reason != null) callout.SetCallReason(c.Reason.Value);
            foreach (var item in c.StolenItems) callout.AddStolenItem(item);
            if (c.Detention != null) callout.SetDetention(c.Detention);
            callout.DepartmentAtFault = c.DepartmentAtFault;
            department.RegisterCallout(callout);
        }

        return department;
    }

    /// <summary>По номеру из файла находит сам объект в хранилище.</summary>
    private static T Find<T>(Repository<T> repository, int id) where T : class, IEntity
    {
        var item = repository.GetById(id);
        if (item == null) throw new InvalidOperationException($"В файле с данными нет объекта {typeof(T).Name} с номером {id}");
        return item;
    }
}
