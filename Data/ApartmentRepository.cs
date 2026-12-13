using SecurityApp.Models;

namespace SecurityApp.Data;

public class ApartmentRepository : Repository<Apartment>
{
    public List<Apartment> FindByAddress(string address)
    {
        ArgumentNullException.ThrowIfNull(address);
        var found = new List<Apartment>();
        foreach (var apartment in items)
        {
            if (apartment.Address.Contains(address, StringComparison.OrdinalIgnoreCase)) found.Add(apartment);
        }

        
        return found;
    }
}