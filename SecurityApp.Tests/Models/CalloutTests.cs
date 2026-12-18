using SecurityApp.Models;

namespace SecurityApp.Tests.Models;

public sealed class CalloutTests
{
    private static Callout WithReason(CallReason reason)
    {
        var callout = Make.Callout();
        callout.SetCallReason(reason);
        return callout;
    }

    // Создание

    [Fact]
    public void NewCallout_HasNoReasonNoTheftNoDetention()
    {
        var callout = Make.Callout();

        Assert.Null(callout.Reason);
        Assert.False(callout.HasTheft());
        Assert.Equal(0m, callout.GetStolenTotal());
        Assert.Null(callout.Detention);
        Assert.False(callout.DepartmentAtFault);
    }

    [Fact]
    public void Constructor_NullApartment_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new Callout(1, null!, DateTime.Now, Make.Crew()));
    }

    [Fact]
    public void Constructor_NullCrew_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new Callout(1, Make.Apartment(), DateTime.Now, null!));
    }

    [Fact]
    public void Constructor_NegativeId_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Make.Callout(-1));
    }

    // Причина

    [Fact]
    public void SetCallReason_FirstTime_SetsReason()
    {
        Assert.Equal(CallReason.Intrusion, WithReason(CallReason.Intrusion).Reason);
    }

    [Fact]
    public void SetCallReason_SecondTime_Throws()
    {
        var callout = WithReason(CallReason.FalseAlarm);

        Assert.Throws<ArgumentException>(() => callout.SetCallReason(CallReason.Intrusion));
        Assert.Equal(CallReason.FalseAlarm, callout.Reason);   // Причина не должна поменяться
    }

    [Fact]
    public void SetCallReason_UndefinedValue_Throws()
    {
        var callout = Make.Callout();

        Assert.ThrowsAny<ArgumentException>(() => callout.SetCallReason((CallReason)42));
        Assert.Null(callout.Reason);
    }

    // Кражи

    [Fact]
    public void AddStolenItem_Intrusion_AddsAndSums()
    {
        var callout = WithReason(CallReason.Intrusion);

        callout.AddStolenItem(new StolenItem("Ноутбук", 70000));
        callout.AddStolenItem(new StolenItem("Украшения", 30000));

        Assert.True(callout.HasTheft());
        Assert.Equal(2, callout.StolenItems.Count);
        Assert.Equal(100000m, callout.GetStolenTotal());
    }

    [Fact]
    public void AddStolenItem_BeforeReason_Throws()
    {
        var callout = Make.Callout();

        Assert.Throws<ArgumentException>(() => callout.AddStolenItem(new StolenItem("Ноутбук", 70000)));
        Assert.False(callout.HasTheft());
    }

    [Theory]
    [InlineData(CallReason.FalseAlarm)]
    [InlineData(CallReason.DisarmViolation)]
    public void AddStolenItem_NotIntrusion_Throws(CallReason reason)
    {
        var callout = WithReason(reason);

        Assert.Throws<ArgumentException>(() => callout.AddStolenItem(new StolenItem("Ноутбук", 70000)));
    }

    [Fact]
    public void AddStolenItem_Null_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => WithReason(CallReason.Intrusion).AddStolenItem(null!));
    }

    // Задержание

    [Fact]
    public void SetDetention_Intrusion_SetsDocument()
    {
        var callout = WithReason(CallReason.Intrusion);

        callout.SetDetention(new DetentionDocument("45", Make.Date(6, 2), ""));

        Assert.Equal("45", callout.Detention?.Number);
    }

    [Fact]
    public void SetDetention_SecondTime_ReplacesDocument()
    {
        var callout = WithReason(CallReason.Intrusion);
        callout.SetDetention(new DetentionDocument("45", Make.Date(6, 2), ""));

        callout.SetDetention(new DetentionDocument("46", Make.Date(6, 2), "Исправлен номер"));

        Assert.Equal("46", callout.Detention?.Number);
    }

    [Fact]
    public void SetDetention_BeforeReason_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            Make.Callout().SetDetention(new DetentionDocument("45", DateTime.Today, "")));
    }

    [Theory]
    [InlineData(CallReason.FalseAlarm)]
    [InlineData(CallReason.DisarmViolation)]
    public void SetDetention_NotIntrusion_Throws(CallReason reason)
    {
        // Задержать можно только вора, клиенту, нарушившему правила, только штраф
        Assert.Throws<ArgumentException>(() =>
            WithReason(reason).SetDetention(new DetentionDocument("45", DateTime.Today, "")));
    }

    [Fact]
    public void SetDetention_Null_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => WithReason(CallReason.Intrusion).SetDetention(null!));
    }
}
