using SecurityApp.Models;

namespace SecurityApp.Data;

public class CalloutRepository : Repository<Callout>
{
    public List<Callout> GetByApartment(Apartment a)
    {
        ArgumentNullException.ThrowIfNull(a);
        var found = new List<Callout>();
        foreach (var callout in items)
        {
            if (callout.Apartment.Id == a.Id) found.Add(callout);
        }



        return found;
    }

    public List<Callout> GetByPeriod(DateTime from, DateTime to)
    {
        if (from > to) throw new ArgumentException("Начальная дата не может быть позже конечной");
        var found = new List<Callout>();
        foreach (var callout in items)
        {
            if (callout.CalledAt.Date >= from.Date && callout.CalledAt.Date <= to.Date) found.Add(callout);
        }


        return found;
    }
}