using SecurityApp.Models;
using SecurityApp.Services;

namespace SecurityApp.UI;

/// <summary>Окно добавления клиента.</summary>
public partial class ClientForm : Form
{
    private readonly SecurityDepartment _department;

    public ClientForm(SecurityDepartment department)
    {
        InitializeComponent();
        _department = department;
    }

    private void okButton_Click(object sender, EventArgs e)
    {
        foreach (var box in new[] { fullNameBox, addressBox, phoneBox, seriesBox, numberBox, issuedByBox })
        {
            if (box.Text.Trim() == "")
            {
                UiHelper.ShowError("Заполните все поля");
                return;
            }
        }

        try
        {
            var passport = new Passport(seriesBox.Text, numberBox.Text, issueDatePicker.Value.Date, issuedByBox.Text);
            _department.Clients.Add(new Client(UiHelper.NextId(_department.Clients),
                fullNameBox.Text, addressBox.Text, phoneBox.Text, passport));
            DialogResult = DialogResult.OK;   // закрывает окно
        }
        catch (Exception ex)
        {
            UiHelper.ShowError(ex.Message);
        }
    }
}
