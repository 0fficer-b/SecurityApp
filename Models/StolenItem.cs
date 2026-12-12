namespace SecurityApp.Models;
/// <summary>
/// Украденная вещь и ее цена
/// </summary>
public class StolenItem
{
    private string _name = "";
    private decimal _estimatedvalue;

    public string Name
    {
        get => _name;
        set
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            _name = value;
        }
    }

    public decimal EstimatedValue
    {
        get => _estimatedvalue;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            _estimatedvalue = value;
        }
    }

    public StolenItem(string name, decimal estimatedvalue)
    {
        Name = name;
        EstimatedValue = estimatedvalue;
    }
}