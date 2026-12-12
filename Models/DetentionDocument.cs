using System.Xml.Linq;

namespace SecurityApp.Models;
/// <summary>
/// Документ о задержании; сведения о документе, оформленном при задержании, для передачи органам
/// </summary>
public class DetentionDocument
{
    private string _number = "";
    private DateTime _date;
    private string _description = "";

    public string Number
    {
        get => _number;
        set
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            _number = value;
        }
    }

    public DateTime Date { get => _date; set => _date = value; }

    public string Description
    {
        get => _description; set => _description = value;
    }

    public DetentionDocument(string number, DateTime date, string description)
    {
        Number = number;
        Date = date;
        Description = description;
    }
}