using SecurityApp.Models;

namespace SecurityApp.Services;

/// <summary>
/// Данные отдела в том виде, в котором они лежат в файле.
/// Договоры и выезды хранят не сами объекты, а их номера (Id), как в базе данных.
/// </summary>
public class DepartmentData
{
    public List<Client> Clients { get; set; } = new List<Client>();
    public List<Apartment> Apartments { get; set; } = new List<Apartment>();
    public List<Crew> Crews { get; set; } = new List<Crew>();
    public List<ContractData> Contracts { get; set; } = new List<ContractData>();
    public List<CalloutData> Callouts { get; set; } = new List<CalloutData>();
}

public class ContractData
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Fine { get; set; }
    public decimal InsuranceRate { get; set; }
    public string AdditionalTerms { get; set; } = "";
    public List<ContractItemData> Items { get; set; } = new List<ContractItemData>();
}

public class ContractItemData
{
    public int ApartmentId { get; set; }
    public decimal MonthlyFee { get; set; }
}

public class CalloutData
{
    public int Id { get; set; }
    public int ApartmentId { get; set; }
    public DateTime CalledAt { get; set; }
    public int CrewId { get; set; }
    public CallReason? Reason { get; set; }
    public bool DepartmentAtFault { get; set; }
    public List<StolenItem> StolenItems { get; set; } = new List<StolenItem>();
    public DetentionDocument? Detention { get; set; }
}
