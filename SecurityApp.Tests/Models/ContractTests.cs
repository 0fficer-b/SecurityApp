using SecurityApp.Models;

namespace SecurityApp.Tests.Models;

public sealed class ContractTests
{
    private static Contract Create(decimal fine = 1500, decimal insuranceRate = 80, string additionalTerms = "",
        List<ContractItem>? items = null, DateTime? start = null, DateTime? end = null)
    {
        items ??= new List<ContractItem> { new ContractItem(Make.Apartment(1), 900), new ContractItem(Make.Apartment(2), 700) };
        return new Contract(17, Make.Client(), start ?? Make.Date(1, 1), end ?? Make.Date(12, 31),
            fine, insuranceRate, additionalTerms, items);
    }

    // Конструктор

    [Fact]
    public void Constructor_ValidData_SetsAllProperties()
    {
        var contract = Create();

        Assert.Equal(17, contract.Id);
        Assert.Equal(Make.Date(1, 1), contract.StartDate);
        Assert.Equal(Make.Date(12, 31), contract.EndDate);
        Assert.Equal(1500m, contract.Fine);
        Assert.Equal(80m, contract.InsuranceRate);
        Assert.Equal(2, contract.Items.Count);
    }

    [Fact]
    public void Constructor_NegativeFine_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Create(fine: -1));
    }

    [Fact]
    public void Constructor_ZeroFineAndZeroRate_AreAllowed()
    {
        var contract = Create(fine: 0, insuranceRate: 0);

        Assert.Equal(0m, contract.Fine);
        Assert.Equal(0m, contract.InsuranceRate);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    [InlineData(150)]
    public void Constructor_RateOutside0To100_Throws(int rate)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Create(insuranceRate: rate));
    }

    [Fact]
    public void Constructor_Rate100_IsAllowed()
    {
        Assert.Equal(100m, Create(insuranceRate: 100).InsuranceRate);
    }

    [Fact]
    public void Constructor_NullAdditionalTerms_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => Create(additionalTerms: null!));
    }

    [Fact]
    public void Constructor_NullClient_Throws()
    {
        var items = new List<ContractItem> { new ContractItem(Make.Apartment(), 900) };

        Assert.Throws<ArgumentNullException>(() =>
            new Contract(1, null!, Make.Date(1, 1), Make.Date(12, 31), 0, 0, "", items));
    }

    [Fact]
    public void Constructor_EndBeforeStart_Throws()
    {
        Assert.Throws<ArgumentException>(() => Create(start: Make.Date(12, 31), end: Make.Date(1, 1)));
    }

    [Fact]
    public void Constructor_EndEqualsStart_Throws()
    {
        Assert.Throws<ArgumentException>(() => Create(start: Make.Date(3, 1), end: Make.Date(3, 1)));
    }

    [Fact]
    public void Constructor_NullItems_Throws()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new Contract(1, Make.Client(), Make.Date(1, 1), Make.Date(12, 31), 0, 0, "", null!));
    }

    [Fact]
    public void Constructor_EmptyItems_Throws()
    {
        Assert.Throws<ArgumentException>(() => Create(items: new List<ContractItem>()));
    }

    [Fact]
    public void Constructor_SameApartmentTwice_Throws()
    {
        // Разные объекты, но один и тот же Id квартиры
        var items = new List<ContractItem>
        {
            new ContractItem(Make.Apartment(1), 900),
            new ContractItem(Make.Apartment(1), 700)
        };

        Assert.Throws<ArgumentException>(() => Create(items: items));
    }

    [Fact]
    public void Constructor_CopiesItemsList()
    {
        var items = new List<ContractItem> { new ContractItem(Make.Apartment(1), 900) };
        var contract = Create(items: items);

        // Внешний список меняется после подписания договора
        items.Add(new ContractItem(Make.Apartment(2), 700));

        Assert.Single(contract.Items);   // Договор должен хранить свою копию списка
    }

    // Методы

    [Fact]
    public void GetMonthlyTotal_SumsAllItems()
    {
        Assert.Equal(1600m, Create().GetMonthlyTotal());
    }

    [Fact]
    public void Covers_ApartmentFromContract_ReturnsTrue()
    {
        // Другой объект с тем же Id: сравнение идёт по Id, а не по ссылке
        Assert.True(Create().Covers(Make.Apartment(2)));
    }

    [Fact]
    public void Covers_OtherApartment_ReturnsFalse()
    {
        Assert.False(Create().Covers(Make.Apartment(99)));
    }

    [Fact]
    public void Covers_Null_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => Create().Covers(null!));
    }

    [Theory]
    [InlineData(1, 1, 0, 0, true)]      // первый день
    [InlineData(1, 1, 9, 0, true)]      // первый день, утро
    [InlineData(3, 15, 12, 0, true)]    // середина
    [InlineData(12, 31, 23, 50, true)]  // последний день, поздний вечер
    public void IsActiveOn_DateInsidePeriod_ReturnsTrue(int month, int day, int hour, int minute, bool expected)
    {
        Assert.Equal(expected, Create().IsActiveOn(Make.Date(month, day, hour, minute)));
    }

    [Fact]
    public void IsActiveOn_DayBeforeStart_ReturnsFalse()
    {
        Assert.False(Create().IsActiveOn(new DateTime(2025, 12, 31, 23, 59, 0)));
    }

    [Fact]
    public void IsActiveOn_DayAfterEnd_ReturnsFalse()
    {
        Assert.False(Create().IsActiveOn(new DateTime(2027, 1, 1)));
    }
}
