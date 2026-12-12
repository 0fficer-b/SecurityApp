using SecurityApp.Data;

namespace SecurityApp.Models;

public class Client : IEntity
{
    private int _id;
    private string _fullName = "";
    private string _address = "";
    private string _phone = "";
    private Passport _passport = null!;

    public int Id
    {
        get => _id;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);
            _id = value;
        }
    }

    public string FullName
    {
        get => _fullName;
        set
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            _fullName = value;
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

    public string Phone
    {
        get => _phone;
        set
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            _phone = value;
        }
    }

    public Passport Passport
    {
        get => _passport;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            _passport = value;
        }
    }

    public Client(int id, string fullName, string address, string phone, Passport passport)
    {
        Id = id;
        FullName = fullName;
        Address = address;
        Phone = phone;
        Passport = passport;
    }
}