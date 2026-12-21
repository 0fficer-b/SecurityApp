using SecurityApp.Models;
using SecurityApp.Services;

namespace SecurityApp.Tests.Services;

public sealed class DataStorageTests : IDisposable
{
    private readonly string _path = Path.GetTempFileName();

    // Выполняется после каждого теста: удаляет временный файл
    public void Dispose() => File.Delete(_path);

    private SecurityDepartment SaveAndLoad()
    {
        var department = new SecurityDepartment();
        TestData.Fill(department);
        DataStorage.Save(department, _path);
        return DataStorage.Load(_path);
    }

    [Fact]
    public void SaveAndLoad_KeepsAllObjects()
    {
        var loaded = SaveAndLoad();

        Assert.Equal(3, loaded.Clients.GetAll().Count);
        Assert.Equal(4, loaded.Apartments.GetAll().Count);
        Assert.Equal("1.png", loaded.Apartments.GetById(1)!.PlanImage);
        Assert.Equal(2, loaded.Crews.GetAll().Count);
        Assert.Equal(3, loaded.Contracts.GetAll().Count);
        Assert.Equal(5, loaded.Callouts.GetAll().Count);
    }

    [Fact]
    public void SaveAndLoad_KeepsCalloutResult()
    {
        var callout = SaveAndLoad().Callouts.GetById(2)!;

        Assert.Equal(CallReason.Intrusion, callout.Reason);
        Assert.Equal(new DateTime(2026, 6, 2, 3, 40, 0), callout.CalledAt);
        Assert.Equal(2, callout.StolenItems.Count);
        Assert.Equal("45", callout.Detention?.Number);
        Assert.True(callout.DepartmentAtFault);
    }

    [Fact]
    public void SaveAndLoad_KeepsPayments()
    {
        var loaded = SaveAndLoad();

        Assert.Equal(1600m, loaded.Contracts.GetById(17)!.GetMonthlyTotal());
        Assert.Equal(1500m, loaded.Payments.CalculateFine(loaded.Callouts.GetById(1)!));
        Assert.Equal(80000m, loaded.Payments.CalculateInsurance(loaded.Callouts.GetById(2)!));
    }

    [Fact]
    public void Load_UnknownClientInContract_Throws()
    {
        // Договор ссылается на клиента, которого в файле нет
        File.WriteAllText(_path, """
            { "Contracts": [ { "Id": 1, "ClientId": 99, "StartDate": "2026-01-01", "EndDate": "2026-12-31" } ] }
            """);

        Assert.Throws<InvalidOperationException>(() => DataStorage.Load(_path));
    }
}
