using SecurityApp.Models;

namespace SecurityApp.UI;

/// <summary>Окно оформления результата выезда: причина, кражи, задержание.</summary>
public partial class CalloutResultForm : Form
{
    private readonly Callout _callout;
    private readonly List<StolenItem> _stolenItems = new List<StolenItem>();

    public CalloutResultForm(Callout callout)
    {
        InitializeComponent();
        _callout = callout;
        calloutLabel.Text = $"Выезд {callout.Id} от {callout.CalledAt:dd.MM.yyyy HH:mm}, {callout.Apartment.Address}";
        detentionDatePicker.Value = callout.CalledAt;
        foreach (var reason in Enum.GetValues<CallReason>()) reasonBox.Items.Add(UiHelper.ToText(reason));
    }

    // Кражи и задержание доступны только при проникновении посторонних
    private void reasonBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        intrusionGroup.Enabled = (CallReason)reasonBox.SelectedIndex == CallReason.Intrusion;
    }

    private void addStolenButton_Click(object sender, EventArgs e)
    {
        if (stolenNameBox.Text.Trim() == "")
        {
            UiHelper.ShowError("Введите название вещи");
            return;
        }

        _stolenItems.Add(new StolenItem(stolenNameBox.Text, stolenValueBox.Value));
        stolenBox.Items.Add($"{stolenNameBox.Text}: {stolenValueBox.Value:N2} руб.");
        stolenNameBox.Clear();
    }

    private void okButton_Click(object sender, EventArgs e)
    {
        if (reasonBox.SelectedIndex == -1)
        {
            UiHelper.ShowError("Выберите причину вызова");
            return;
        }

        var reason = (CallReason)reasonBox.SelectedIndex;
        bool detained = reason == CallReason.Intrusion && detentionBox.Checked;
        if (detained && detentionNumberBox.Text.Trim() == "")
        {
            UiHelper.ShowError("Введите номер протокола");
            return;
        }

        // Всё проверено до SetCallReason: причину можно установить только один раз
        _callout.SetCallReason(reason);
        if (reason == CallReason.Intrusion)
        {
            foreach (var item in _stolenItems) _callout.AddStolenItem(item);
            _callout.DepartmentAtFault = faultBox.Checked;
        }
        if (detained)
        {
            _callout.SetDetention(new DetentionDocument(detentionNumberBox.Text, detentionDatePicker.Value.Date, detentionTextBox.Text));
        }
        DialogResult = DialogResult.OK;
    }
}
