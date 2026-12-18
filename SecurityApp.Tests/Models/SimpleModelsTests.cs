using SecurityApp.Models;

namespace SecurityApp.Tests.Models;

/// <summary>Passport, Client, Crew, StolenItem, DetentionDocument, ContractItem.</summary>
public sealed class SimpleModelsTests
{
    // Passport

    [Fact]
    public void Passport_ValidData_IsCreated()
    {
        var passport = new Passport("4510", "123456", new DateTime(2015, 4, 20), "ОВД");

        Assert.Equal("4510", passport.Series);
        Assert.Equal("123456", passport.Number);
        Assert.Equal("ОВД", passport.IssuedBy);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Passport_EmptySeries_Throws(string? series)
    {

        Assert.ThrowsAny<ArgumentException>(() => new Passport(series!, "123456", DateTime.Today, "ОВД"));
    }

    [Fact]
    public void Passport_ChangeNumberToEmpty_Throws()
    {
        var passport = Make.Passport();

        Assert.ThrowsAny<ArgumentException>(() => passport.Number = "");
        Assert.Equal("123456", passport.Number);   // Неправильное значение не должно записаться
    }

    // Client

    [Fact]
    public void Client_ValidData_IsCreated()
    {
        var client = Make.Client(5, "Петрова Анна");

        Assert.Equal(5, client.Id);
        Assert.Equal("Петрова Анна", client.FullName);
        Assert.NotNull(client.Passport);
    }

    [Fact]
    public void Client_NegativeId_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Make.Client(-1));
    }

    [Fact]
    public void Client_ZeroId_IsAllowed()
    {
        Assert.Equal(0, Make.Client(0).Id);
    }

    [Fact]
    public void Client_EmptyFullName_Throws()
    {
        Assert.ThrowsAny<ArgumentException>(() => Make.Client(1, " "));
    }

    [Fact]
    public void Client_NullPassport_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new Client(1, "Иванов", "Адрес", "+7", null!));
    }

    // Crew

    [Fact]
    public void Crew_EmptyCommander_Throws()
    {
        Assert.ThrowsAny<ArgumentException>(() => new Crew(1, ""));
    }

    // StolenItem

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void StolenItem_NotPositiveValue_Throws(int value)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new StolenItem("Ноутбук", value));
    }

    [Fact]
    public void StolenItem_EmptyName_Throws()
    {
        Assert.ThrowsAny<ArgumentException>(() => new StolenItem("", 1000));
    }

    // DetentionDocument

    [Fact]
    public void DetentionDocument_EmptyNumber_Throws()
    {
        Assert.ThrowsAny<ArgumentException>(() => new DetentionDocument("", DateTime.Today, "Описание"));
    }

    [Fact]
    public void DetentionDocument_EmptyDescription_IsAllowed()
    {
        var document = new DetentionDocument("45", DateTime.Today, "");

        Assert.Equal("", document.Description);
    }

    // ContractItem

    [Fact]
    public void ContractItem_NullApartment_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new ContractItem(null!, 1000));
    }

    [Fact]
    public void ContractItem_ZeroFee_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ContractItem(Make.Apartment(), 0));
    }
}
