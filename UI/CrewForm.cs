using SecurityApp.Models;
using SecurityApp.Services;

namespace SecurityApp.UI;

/// <summary>Окно добавления экипажа.</summary>
public partial class CrewForm : Form
{
    private readonly SecurityDepartment _department;

    public CrewForm(SecurityDepartment department)
    {
        InitializeComponent();
        _department = department;
    }

    private void okButton_Click(object sender, EventArgs e)
    {
        if (commanderBox.Text.Trim() == "")
        {
            UiHelper.ShowError("Введите ФИО командира");
            return;
        }

        _department.Crews.Add(new Crew(UiHelper.NextId(_department.Crews), commanderBox.Text));
        DialogResult = DialogResult.OK;
    }
}
