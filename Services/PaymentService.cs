using SecurityApp.Data;
using SecurityApp.Models;

namespace SecurityApp.Services;

public class PaymentService
{
    private readonly ContractRepository _contracts;

    public PaymentService(ContractRepository contracts)
    {
        ArgumentNullException.ThrowIfNull(contracts);
        _contracts = contracts;
    }

    public decimal CalculateFine(Callout callout)
    {
        var contract = CheckActiveContract(callout);
        if (callout.Reason == CallReason.DisarmViolation) return contract.Fine;
        return 0;
    }

    public decimal CalculateInsurance(Callout callout)
    {
        var contract = CheckActiveContract(callout);
        if (!callout.DepartmentAtFault || !callout.HasTheft()) return 0;

        decimal damage = callout.GetStolenTotal();
        return damage * contract.InsuranceRate / 100;
    }

    private Contract CheckActiveContract(Callout callout)
    {
        ArgumentNullException.ThrowIfNull(callout);

        var contract = _contracts.FindActive(callout.Apartment, callout.CalledAt);
        if (contract == null)
        {
            throw new InvalidOperationException(
                $"Нет действующего договора на квартиру \"{callout.Apartment.Address}\" на {callout.CalledAt:dd.MM.yyyy}");
        }
        return contract;
    }
}