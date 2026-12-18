using SecurityApp.Services;

namespace SecurityApp.Tests.Services;


public sealed class TestDataTests
{
    private readonly SecurityDepartment _department;


    public TestDataTests()
    {
        _department = new SecurityDepartment();
        TestData.Fill(_department);
    }

    [Fact]
    public void Fill_CreatesAllObjects()
    {
        Assert.Equal(3, _department.Clients.GetAll().Count);
        Assert.Equal(4, _department.Apartments.GetAll().Count);
        Assert.Equal(2, _department.Crews.GetAll().Count);
        Assert.Equal(3, _department.Contracts.GetAll().Count);
        Assert.Equal(5, _department.Callouts.GetAll().Count);
    }

    [Fact]
    public void Fill_IvanovContract_Costs1600PerMonth()
    {
        Assert.Equal(1600m, _department.Contracts.GetById(17)!.GetMonthlyTotal());
    }

    [Fact]
    public void Fill_Callout1_Fine1500()
    {
        Assert.Equal(1500m, _department.Payments.CalculateFine(_department.Callouts.GetById(1)!));
    }

    [Fact]
    public void Fill_Callout2_Insurance80000()
    {
        Assert.Equal(80000m, _department.Payments.CalculateInsurance(_department.Callouts.GetById(2)!));
    }

    [Fact]
    public void Fill_Callout4_NoInsuranceBecauseDepartmentNotAtFault()
    {
        Assert.Equal(0m, _department.Payments.CalculateInsurance(_department.Callouts.GetById(4)!));
    }

    [Fact]
    public void Fill_Callout5_ReasonNotSet()
    {
        Assert.Null(_department.Callouts.GetById(5)!.Reason);
    }

    [Fact]
    public void Fill_Null_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => TestData.Fill(null!));
    }
}
