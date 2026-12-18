using SecurityApp.Models;

namespace SecurityApp.Tests.Models;

public sealed class ApartmentTests
{
    private static Apartment Create(int houseFloors, int floor) =>
        new Apartment(1, "ул. Ленина, д. 5", houseFloors, true, HouseType.Panel, floor,
            DoorType.Metal, BalconyType.None, "1 комната");

    [Fact]
    public void Constructor_ValidData_SetsAllProperties()
    {
        var apartment = new Apartment(3, "ул. Мира, д. 1, кв. 3", 5, false, HouseType.Brick, 1,
            DoorType.Wooden, BalconyType.Combined, "3 комнаты");

        Assert.Equal(3, apartment.Id);
        Assert.Equal("ул. Мира, д. 1, кв. 3", apartment.Address);
        Assert.Equal(5, apartment.HouseFloors);
        Assert.Equal(1, apartment.Floor);
        Assert.False(apartment.HasCodeLock);
        Assert.Equal(HouseType.Brick, apartment.HouseType);
        Assert.Equal(DoorType.Wooden, apartment.DoorType);
        Assert.Equal(BalconyType.Combined, apartment.BalconyType);
        Assert.Equal("3 комнаты", apartment.PlanDescription);
    }

    [Fact]
    public void Floor_EqualToHouseFloors_IsAllowed()
    {
        Assert.Equal(9, Create(9, 9).Floor);
    }

    [Theory]
    [InlineData(9, 12)]   // 12-й этаж в 9-этажке
    [InlineData(9, 0)]    // нулевого этажа нет
    [InlineData(9, -1)]
    public void Floor_OutsideHouse_Throws(int houseFloors, int floor)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Create(houseFloors, floor));
    }

    [Fact]
    public void HouseFloors_Zero_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Create(0, 1));
    }

    [Fact]
    public void HouseFloors_LessThanFloorAfterCreation_Throws()
    {
        var apartment = Create(9, 5);

        Assert.Throws<ArgumentOutOfRangeException>(() => apartment.HouseFloors = 4);
        Assert.Equal(9, apartment.HouseFloors);
    }

    [Fact]
    public void HouseType_UndefinedValue_Throws()
    {
        var apartment = Create(9, 3);

        // В enum можно записать любое число, проверка Enum.IsDefined это ловит
        Assert.Throws<ArgumentOutOfRangeException>(() => apartment.HouseType = (HouseType)42);
    }

    [Fact]
    public void DoorType_UndefinedValue_Throws()
    {
        var apartment = Create(9, 3);

        Assert.Throws<ArgumentOutOfRangeException>(() => apartment.DoorType = (DoorType)42);
    }

    [Fact]
    public void BalconyType_UndefinedValue_Throws()
    {
        var apartment = Create(9, 3);

        Assert.Throws<ArgumentOutOfRangeException>(() => apartment.BalconyType = (BalconyType)42);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void PlanDescription_Empty_Throws(string description)
    {
        var apartment = Create(9, 3);

        Assert.ThrowsAny<ArgumentException>(() => apartment.PlanDescription = description);
    }

    [Fact]
    public void Address_Empty_Throws()
    {
        Assert.ThrowsAny<ArgumentException>(() => Make.Apartment(1, ""));
    }
}
