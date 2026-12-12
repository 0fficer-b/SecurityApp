using SecurityApp.Data;

namespace SecurityApp.Models;

public class Apartment : IEntity
{
    private int _id;
    private string _address = "";
    private int _houseFloors;
    private HouseType _houseType;
    private int _floor;
    private DoorType _doorType;
    private BalconyType _balconyType;
    private string _planFilePath = "";

    public int Id
    {
        get => _id;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);
            _id = value;
        }
    }

    public string Address
    {
        get => _address;
        set
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            _address = value;
        }
    }

    public int HouseFloors
    {
        get => _houseFloors;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            if (value < _floor) throw new ArgumentOutOfRangeException(nameof(value), $"Этажей минимум {_floor}");
            _houseFloors = value;
        }
    }

    public bool HasCodeLock { get; set; }
    
    public HouseType HouseType
    {
        get => _houseType;
        set
        {
            if (!Enum.IsDefined(typeof(HouseType), value)) throw new ArgumentOutOfRangeException(nameof(value), "Такого типа дома нет");
            _houseType = value;
        }
    }

    public int Floor
    {
        get => _floor;
        set
        {
            if (value <= 0 || value > _houseFloors) throw new ArgumentOutOfRangeException(nameof(value), "Такого этажа не существует");
            _floor = value;
        }
    }

    public DoorType DoorType
    {
        get => _doorType;
        set
        {
            if (!Enum.IsDefined(typeof(DoorType), value)) throw new ArgumentOutOfRangeException(nameof(value), "Такого типа двери нет");
            _doorType = value;
        }
    }

    public BalconyType BalconyType
    {
        get => _balconyType;
        set
        {
            if (!Enum.IsDefined(typeof(BalconyType), value)) throw new ArgumentOutOfRangeException(nameof(value), "Такого типа балкона нет");
            _balconyType = value;
        }
    }

    public string PlanFilePath
    {
        get => _planFilePath;
        set
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            _planFilePath = value;
        }
    }

    public Apartment(int id, string address, int housefloors, bool hascodelock, HouseType houseType, int floor, DoorType doorType,  BalconyType balconyType,  string planFilePath)
    {
        Id = id;
        Address = address;
        HouseFloors = housefloors;
        HasCodeLock = hascodelock;
        HouseType = houseType;
        Floor = floor;
        DoorType = doorType;
        BalconyType = balconyType;
        PlanFilePath = planFilePath;
    }
}