using SecurityApp.Data;
using SecurityApp.Models;

namespace SecurityApp.Tests.Data;

/// <summary>Поиск в ClientRepository, ApartmentRepository и CalloutRepository.</summary>
public sealed class SearchRepositoriesTests
{
    // ClientRepository.FindByName

    private static ClientRepository Clients()
    {
        var clients = new ClientRepository();
        clients.Add(Make.Client(1, "Иванов Иван Иванович"));
        clients.Add(Make.Client(2, "Петрова Анна Сергеевна"));
        clients.Add(Make.Client(3, "Иванова Мария Петровна"));
        return clients;
    }

    [Fact]
    public void FindByName_PartOfName_FindsAllMatches()
    {
        // «Иванов» входит и в «Иванов», и в «Иванова»
        Assert.Equal(2, Clients().FindByName("Иванов").Count);
    }

    [Fact]
    public void FindByName_IgnoresCase()
    {
        var found = Clients().FindByName("петрова");

        Assert.Single(found);
        Assert.Equal(2, found[0].Id);
    }

    [Fact]
    public void FindByName_NothingFound_ReturnsEmptyList()
    {
        // Пустой результат это не ошибка
        Assert.Empty(Clients().FindByName("Сидоров"));
    }

    [Fact]
    public void FindByName_Null_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => Clients().FindByName(null!));
    }

    // ApartmentRepository.FindByAddress

    [Fact]
    public void FindByAddress_PartOfAddress_IgnoresCase()
    {
        var apartments = new ApartmentRepository();
        apartments.Add(Make.Apartment(1, "ул. Ленина, д. 5, кв. 12"));
        apartments.Add(Make.Apartment(2, "ул. Мира, д. 1, кв. 3"));

        var found = apartments.FindByAddress("ЛЕНИНА");

        Assert.Single(found);
        Assert.Equal(1, found[0].Id);
    }

    [Fact]
    public void FindByAddress_Null_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new ApartmentRepository().FindByAddress(null!));
    }

    // CalloutRepository

    private static readonly Apartment Lenina = Make.Apartment(1);
    private static readonly Apartment Mira = Make.Apartment(2, "ул. Мира");

    private static CalloutRepository Callouts()
    {
        var callouts = new CalloutRepository();
        callouts.Add(Make.Callout(1, Lenina, Make.Date(3, 1, 0, 10)));
        callouts.Add(Make.Callout(2, Lenina, Make.Date(3, 31, 23, 50)));
        callouts.Add(Make.Callout(3, Mira, Make.Date(4, 2, 9, 0)));
        return callouts;
    }

    [Fact]
    public void GetByApartment_ComparesById()
    {
        // Другой объект квартиры с тем же Id
        Assert.Equal(2, Callouts().GetByApartment(Make.Apartment(1)).Count);
    }

    [Fact]
    public void GetByApartment_NoCallouts_ReturnsEmptyList()
    {
        Assert.Empty(Callouts().GetByApartment(Make.Apartment(99)));
    }

    [Fact]
    public void GetByApartment_Null_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => Callouts().GetByApartment(null!));
    }

    [Fact]
    public void GetByPeriod_IncludesFirstAndLastDay()
    {
        // Выезд 31.03 в 23:50 входит в период «с 01.03 по 31.03»
        Assert.Equal(2, Callouts().GetByPeriod(Make.Date(3, 1), Make.Date(3, 31)).Count);
    }

    [Fact]
    public void GetByPeriod_TimeInBoundsIsIgnored()
    {
        // Границы с временем: сравниваются только дни
        Assert.Equal(2, Callouts().GetByPeriod(Make.Date(3, 1, 15, 0), Make.Date(3, 31, 12, 0)).Count);
    }

    [Fact]
    public void GetByPeriod_OneDay_FindsThatDay()
    {
        Assert.Single(Callouts().GetByPeriod(Make.Date(4, 2), Make.Date(4, 2)));
    }

    [Fact]
    public void GetByPeriod_FromAfterTo_Throws()
    {
        Assert.Throws<ArgumentException>(() => Callouts().GetByPeriod(Make.Date(3, 31), Make.Date(3, 1)));
    }
}
