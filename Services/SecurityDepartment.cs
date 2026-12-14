using SecurityApp.Data;
using SecurityApp.Models;

namespace SecurityApp.Services;

public class SecurityDepartment
{
    public ClientRepository Clients { get; }
    public ApartmentRepository Apartments { get; }
    public ContractRepository Contracts { get; }
    public CrewRepository Crews { get; }
    public CalloutRepository Callouts { get; }
    public PaymentService Payments { get; }

    public SecurityDepartment()
    {
        Clients = new ClientRepository();
        Apartments = new ApartmentRepository();
        Contracts = new ContractRepository();
        Crews = new CrewRepository();
        Callouts = new CalloutRepository();
        Payments = new PaymentService(Contracts);
    }

    public void RegisterCallout(Callout callout)
    {
        ArgumentNullException.ThrowIfNull(callout);

        if (Apartments.GetById(callout.Apartment.Id) == null)
        {
            throw new InvalidOperationException(
                $"Квартира \"{callout.Apartment.Address}\" не зарегистрирована в отделе");
        }

        if (Crews.GetById(callout.Crew.Id) == null)
        {
            throw new InvalidOperationException(
                $"Экипаж {callout.Crew.Id} ({callout.Crew.CommanderName}) не зарегистрирован в отделе");
        }

        var contract = Contracts.FindActive(callout.Apartment, callout.CalledAt);
        if (contract == null)
        {
            throw new InvalidOperationException(
                $"Нет действующего договора на квартиру \"{callout.Apartment.Address}\" на {callout.CalledAt:dd.MM.yyyy}");
        }

        Callouts.Add(callout);
    }
}