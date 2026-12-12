namespace SecurityApp.Models;

public class ContractItem
{
    private readonly Apartment _apartment;
    private readonly decimal _monthlyFee;

    public Apartment Apartment => _apartment;

    public decimal MonthlyFee => _monthlyFee;

    public ContractItem(Apartment apartment, decimal monthlyFee)
    {
        ArgumentNullException.ThrowIfNull(apartment);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(monthlyFee);
        _apartment = apartment;
        _monthlyFee = monthlyFee;
    }
}