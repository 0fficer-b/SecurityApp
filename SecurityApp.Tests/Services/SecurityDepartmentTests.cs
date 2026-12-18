using SecurityApp.Models;
using SecurityApp.Services;

namespace SecurityApp.Tests.Services;

public sealed class SecurityDepartmentTests
{
    private readonly SecurityDepartment _department;
    private readonly Apartment _apartment;
    private readonly Crew _crew;


    public SecurityDepartmentTests()
    {
        _department = new SecurityDepartment();
        _apartment = Make.Apartment(1);
        _crew = Make.Crew(1);
        _department.Apartments.Add(_apartment);
        _department.Crews.Add(_crew);
        _department.Contracts.Add(Make.Contract2026(17, _apartment));
    }

    [Fact]
    public void RegisterCallout_ApartmentUnderContract_IsAdded()
    {
        _department.RegisterCallout(Make.Callout(1, _apartment, Make.Date(6, 2, 3, 40), _crew));

        Assert.Single(_department.Callouts.GetAll());
    }

    [Fact]
    public void RegisterCallout_LastDayOfContract_IsAdded()
    {
        _department.RegisterCallout(Make.Callout(1, _apartment, Make.Date(12, 31, 23, 0), _crew));

        Assert.Single(_department.Callouts.GetAll());
    }

    [Fact]
    public void RegisterCallout_NoActiveContract_Throws()
    {
        var callout = Make.Callout(1, _apartment, new DateTime(2027, 2, 1), _crew);

        Assert.Throws<InvalidOperationException>(() => _department.RegisterCallout(callout));
        Assert.Empty(_department.Callouts.GetAll());
    }

    [Fact]
    public void RegisterCallout_UnknownApartment_Throws()
    {
        // У квартиры есть договор, но в отделе она не зарегистрирована
        var unknown = Make.Apartment(9, "ул. Новая, д. 7");
        _department.Contracts.Add(Make.Contract2026(18, unknown));

        Assert.Throws<InvalidOperationException>(() =>
            _department.RegisterCallout(Make.Callout(1, unknown, Make.Date(6, 2), _crew)));
        Assert.Empty(_department.Callouts.GetAll());
    }

    [Fact]
    public void RegisterCallout_UnknownCrew_Throws()
    {
        Assert.Throws<InvalidOperationException>(() =>
            _department.RegisterCallout(Make.Callout(1, _apartment, Make.Date(6, 2), Make.Crew(9))));
    }

    [Fact]
    public void RegisterCallout_DuplicateId_Throws()
    {
        _department.RegisterCallout(Make.Callout(1, _apartment, Make.Date(6, 2), _crew));

        Assert.Throws<ArgumentException>(() =>
            _department.RegisterCallout(Make.Callout(1, _apartment, Make.Date(6, 3), _crew)));
    }

    [Fact]
    public void RegisterCallout_Null_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => _department.RegisterCallout(null!));
    }

    [Fact]
    public void Payments_UsesDepartmentContracts()
    {
        // Договор добавлен в отдел, а PaymentService его видит: это одно и то же хранилище
        var callout = Make.Callout(1, _apartment, Make.Date(3, 15, 19, 5), _crew);
        callout.SetCallReason(CallReason.DisarmViolation);

        Assert.Equal(1500m, _department.Payments.CalculateFine(callout));
    }
}
