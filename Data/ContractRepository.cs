using SecurityApp.Models;

namespace SecurityApp.Data;

public class ContractRepository : Repository<Contract>
{
    /// <summary>
    /// Добавляет договор, если ни одна его квартира не охраняется
    /// другим договором в пересекающийся период.
    /// </summary>
    public override void Add(Contract contract)
    {
        ArgumentNullException.ThrowIfNull(contract);

        // items - договоры, которые уже лежат в хранилище (старые)
        foreach (var old in items)
        {
            // Периоды НЕ пересекаются, если новый начинается после конца старого
            // или заканчивается раньше начала старого. Такой старый договор не мешает.
            bool noOverlap = contract.StartDate > old.EndDate || contract.EndDate < old.StartDate;
            if (noOverlap) continue;

            // Периоды пересекаются: проверяем каждую квартиру нового договора
            foreach (var item in contract.Items)
            {
                if (old.Covers(item.Apartment))
                {
                    throw new InvalidOperationException(
                        $"Квартира \"{item.Apartment.Address}\" уже охраняется договором {old.Id} " +
                        $"({old.StartDate:dd.MM.yyyy} - {old.EndDate:dd.MM.yyyy})");
                }
            }
        }

        // Конфликтов нет: родитель проверит Id и добавит договор в items
        base.Add(contract);
    }

    /// <summary>
    /// Договор, который охраняет квартиру в указанный день, или null.
    /// </summary>
    public Contract? FindActive(Apartment apartment, DateTime date)
    {
        ArgumentNullException.ThrowIfNull(apartment);

        foreach (var contract in items)
        {
            if (contract.Covers(apartment) && contract.IsActiveOn(date)) return contract;
        }
        return null;
    }

    /// <summary>
    /// Все договоры клиента.
    /// </summary>
    public List<Contract> GetByClient(Client client)
    {
        ArgumentNullException.ThrowIfNull(client);

        var found = new List<Contract>();
        foreach (var contract in items)
        {
            if (contract.Client.Id == client.Id) found.Add(contract);
        }
        return found;
    }
}
