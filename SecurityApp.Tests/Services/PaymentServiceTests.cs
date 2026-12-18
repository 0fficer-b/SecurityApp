using SecurityApp.Data;
using SecurityApp.Models;
using SecurityApp.Services;

namespace SecurityApp.Tests.Services;

public sealed class PaymentServiceTests
{
    private static readonly Apartment Apartment12 = Make.Apartment(1);

    private readonly ContractRepository _contracts;
    private readonly PaymentService _payments;


    public PaymentServiceTests()
    {
        // Договор 17: кв. 12, 2026 год, штраф 1500, страхование 80 %
        _contracts = new ContractRepository();
        _contracts.Add(Make.Contract2026(17, Apartment12));
        _payments = new PaymentService(_contracts);
    }

    private static Callout Callout(CallReason? reason, DateTime? calledAt = null, Apartment? apartment = null)
    {
        var callout = Make.Callout(1, apartment ?? Apartment12, calledAt ?? Make.Date(6, 2, 3, 40));
        if (reason != null) callout.SetCallReason(reason.Value);
        return callout;
    }

    private static Callout Theft(decimal damage, bool departmentAtFault)
    {
        var callout = Callout(CallReason.Intrusion);
        callout.AddStolenItem(new StolenItem("Ноутбук", damage));
        callout.DepartmentAtFault = departmentAtFault;
        return callout;
    }

    [Fact]
    public void Constructor_Null_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new PaymentService(null!));
    }

    // Штраф

    [Fact]
    public void CalculateFine_DisarmViolation_ReturnsFineFromContract()
    {
        Assert.Equal(1500m, _payments.CalculateFine(Callout(CallReason.DisarmViolation)));
    }

    [Theory]
    [InlineData(CallReason.FalseAlarm)]
    [InlineData(CallReason.Intrusion)]
    public void CalculateFine_OtherReasons_ReturnsZero(CallReason reason)
    {
        Assert.Equal(0m, _payments.CalculateFine(Callout(reason)));
    }

    [Fact]
    public void CalculateFine_ReasonNotSet_ReturnsZero()
    {
        Assert.Equal(0m, _payments.CalculateFine(Callout(null)));
    }

    // Страховка

    [Fact]
    public void CalculateInsurance_TheftByDepartmentFault_ReturnsDamageTimesRate()
    {

        Assert.Equal(80000m, _payments.CalculateInsurance(Theft(100000, departmentAtFault: true)));
    }

    [Fact]
    public void CalculateInsurance_DepartmentNotAtFault_ReturnsZero()
    {
        Assert.Equal(0m, _payments.CalculateInsurance(Theft(100000, departmentAtFault: false)));
    }

    [Fact]
    public void CalculateInsurance_IntrusionWithoutTheft_ReturnsZero()
    {
        var callout = Callout(CallReason.Intrusion);
        callout.DepartmentAtFault = true;

        Assert.Equal(0m, _payments.CalculateInsurance(callout));
    }

    [Fact]
    public void CalculateInsurance_KeepsKopecks()
    {

        Assert.Equal(266.664m, _payments.CalculateInsurance(Theft(333.33m, departmentAtFault: true)));
    }

    // Нет действующего договора

    [Fact]
    public void Calculate_ApartmentWithoutContract_Throws()
    {
        var callout = Callout(CallReason.DisarmViolation, apartment: Make.Apartment(2, "ул. Мира"));

        Assert.Throws<InvalidOperationException>(() => _payments.CalculateFine(callout));
        Assert.Throws<InvalidOperationException>(() => _payments.CalculateInsurance(callout));
    }

    [Fact]
    public void Calculate_ContractExpired_Throws()
    {
        var callout = Callout(CallReason.DisarmViolation, calledAt: new DateTime(2027, 2, 1));

        Assert.Throws<InvalidOperationException>(() => _payments.CalculateFine(callout));
    }

    [Fact]
    public void Calculate_NullCallout_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => _payments.CalculateFine(null!));
        Assert.Throws<ArgumentNullException>(() => _payments.CalculateInsurance(null!));
    }

    [Fact]
    public void Service_SeesContractsAddedLater()
    {
        // Сервис работает с тем же хранилищем, а не со своей копией
        var apartment3 = Make.Apartment(2, "ул. Мира");
        _contracts.Add(Make.Contract2026(18, apartment3));

        Assert.Equal(1500m, _payments.CalculateFine(Callout(CallReason.DisarmViolation, apartment: apartment3)));
    }
}
