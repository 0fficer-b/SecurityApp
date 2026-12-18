using SecurityApp.Data;
using SecurityApp.Models;

namespace SecurityApp.Tests.Data;

public sealed class ContractRepositoryTests
{
    private static readonly Apartment Apartment12 = Make.Apartment(1);
    private static readonly Apartment Apartment3 = Make.Apartment(2, "ул. Мира, д. 1, кв. 3");

    private readonly ContractRepository _contracts;


    public ContractRepositoryTests()
    {
        // Старый договор: кв. 12, весь 2026 год
        _contracts = new ContractRepository();
        _contracts.Add(Make.Contract2026(17, Apartment12));
    }

    // Add: пересечение периодов

    [Theory]
    [InlineData(2027, 1, 1, 2027, 12, 31)]   // Целиком позже
    [InlineData(2025, 1, 1, 2025, 12, 31)]   // Целиком раньше
    public void Add_SameApartmentNoOverlap_IsAdded(int y1, int m1, int d1, int y2, int m2, int d2)
    {
        _contracts.Add(Make.Contract(20, Make.Client(), new DateTime(y1, m1, d1), new DateTime(y2, m2, d2), Apartment12));

        Assert.Equal(2, _contracts.GetAll().Count);
    }

    [Theory]
    [InlineData(2026, 6, 1, 2027, 5, 31)]   // Заходит внутрь с конца
    [InlineData(2025, 6, 1, 2026, 1, 31)]   // Заходит внутрь с начала
    [InlineData(2026, 3, 1, 2026, 4, 1)]   // Вложен в старый
    [InlineData(2025, 1, 1, 2027, 12, 31)]   // Охватывает старый
    [InlineData(2026, 12, 31, 2027, 6, 30)]   // Общий день 31.12
    [InlineData(2025, 6, 1, 2026, 1, 1)]   // Общий день 01.01
    public void Add_SameApartmentOverlap_Throws(int y1, int m1, int d1, int y2, int m2, int d2)
    {
        var contract = Make.Contract(20, Make.Client(), new DateTime(y1, m1, d1), new DateTime(y2, m2, d2), Apartment12);

        Assert.Throws<InvalidOperationException>(() => _contracts.Add(contract));
        Assert.Single(_contracts.GetAll());   // Конфликтующий договор не должен попасть в хранилище
    }

    [Fact]
    public void Add_OtherApartmentSamePeriod_IsAdded()
    {
        _contracts.Add(Make.Contract2026(18, Apartment3));

        Assert.Equal(2, _contracts.GetAll().Count);
    }

    [Fact]
    public void Add_OneOfSeveralApartmentsTaken_Throws()
    {
        // Новый договор на две квартиры, одна из них уже под охраной
        var contract = Make.Contract(20, Make.Client(2, "Петров"), Make.Date(6, 1), new DateTime(2027, 12, 31),
            Apartment3, Apartment12);

        var error = Assert.Throws<InvalidOperationException>(() => _contracts.Add(contract));
        Assert.Contains("договором 17", error.Message);
    }

    [Fact]
    public void Add_DuplicateId_Throws()
    {
        // Проверку Id делает base.Add
        Assert.Throws<ArgumentException>(() =>
            _contracts.Add(Make.Contract(17, Make.Client(), new DateTime(2030, 1, 1), new DateTime(2030, 12, 31), Apartment3)));
    }

    [Fact]
    public void Add_Null_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => _contracts.Add(null!));
    }

    // FindActive

    [Fact]
    public void FindActive_DateInsideContract_ReturnsContract()
    {
        Assert.Equal(17, _contracts.FindActive(Apartment12, Make.Date(3, 15, 10, 0))?.Id);
    }

    [Fact]
    public void FindActive_PicksContractForThatYear()
    {
        _contracts.Add(Make.Contract(18, Make.Client(), new DateTime(2027, 1, 1), new DateTime(2027, 12, 31), Apartment12));

        Assert.Equal(18, _contracts.FindActive(Apartment12, new DateTime(2027, 3, 15))?.Id);
    }

    [Fact]
    public void FindActive_NoContractOnDate_ReturnsNull()
    {
        Assert.Null(_contracts.FindActive(Apartment12, new DateTime(2028, 1, 1)));
    }

    [Fact]
    public void FindActive_ApartmentWithoutContract_ReturnsNull()
    {
        Assert.Null(_contracts.FindActive(Apartment3, Make.Date(3, 15)));
    }

    // GetByClient

    [Fact]
    public void GetByClient_ReturnsOnlyThatClientContracts()
    {
        _contracts.Add(Make.Contract(18, Make.Client(2, "Петрова"), Make.Date(1, 1), Make.Date(12, 31), Apartment3));
        _contracts.Add(Make.Contract(19, Make.Client(1), new DateTime(2027, 1, 1), new DateTime(2027, 12, 31), Apartment12));

        var found = _contracts.GetByClient(Make.Client(1));

        Assert.Equal(2, found.Count);
        Assert.Equal(17, found[0].Id);
        Assert.Equal(19, found[1].Id);
    }

    [Fact]
    public void GetByClient_NoContracts_ReturnsEmptyList()
    {
        Assert.Empty(_contracts.GetByClient(Make.Client(99)));
    }
}
