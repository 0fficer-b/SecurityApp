using SecurityApp.Data;

namespace SecurityApp.Models;

public class Crew : IEntity
{
    private int _id;

    private string _commanderName = "";

    public int Id
    {
        get => _id;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);
            _id = value;
        }
    }

    public string CommanderName
    {
        get => _commanderName;
        set
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            _commanderName = value;
        }
    }

    public Crew(int id, string commanderName)
    {
        Id = id;
        CommanderName = commanderName;
    }
}