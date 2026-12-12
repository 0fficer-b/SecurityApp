namespace SecurityApp.Models;
/// <summary>
/// Паспорт клиента
/// </summary>
public class Passport
{
    private string _series = "";
    private string _number = "";
    private DateTime _issuedate;
    private string _issuedby = "";

    public string Series { 
        get => _series; 
        set 
        {
            CheckString(value);
            _series = value;
        }  
    }

    public string Number
    {
        get => _number;
        set
        {
            CheckString(value);
            _number = value;
        }
    }

    public string IssuedBy
    {
        get => _issuedby;
        set
        {
            CheckString(value);
            _issuedby = value;
        }
    }

    public DateTime IssueDate { get => _issuedate; set => _issuedate = value; }

    public Passport(string series, string number, DateTime issuedate, string issuedby)
    {
        Series = series;
        Number = number;
        IssueDate = issuedate;
        IssuedBy = issuedby;
    }

    private void CheckString(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
    }
}