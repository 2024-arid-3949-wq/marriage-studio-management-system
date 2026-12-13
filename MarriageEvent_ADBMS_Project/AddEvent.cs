namespace MarriageEvent_ADBMS_Project;

public partial class AddEvent : Form
{
    public AddEvent()
    {
        InitializeComponent();
        CrudForm.Attach(this, "event", new[] { ("event_id", "int", true), ("type", "string", true), ("date", "date", true), ("time", "time", true), ("status", "string", true) }, new TextBox[] { txtEventId, txtType, txtDate, txtTime, txtStatus }, dgvRecords, btnAdd, btnUpdate, btnDelete, btnClear, btnBack);
    }
}
