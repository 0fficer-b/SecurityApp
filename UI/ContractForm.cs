using SecurityApp.Models;
using SecurityApp.Services;

namespace SecurityApp.UI;

/// <summary>Окно заключения договора.</summary>
public partial class ContractForm : Form
{
    private readonly SecurityDepartment _department;
    private readonly List<ContractItem> _items = new List<ContractItem>();

    public ContractForm(SecurityDepartment department)
    {
        InitializeComponent();
        _department = department;

        // DisplayMember - какое свойство объекта показывать в списке
        clientBox.DisplayMember = "FullName";
        clientBox.DataSource = department.Clients.GetAll();
        apartmentBox.DisplayMember = "Address";
        apartmentBox.DataSource = department.Apartments.GetAll();
        endPicker.Value = startPicker.Value.AddYears(1);
    }

    private void addItemButton_Click(object sender, EventArgs e)
    {
        var apartment = (Apartment?)apartmentBox.SelectedItem;
        if (apartment == null) return;

        _items.Add(new ContractItem(apartment, feeBox.Value));
        itemsBox.Items.Add($"{apartment.Address}: {feeBox.Value:N2} руб.");
    }

    private void clearItemsButton_Click(object sender, EventArgs e)
    {
        _items.Clear();
        itemsBox.Items.Clear();
    }

    private void okButton_Click(object sender, EventArgs e)
    {
        var client = (Client?)clientBox.SelectedItem;
        if (client == null)
        {
            UiHelper.ShowError("Сначала добавьте клиента");
            return;
        }

        try
        {
            // Даты, повтор квартир и пересечение с другими договорами проверяют Contract и ContractRepository
            _department.Contracts.Add(new Contract(UiHelper.NextId(_department.Contracts), client,
                startPicker.Value.Date, endPicker.Value.Date, fineBox.Value, rateBox.Value, termsBox.Text, _items));
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            UiHelper.ShowError(ex.Message);
        }
    }
}
