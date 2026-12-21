using SecurityApp.Models;
using SecurityApp.Services;

namespace SecurityApp.UI;

/// <summary>Окно добавления квартиры.</summary>
public partial class ApartmentForm : Form
{
    private readonly SecurityDepartment _department;

    public ApartmentForm(SecurityDepartment department)
    {
        InitializeComponent();
        _department = department;

        // Названия идут в том же порядке, что и значения перечислений,
        // поэтому номер выбранной строки равен значению перечисления
        foreach (var type in Enum.GetValues<HouseType>()) houseTypeBox.Items.Add(UiHelper.ToText(type));
        foreach (var type in Enum.GetValues<DoorType>()) doorTypeBox.Items.Add(UiHelper.ToText(type));
        foreach (var type in Enum.GetValues<BalconyType>()) balconyTypeBox.Items.Add(UiHelper.ToText(type));
        houseTypeBox.SelectedIndex = 0;
        doorTypeBox.SelectedIndex = 0;
        balconyTypeBox.SelectedIndex = 0;
    }

    private void okButton_Click(object sender, EventArgs e)
    {
        if (addressBox.Text.Trim() == "" || planBox.Text.Trim() == "")
        {
            UiHelper.ShowError("Заполните адрес и описание плана");
            return;
        }

        try
        {
            _department.Apartments.Add(new Apartment(UiHelper.NextId(_department.Apartments), addressBox.Text,
                (int)houseFloorsBox.Value, codeLockBox.Checked, (HouseType)houseTypeBox.SelectedIndex, (int)floorBox.Value,
                (DoorType)doorTypeBox.SelectedIndex, (BalconyType)balconyTypeBox.SelectedIndex, planBox.Text));
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            UiHelper.ShowError(ex.Message);
        }
    }
}
