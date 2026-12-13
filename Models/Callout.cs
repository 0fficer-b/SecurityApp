using SecurityApp.Data;

namespace SecurityApp.Models;

public class Callout : IEntity
{
    private readonly int _id;
    private readonly Apartment _apartment;
    private readonly DateTime _calledAt;
    private readonly Crew _crew;
    private CallReason? _reason;
    private readonly List<StolenItem> _stolenItems = new List<StolenItem>();
    private DetentionDocument? _detention;

    public int Id => _id;
    public Apartment Apartment => _apartment;
    public DateTime CalledAt => _calledAt;
    public Crew Crew => _crew;
    public CallReason? Reason => _reason;
    public DetentionDocument? Detention => _detention;

    public bool DepartmentAtFault { get; set; }
    public IReadOnlyList<StolenItem> StolenItems => _stolenItems;

    public Callout(int id, Apartment apartment,  DateTime calledAt,  Crew crew)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(id);
        _id = id;

        ArgumentNullException.ThrowIfNull(apartment);
        _apartment = apartment;

        _calledAt = calledAt;

        ArgumentNullException.ThrowIfNull(crew);
        _crew = crew;
    }

    public bool HasTheft()
    {
        return (_stolenItems.Count > 0);
    }

    public decimal GetStolenTotal()
    {
        decimal total = 0;
        foreach (var item in _stolenItems)
        {
            total += item.EstimatedValue;
        }
        return total;
    }

    public void SetCallReason(CallReason reason)
    {
        if (_reason != null) throw new ArgumentException("Причина вызова уже установлена");
        if (!Enum.IsDefined(reason)) throw new ArgumentException("Такого вызова нет");
        _reason = reason;
    }

    public void AddStolenItem(StolenItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (_reason == null) throw new ArgumentException("Вызов еще не определен, украденный предмет нельзя добавить");
        if (_reason == CallReason.FalseAlarm) throw new ArgumentException("Вызов ложный, ничего не украдено");
        if (_reason == CallReason.DisarmViolation) throw new ArgumentException("Клиент нарушил правила отключения, ничего не украдено");
        _stolenItems.Add(item);
    }

    public void SetDetention(DetentionDocument detention)
    {
        ArgumentNullException.ThrowIfNull(detention);
        if (_reason != CallReason.Intrusion) throw new ArgumentException("Протокол о задержаний можно оформить только если произолшло проникновение (и преступник пойман)");
        _detention = detention;
    }
}