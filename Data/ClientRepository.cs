using SecurityApp.Models;

namespace SecurityApp.Data;

public class ClientRepository : Repository<Client>
{
    public List<Client> FindByName(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        var found = new List<Client>();
        foreach (var client in items)
        {
            if (client.FullName.Contains(name, StringComparison.OrdinalIgnoreCase)) found.Add(client);
        }

        return found;
    }
}