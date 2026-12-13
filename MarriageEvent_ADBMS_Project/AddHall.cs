namespace MarriageEvent_ADBMS_Project;

public partial class AddHall : Form
{
    public AddHall()
    {
        InitializeComponent();
        CrudForm.Attach(this, "hall", new[] { ("hall_id", "int", true), ("name", "string", true), ("capacity", "int", true), ("location", "string", true), ("price", "decimal", true) }, new TextBox[] { txtHallId, txtName, txtCapacity, txtLocation, txtPrice }, dgvRecords, btnAdd, btnUpdate, btnDelete, btnClear, btnBack);
    }
}
