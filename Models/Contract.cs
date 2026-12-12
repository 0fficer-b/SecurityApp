using SecurityApp.Data;

namespace SecurityApp.Models;

public class Contract : IEntity
{
    private readonly int _id;
    private readonly Client _client;
    private readonly DateTime _startDate;
    private readonly DateTime _endDate;
    private readonly decimal _fine;
    private readonly decimal _insuranceRate;
    private readonly string _additionalTerms;
    private readonly List<ContractItem> _items;


    public int Id => _id;
    public Client Client => _client;
    public DateTime StartDate => _startDate;
    public DateTime EndDate => _endDate;
    public decimal Fine => _fine;
    public decimal InsuranceRate => _insuranceRate;
    public string AdditionalTerms => _additionalTerms;
    public IReadOnlyList<ContractItem> Items => _items;


    public Contract(int id, Client client, DateTime startDate, DateTime endDate, decimal fine, decimal insuranceRate, string additionalTerms, List<ContractItem> items)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(id);
        ArgumentNullException.ThrowIfNull(client);
        ArgumentOutOfRangeException.ThrowIfNegative(fine);

        ArgumentOutOfRangeException.ThrowIfNegative(insuranceRate);
        if (insuranceRate > 100) throw new ArgumentOutOfRangeException(nameof(insuranceRate), "Возмещение ущерба измеряется в процентах, оно не может быть больше 100");

        ArgumentNullException.ThrowIfNull(additionalTerms);

        if (endDate <=  startDate) throw new ArgumentException("Неверный промежуток времени");

        ArgumentNullException.ThrowIfNull(items);
        if (items.Count == 0) throw new ArgumentException("В контракте нет охраняемых объектов");
        _items = new List<ContractItem>();
        foreach(var item in items)
        {
            if (Covers(item.Apartment)) throw new ArgumentException("В контракте уже содержится этот объект");

            _items.Add(item);
        }

        _id = id;
        _client = client;
        _startDate = startDate;
        _endDate = endDate;
        _fine = fine;
        _insuranceRate = insuranceRate;
        _additionalTerms = additionalTerms;   
    }

    public bool Covers(Apartment a)
    {
        ArgumentNullException.ThrowIfNull(a);
        foreach (ContractItem item2 in _items) 
        { 
            if  (item2.Apartment.Id == a.Id) return true;
        } 
        return false;
    }

    public bool IsActiveOn(DateTime date)
    {
        return date.Date >= _startDate && date.Date <= _endDate;
    }

    public decimal GetMonthlyTotal()
    {
        decimal total = 0;

        foreach(ContractItem item2 in _items)
        {
            total += item2.MonthlyFee;
        }

        return total;
    }
    
}