using SecurityApp.Models;
using SecurityApp.Services;

namespace SecurityApp.UI;

/// <summary>Окно регистрации выезда.</summary>
public partial class CalloutForm : Form
{
    private readonly SecurityDepartment _department;

    public CalloutForm(SecurityDepartment department)
    {
        InitializeComponent();
        _department = department;

        apartmentBox.DisplayMember = "Address";
        apartmentBox.DataSource = department.Apartments.GetAll();
        crewBox.DisplayMember = "CommanderName";
        crewBox.DataSource = department.Crews.GetAll();
    }

    private void okButton_Click(object sender, EventArgs e)
    {
        var apartment = (Apartment?)apartmentBox.SelectedItem;
        var crew = (Crew?)crewBox.SelectedItem;
        if (apartment == null || crew == null)
        {
            UiHelper.ShowError("Выберите квартиру и экипаж");
            return;
        }

        try
        {
            // Есть ли действующий договор, проверяет RegisterCallout
            _department.RegisterCallout(new Callout(UiHelper.NextId(_department.Callouts), apartment, calledAtPicker.Value, crew));
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            UiHelper.ShowError(ex.Message);
        }
    }
}
