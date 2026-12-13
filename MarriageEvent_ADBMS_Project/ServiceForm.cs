namespace MarriageEvent_ADBMS_Project;

public partial class ServiceForm : Form
{
    public ServiceForm()
    {
        InitializeComponent();
        CrudForm.Attach(this, "service", new[] { ("service_id", "int", true), ("name", "string", true), ("price", "decimal", true), ("details", "string", false) }, new TextBox[] { txtServiceId, txtName, txtPrice, txtDetails }, dgvRecords, btnAdd, btnUpdate, btnDelete, btnClear, btnBack);
    }
}
